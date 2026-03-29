namespace FR_PracticaFinal;

public class Hand : CardCollection<NormalCard>
{
    public int TotalValue
    {
        get
        {
            int total = Cards.Sum(card => card.NumericalValue);
            int aces = Cards.Count(card => card.Rank == Card.Ranks.As);
            for (int i = 0; i < aces; i++)
            {
                if (total + 10 <= 21) total += 10;
            }

            return total;
        }
    }
    
    public Hand() : base(){}
    
}