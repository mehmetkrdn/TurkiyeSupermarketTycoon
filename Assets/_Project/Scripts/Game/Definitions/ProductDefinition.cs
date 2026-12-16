using UnityEngine;

namespace Tycoon.Definitions
{
    [CreateAssetMenu(fileName = "Product_", menuName = "Tycoon/Product Definition")]
    public class ProductDefinition : ScriptableObject
    {
        [Header("Kimlik")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private ProductCategory category;

        [Header("Fiyatlar (TL)")]
        [Tooltip("Toptancıdan alış fiyatı")]
        [SerializeField, Min(0)] private float purchasePrice;
        [Tooltip("Piyasadaki normal satış fiyatı. Talep bu fiyata göre hesaplanacak.")]
        [SerializeField, Min(0)] private float referenceSellPrice;

        [Header("Talep")]
        [Tooltip("Bir müşterinin referans fiyatta günde ortalama kaç adet aldığı")]
        [SerializeField, Min(0)] private float demandPerCustomer;

        public string Id => id;
        public string DisplayName => displayName;
        public ProductCategory Category => category;
        public decimal PurchasePrice => (decimal)purchasePrice;
        public decimal ReferenceSellPrice => (decimal)referenceSellPrice;
        public float DemandPerCustomer => demandPerCustomer;
    }
}