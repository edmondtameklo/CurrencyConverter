using System;
using System.Collections.Generic;
using CurrencyConverter.Models;
using CurrencyConverter.Services;
using Microsoft.Maui.Controls;

namespace CurrencyConverter;

public partial class MainPage : ContentPage
{
    private CurrencyService _currencyService;
    private List<Currency> _currencies;
    private double _amount = 0;

    public MainPage()
    {
        InitializeComponent();
        _currencyService = new CurrencyService();
        _currencies = _currencyService.GetAllCurrencies();

        // Remplir les Picker
        foreach (var currency in _currencies)
        {
            SourceCurrencyPicker.Items.Add(currency.ToString());
            TargetCurrencyPicker.Items.Add(currency.ToString());
        }

        // Sélectionner les valeurs par défaut
        if (_currencies.Count > 0)
        {
            SourceCurrencyPicker.SelectedIndex = 0; // USD
            TargetCurrencyPicker.SelectedIndex = 1; // EUR
        }

        ConvertButton.IsEnabled = false;
    }

    private void OnAmountChanged(object sender, TextChangedEventArgs e)
    {
        ValidateAndUpdateButton();
    }

    private void OnSourceCurrencyChanged(object sender, EventArgs e)
    {
        ValidateAndUpdateButton();
    }

    private void OnTargetCurrencyChanged(object sender, EventArgs e)
    {
        ValidateAndUpdateButton();
    }

    private void ValidateAndUpdateButton()
    {
        bool isValidAmount = double.TryParse(AmountEntry.Text, out _amount) && _amount > 0;
        bool hasSourceSelection = SourceCurrencyPicker.SelectedIndex >= 0;
        bool hasTargetSelection = TargetCurrencyPicker.SelectedIndex >= 0;

        ConvertButton.IsEnabled = isValidAmount && hasSourceSelection && hasTargetSelection;
    }

    private void OnConvertClicked(object sender, EventArgs e)
    {
        try
        {
            if (SourceCurrencyPicker.SelectedIndex < 0 || TargetCurrencyPicker.SelectedIndex < 0)
            {
                DisplayAlert("Ошибка", "Пожалуйста, выберите исходную и целевую валюты", "OK");
                return;
            }

            if (_amount <= 0)
            {
                DisplayAlert("Ошибка", "Пожалуйста, введите корректную сумму", "OK");
                return;
            }

            Currency fromCurrency = _currencies[SourceCurrencyPicker.SelectedIndex];
            Currency toCurrency = _currencies[TargetCurrencyPicker.SelectedIndex];

            double result = _currencyService.Convert(_amount, fromCurrency, toCurrency);
            ResultLabel.Text = $"{result} {toCurrency.Symbol}";

            double rate = result / _amount;
            RateInfoLabel.Text = $"1 {fromCurrency.Code} = {rate:F2} {toCurrency.Code}";
        }
        catch (Exception ex)
        {
            DisplayAlert("Ошибка", $"Произошла ошибка: {ex.Message}", "OK");
        }
    }
}