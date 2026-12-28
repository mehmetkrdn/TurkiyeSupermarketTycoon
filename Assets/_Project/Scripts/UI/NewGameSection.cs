using System;
using UnityEngine;
using UnityEngine.UI;

namespace Tycoon.UI
{
    // "Yeni oyun" butonu ve onay penceresi. Kaydı kendisi silmez, sadece haber verir.
    public class NewGameSection : MonoBehaviour
    {
        [SerializeField] private Button newGameButton;
        [SerializeField] private GameObject confirmPanel;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        public event Action Confirmed;

        private void Awake()
        {
            newGameButton.onClick.AddListener(() => confirmPanel.SetActive(true));
            noButton.onClick.AddListener(() => confirmPanel.SetActive(false));
            yesButton.onClick.AddListener(() =>
            {
                confirmPanel.SetActive(false);
                Confirmed?.Invoke();
            });
            confirmPanel.SetActive(false);
        }
    }
}
