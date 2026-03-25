namespace Simulacrum.Scripts.Interaction
{
    public class InteractionContext
    {
        public InteractionResult Result { get; private set; } = InteractionResult.None;

        public bool IsDone => Result.status != InteractionStatus.None;
        public bool IsCancelled => Result.status == InteractionStatus.Cancelled;

        public void Succeed(string msg = "")
        {
            Result = new InteractionResult(InteractionStatus.Succeeded, msg);
        }

        public void Fail(string msg = "")
        {
            Result = new InteractionResult(InteractionStatus.Failed, msg);
        }

        public void Cancel(string msg = "")
        {
            Result = new InteractionResult(InteractionStatus.Cancelled, msg);
        }

        public bool TrySet(InteractionStatus status, string msg)
        {
            if (IsDone) return false;
            Result = new InteractionResult(status, msg);
            return true;
        }
    }
}