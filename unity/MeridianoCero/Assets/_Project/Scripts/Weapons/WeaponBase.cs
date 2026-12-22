using MeridianoCero.Core;
using MeridianoCero.Data;
using MeridianoCero.Player;
using UnityEngine;

namespace MeridianoCero.Weapons
{
    /// <summary>
    /// Clase base para todas las armas de Meridiano Cero.
    /// Incluye gestión de cargador, cadencia y la ventana dorada de recarga activa "Sobrecuerda".
    /// </summary>
    public abstract class WeaponBase : MonoBehaviour
    {
        [SerializeField] protected WeaponDataSO data;
        [SerializeField] protected Camera aimCamera;
        [SerializeField] protected PlayerLookCamera lookCamera;
        [SerializeField] protected PlayerMotor motor;
        [SerializeField] protected CadenceSystem cadence;
        [SerializeField] protected LayerMask hitMask = ~0;

        public WeaponDataSO Data => data;
        public int CurrentAmmo { get; protected set; }
        public bool IsReloading { get; protected set; }
        public float ReloadProgress01 => IsReloading ? Mathf.Clamp01(_reloadElapsed / Mathf.Max(0.01f, data.reloadDuration)) : 0f;
        public bool IsOverwindActive => _overwindBuffTimer > 0f;

        protected float _nextFireTime;
        protected float _reloadElapsed;
        protected float _overwindBuffTimer;
        protected bool _jammedAttempt;

        protected virtual void Awake()
        {
            if (data != null)
                CurrentAmmo = data.magazineSize;
        }

        public virtual void Configure(WeaponDataSO weaponData, Camera cam, PlayerLookCamera look, PlayerMotor playerMotor, CadenceSystem cadenceSystem, LayerMask mask)
        {
            data = weaponData;
            aimCamera = cam;
            lookCamera = look;
            motor = playerMotor;
            cadence = cadenceSystem;
            hitMask = mask;
            if (data != null)
                CurrentAmmo = data.magazineSize;
        }

        protected virtual void Update()
        {
            if (_overwindBuffTimer > 0f)
                _overwindBuffTimer -= Time.deltaTime;

            if (IsReloading && data != null)
            {
                _reloadElapsed += Time.deltaTime;
                if (_reloadElapsed >= data.reloadDuration)
                    CompleteReload(overwindSuccess: false);
            }
        }

        public virtual void TryPrimaryFire()
        {
            if (data == null || IsReloading || Time.time < _nextFireTime)
                return;

            if (CurrentAmmo <= 0)
            {
                StartReload();
                return;
            }

            _nextFireTime = Time.time + (1f / Mathf.Max(0.1f, data.fireRate));
            CurrentAmmo--;

            FirePrimaryImpl();

            if (lookCamera != null)
                lookCamera.AddRecoil(data.recoilPitch, data.recoilYawJitter);

            if (CurrentAmmo == 0)
                StartReload();
        }

        public virtual void TryAltFire()
        {
            // Sobrescribir en subclases (Clavo Guía, Descarga de Retroceso, Hilo de Huso, Retorno, Detonación).
        }

        public virtual void HandleReloadInput()
        {
            if (data == null) return;

            if (!IsReloading)
            {
                if (CurrentAmmo < data.magazineSize)
                    StartReload();
                return;
            }

            // Recarga activa "Sobrecuerda"
            if (_jammedAttempt) return;

            float p = ReloadProgress01;
            if (p >= data.overwindWindowStart01 && p <= data.overwindWindowEnd01)
            {
                CompleteReload(overwindSuccess: true);
            }
            else
            {
                _jammedAttempt = true;
                _reloadElapsed = Mathf.Max(0f, _reloadElapsed - data.overwindJamPenalty);
            }
        }

        protected void StartReload()
        {
            IsReloading = true;
            _reloadElapsed = 0f;
            _jammedAttempt = false;
        }

        protected void CompleteReload(bool overwindSuccess)
        {
            IsReloading = false;
            _reloadElapsed = 0f;
            _jammedAttempt = false;
            CurrentAmmo = data.magazineSize;

            if (overwindSuccess)
            {
                _overwindBuffTimer = 3.0f;
                GameEvents.RaiseOverwindTriggered(3.0f, data.displayName);
                cadence?.RegisterStyleEvent(45f, data.weaponId, motor != null && !motor.IsGrounded, isCombo: true);
            }
        }

        protected abstract void FirePrimaryImpl();
    }
}
