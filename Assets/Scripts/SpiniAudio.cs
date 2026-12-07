using UnityEngine;

public class SpiniAudio : MonoBehaviour
{
    public static SpiniAudio Instance { get; private set; }
    [Header("Gameplay")]
    public AudioClip aimLock, shot, wallBounce, sandEntry, waterSplash, holeSink;
    [Header("Scoring")]
    public AudioClip par, birdie, holeInOne, overPar, multiplierIncrease, streakBroken, gameOver, menuSelection;
    [Header("Music")]
    public AudioClip menuMusic, gameplayMusic;
    [Range(0,1)] public float musicVolume=.2f, effectsVolume=.7f;
    AudioSource music, effects;
    void Awake(){ Instance=this; music=gameObject.AddComponent<AudioSource>(); effects=gameObject.AddComponent<AudioSource>(); music.playOnAwake=false; effects.playOnAwake=false; music.loop=true; }
    public static SpiniAudio Ensure(GameObject owner){ return Instance ? Instance : owner.AddComponent<SpiniAudio>(); }
    public static bool Play(AudioClip clip,float volume=1,float pitch=1){ if(!Instance || !clip)return false; Instance.effects.pitch=pitch; Instance.effects.PlayOneShot(clip,volume*Instance.effectsVolume); return true; }
    public void Music(bool menu){ var clip=menu?menuMusic:gameplayMusic; if(!clip)clip=menu?gameplayMusic:menuMusic; music.volume=musicVolume; if(music.clip==clip && music.isPlaying)return; music.Stop(); music.clip=clip; if(clip)music.Play(); }
    public static void Cue(System.Func<SpiniAudio,AudioClip> select){ if(Instance)Play(select(Instance)); }
}
