namespace Simulacrum.Scripts.Registries
{
    public enum RegistryStatus
    {
        Registering,
        Registered,
        Unregistered
    }

    public interface IRegistry
    {
        RegistryStatus Status { get; }
        void Startup();
    }
}