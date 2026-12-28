using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Tycoon.Definitions;
using UnityEditor;
using UnityEngine;

namespace Tycoon.EditorTools
{
    // cities.csv dosyasını okuyup 81 şehir asset'ini oluşturur ya da günceller.
    // Sadece editörde çalışır, oyunun içine girmez.
    public static class CityImporter
    {
        private const string CsvPath = "Assets/_Project/Data/cities.csv";
        private const string DataFolder = "Assets/_Project/Data";
        private const string CityFolder = DataFolder + "/Cities";
        private const string DatabasePath = "Assets/_Project/Data/GameDatabase.asset";
        private const int ColumnCount = 9;

        [MenuItem("Tycoon/Şehirleri CSV'den içe aktar")]
        public static void Import()
        {
            var database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            bool ready = true;
            if (database == null) { Debug.LogError($"Bulunamadı: {DatabasePath}"); ready = false; }
            if (!File.Exists(CsvPath)) { Debug.LogError($"Bulunamadı: {CsvPath}"); ready = false; }
            if (!ready) return;

            // 1) Önce dosyanın tamamını oku. Tek hata bile varsa hiçbir asset'e dokunma.
            if (!TryReadRows(out List<string[]> rows)) return;

            // Cities klasörü yoksa oluştur.
            if (!AssetDatabase.IsValidFolder(CityFolder))
                AssetDatabase.CreateFolder(DataFolder, "Cities");

            // 2) Mevcut şehirleri Id'ye göre bul (İstanbul, Ankara... yeniden oluşturulmasın).
            Dictionary<string, CityDefinition> existing = FindExistingCities();

            // 3) Her satır için asset'i güncelle ya da oluştur.
            var cities = new List<CityDefinition>();
            int created = 0;
            foreach (string[] row in rows)
            {
                bool isNew = !existing.TryGetValue(row[0], out CityDefinition city);
                if (isNew) city = ScriptableObject.CreateInstance<CityDefinition>();

                Fill(city, row);

                if (isNew)
                {
                    AssetDatabase.CreateAsset(city, $"{CityFolder}/City_{row[0]}_{row[2]}.asset");
                    created++;
                }
                cities.Add(city);
            }

            // 4) GameDatabase'in şehir listesini plaka sırasıyla doldur.
            var db = new SerializedObject(database);
            SerializedProperty list = db.FindProperty("cities");
            list.arraySize = cities.Count;
            for (int i = 0; i < cities.Count; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = cities[i];
            db.ApplyModifiedProperties();

            AssetDatabase.SaveAssets();
            Debug.Log($"{cities.Count} şehir hazır: {created} yeni, {cities.Count - created} güncellendi.");
        }

        private static bool TryReadRows(out List<string[]> rows)
        {
            rows = new List<string[]>();
            string[] lines = File.ReadAllLines(CsvPath, Encoding.UTF8);

            for (int i = 1; i < lines.Length; i++) // 0. satır başlık
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] row = lines[i].Split(',');
                bool ok = row.Length == ColumnCount && int.TryParse(row[3], out _);
                for (int c = 4; ok && c < ColumnCount; c++)
                    ok = TryFloat(row[c], out _);

                if (!ok)
                {
                    Debug.LogError($"cities.csv {i + 1}. satır okunamadı: {lines[i]}");
                    return false;
                }
                rows.Add(row);
            }
            return true;
        }

        private static Dictionary<string, CityDefinition> FindExistingCities()
        {
            var result = new Dictionary<string, CityDefinition>();
            // Tüm projede ara: şehirler başka bir klasördeyse de bulunsun, kopyası oluşmasın.
            foreach (string guid in AssetDatabase.FindAssets("t:CityDefinition", new[] { "Assets" }))
            {
                var city = AssetDatabase.LoadAssetAtPath<CityDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                if (city == null || city.Id == null) continue;
                result[city.Id.Trim(' ', '"')] = city; // "06" gibi tırnaklı kalmış Id'leri de yakala
            }
            return result;
        }

        private static void Fill(CityDefinition city, string[] row)
        {
            var so = new SerializedObject(city);
            so.FindProperty("id").stringValue = row[0];
            so.FindProperty("displayName").stringValue = row[1];
            so.FindProperty("population").intValue = int.Parse(row[3]);
            so.FindProperty("incomeIndex").floatValue = ToFloat(row[4]);
            so.FindProperty("rentMultiplier").floatValue = ToFloat(row[5]);
            so.FindProperty("laborCostMultiplier").floatValue = ToFloat(row[6]);
            so.FindProperty("multipliersAreEstimated").boolValue = true;
            so.FindProperty("latitude").floatValue = ToFloat(row[7]);
            so.FindProperty("longitude").floatValue = ToFloat(row[8]);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // InvariantCulture: ondalık ayırıcı her bilgisayarda nokta olsun.
        private static bool TryFloat(string text, out float value) =>
            float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        private static float ToFloat(string text) =>
            float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}
