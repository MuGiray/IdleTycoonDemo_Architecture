using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Oyunun ekonomik verilerini (Altın vb.) tutan ScriptableObject.
/// Model-View-Presenter (MVP) yapısındaki "Model" katmanıdır.
/// Sahneden bağımsız yaşar.
/// </summary>
[CreateAssetMenu(fileName = "New Resource", menuName = "Tycoon/Resource Data")]
public class ResourceData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string _resourceName;
    
    [Header("Runtime Values")]
    [SerializeField] private double _currentAmount;

    // Encapsulation: Dışarıdan sadece okunabilir.
    public double CurrentAmount => _currentAmount;

    // Observer Pattern: Değer değiştiğinde UI'ı tetikler.
    public UnityAction<double> OnAmountChanged;

    /// <summary>
    /// Kaynağa güvenli şekilde ekleme yapar.
    /// </summary>
    public void Add(double amount)
    {
        if (amount < 0) return; // Negatif değer koruması

        _currentAmount += amount;
        OnAmountChanged?.Invoke(_currentAmount);
    }

    /// <summary>
    /// Harcama işlemi yapar. Bakiye yetersizse false döner.
    /// </summary>
    public bool TrySpend(double amount)
    {
        if (_currentAmount >= amount)
        {
            _currentAmount -= amount;
            OnAmountChanged?.Invoke(_currentAmount);
            return true;
        }
        return false;
    }

    /// <summary>
    /// SaveManager tarafından veriyi geri yüklemek için kullanılır.
    /// </summary>
    public void SetAmount(double amount)
    {
        _currentAmount = amount;
        OnAmountChanged?.Invoke(_currentAmount);
    }

    public void ResetData()
    {
        _currentAmount = 0;
        OnAmountChanged?.Invoke(_currentAmount);
    }
}