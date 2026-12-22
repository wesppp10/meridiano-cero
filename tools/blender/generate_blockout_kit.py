"""
Meridiano Cero — Generador de Kit Modular 3D de Blockout para Blender 4.x.

Ejecutar en modo headless desde la raíz del repo:
    blender --background --python tools/blender/generate_blockout_kit.py

O abrir en el Scripting Tab de Blender y pulsar Run Script.
Exporta mallas limpias en escala 1u = 1m (.glb) listas para arrastrar a Unity 6 (URP),
siguiendo las métricas arquitectónicas de docs/06_DISENO_DE_NIVELES.md.
"""

import math
import os
import sys

try:
    import bpy
    import bmesh
except ImportError:
    print(
        "[ERROR] Este script debe ejecutarse dentro de Blender:\n"
        "  blender --background --python tools/blender/generate_blockout_kit.py"
    )
    sys.exit(1)


SCRIPT_DIR = os.path.dirname(os.path.abspath(__file__))
REPO_ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, "..", ".."))
EXPORT_DIR = os.path.join(REPO_ROOT, "assets_source", "blender", "export")


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_material(name, rgba, metallic=0.0, roughness=0.45, emission=None, emission_strength=0.0):
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        if emission is not None and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = emission
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat


def create_materials():
    return {
        "alabaster": make_material("M_Porcelain_Alabaster", (0.918, 0.894, 0.843, 1.0), metallic=0.0, roughness=0.35),
        "obsidian": make_material("M_Slate_Obsidian", (0.122, 0.141, 0.169, 1.0), metallic=0.1, roughness=0.55),
        "brass": make_material("M_Brass_Hammered", (0.776, 0.592, 0.286, 1.0), metallic=0.95, roughness=0.42),
        "verdigris": make_material("M_Verdigris_Copper", (0.306, 0.541, 0.498, 1.0), metallic=0.4, roughness=0.62),
        "amber": make_material(
            "M_Emission_SolarAmber",
            (1.0, 0.682, 0.169, 1.0),
            metallic=0.0,
            roughness=0.2,
            emission=(1.0, 0.682, 0.169, 1.0),
            emission_strength=3.5,
        ),
        "cobalt": make_material(
            "M_Emission_CobaltQuartz",
            (0.231, 0.553, 1.0, 1.0),
            metallic=0.0,
            roughness=0.15,
            emission=(0.231, 0.553, 1.0, 1.0),
            emission_strength=4.0,
        ),
    }


def apply_transform(obj):
    bpy.ops.object.select_all(action="DESELECT")
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)


def add_bevel(obj, width=0.06, segments=2):
    mod = obj.modifiers.new(name="Bevel", type="BEVEL")
    mod.width = width
    mod.segments = segments
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.modifier_apply(modifier=mod.name)


def export_glb(objs, filename):
    os.makedirs(EXPORT_DIR, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.select_set(True)
    path = os.path.join(EXPORT_DIR, filename)
    bpy.ops.export_scene.gltf(
        filepath=path,
        use_selection=True,
        export_format="GLB",
        export_yup=True,
        export_apply=True,
    )
    print(f"[EXPORT] {path}")


def build_platform_8x8(mats):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, -0.5))
    base = bpy.context.active_object
    base.name = "SM_Platform_8x8"
    base.scale = (8.0, 8.0, 1.0)
    apply_transform(base)
    add_bevel(base, width=0.08, segments=2)
    base.data.materials.append(mats["alabaster"])

    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, -0.95))
    trim = bpy.context.active_object
    trim.name = "SM_Platform_8x8_BrassTrim"
    trim.scale = (8.24, 8.24, 0.18)
    apply_transform(trim)
    trim.data.materials.append(mats["brass"])

    export_glb([base, trim], "SM_Platform_8x8.glb")


def build_ramp_coilslide(mats):
    # Rampa de 22 grados (10 m de avance horizontal, ~4.04 m de altura, 5 m de ancho)
    width = 5.0
    length = 10.0
    height = math.tan(math.radians(22.0)) * length

    mesh = bpy.data.meshes.new("SM_Ramp_CoilSlide_Mesh")
    obj = bpy.data.objects.new("SM_Ramp_CoilSlide", mesh)
    bpy.context.collection.objects.link(obj)

    bm = bmesh.new()
    hw = width * 0.5
    v0 = bm.verts.new((-hw, 0.0, 0.0))
    v1 = bm.verts.new((hw, 0.0, 0.0))
    v2 = bm.verts.new((hw, length, 0.0))
    v3 = bm.verts.new((-hw, length, 0.0))
    v4 = bm.verts.new((-hw, length, height))
    v5 = bm.verts.new((hw, length, height))

    bm.faces.new((v0, v3, v2, v1))  # base
    bm.faces.new((v0, v1, v5, v4))  # rampa inclinada
    bm.faces.new((v3, v4, v5, v2))  # trasera
    bm.faces.new((v0, v4, v3))      # lado izq
    bm.faces.new((v1, v2, v5))      # lado der
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()

    obj.data.materials.append(mats["brass"])
    export_glb([obj], "SM_Ramp_CoilSlide.glb")


def build_wallrun_plate(mats):
    # Panel lateral de Wall-Skim: 12 m largo x 4 m alto x 0.4 m grosor
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, 2.0))
    panel = bpy.context.active_object
    panel.name = "SM_WallRun_Plate"
    panel.scale = (0.4, 12.0, 4.0)
    apply_transform(panel)
    add_bevel(panel, width=0.05, segments=2)
    panel.data.materials.append(mats["brass"])

    # Dos franjas emisivas ámbar horizontales que comunican dirección
    strips = []
    for z in (1.3, 2.7):
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.22, 0.0, z))
        s = bpy.context.active_object
        s.name = f"SM_WallRun_Strip_{z:.1f}"
        s.scale = (0.04, 11.4, 0.14)
        apply_transform(s)
        s.data.materials.append(mats["amber"])
        strips.append(s)

    export_glb([panel] + strips, "SM_WallRun_Plate.glb")


def build_pendulum_node(mats):
    bpy.ops.mesh.primitive_torus_add(
        major_radius=1.0,
        minor_radius=0.14,
        major_segments=32,
        minor_segments=12,
        location=(0.0, 0.0, 0.0),
        rotation=(math.pi * 0.5, 0.0, 0.0),
    )
    ring = bpy.context.active_object
    ring.name = "SM_Pendulum_Node_Ring"
    ring.data.materials.append(mats["brass"])

    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=0.38, location=(0.0, 0.0, 0.0))
    core = bpy.context.active_object
    core.name = "SM_Pendulum_Node_Core"
    core.data.materials.append(mats["amber"])

    export_glb([ring, core], "SM_Pendulum_Node.glb")


def build_pillar_fluted(mats):
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.95, depth=10.0, location=(0.0, 0.0, 5.0))
    col = bpy.context.active_object
    col.name = "SM_Pillar_Fluted"
    col.data.materials.append(mats["alabaster"])

    parts = [col]
    for idx, z in enumerate((0.4, 9.6)):
        bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=1.28, depth=0.8, location=(0.0, 0.0, z))
        cap = bpy.context.active_object
        cap.name = f"SM_Pillar_Cap_{idx}"
        cap.data.materials.append(mats["brass"])
        parts.append(cap)

    export_glb(parts, "SM_Pillar_Fluted.glb")


def build_giant_gear(mats, teeth=24, outer_r=8.0, inner_r=6.8, hole_r=4.6, thickness=0.9):
    mesh = bpy.data.meshes.new("SM_Giant_Gear_Mesh")
    obj = bpy.data.objects.new("SM_Giant_Gear", mesh)
    bpy.context.collection.objects.link(obj)
    bm = bmesh.new()

    step = (2.0 * math.pi) / (teeth * 4)
    ring_outer = []
    ring_inner = []
    for i in range(teeth * 4):
        angle = i * step
        phase = i % 4
        r = outer_r if phase in (1, 2) else inner_r
        ring_outer.append(bm.verts.new((math.cos(angle) * r, math.sin(angle) * r, -thickness * 0.5)))
        ring_inner.append(bm.verts.new((math.cos(angle) * hole_r, math.sin(angle) * hole_r, -thickness * 0.5)))

    n = len(ring_outer)
    bottom_faces = []
    for i in range(n):
        j = (i + 1) % n
        bottom_faces.append(bm.faces.new((ring_inner[i], ring_outer[i], ring_outer[j], ring_inner[j])))

    extruded = bmesh.ops.extrude_face_region(bm, geom=bottom_faces)
    top_verts = [g for g in extruded["geom"] if isinstance(g, bmesh.types.BMVert)]
    bmesh.ops.translate(bm, verts=top_verts, vec=(0.0, 0.0, thickness))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(mesh)
    bm.free()

    obj.data.materials.append(mats["brass"])
    export_glb([obj], "SM_Giant_Gear.glb")


def build_gravity_strip(mats):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, -0.25))
    slab = bpy.context.active_object
    slab.name = "SM_Gravity_Strip"
    slab.scale = (4.0, 14.0, 0.5)
    apply_transform(slab)
    add_bevel(slab, width=0.05, segments=2)
    slab.data.materials.append(mats["obsidian"])

    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0.0, 0.0, 0.03))
    inlay = bpy.context.active_object
    inlay.name = "SM_Gravity_Strip_Quartz"
    inlay.scale = (2.8, 13.4, 0.06)
    apply_transform(inlay)
    inlay.data.materials.append(mats["cobalt"])

    export_glb([slab, inlay], "SM_Gravity_Strip.glb")


def main():
    builders = [
        build_platform_8x8,
        build_ramp_coilslide,
        build_wallrun_plate,
        build_pendulum_node,
        build_pillar_fluted,
        build_giant_gear,
        build_gravity_strip,
    ]
    for builder in builders:
        clear_scene()
        mats = create_materials()
        builder(mats)
    print(f"\n[LISTO] Se exportaron {len(builders)} piezas modulares .glb a: {EXPORT_DIR}")


if __name__ == "__main__":
    main()
