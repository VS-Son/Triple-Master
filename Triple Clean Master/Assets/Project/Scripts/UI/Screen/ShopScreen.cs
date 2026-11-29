using System;
using Project.Scripts.Effect;
using Project.Scripts.IAP_shop.ShopCellView.PackCellView;
using Project.Scripts.Manager;
using TMPro;
using UnityEngine;

namespace Project.Scripts.UI.Screen
{
    public class ShopScreen : UIScreen
    {
        [SerializeField] private TMP_Text undoValue;
        [SerializeField] private TMP_Text magicWandValue;
        [SerializeField] private TMP_Text shuffleValue;

        [Header("Header")]
        [SerializeField] private TMP_Text coinValue;

        private void OnEnable()
        {
            PlayerInventoryManager.OnCoinchange += UpdateTextCoin;
            PackageCellView.OnPurchase += UpdateTextBoosters;
            UpdateTextCoin(PlayerInventoryManager.Coin);
            UpdateTextBoosters();
        }

        private void OnDisable()
        {
            PlayerInventoryManager.OnCoinchange -= UpdateTextCoin;
            PackageCellView.OnPurchase -= UpdateTextBoosters;
        }

        // Packages add boosters, so the counters in the Store header must follow every purchase
        private void UpdateTextBoosters()
        {
            UpdateTextUndo(PlayerInventoryManager.UndoCount);
            UpdateTextMagicWand(PlayerInventoryManager.MagicWandCount);
            UpdateTextShuffle(PlayerInventoryManager.ShuffleCount);
        }

        private void UpdateTextCoin(int coin)
        {
            if (coinValue != null) coinValue.text = $"{coin}";
        }

        // Close button in the Store header; same flow as the status bar back button
        public void OnClose()
        {
            UIManager.GetCommon<StatusBar>(CommonUIType.StatusBar).OnBack();
        }

        public void UpdateTextUndo(int currentUndo)
        {
            if (undoValue != null) undoValue.text = $"{currentUndo}";
        }
        public void UpdateTextMagicWand( int currentMagic)
        {
            if (magicWandValue != null) magicWandValue.text = $"{currentMagic}";
        }
        public void UpdateTextShuffle( int currentShuffle)
        {
            if (shuffleValue != null) shuffleValue.text = $"{currentShuffle}";
        }
    }
}
