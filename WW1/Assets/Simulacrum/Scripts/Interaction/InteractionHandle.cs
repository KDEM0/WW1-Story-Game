using System;
using UnityEngine;

namespace Simulacrum.Scripts.Interaction
{
    public enum InteractionPhase { Rejected, Queued, Running, Finished }

    public class InteractionHandle : CustomYieldInstruction
    {
        public InteractionPhase Phase { get; internal set; }
        public InteractionResult Result { get; internal set; }

        public event Action<InteractionHandle> Started;
        public event Action<InteractionHandle> Finished;

        public override bool keepWaiting => Phase is InteractionPhase.Queued or InteractionPhase.Running;

        internal InteractionHandle()
        {
            Phase = InteractionPhase.Queued;
        }

        internal void FireStarted() => Started?.Invoke(this);

        internal void FireFinished()
        {
            try { Finished?.Invoke(this); }
            finally { Clear(); }
        }

        private void Clear()
        {
            Started = null;
            Finished = null;
        }
    }
}