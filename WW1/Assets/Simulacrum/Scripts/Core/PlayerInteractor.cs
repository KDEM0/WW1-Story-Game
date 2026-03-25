using Simulacrum.Scripts.Interaction;
using UnityEngine;

namespace Simulacrum.Scripts.Core
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private InteractionPrompt prompt;

        [SerializeField] private float useRange = 3.0f;
        [SerializeField] private LayerMask layerMask = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;
        [SerializeField] private bool debug;

        private Interactable _current;

        private PlayerInputFrame _input;
        private RaycastHit _lastHit;

        private Ray _lastRay;
        private Interactable _pressedOn;

        private void Awake()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) Debug.LogError("PlayerInteractor: No camera assigned and no MainCamera found.", this);

            if (prompt == null) Debug.LogError("PlayerInteractor: No prompt assigned.", this);
        }

        private void Update()
        {
            AcquireTarget();

            if (_input.InteractDown) _pressedOn = _current;

            if (_input.InteractUp)
            {
                if (_pressedOn && _current == _pressedOn)
                    Managers.Managers.Interaction.Request(_current, OnInteractionFinished);

                _pressedOn = null;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (!debug) return;

            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(_lastRay.origin, _lastRay.origin + _lastRay.direction * useRange);

            if (_lastHit.collider == null) return;

            var interactable = _lastHit.collider.GetComponentInParent<Interactable>();
            Gizmos.color = interactable != null ? Color.green : Color.red;
            Gizmos.DrawSphere(_lastHit.point, 0.2f);
        }

        public void SetInput(PlayerInputFrame input)
        {
            _input = input;
        }

        private void AcquireTarget()
        {
            if (cam == null) return;

            _lastRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            if (!Physics.Raycast(_lastRay, out _lastHit, useRange, layerMask, triggerInteraction))
            {
                _lastHit = default;
                SetCurrent(null);
                return;
            }

            var next = _lastHit.collider.GetComponentInParent<Interactable>();
            SetCurrent(next);
        }

        private void SetCurrent(Interactable next)
        {
            if (_current == next) return;

            if (_current != null) _current.OnFocusExit();

            _current = next;

            if (_current != null) _current.OnFocusEnter();

            if (prompt == null) return;

            if (_current == null) prompt.Hide();
            else prompt.Show(_current.PromptText.Item1, _current.PromptText.Item2);
        }

        private void OnInteractionFinished(InteractionResult result)
        {
            Debug.Log($"PlayerInteractor: Interaction Finished [{result.status}: {result.message}]");
        }
    }
}