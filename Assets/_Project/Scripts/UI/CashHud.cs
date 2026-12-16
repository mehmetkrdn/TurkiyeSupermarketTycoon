using TMPro;
using UnityEngine;

namespace Tycoon.UI
{
    public class CashHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text cashText;

        public void SetCash(decimal cash) => cashText.text = "Nakit: " + MoneyFormat.Tl(cash);
    }
}