using UnityEngine;

namespace PylonSystem.Anton
{
    public interface ITransmitterable
    {
        void Transmite(IRecieverable target);
        void DrawRay(Vector3 origin, Vector3 target);

        void DeleteRay();
    }

    public interface IRecieverable
    {
        void Recieve(ITransmitterable sender);
    }

    public interface IRepeatable : ITransmitterable, IRecieverable { }
}