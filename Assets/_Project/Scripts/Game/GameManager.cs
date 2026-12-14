using Tycoon.Definitions;
using Tycoon.UI;
using UnityEngine;

namespace Tycoon.Game
{
    // Composition root: oyunun parçalarını oluşturup birbirine bağlayan tek yer.
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameDatabase database;
        [SerializeField] private MapView mapView;
        [SerializeField] private CityInfoPanel cityInfoPanel;

        private void Start()
        {
            foreach (string error in database.Validate())
                Debug.LogError(error, database);

            cityInfoPanel.Hide();
            mapView.CitySelected += cityInfoPanel.Show;
            mapView.Build(database.Cities);
        }

        private void OnDestroy()
        {
            if (mapView != null)
                mapView.CitySelected -= cityInfoPanel.Show;
        }
    }
}

/*
 * Neden Awake değil Start: Unity önce sahnedeki bütün Awake'leri, sonra bütün Start'ları çalıştırır. Start'a geldiğimizde panelin butonu bağlanmış oluyor.
Neden OnDestroy'da -=: Event'e abone olan, işi bitince aboneliği bırakır. Burada sahne kapanınca ikisi de yok olduğu için sorun çıkmazdı, ama Adım 3'te paneller açılıp kapandıkça bu 
alışkanlık bizi hafıza sızıntısından koruyacak.
Kim kimi tanıyor: MapView panelden habersiz, panel de haritadan habersiz. İkisini sadece GameManager tanıyor ve tek satırla bağlıyor (CitySelected += Show).
*/