using System;

[Serializable] // Bu sınıfın JSON'a dönüşebileceğini Unity'ye söyler.
public class SaveData
{
    // Kaydetmek istediğimiz her şeyi buraya ekleyeceğiz.
    public double GoldAmount;
    public int MineLevel;
}