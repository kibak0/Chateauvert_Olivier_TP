using UnityEngine;

public class GestionnaireAudio : MonoBehaviour
{
    [Header("Musique et ambiance")]
    [SerializeField] private AudioClip musique;
    [SerializeField] private AudioClip ambianceFoule;

    [Header("Effets sonores")]
    [SerializeField] private AudioClip[] sonsTir;
    [SerializeField] private AudioClip[] sonsChocBalle;
    [SerializeField] private AudioClip[] sonsChocBande;
    [SerializeField] private AudioClip sonEmpoche;
    [SerializeField] private AudioClip sonTourJoueur;
    [SerializeField] private AudioClip sonVictoire;

    private const float VolumeMusique = 0.3f;
    private const float VolumeAmbiance = 0.15f;
    private const float VariationPitch = 0.2f;

    private static GestionnaireAudio instance;

    // Plusieurs sources pour jouer des sons en meme temps avec pitch different
    private readonly AudioSource[] sources = new AudioSource[8];
    private int prochaineSource;

    private void Awake()
    {
        // Musique / ambiance
        instance = this;

        for (int i = 0; i < sources.Length; i++)
            sources[i] = gameObject.AddComponent<AudioSource>();

        PlayEnLoop(musique, VolumeMusique);
        PlayEnLoop(ambianceFoule, VolumeAmbiance);
    }

    public static void PlayTir(float volume) => Play(GetRandomClip(instance.sonsTir), volume, true);
    public static void PlayChocBalle(float volume) => Play(GetRandomClip(instance.sonsChocBalle), volume, true);
    public static void PlayChocBande(float volume) => Play(GetRandomClip(instance.sonsChocBande), volume, true);
    public static void PlayEmpoche() => Play(instance.sonEmpoche, 1f, true);
    public static void PlayTourJoueur() => Play(instance.sonTourJoueur, 0.6f, false);
    public static void PlayVictoire() => Play(instance.sonVictoire, 1f, false);

    private static AudioClip GetRandomClip(AudioClip[] clips)
    {
        if (clips.Length == 0)
            return null;
        return clips[Random.Range(0, clips.Length)];
    }

    // Play un son, pitch random pour les SFX
    private static void Play(AudioClip clip, float volume, bool varierPitch)
    {
        if (clip == null || volume <= 0f)
            return;

        AudioSource source = instance.sources[instance.prochaineSource];
        instance.prochaineSource = (instance.prochaineSource + 1) % instance.sources.Length;

        source.pitch = 1f;
        if (varierPitch)
            source.pitch += Random.Range(-VariationPitch, VariationPitch);
        source.PlayOneShot(clip, volume);
    }

    // Play en loop
    private void PlayEnLoop(AudioClip clip, float volume)
    {
        if (clip == null)
            return;

        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.loop = true;
        source.Play();
    }
}