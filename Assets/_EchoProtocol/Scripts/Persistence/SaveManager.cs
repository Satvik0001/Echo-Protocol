using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Snapshot of player progression data loaded from PlayerPrefs.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public int CurrentLevel = 1;
        public HashSet<int> CompletedLevels = new HashSet<int>();
        public Dictionary<int, int> BestLoopCounts = new Dictionary<int, int>();
        public Dictionary<int, float> BestTimes = new Dictionary<int, float>();
    }

    /// <summary>
    /// Static persistence manager for player progression using PlayerPrefs.
    /// </summary>
    public static class SaveManager
    {
        private const string KeyHasSave = "EchoProtocol_HasSave";
        private const string KeyCurrentLevel = "EchoProtocol_CurrentLevel";
        private const string KeyLevelsCompleted = "EchoProtocol_LevelsCompleted";
        private const string KeyBestLoopsPrefix = "EchoProtocol_BestLoops_";
        private const string KeyBestEchoesPrefix = "EchoProtocol_BestEchoes_";
        private const string KeyBestTimePrefix = "EchoProtocol_BestTime_";

        private static SaveData _cachedData;

        public static int CurrentLevel => (_cachedData ?? LoadProgress()).CurrentLevel;

        public static bool HasSaveData()
        {
            return PlayerPrefs.GetInt(KeyHasSave, 0) == 1;
        }

        public static void SaveProgress(int level, int loops, int echoes, float time)
        {
            SaveData data = _cachedData ?? LoadProgress();

            data.CompletedLevels.Add(level);
            if (level >= data.CurrentLevel)
            {
                data.CurrentLevel = level + 1;
            }

            if (!data.BestLoopCounts.TryGetValue(level, out int prevBestLoops) || loops < prevBestLoops)
            {
                data.BestLoopCounts[level] = loops;
                PlayerPrefs.SetInt(KeyBestLoopsPrefix + level, loops);
            }

            if (!data.BestTimes.TryGetValue(level, out float prevBestTime) || time < prevBestTime)
            {
                data.BestTimes[level] = time;
                PlayerPrefs.SetFloat(KeyBestTimePrefix + level, time);
            }

            int prevEchoes = PlayerPrefs.GetInt(KeyBestEchoesPrefix + level, int.MaxValue);
            if (echoes < prevEchoes)
            {
                PlayerPrefs.SetInt(KeyBestEchoesPrefix + level, echoes);
            }

            PlayerPrefs.SetInt(KeyHasSave, 1);
            PlayerPrefs.SetInt(KeyCurrentLevel, data.CurrentLevel);
            PlayerPrefs.SetString(KeyLevelsCompleted, SerializeCompletedLevels(data.CompletedLevels));
            PlayerPrefs.Save();

            _cachedData = data;
        }

        public static SaveData LoadProgress()
        {
            SaveData data = new SaveData
            {
                CurrentLevel = Mathf.Max(1, PlayerPrefs.GetInt(KeyCurrentLevel, 1))
            };

            string completedRaw = PlayerPrefs.GetString(KeyLevelsCompleted, string.Empty);
            if (!string.IsNullOrEmpty(completedRaw))
            {
                string[] parts = completedRaw.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    if (int.TryParse(parts[i].Trim(), out int lvl))
                    {
                        data.CompletedLevels.Add(lvl);

                        int bestLoops = PlayerPrefs.GetInt(KeyBestLoopsPrefix + lvl, -1);
                        if (bestLoops > 0) data.BestLoopCounts[lvl] = bestLoops;

                        float bestTime = PlayerPrefs.GetFloat(KeyBestTimePrefix + lvl, -1f);
                        if (bestTime >= 0f) data.BestTimes[lvl] = bestTime;
                    }
                }
            }

            _cachedData = data;
            return data;
        }

        public static bool IsLevelCompleted(int level)
        {
            SaveData data = _cachedData ?? LoadProgress();
            return data.CompletedLevels.Contains(level);
        }

        public static int GetBestLoopCount(int level)
        {
            SaveData data = _cachedData ?? LoadProgress();
            return data.BestLoopCounts.TryGetValue(level, out int loops) ? loops : 0;
        }

        public static void ClearSave()
        {
            // Clear known per-level keys up to a reasonable prototype range
            for (int lvl = 1; lvl <= 20; lvl++)
            {
                PlayerPrefs.DeleteKey(KeyBestLoopsPrefix + lvl);
                PlayerPrefs.DeleteKey(KeyBestEchoesPrefix + lvl);
                PlayerPrefs.DeleteKey(KeyBestTimePrefix + lvl);
            }

            PlayerPrefs.DeleteKey(KeyHasSave);
            PlayerPrefs.DeleteKey(KeyCurrentLevel);
            PlayerPrefs.DeleteKey(KeyLevelsCompleted);
            PlayerPrefs.Save();

            _cachedData = new SaveData();
        }

        private static string SerializeCompletedLevels(HashSet<int> levels)
        {
            if (levels == null || levels.Count == 0) return string.Empty;

            List<int> sorted = new List<int>(levels);
            sorted.Sort();
            return string.Join(",", sorted);
        }
    }
}
