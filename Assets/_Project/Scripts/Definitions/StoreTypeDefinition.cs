using UnityEngine;

namespace Tycoon.Definitions
{
    [CreateAssetMenu(fileName = "StoreType_", menuName = "Tycoon/Store Type Definition")]
    public class StoreTypeDefinition : ScriptableObject
    {
        [Header("Kimlik")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;

        [Header("Maliyetler (TL, Türkiye ortalaması, şehir çarpanıyla çarpılır)")]
        [SerializeField, Min(0)] private float setupCost;
        [SerializeField, Min(0)] private float monthlyRent;
        [SerializeField, Min(0)] private float dailyWagePerEmployee;

        [Header("Kapasite")]
        [SerializeField, Min(1)] private int employeeCount = 1;
        [Tooltip("Mağazanın alabileceği toplam ürün adedi")]
        [SerializeField, Min(1)] private int stockCapacity = 1;
        [Tooltip("Günde en fazla kaç müşteriye hizmet verebilir")]
        [SerializeField, Min(1)] private int dailyCustomerCapacity = 1;

        public string Id => id;
        public string DisplayName => displayName;
        public decimal SetupCost => (decimal)setupCost;
        public decimal MonthlyRent => (decimal)monthlyRent;
        public decimal DailyWagePerEmployee => (decimal)dailyWagePerEmployee;
        public int EmployeeCount => employeeCount;
        public int StockCapacity => stockCapacity;
        public int DailyCustomerCapacity => dailyCustomerCapacity;
    }
}