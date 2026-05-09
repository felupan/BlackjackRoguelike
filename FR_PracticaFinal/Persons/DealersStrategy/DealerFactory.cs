using FR_PracticaFinal.Interfaces;

namespace FR_PracticaFinal.Persons.DealersStrategy;

public static class DealerFactory
{
    private static Random rng = new Random();
    private static IDealerStrategy[] strategies = 
    {
        new NormalDealerStrategy(),
        new AggressiveDealerStrategy(),
        new DefensiveDealerStrategy()
    };
    public static Dealer CreateRandom() => new Dealer(strategies[rng.Next(strategies.Length)]);
}