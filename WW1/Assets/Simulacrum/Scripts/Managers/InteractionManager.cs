using Simulacrum.Scripts.Interaction;
using System;
using System.Collections;
using UnityEngine;

namespace Simulacrum.Scripts.Managers
{
    public class InteractionManager : MonoBehaviour, IGameManager
    {
        private bool _busy;

        private InteractionContext _currentCtx;

        public ManagerStatus Status { get; private set; }

        public void Startup()
        {
            Debug.Log("Interaction manager starting...");
            Status = ManagerStatus.Initializing;
            Status = ManagerStatus.Started;
        }

        public InteractionHandle Request(Interactable interactable, Action<InteractionResult> onFinished = null)
        {
            var handle = new InteractionHandle();

            if (onFinished != null)
                handle.Finished += h => onFinished(h.Result);

            if (_busy)
                return Reject(handle, "Busy");

            if (interactable == null)
                return Reject(handle, "No interactable");

            var ctx = new InteractionContext();

            if (!interactable.TryBeginInteraction(ctx, out var routine) || routine == null)
                return Reject(handle, "Interactable is in use");

            _busy = true;
            _currentCtx = ctx;

            StartCoroutine(Run(handle, routine, ctx, interactable.IsModal));
            return handle;
        }

        public void CancelCurrent(string msg = "Cancelled")
        {
            if (!_busy && _currentCtx == null) return;
            _currentCtx.Cancel(msg);
        }

        private static InteractionHandle Reject(InteractionHandle handle, string message)
        {
            handle.Phase = InteractionPhase.Rejected;
            handle.Result = new InteractionResult(InteractionStatus.Failed, message);
            handle.FireFinished();
            return handle;
        }

        private IEnumerator Run(InteractionHandle handle, IEnumerator routine, InteractionContext ctx,
            bool modal)
        {
            handle.Phase = InteractionPhase.Running;
            handle.FireStarted();

            if (modal)
            {
                Managers.Level.LockPlayer(routine);
                FindFirstObjectByType<CompassAdapter>()?.SetVisible(false);
            }

            try
            {
                yield return routine;
            }
            finally
            {
                if (modal)
                {
                    Managers.Level.UnlockPlayer(routine);
                    FindFirstObjectByType<CompassAdapter>()?.SetVisible(true);
                }

                _busy = false;
                _currentCtx = null;

                handle.Phase = InteractionPhase.Finished;
                handle.Result = ctx.Result;
                handle.FireFinished();
            }
        }
    }
}