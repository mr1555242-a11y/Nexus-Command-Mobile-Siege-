using System;
using UnityEngine;

namespace NexusCommand.Core
{
    public class SiegeCombatManager : MonoBehaviour
    {
        [SerializeField] private HeroRosterManager heroRoster;
        [SerializeField] private BaseBuildingManager baseBuilding;

        [Header("Siege Battle Settings")]
        [SerializeField] private int enemyPower = 200;
        [SerializeField] private float heroSkillCooldownMax = 8f;

        private float _skillCooldownRemaining;
        private bool _battleActive;

        public event Action<bool, int, int> OnSiegeFinished;
        public event Action<float> OnSkillCooldownChanged;

        public bool IsSkillReady => _skillCooldownRemaining <= 0f;

        private void Update()
        {
            if (!_battleActive) return;

            if (_skillCooldownRemaining > 0f)
            {
                _skillCooldownRemaining = Mathf.Max(0f, _skillCooldownRemaining - Time.deltaTime);
                OnSkillCooldownChanged?.Invoke(1f - (_skillCooldownRemaining / heroSkillCooldownMax));
            }
        }

        public bool StartSiegeBattle(int targetEnemyPower, int energyCost = 15)
        {
            if (_battleActive || GameManager.Instance == null)
            {
                return false;
            }

            if (!GameManager.Instance.SpendResources(0, energyCost))
            {
                return false;
            }

            enemyPower = Mathf.Max(50, targetEnemyPower);
            _skillCooldownRemaining = 0f;
            _battleActive = true;
            OnSkillCooldownChanged?.Invoke(1f);
            return true;
        }

        public int ActivateHeroSkill()
        {
            if (!_battleActive || !IsSkillReady)
            {
                return 0;
            }

            _skillCooldownRemaining = heroSkillCooldownMax;
            int squadPower = heroRoster != null ? heroRoster.GetSquadPower() : 100;
            int skillDamage = Mathf.RoundToInt(squadPower * 1.5f);
            enemyPower = Mathf.Max(0, enemyPower - skillDamage);
            OnSkillCooldownChanged?.Invoke(0f);

            if (enemyPower == 0)
            {
                ResolveSiege(true);
            }

            return skillDamage;
        }

        public void ResolveSiege(bool victory)
        {
            if (!_battleActive) return;

            _battleActive = false;
            int defenseBonus = baseBuilding != null ? Mathf.RoundToInt(baseBuilding.GetTotalBaseDefensePower() * 0.1f) : 0;
            int goldReward = victory ? 180 + defenseBonus : 35;
            int xpReward = victory ? 75 : 20;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddResources(goldReward, 0);
                GameManager.Instance.GrantXP(xpReward);
            }

            OnSiegeFinished?.Invoke(victory, goldReward, xpReward);
        }
    }
}
<style>
  #nexus-banner {
    position: fixed;
    top: 16px;
    left: 50%;
    transform: translateX(-50%);
    background: linear-gradient(90deg, #2563eb, #7c3aed);
    color: #fff;
    padding: 8px 16px;
    border-radius: 999px;
    font-size: 0.85rem;
    font-weight: 700;
    box-shadow: 0 8px 24px rgba(0, 0, 0, 0.45);
    z-index: 9999;
    opacity: 0;
    pointer-events: none;
    transition: opacity 0.25s ease, transform 0.25s ease;
  }
  #nexus-banner.show {
    opacity: 1;
    transform: translateX(-50%) translateY(4px);
  }
</style>

<div id="nexus-banner"></div>

<script>
  (function () {
    const banner = document.getElementById("nexus-banner");
    let bannerTimer = null;
    let strikeCombo = 0;

    function showBanner(text) {
      if (!banner) return;
      banner.textContent = text;
      banner.classList.add("show");
      clearTimeout(bannerTimer);
      bannerTimer = setTimeout(() => {
        banner.classList.remove("show");
      }, 1500);
    }

    document.addEventListener("click", (e) => {
      const btn = e.target.closest("button");
      if (!btn || btn.disabled) return;

      const label = btn.textContent.trim();
      if (label.includes("Strike Target")) {
        strikeCombo += 1;
        if (strikeCombo % 3 === 0) {
          showBanner(`⚡ ${strikeCombo}x Strike Combo! Keep pushing!`);
        }
      } else if (label.includes("Hero Skill")) {
        strikeCombo = 0;
        showBanner("💥 Hero Skill Unleashed!");
      } else if (label.includes("Retry Sector")) {
        strikeCombo = 0;
        showBanner("🔄 Squad Redeployed — Try Again!");
      } else if (label.includes("Claim")) {
        showBanner("🎁 Quest Reward Claimed!");
      }
    });
  })();
</script>
