using FR_PracticaFinal.Interfaces;

namespace FR_PracticaFinal.Persons.DealersStrategy;

public class DealerFactory
{
    private static Random rng;
    private static IDealerStrategy[] strategies = 
    {
        new NormalDealerStrategy(),
        new AggressiveDealerStrategy(),
        new DefensiveDealerStrategy()
    };
    public static Dealer CreateRandom() => new Dealer(strategies[rng.Next(strategies.Length)]);
}