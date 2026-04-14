namespace LegacyRenewalApp;

public interface ITaxCalc
{
    decimal CalculateRate(string country);
}