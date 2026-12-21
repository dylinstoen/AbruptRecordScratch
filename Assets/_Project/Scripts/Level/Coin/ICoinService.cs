using System;
using UnityEngine;
// ARCH_KEEP:
namespace Assets._Project.Scripts.Level.Coins {
    public interface ICoinService {
        public void AddCoins(int value);

        public int GetCoins();
        public void ResetCoins();

        event Action<int> CoinsChanged;
    }
}

