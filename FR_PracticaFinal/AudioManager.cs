using System.Numerics;
using FR_PracticaFinal.Hands;
using Raylib_cs;
namespace FR_PracticaFinal;

public class AudioManager
{
    private Sound CardSound { get; set; }
    public static AudioManager Instance { get; private set; }
    
    public AudioManager()
    {
        if (Instance != null)
        {
            throw new Exception("UIManager already exists!");
        }
        Instance = this;
        CardSound = Raylib.LoadSound("card_deal.ogg");
    }

    public void PlayCardSound(float volume = 0.4f)
    {
        if (!Raylib.IsSoundPlaying(CardSound))
        {
            Raylib.SetSoundVolume(CardSound,volume);
            Raylib.PlaySound(CardSound);
        }
    }

    public void PlaySound(Sound sound, float volume = 0.4f)
    {
        if (!Raylib.IsSoundPlaying(sound))
        {
            Raylib.SetSoundVolume(sound,volume);
            Raylib.PlaySound(sound);
        }
    }
    
    public void Unload()
    {
        Raylib.UnloadSound(CardSound);
    }
}