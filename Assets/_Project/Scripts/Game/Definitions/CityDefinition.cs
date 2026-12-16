using UnityEngine;

namespace Tycoon.Definitions
{
    [CreateAssetMenu(fileName = "City_", menuName = "Tycoon/City Definition")]
    public class CityDefinition : ScriptableObject
    {
        [Header("Kimlik")]
        [Tooltip("Plaka kodu, örn. \"34\". Kayıt dosyası şehri bu Id ile tanır, sonradan değiştirme.")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;

        [Header("Demografi")]
        [Tooltip("Kaynak: TÜİK ADNKS")]
        [SerializeField, Min(0)] private int population;

        [Header("Ekonomi çarpanları (1.0 = Türkiye ortalaması)")]
        [SerializeField, Min(0.1f)] private float incomeIndex = 1f;
        [SerializeField, Min(0.1f)] private float rentMultiplier = 1f;
        [SerializeField, Min(0.1f)] private float laborCostMultiplier = 1f;
        [Tooltip("İşaretliyse çarpanlar tahminidir, gerçek veri değildir.")]
        [SerializeField] private bool multipliersAreEstimated = true;

        [Header("Konum (il merkezi, derece)")]
        [SerializeField] private float latitude;
        [SerializeField] private float longitude;

        public string Id => id;
        public string DisplayName => displayName;
        public int Population => population;
        public float IncomeIndex => incomeIndex;
        public float RentMultiplier => rentMultiplier;
        public float LaborCostMultiplier => laborCostMultiplier;
        public bool MultipliersAreEstimated => multipliersAreEstimated;
        public float Latitude => latitude;
        public float Longitude => longitude;
    }
}