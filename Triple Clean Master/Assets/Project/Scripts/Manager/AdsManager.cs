using System;
using System.Collections.Generic;
using Unity.Services.LevelPlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Project.Scripts.Manager
{
    public enum AdPlacement { Booster, Revive, Shop }

    public class AdsManager : Singleton<AdsManager>
    {
        [SerializeField] private string appKey = "2a01ae3a5";
        [FormerlySerializedAs("rewardedAdUnitId")]
        [SerializeField] private string boosterAdUnitId = "guz290c8g7i3gg35";
        [SerializeField] private string reviveAdUnitId = "ly3o8079z3bbg6pb";
        [SerializeField] private string shopAdUnitId = "khoaieucjdc02lx3";

        private const float RewardGraceTime = 1.5f;
        private const float RewardDelayAfterClose = 0.2f;

        private readonly Dictionary<AdPlacement, LevelPlayRewardedAd> _rewardedAds = new();
        private LevelPlayRewardedAd _rewardedAd;
        private Action _onRewarded;
        private Action _onFailed;
        private Action _onCancel;
        private bool _isShowing;

        private volatile bool _rewardEarned;
        private volatile bool _adClosed;
        private volatile bool _displayFailed;
        private float _closedTime = -1f;

        private void Start()
        {
            LevelPlay.OnInitSuccess += OnInitSuccess;
            LevelPlay.OnInitFailed += OnInitFailed;
            LevelPlay.Init(appKey);
        }

        private void OnDestroy()
        {
            LevelPlay.OnInitSuccess -= OnInitSuccess;
            LevelPlay.OnInitFailed -= OnInitFailed;
            SetInputBlocked(false);
            foreach (var ad in _rewardedAds.Values) ad.DestroyAd();
            _rewardedAds.Clear();
        }

        private void OnInitSuccess(LevelPlayConfiguration config)
        {
            CreateRewardedAd(AdPlacement.Booster, boosterAdUnitId);
            CreateRewardedAd(AdPlacement.Revive, reviveAdUnitId);
            CreateRewardedAd(AdPlacement.Shop, shopAdUnitId);
        }

        private void CreateRewardedAd(AdPlacement placement, string adUnitId)
        {
            if (string.IsNullOrEmpty(adUnitId) || _rewardedAds.ContainsKey(placement)) return;
            var ad = new LevelPlayRewardedAd(adUnitId);
            // Only one ad is shown at a time, so all placements share the same result flags
            ad.OnAdRewarded += OnAdRewarded;
            ad.OnAdClosed += OnAdClosed;
            ad.OnAdDisplayFailed += OnAdDisplayFailed;
            ad.OnAdLoadFailed += error => Debug.LogWarning($"[Ads] Rewarded {placement} load failed: {error}");
            _rewardedAds[placement] = ad;
            ad.LoadAd();
        }

        private void OnInitFailed(LevelPlayInitError error)
        {
            Debug.LogWarning($"[Ads] LevelPlay init failed: {error}");
        }

        public static void ShowRewarded(AdPlacement placement, Action onRewarded, Action onFailed = null, Action onCancel = null)
        {
            var instance = Instance;
            if (instance._isShowing) return;

            instance._rewardedAds.TryGetValue(placement, out var ad);
            if (ad == null || !ad.IsAdReady())
            {
                onFailed?.Invoke();
                ad?.LoadAd();
                return;
            }

            instance._isShowing = true;
            instance._rewardEarned = false;
            instance._adClosed = false;
            instance._displayFailed = false;
            instance._closedTime = -1f;
            instance._onRewarded = onRewarded;
            instance._onFailed = onFailed;
            instance._onCancel = onCancel;
            instance._rewardedAd = ad;
            instance.SetInputBlocked(true);
            ad.ShowAd();
        }

        private EventSystem _blockedEventSystem;

        private void SetInputBlocked(bool blocked)
        {
            if (blocked)
            {
                var es = EventSystem.current;
                if (es == null) return;
                _blockedEventSystem = es;
                es.enabled = false;
            }
            else if (_blockedEventSystem != null)
            {
                _blockedEventSystem.enabled = true;
                _blockedEventSystem = null;
            }
        }

        private void Update()
        {
            if (!_isShowing) return;

            if (_displayFailed)
            {
                Finish(_onFailed);
                _rewardedAd?.LoadAd();
                return;
            }

            if (!_adClosed) return;

            if (_closedTime < 0f)
            {
                _closedTime = Time.realtimeSinceStartup;
                _rewardedAd?.LoadAd();
            }

            float elapsed = Time.realtimeSinceStartup - _closedTime;
            if (_rewardEarned)
            {
                if (elapsed >= RewardDelayAfterClose) Finish(_onRewarded);
            }
            else if (elapsed >= RewardGraceTime)
            {
                Finish(_onCancel);
            }
        }

        private void Finish(Action callback)
        {
            _isShowing = false;
            _rewardEarned = false;
            _adClosed = false;
            _displayFailed = false;
            _closedTime = -1f;
            _onRewarded = null;
            _onFailed = null;
            _onCancel = null;
            SetInputBlocked(false);
            callback?.Invoke();
        }

        private void OnAdRewarded(LevelPlayAdInfo info, LevelPlayReward reward)
        {
            _rewardEarned = true;
        }

        private void OnAdClosed(LevelPlayAdInfo info)
        {
            _adClosed = true;
        }

        private void OnAdDisplayFailed(LevelPlayAdInfo info, LevelPlayAdError error)
        {
            Debug.LogWarning($"[Ads] Rewarded display failed: {error}");
            _displayFailed = true;
        }
    }
}
