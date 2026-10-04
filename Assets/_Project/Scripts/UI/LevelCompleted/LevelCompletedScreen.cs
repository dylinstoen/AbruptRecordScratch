using _Project.Scripts.Core.Level.Interface;
using _Project.Scripts.Gameplay;
using _Project.Scripts.UI.DeathScreen;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.UI {
    public class LevelCompletedScreen : MonoBehaviour, ILevelCompleteScreen {
        [SerializeField] private GameObject levelCompletedScreen;
        [SerializeField] private TMP_Text coinText;
        private ICoinService _coinService;

        private void CompleteLevel() {
            levelCompletedScreen.SetActive(true);
            coinText.text = "You Scored: " + _coinService.GetCoins().ToString() + " Points";
        }
        public void Initialize(ICoinService coinService) {
            _coinService = coinService;
        }

        public void Show() {
            CompleteLevel();
        }
        public void Hide() {
            levelCompletedScreen.SetActive(false);
        }
    }
}

