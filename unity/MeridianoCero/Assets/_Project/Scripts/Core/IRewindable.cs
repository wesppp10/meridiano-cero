using UnityEngine;

namespace MeridianoCero.Core
{
    /// <summary>
    /// Contrato ligero para objetos que responden al rebobinado de Giro de Muelle
    /// (por ejemplo proyectiles enemigos que cruzan el Eco de Cuarzo).
    /// </summary>
    public interface IRewindable
    {
        void OnRewindReverse(Vector3 echoOrigin);
    }
}
