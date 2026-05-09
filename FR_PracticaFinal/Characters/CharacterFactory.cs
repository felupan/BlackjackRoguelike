namespace FR_PracticaFinal.Characters;

public static class CharacterFactory
{
    private static Character[]? _availableCharacters;
    
    public static Character[] AvailableCharacters => 
        _availableCharacters ??= new Character[]
        {
            new FireCharacter(),
            new MysteriousCharacter()
        };
}