namespace FR_PracticaFinal.Persons;

public abstract class Person
{
    public Hand Hand { get; private set; }
    private int _lives = 4;

    public int Lives
    {
        get => _lives;
        set
        {
            if (value <= 0) _lives = 0;
            else if (value >= 10) _lives = 10;
            else _lives = value;
        }
    }
    public int MaxLives { get; private set; }
    
    public Person()
    {
        Hand = new Hand();
        MaxLives = Lives;
    }

    public abstract void Turn();

    public void AddLives(int amount = 1)
    {
        Lives += amount;
    }

    public void RemoveLives(int amount = 1)
    {
        Lives -= amount;
    }
}