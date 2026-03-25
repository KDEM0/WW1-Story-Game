namespace Simulacrum.Scripts.Interaction
{
    public readonly struct InteractionResult
    {
        public static readonly InteractionResult None = new(InteractionStatus.None, string.Empty);

        public readonly InteractionStatus status;
        public readonly string message;

        public InteractionResult(InteractionStatus status, string message)
        {
            this.status = status;
            this.message = message;
        }
    }
}