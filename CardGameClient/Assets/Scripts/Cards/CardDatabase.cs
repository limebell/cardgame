using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace CardGame.Client.Cards
{
    public static class CardDatabase
    {
        public static List<CardData> Cards { get; private set; } = new List<CardData>();

        public static bool IsLoaded { get; private set; } = false;

        public static void Load()
        {
            if (IsLoaded) return;

            var localPath = Path.Combine(
                Application.streamingAssetsPath,
                "cards.json"
            );

            if (!File.Exists(localPath))
            {
                Debug.LogError("Card data file not found at path: " + localPath);
                IsLoaded = false;
                return;
            }

            var localData = File.ReadAllText(localPath);
            Cards = JsonConvert.DeserializeObject<List<CardData>>(localData)
                ?? new List<CardData>();

            IsLoaded = true;
        }
    }
}
