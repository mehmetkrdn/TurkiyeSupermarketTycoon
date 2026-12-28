using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Tycoon.Simulation;

namespace Tycoon.Save
{
    // Kayıt dosyasının en dış katmanı: oyunun durumu + dosyanın sürümü.
    public class SaveData
    {
        public int Version;
        public GameState State;
    }

    // GameState <-> JSON metni. Dosyayla ilgilenmez, o iş SaveFile'da.
    public static class SaveSerializer
    {
        // GameState'in yapısı eski kayıtları bozacak şekilde değişince 1 artır.
        public const int CurrentVersion = 1;

        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            ContractResolver = new WritableOnlyResolver()
        };

        public static string ToJson(GameState state) =>
            JsonConvert.SerializeObject(new SaveData { Version = CurrentVersion, State = state }, Settings);

        // Bozuk ya da okunamayan kayıtta hata fırlatmaz, false döner ve nedenini yazar.
        public static bool TryFromJson(string json, out GameState state, out string error)
        {
            state = null;
            error = null;

            SaveData data;
            try
            {
                data = JsonConvert.DeserializeObject<SaveData>(json, Settings);
            }
            catch (JsonException e)
            {
                error = "Kayıt bozuk: " + e.Message;
                return false;
            }

            if (data?.State?.Company?.Stores == null)
            {
                error = "Kayıt boş ya da eksik.";
                return false;
            }
            if (data.Version != CurrentVersion)
            {
                error = $"Kayıt sürümü {data.Version}, beklenen {CurrentVersion}.";
                return false;
            }

            state = data.State;
            return true;
        }

        // TotalUnits gibi hesaplanan (sadece okunabilen) özellikleri dosyaya yazma.
        private class WritableOnlyResolver : DefaultContractResolver
        {
            protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
            {
                var result = new List<JsonProperty>();
                foreach (var property in base.CreateProperties(type, memberSerialization))
                    if (property.Writable) result.Add(property);
                return result;
            }
        }
    }
}
