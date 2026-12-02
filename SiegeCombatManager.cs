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
