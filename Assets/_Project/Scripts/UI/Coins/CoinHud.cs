using Assets._Project.Scripts.Level.Coins;
using TMPro;
using UnityEngine;
// ARCH_KEEP:
namespace Assets._Project.Scripts.UI.Coins {
    public class CoinHud : MonoBehaviour {
        private ICoinService _coinService;

        [SerializeField] private TMP_Text coinText;

        public void Initalize(ICoinService coinService) {
            _coinService = coinService;
            _coinService.CoinsChanged += UpdateDisplay;
        }

        private void OnDisable() {
            if (_coinService == null)
                return;
            _coinService.CoinsChanged -= UpdateDisplay;
        }

        public void UpdateDisplay(int coinCount) {
            coinText.text = "Coins: " + coinCount.ToString("D8");
        }
    }

}

