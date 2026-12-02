using System;
using UnityEngine;

namespace NexusCommand.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Player Progression & Economy")]
        [SerializeField] private int playerLevel = 1;
        [SerializeField] private int currentXP = 0;
        [SerializeField] private int xpToNextLevel = 100;
        [SerializeField] private int gold = 500;
        [SerializeField] private int energy = 100;
        [SerializeField] private int maxEnergy = 100;
        [SerializeField] private int dailyChallengesCompleted = 0;

        public event Action<int, int> OnResourcesChanged;
        public event Action<int, int, int> OnProgressionChanged;

        public int Gold => gold;
        public int Energy => energy;
        public int PlayerLevel => playerLevel;
        public int DailyChallengesCompleted => dailyChallengesCompleted;

        private const string SavePrefix = "NexusCommand_v1_";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadProgress();
        }

        public bool SpendResources(int goldCost, int energyCost)
        {
            if (gold < goldCost || energy < energyCost)
            {
                return false;
            }

            gold -= goldCost;
            energy -= energyCost;
            OnResourcesChanged?.Invoke(gold, energy);
            SaveProgress();
            return true;
        }

        public void AddResources(int goldAmount, int energyAmount)
        {
            gold = Mathf.Max(0, gold + goldAmount);
            energy = Mathf.Clamp(energy + energyAmount, 0, maxEnergy);
            OnResourcesChanged?.Invoke(gold, energy);
            SaveProgress();
        }

        public void GrantXP(int amount)
        {
            if (amount <= 0) return;

            currentXP += amount;
            while (currentXP >= xpToNextLevel)
            {
                currentXP -= xpToNextLevel;
                playerLevel++;
                xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * 1.25f);
                gold += 150;
            }

            OnProgressionChanged?.Invoke(playerLevel, currentXP, xpToNextLevel);
            SaveProgress();
        }

        public void CompleteDailyChallenge(int goldReward = 120, int xpReward = 50)
        {
            dailyChallengesCompleted++;
            AddResources(goldReward, 20);
            GrantXP(xpReward);
        }

        public void SaveProgress()
        {
            PlayerPrefs.SetInt(SavePrefix + "Level", playerLevel);
            PlayerPrefs.SetInt(SavePrefix + "XP", currentXP);
            PlayerPrefs.SetInt(SavePrefix + "XPNext", xpToNextLevel);
            PlayerPrefs.SetInt(SavePrefix + "Gold", gold);
            PlayerPrefs.SetInt(SavePrefix + "Energy", energy);
            PlayerPrefs.SetInt(SavePrefix + "Daily", dailyChallengesCompleted);
            PlayerPrefs.Save();
        }

        public void LoadProgress()
        {
            playerLevel = PlayerPrefs.GetInt(SavePrefix + "Level", 1);
            currentXP = PlayerPrefs.GetInt(SavePrefix + "XP", 0);
            xpToNextLevel = PlayerPrefs.GetInt(SavePrefix + "XPNext", 100);
            gold = PlayerPrefs.GetInt(SavePrefix + "Gold", 500);
            energy = PlayerPrefs.GetInt(SavePrefix + "Energy", maxEnergy);
            dailyChallengesCompleted = PlayerPrefs.GetInt(SavePrefix + "Daily", 0);
        }
    }
}
