namespace Rupee_Dollar.Extensions
{
    public static class CurrencyExtensions
    {
        public static decimal ToINR(this decimal amountInUSD)
        {
            const decimal exchangeRate = 82.50m; // Example exchange rate
            return amountInUSD * exchangeRate;
        }
    }
}
