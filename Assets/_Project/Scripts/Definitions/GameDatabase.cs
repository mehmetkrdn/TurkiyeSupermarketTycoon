using System.Collections.Generic;
using UnityEngine;

namespace Tycoon.Definitions
{
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "Tycoon/Game Database")]
    public class GameDatabase : ScriptableObject
    {
        [SerializeField] private List<CityDefinition> cities = new();
        [SerializeField] private List<StoreTypeDefinition> storeTypes = new();
        [SerializeField] private List<ProductDefinition> products = new();

        // Dışarıya salt okunur liste veriyoruz: kimse listeye eleman ekleyip çıkaramasın.
        public IReadOnlyList<CityDefinition> Cities => cities;
        public IReadOnlyList<StoreTypeDefinition> StoreTypes => storeTypes;
        public IReadOnlyList<ProductDefinition> Products => products;

        // Basit doğrusal arama. 81 şehir için fazlasıyla hızlı.
        // Yavaşladığını ölçersek Dictionary'ye geçeriz.
        public CityDefinition FindCity(string id) => cities.Find(c => c != null && c.Id == id);
        public StoreTypeDefinition FindStoreType(string id) => storeTypes.Find(s => s != null && s.Id == id);
        public ProductDefinition FindProduct(string id) => products.Find(p => p != null && p.Id == id);

        // Verilerde mantık hatası var mı? Hataların listesini döner, boşsa her şey yolunda.
        public List<string> Validate()
        {
            var errors = new List<string>();

            CheckIds(cities, c => c.Id, "Şehir", errors);
            CheckIds(storeTypes, s => s.Id, "Mağaza tipi", errors);
            CheckIds(products, p => p.Id, "Ürün", errors);

            foreach (var city in cities)
            {
                if (city != null && city.Population <= 0)
                    errors.Add($"Şehir '{city.Id}': nüfus 0 olamaz.");
            }

            foreach (var product in products)
            {
                if (product != null && product.ReferenceSellPrice <= product.PurchasePrice)
                    errors.Add($"Ürün '{product.Id}': satış fiyatı alış fiyatından yüksek olmalı.");
            }

            return errors;
        }

        // Boş eleman, boş Id ve tekrar eden Id kontrolü.
        // Üç liste için aynı kodu yazmamak için generic yaptık.
        private static void CheckIds<T>(List<T> items, System.Func<T, string> getId,
                                        string label, List<string> errors) where T : Object
        {
            var seen = new HashSet<string>();
            for (int i = 0; i < items.Count; i++)
            {
                T item = items[i];
                if (item == null)
                {
                    errors.Add($"{label} listesinde {i}. eleman boş.");
                    continue;
                }

                string id = getId(item);
                if (string.IsNullOrWhiteSpace(id))
                    errors.Add($"{label} '{item.name}': Id boş.");
                else if (!seen.Add(id))
                    errors.Add($"{label} Id tekrar ediyor: '{id}'.");
            }
        }
    }
}