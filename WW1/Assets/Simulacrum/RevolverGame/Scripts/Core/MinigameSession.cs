using System;
using System.Collections;
using System.Collections.Generic;
using Minigame_Synthesis.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace Minigame_Synthesis
{
    public class MinigameSession : MonoBehaviour
    {
        private enum GamePhase
        {
            Idle,
            ScrewPlace,
            ScrewFasten,
            BulletPlace,
            Completed
        }
        
        [Header("Core")]
        [SerializeField] private PointerService pointer;
        [SerializeField] private RectTransform gamePanel;
        [SerializeField] private CylinderControl cylinder;
        [SerializeField] private MinigameSfx sfx;
        
        [Header("Sources")]
        [SerializeField] private List<MinigameItemSource> sources = new();
        
        [Header("Tool")]
        [SerializeField] private RectTransform tool;
        [SerializeField] private RectTransform toolGhostPrefab;
        [SerializeField] private ScrewSlot[] screwSlots;

        public event Action Completed;
        
        private List<MinigameItemSource> _screws = new();
        private List<MinigameItemSource> _bullets = new();
        
        private Button _toolButton;

        private GamePhase _phase = GamePhase.Idle;
        private bool _running;
        

        private int _screwsRequired;
        private int _bulletsRequired;
        
        private int _screwsPlaced;
        private int _screwsFastened;
        private int _bulletsPlaced;
        
        private void Awake()
        {
            ValidateRefs();
            CacheSources();

            HideAllSources();
            SetToolAvailable(false);
            SetScrewIndicators(false);
        }

        private void OnEnable()
        {
            foreach (MinigameItemSource src in sources)
            {
                if (!src) continue;
                src.Clicked += HandleSourceClicked;
            }
            
            if (_toolButton) _toolButton.onClick.AddListener(HandleToolClicked);
        }

        private void OnDisable()
        {
            foreach (MinigameItemSource src in sources)
            {
                if (!src) continue;
                src.Clicked -= HandleSourceClicked;
            }
            
            if (_toolButton) _toolButton.onClick.RemoveListener(HandleToolClicked);
        }

        public void Begin()
        {
            if (_running) return;

            ResetProgress();
            _running = true;

            SetPhase(GamePhase.ScrewPlace);
        }

        private void SetPhase(GamePhase next)
        {
            if (_phase == next) return;

            EndPointerOpIfAny();

            _phase = next;

            switch (_phase)
            {
                case GamePhase.Idle:
                    HideAllSources();
                    SetToolAvailable(false);
                    SetScrewIndicators(false);
                    break;
                case GamePhase.ScrewPlace:
                    ShowSources(_screws, true);
                    ShowSources(_bullets, false);
                    SetToolAvailable(false);
                    SetScrewIndicators(false);
                    break;
                case GamePhase.ScrewFasten:
                    HideAllSources();
                    SetToolAvailable(true);
                    break;
                case GamePhase.BulletPlace:
                    ShowSources(_bullets, true);
                    SetToolAvailable(false);
                    SetScrewIndicators(false);
                    break;
                case GamePhase.Completed:
                    _running = false;
                    HideAllSources();
                    SetToolAvailable(false);
                    SetScrewIndicators(false);
                    Completed?.Invoke();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ShowSources(List<MinigameItemSource> list, bool show)
        {
            foreach (var src in list)
            {
                if (!src) continue;
                src.SetAvailable(show);
            }
        }

        private void EndPointerOpIfAny()
        {
            if (pointer != null && pointer.Active)
                pointer.End();
        }

        private void ResetProgress()
        {
           _phase = GamePhase.Idle;
           _screwsPlaced = 0;
           _screwsFastened = 0;
           _bulletsPlaced = 0;
        }

        public void Abort()
        {
            if (!_running && _phase == GamePhase.Idle) return;

            _running = false;
            EndPointerOpIfAny();
            SetPhase(GamePhase.Idle);
        }

        private void HandleSourceClicked(MinigameItemSource source)
        {
            if (!_running || !source || !source.Def) return;
            if (pointer && pointer.Active) return;
            
            sfx?.Play(SfxID.Click);
            StartPlace(source);
        }
        private void HandleToolClicked()
        {
            if (!_running) return;
            if (_phase != GamePhase.ScrewFasten) return;
            if (pointer && pointer.Active) return;
            
            sfx?.Play(SfxID.Click);
            SetScrewIndicators(true);
            StartFasten();
        }
        

        private void SetScrewIndicators(bool show)
        {
            if (screwSlots == null) return;

            foreach (MinigameSlot slot in screwSlots)
            {
                if (!slot) continue;
                slot.ShowIndicator(show);
            }
        }

        private void SetToolAvailable(bool available)
        {
            if (_toolButton) _toolButton.interactable = available;
        }

        private void HideAllSources()
        {
            foreach (MinigameItemSource src in sources)
            {
               if (!src) continue;
               src.SetAvailable(false);
            }
        }

        private void CacheSources()
        {
            _screws.Clear();
            _bullets.Clear();

            foreach (MinigameItemSource src in sources)
            {
                if (!src || !src.Def) continue;

                switch (src.Def.kind)
                {
                    case SlotKind.Screw:
                        _screws.Add(src);
                        break;
                    case SlotKind.Bullet:
                        _bullets.Add(src);
                        break;
                }
            }
            
            _screwsRequired = _screws.Count;
            _bulletsRequired = _bullets.Count;
            
            if (screwSlots != null && screwSlots.Length > 0 && _screwsRequired != screwSlots.Length)
                Debug.LogWarning($"[MinigameSession] Screw sources ({_screwsRequired}) != screw slots ({screwSlots.Length}).", this);
        }

        private void ValidateRefs()
        {
            if (!pointer) Debug.LogError("[MinigameSession] Missing PointerService", this);
            if (!gamePanel) Debug.LogError("[MinigameSession] Missing GamePanel", this);
            if (!cylinder) Debug.LogError("[MinigameSession] Missing CylinderControl", this);
            if (!sfx) Debug.LogError("[MinigameSession] Missing MinigameSfx", this);

            if (!tool) Debug.LogError("[MinigameSession] Missing tool RectTransform", this);
            _toolButton = tool ? tool.GetComponent<Button>() : null;
            if (!_toolButton) Debug.LogError("[MinigameSession] Tool is missing Button component", this);

            if (!toolGhostPrefab) Debug.LogError("[MinigameSession] Missing toolGhostPrefab", this);
        }
        

        private void StartPlace(MinigameItemSource source)
        {
            var rect = (RectTransform)source.transform;
            PlaceableDef def = source.Def;
            
            pointer.Begin(new PointerService.Op
            {
                ghostParent = gamePanel,
                ghostPrefab = def.ghostPrefab,
                area = gamePanel,
                
                hideCursor = true,
                hideGhostWhileSnapped = true,
                
                endAfterValidClick = true,
                cancelAfterInvalidClick = true,
                
                isValidSlot = slot => slot && slot.CanAccept(def),
                
                onHoverChanged = (slot, hovering) =>
                {
                    if (slot.IsFilled) return;
                    sfx.Play(hovering ? SfxID.SnapIn : SfxID.SnapOut);
                    slot.Preview(hovering, cylinder);
                },
                
                onValidClick = slot =>
                {
                    source.Clicked -= HandleSourceClicked;
                    ApplyPlacement(def, slot);
                    Destroy(source.gameObject);
                    TryAdvancePhase();
                },
                
                onInvalidClick = anchoredPos => rect.anchoredPosition = anchoredPos,
            });
        }
        
        private bool IsFastenableScrewSlot(MinigameSlot slot)
        {
            return slot
                   && slot.Kind == SlotKind.Screw
                   && slot.IsFilled
                   && !slot.IsFastened;
        }
        
        
        private void ApplyPlacement(PlaceableDef def, MinigameSlot slot)
        {
            if (def.kind == SlotKind.Screw)
            {
                slot.Place(def);
                _screwsPlaced++;
                sfx?.Play(SfxID.PlaceScrew);
                return;
            }

            slot.Place(def, cylinder);
            _bulletsPlaced++;
            sfx?.Play(SfxID.PlaceBullet);
        }

        private void TryAdvancePhase()
        {
            if (!_running) return;

            switch (_phase)
            {
                case GamePhase.ScrewPlace when _screwsPlaced >= _screwsRequired:
                    SetPhase(GamePhase.ScrewFasten);
                    break;
                case GamePhase.ScrewFasten when _screwsFastened >= _screwsRequired:
                    SetPhase(GamePhase.BulletPlace);
                    break;
                case GamePhase.BulletPlace when  _bulletsPlaced >= _bulletsRequired:
                    SetPhase(GamePhase.Completed);
                    break;
            }
        }

        private void StartFasten()
        { 
            pointer.Begin(new PointerService.Op
            {
                ghostParent = gamePanel,
                ghostPrefab = toolGhostPrefab,
                area = gamePanel,

                hideCursor = true,
                hideGhostWhileSnapped = false,

                endAfterValidClick = false,
                cancelAfterInvalidClick = true,

                isValidSlot = IsFastenableScrewSlot,

                onValidClick = slot =>
                {
                    sfx.Play(SfxID.Turn);

                    bool wasFastened = slot.IsFastened;
                    slot.TryFasten();

                    if (wasFastened || !slot.IsFastened) return;
                    
                    _screwsFastened++;
                    sfx?.Play(SfxID.Fasten);
                    TryAdvancePhase();
                },

                onEnded = () =>
                {
                    foreach (var s in screwSlots) s.ShowIndicator(false);
                }
            });
        }
    }
}