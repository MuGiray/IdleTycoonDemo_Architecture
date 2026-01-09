using UnityEngine;
using TMPro;

/// <summary>
/// Pasif gelir üreten jeneratör birimi.
/// Hem üretim mantığını hem de kendi geliştirmelerini yönetir.
/// </summary>
public class Generator : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private string _generatorName = "Gold Mine";
    [SerializeField] private ResourceData _targetResource; // Dependency Injection (ScriptableObject)
    
    [Header("Economics")]
    [SerializeField] private double _baseCost = 10;
    [SerializeField] private double _baseProduction = 1; 
    [SerializeField] private float _costMultiplier = 1.15f; // Fiyat artış oranı (%15)

    [Header("State")]
    [SerializeField] private int _currentLevel = 0;
    
    // SaveManager erişimi için Getter
    public int CurrentLevel => _currentLevel;

    [Header("UI References")]
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _costText;
    [SerializeField] private TMP_Text _nameText;

    private double _currentCost;

    /// <summary>
    /// Awake kullanıldı çünkü SaveManager Start'ta veriyi yükleyecek.
    /// Önce varsayılan değerler atanmalı. (Race Condition Önlemi)
    /// </summary>
    private void Awake()
    {
        _currentCost = _baseCost;
        UpdateUI();
    }

    private void Update()
    {
        // Pasif Gelir Döngüsü
        if (_currentLevel > 0)
        {
            // Time.deltaTime ile FPS bağımsız üretim
            double production = _currentLevel * _baseProduction * Time.deltaTime;
            _targetResource.Add(production);
        }
    }

    public void TryUpgrade()
    {
        if (_targetResource.TrySpend(_currentCost))
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        _currentLevel++;
        
        // Yeni maliyet hesaplaması
        _currentCost *= _costMultiplier;
        
        UpdateUI();
    }

    /// <summary>
    /// SaveManager tarafından kayıtlı seviyeyi geri yükler.
    /// </summary>
    public void LoadGeneratorState(int savedLevel)
    {
        _currentLevel = savedLevel;
        
        // Maliyeti seviyeye göre tekrar hesapla: Base * (Multiplier ^ Level)
        _currentCost = _baseCost * Mathf.Pow(_costMultiplier, _currentLevel);
        
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (_nameText) _nameText.text = _generatorName;
        if (_levelText) _levelText.text = $"Lvl {_currentLevel}";
        
        // NumberFormatter kütüphanesi ile temiz gösterim (1.5K vb.)
        if (_costText) _costText.text = $"Cost: {NumberFormatter.Format(_currentCost)}";
    }
}