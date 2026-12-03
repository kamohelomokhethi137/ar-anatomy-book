using System;
using System.Collections.Generic;
using UnityEngine;

namespace DiscoverHumanBody.Data
{
    /// <summary>Serializable anatomy content model. Populated from Resources/Data/anatomy_data.json.</summary>
    [Serializable]
    public class AnatomyDatabase
    {
        public List<ChapterData> chapters = new List<ChapterData>();
        public List<QuizQuestion> quiz = new List<QuizQuestion>();

        public ChapterData GetChapter(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < chapters.Count; i++)
                if (chapters[i].id == id) return chapters[i];
            return null;
        }

        public ChapterData GetChapterByTarget(string targetName)
        {
            if (string.IsNullOrEmpty(targetName)) return null;
            for (int i = 0; i < chapters.Count; i++)
                if (string.Equals(chapters[i].imageTargetName, targetName, StringComparison.OrdinalIgnoreCase))
                    return chapters[i];
            return null;
        }
    }

    [Serializable]
    public class ChapterData
    {
        public string id;
        public string title;
        public string subtitle;
        public string description;
        public string imageTargetName;
        public string narration;
        public int pageNumber;
        /// <summary>Resources path of the presentation prefab, e.g. "Models/DigestiveSystem".</summary>
        public string modelPath;
        public float modelScale = 1f;
        public float modelYaw = 180f;
        public float modelPitch;
        /// <summary>Accent colour as RRGGBB.</summary>
        public string accent = "E2543F";
        public List<OrganData> organs = new List<OrganData>();

        public OrganData GetOrgan(string organId)
        {
            if (string.IsNullOrEmpty(organId)) return null;
            for (int i = 0; i < organs.Count; i++)
                if (organs[i].id == organId) return organs[i];
            return null;
        }

        /// <summary>Finds an organ whose id appears inside a mesh/object name (case-insensitive).</summary>
        public OrganData MatchOrganByObjectName(string objectName)
        {
            if (string.IsNullOrEmpty(objectName)) return null;
            string n = objectName.ToLowerInvariant();

            OrganData best = null;
            int bestLen = 0;
            for (int i = 0; i < organs.Count; i++)
            {
                OrganData o = organs[i];
                if (o == null || string.IsNullOrEmpty(o.id)) continue;
                string key = o.id.ToLowerInvariant();
                if (key.Length > bestLen && n.Contains(key))
                {
                    best = o; bestLen = key.Length;
                    continue;
                }
                if (!string.IsNullOrEmpty(o.matchHint) && n.Contains(o.matchHint.ToLowerInvariant()) && o.matchHint.Length > bestLen)
                {
                    best = o; bestLen = o.matchHint.Length;
                }
            }
            return best;
        }
    }

    [Serializable]
    public class OrganData
    {
        public string id;
        public string displayName;
        public string description;
        public string function;
        public string fact;
        public string narration;
        /// <summary>Optional extra substring used to map a mesh name onto this organ.</summary>
        public string matchHint;
        /// <summary>0-based index of the separated mesh this organ lives on, or -1 when the model is a single mesh.</summary>
        public int partIndex = -1;
        /// <summary>Hotspot position in chapter-model space (metres, Y up, origin at the model base).</summary>
        public Vector3 anchor;
        /// <summary>When two organs share one mesh, the closest anchor to the tap wins.</summary>
        public bool showMarker = true;
    }

    [Serializable]
    public class QuizQuestion
    {
        public string chapterId;
        public string question;
        public List<string> options = new List<string>();
        public int correctIndex;
        public string explanation;
    }

    /// <summary>Loads and caches anatomy content from Resources.</summary>
    public static class AnatomyContent
    {
        const string ResourcePath = "Data/anatomy_data";

        static AnatomyDatabase _database;

        public static AnatomyDatabase Database
        {
            get
            {
                if (_database != null) return _database;
                TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
                if (asset == null)
                {
                    Debug.LogError("[AnatomyContent] Missing Resources/" + ResourcePath + ".json");
                    _database = new AnatomyDatabase();
                    return _database;
                }
                try
                {
                    _database = JsonUtility.FromJson<AnatomyDatabase>(asset.text);
                }
                catch (Exception e)
                {
                    Debug.LogError("[AnatomyContent] Failed to parse anatomy data: " + e.Message);
                    _database = new AnatomyDatabase();
                }
                if (_database == null) _database = new AnatomyDatabase();
                return _database;
            }
        }

        public static ChapterData GetChapter(string id) => Database.GetChapter(id);
    }
}
