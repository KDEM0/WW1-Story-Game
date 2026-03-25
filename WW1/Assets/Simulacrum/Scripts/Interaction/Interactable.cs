using System.Collections;
using UnityEngine;

namespace Simulacrum.Scripts.Interaction
{
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] private string interactableName = "Default";
        [SerializeField] private string promptVerb = "Interact";
        [SerializeField] private bool isModal;

        public bool IsModal => isModal;

        public (string, string) PromptText => (interactableName, promptVerb);
        public bool InUse { get; private set; }

        public virtual void OnFocusEnter()
        {
        }

        public virtual void OnFocusExit()
        {
        }

        public bool TryBeginInteraction(InteractionContext ctx, out IEnumerator routine)
        {
            routine = null;
            if (InUse) return false;

            InUse = true;
            routine = Run(ctx);
            return true;
        }

        private IEnumerator Run(InteractionContext ctx)
        {
            try
            {
                yield return Interact(ctx);

                if (!ctx.IsDone)
                    ctx.Fail("Interaction ended without a result.");
            }
            finally
            {
                InUse = false;
            }
        }

        protected abstract IEnumerator Interact(InteractionContext ctx);
    }
}