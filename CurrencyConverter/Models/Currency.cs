using System;

namespace CurrencyConverter.Models;

public class Currency
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Symbol { get; set; }
    public double Rate { get; set; }

    public Currency() { }

    public Currency(string code, string name, string symbol, double rate)
    {
        Code = code;
        Name = name;
        Symbol = symbol;
        Rate = rate;
    }

    public override string ToString()
    {
        return $"{Code} - {Name} ({Symbol})";
    }
}