using UnityEngine;

/// <summary>
/// Büyük sayıları (Big Double) okunabilir metin formatına çeviren yardımcı sınıf.
/// Örn: 1500 -> 1.50K, 1000000 -> 1.00M
/// </summary>
public static class NumberFormatter
{
    private static readonly string[] _suffixes = 
    { 
        "", "K", "M", "B", "T", "aa", "ab", "ac", "ad", "ae", "af", "ag", "ah", "ai", "aj", "ak", "al", "am", "an", "ao", "ap", "aq", "ar", "as", "at", "au", "av", "aw", "ax", "ay", "az",
    };

    public static string Format(double value)
    {
        if (value < 1d) return "0";

        // Logaritma tabanlı basamak hesabı
        int exponent = (int)System.Math.Log10(value);
        int suffixIndex = exponent / 3;

        // Dizi sınır kontrolü
        if (suffixIndex >= _suffixes.Length)
        {
            suffixIndex = _suffixes.Length - 1;
        }

        // Sayıyı küçültme (Örn: 1,500,000 / 1,000,000 = 1.5)
        double divisor = System.Math.Pow(10, suffixIndex * 3);
        double shortValue = value / divisor;

        // Format: Kısaltma yoksa F0, varsa F2 (Virgülden sonra 2 hane)
        string format = (suffixIndex == 0) ? "F0" : "F2";
        
        return $"{shortValue.ToString(format)}{_suffixes[suffixIndex]}";
    }
}