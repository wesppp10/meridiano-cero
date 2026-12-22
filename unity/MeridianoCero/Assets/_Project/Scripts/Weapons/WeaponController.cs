using System.Collections.Generic;
using MeridianoCero.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MeridianoCero.Weapons
{
    /// <summary>
    /// Gestiona el cambio progresivo de armas (1-5 / rueda del ratón) y enruta los inputs
    /// de disparo primario, alt-fire y recarga activa Sobrecuerda hacia el arma activa.
    /// </summary>
    public class WeaponController : MonoBehaviour
    {
        [SerializeField] private List<WeaponBase> weapons = new List<WeaponBase>();
        [SerializeField] private ProgressionState progression;

        public WeaponBase ActiveWeapon => (_activeIndex >= 0 && _activeIndex < weapons.Count) ? weapons[_activeIndex] : null;
        private int _activeIndex;

        private void Start()
        {
            EquipIndex(0);
        }

        public void SetWeapons(List<WeaponBase> list)
        {
            weapons = list;
            EquipIndex(0);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;

            HandleSwitchInput(kb, mouse);

            WeaponBase active = ActiveWeapon;
            if (active == null || mouse == null) return;

            bool fire = active.Data != null && active.Data.isAutomatic
                ? mouse.leftButton.isPressed
                : mouse.leftButton.wasPressedThisFrame;

            if (fire) active.TryPrimaryFire();
            if (mouse.rightButton.wasPressedThisFrame) active.TryAltFire();
            if (kb != null && kb.rKey.wasPressedThisFrame) active.HandleReloadInput();
        }

        private void HandleSwitchInput(Keyboard kb, Mouse mouse)
        {
            if (weapons.Count == 0) return;

            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame) TryEquipSlot(0);
                if (kb.digit2Key.wasPressedThisFrame) TryEquipSlot(1);
                if (kb.digit3Key.wasPressedThisFrame) TryEquipSlot(2);
                if (kb.digit4Key.wasPressedThisFrame) TryEquipSlot(3);
                if (kb.digit5Key.wasPressedThisFrame) TryEquipSlot(4);
            }

            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.1f)
                {
                    int dir = scroll > 0f ? 1 : -1;
                    int next = (_activeIndex + dir + weapons.Count) % weapons.Count;
                    TryEquipSlot(next);
                }
            }
        }

        private void TryEquipSlot(int index)
        {
            if (index < 0 || index >= weapons.Count || weapons[index] == null) return;
            WeaponId id = weapons[index].Data != null ? weapons[index].Data.weaponId : WeaponId.PunzoI;
            if (progression != null && !progression.HasWeapon(id)) return;
            EquipIndex(index);
        }

        private void EquipIndex(int index)
        {
            _activeIndex = Mathf.Clamp(index, 0, Mathf.Max(0, weapons.Count - 1));
            for (int i = 0; i < weapons.Count; i++)
            {
                if (weapons[i] != null)
                    weapons[i].gameObject.SetActive(i == _activeIndex);
            }
        }
    }
}
