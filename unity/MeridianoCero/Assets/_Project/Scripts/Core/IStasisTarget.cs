namespace MeridianoCero.Core
{
    /// <summary>
    /// Implementado por enemigos, proyectiles y discos Diapasón que pueden ser
    /// congelados por Parada de Segundo (Stasis Strike). El daño acumulado durante
    /// estasis detona al terminar multiplicado por damageMultiplier (1.5x por diseño).
    /// </summary>
    public interface IStasisTarget
    {
        bool IsInStasis { get; }
        void EnterStasis(float durationSeconds, float releaseDamageMultiplier);
        void ExitStasis();
    }
}
