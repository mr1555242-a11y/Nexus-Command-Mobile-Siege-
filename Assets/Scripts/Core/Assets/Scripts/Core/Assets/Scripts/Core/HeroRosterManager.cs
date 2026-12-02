using System;
using System.Collections.Generic;
using UnityEngine;

namespace NexusCommand.Core
{
    [Serializable]
    public class HeroData
    {
        public string heroId;
        public string heroName;
        public bool isUnlocked;
        public bool isInActiveSquad;
        public int level = 1;
        public int attackPower = 45;
        public int maxHealth = 250;
        public int upgradeGoldCost = 120;

        public int GetCurrentAttack() => Mathf.RoundToInt(attackPower * (1f + (level - 1) * 0.2f));
        public int GetCurrentHealth() => Mathf.RoundToInt(maxHealth * (1f + (level - 1) * 0.25f));
    }

    public class HeroRosterManager : MonoBehaviour
    {
        [SerializeField] private int maxSquadSize = 3;
        [SerializeField] private List<HeroData> roster = new List<HeroData>();

        public event Action<HeroData> OnHeroUpdated;

        public IReadOnlyList<HeroData> Roster => roster;

        public bool TryUnlockHero(string heroId)
        {
            HeroData hero = roster.Find(h => h.heroId == heroId);
            if (hero == null || hero.isUnlocked || GameManager.Instance == null)
            {
                return false;
            }

            if (!GameManager.Instance.SpendResources(hero.upgradeGoldCost, 10))
            {
                return false;
            }

            hero.isUnlocked = true;
            TrySetActiveSquad(heroId, true);
            OnHeroUpdated?.Invoke(hero);
            return true;
        }

        public bool TryUpgradeHero(string heroId)
        {
            HeroData hero = roster.Find(h => h.heroId == heroId);
            if (hero == null || !hero.isUnlocked || GameManager.Instance == null)
            {
                return false;
            }

            int cost = hero.upgradeGoldCost * hero.level;
            if (!GameManager.Instance.SpendResources(cost, 0))
            {
                return false;
            }

            hero.level++;
            GameManager.Instance.GrantXP(30);
            OnHeroUpdated?.Invoke(hero);
            return true;
        }

        public bool TrySetActiveSquad(string heroId, bool active)
        {
            HeroData hero = roster.Find(h => h.heroId == heroId);
            if (hero == null || !hero.isUnlocked)
            {
                return false;
            }

            if (active && !hero.isInActiveSquad)
            {
                int currentActive = 0;
                foreach (var h in roster)
                {
                    if (h.isInActiveSquad) currentActive++;
                }

                if (currentActive >= maxSquadSize)
                {
                    return false;
                }
            }

            hero.isInActiveSquad = active;
            OnHeroUpdated?.Invoke(hero);
            return true;
        }

        public int GetSquadPower()
        {
            int power = 0;
            foreach (var h in roster)
            {
                if (h.isUnlocked && h.isInActiveSquad)
                {
                    power += h.GetCurrentAttack() + Mathf.RoundToInt(h.GetCurrentHealth() * 0.25f);
                }
            }
            return power;
        }
    }
}
