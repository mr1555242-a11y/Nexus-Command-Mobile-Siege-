using System;
using System.Collections.Generic;
using UnityEngine;

namespace NexusCommand.Core
{
    [Serializable]
    public class BaseStructure
    {
        public string structureId;
        public string displayName;
        public int level = 1;
        public int baseUpgradeGoldCost = 100;
        public int baseEnergyCost = 15;
        public int goldProductionPerMinute = 20;
        public int defensePower = 50;

        public int GetUpgradeGoldCost() => baseUpgradeGoldCost * level;
        public int GetDefenseRating() => defensePower * level;
    }

    public class BaseBuildingManager : MonoBehaviour
    {
        [SerializeField] private List<BaseStructure> structures = new List<BaseStructure>();
        [SerializeField] private float productionIntervalSeconds = 60f;

        private float _productionTimer;

        public event Action<BaseStructure> OnStructureUpgraded;

        private void Update()
        {
            _productionTimer += Time.deltaTime;
            if (_productionTimer >= productionIntervalSeconds)
            {
                _productionTimer -= productionIntervalSeconds;
                CollectPassiveProduction();
            }
        }

        public void CollectPassiveProduction()
        {
            int totalGold = 0;
            foreach (var structure in structures)
            {
                totalGold += structure.goldProductionPerMinute * structure.level;
            }

            if (totalGold > 0 && GameManager.Instance != null)
            {
                GameManager.Instance.AddResources(totalGold, 0);
            }
        }

        public bool TryUpgradeStructure(string structureId)
        {
            BaseStructure target = structures.Find(s => s.structureId == structureId);
            if (target == null || GameManager.Instance == null)
            {
                return false;
            }

            if (!GameManager.Instance.SpendResources(target.GetUpgradeGoldCost(), target.baseEnergyCost))
            {
                return false;
            }

            target.level++;
            GameManager.Instance.GrantXP(25);
            OnStructureUpgraded?.Invoke(target);
            return true;
        }

        public int GetTotalBaseDefensePower()
        {
            int total = 0;
            foreach (var structure in structures)
            {
                total += structure.GetDefenseRating();
            }
            return total;
        }
    }
}
