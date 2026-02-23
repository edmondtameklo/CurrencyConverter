using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services;

public class CurrencyService
{
    private List<Currency> _currencies;

    public CurrencyService()
    {
        _currencies = new List<Currency>
        {
            new Currency("USD", "Доллар США", "$", 1.0),
            new Currency("EUR", "Евро", "€", 0.92),
            new Currency("RUB", "Российский рубль", "₽", 91.5),
            new Currency("GBP", "Фунт стерлингов", "£", 0.79),
            new Currency("JPY", "Японская иена", "¥", 150.2),
            new Currency("CNY", "Китайский юань", "¥", 7.24),
            new Currency("CHF", "Швейцарский франк", "Fr", 0.91),
            new Currency("CAD", "Канадский доллар", "C$", 1.37),
            new Currency("AUD", "Австралийский доллар", "A$", 1.53),
            new Currency("KZT", "Казахстанский тенге", "₸", 449.5)
        };
    }

    public List<Currency> GetAllCurrencies()
    {
        return _currencies;
    }

    public double Convert(double amount, Currency fromCurrency, Currency toCurrency)
    {
        double amountInUSD = amount / fromCurrency.Rate;
        double convertedAmount = amountInUSD * toCurrency.Rate;
        return Math.Round(convertedAmount, 2);
    }
}