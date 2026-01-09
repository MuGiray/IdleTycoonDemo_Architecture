using UnityEngine;
using TMPro; // TextMeshPro için şart

public class ResourceDisplay : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private ResourceData _resourceData; // Hangi veriyi dinleyeceğiz? (Gold)
    [SerializeField] private TMP_Text _amountText;       // Nereye yazacağız?

    // Validasyon: Event dinlemeleri OnEnable/OnDisable içinde yapılmalı.
    // Memory Leak (Bellek Sızıntısı) riskini önler.
    private void OnEnable()
    {
        if (_resourceData != null)
        {
            // Abone ol: Veri değişirse UpdateText fonksiyonunu çalıştır.
            _resourceData.OnAmountChanged += UpdateText;
        }
    }

    private void OnDisable()
    {
        if (_resourceData != null)
        {
            // Abonelikten çık: Obje yok olunca dinlemeyi bırak.
            // Bunu yapmazsan "MissingReferenceException" alırsın.
            _resourceData.OnAmountChanged -= UpdateText;
        }
    }

    private void Start()
    {
        // Oyun başladığında, veri kabında ne varsa (SaveManager ne yüklediyse) onu göster.
        if (_resourceData != null)
        {
            UpdateText(_resourceData.CurrentAmount);
        }
    }

    // Bu fonksiyon sadece veri değiştiğinde çalışır. (Sıfır CPU Yükü)
    private void UpdateText(double newAmount)
    {
        // Formatlayıcıyı kullan
        _amountText.text = NumberFormatter.Format(newAmount);
    }

    // Butona bağlanacak fonksiyon
    public void ClickButton()
    {
        if (_resourceData != null)
        {
            _resourceData.Add(1); // 1 Altın ekle
        }
    }
}