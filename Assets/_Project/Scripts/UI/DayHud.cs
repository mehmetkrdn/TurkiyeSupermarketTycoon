using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tycoon.UI
{
    public class DayHud : MonoBehaviour
    {
        [SerializeField] TMP_Text dayText;
        [SerializeField] Button endDayButton;

        public event Action EndDayClicked;

        void Awake()
        {
            endDayButton.onClick.AddListener(() => EndDayClicked?.Invoke());
        }

        public void SetDay(int day)
        {
            dayText.text = $"Gün {day}";
        }
    }
}