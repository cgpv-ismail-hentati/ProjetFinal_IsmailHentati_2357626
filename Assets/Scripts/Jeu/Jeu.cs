using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Fait rouler la machine a etats du jeu: Menu, CompteARebours, EnJeu, Fin.
/// Donne aux etats des methodes pour agir sur la scene.
/// Inspire des notes de cours et de mon jeu (mini-putt).
/// Utilisation de Claude pour organiser le script et pour quelques ameliorations et quelques suggestions pour éviter des erreus de unity.
/// </summary>
public class Jeu : MonoBehaviour
{
    [Header("Références")]
    [SerializeField, Tooltip("Script du joueur")]
    private ControlerJoueur joueur;

    [SerializeField, Tooltip("Zone d'arrivée du parcours")]
    private ZoneArrivee zoneArrivee;

    [SerializeField, Tooltip("Compteur de pieces")]
    private CompteurPieces compteurPieces;

    [SerializeField, Tooltip("Texte pour les messages au joueur")]
    private TextMeshProUGUI texteMessage;


    [Header("Menu")]
    [SerializeField, Tooltip("Panneau de menu")]
    private GameObject panneauMenu;

    [SerializeField, Tooltip("Champ pour entrer le nom")]
    private TMP_InputField champNom;

    [SerializeField, Tooltip("Slider du volume")]
    private Slider sliderVolume;

    [SerializeField, Tooltip("AudioMixer du jeu")]
    private AudioMixer audioMixer;

    [SerializeField, Tooltip("Volume minimum en decibels")]
    private float minVolumeDecibel = -80f;

    [SerializeField, Tooltip("Volume maximum en decibels")]
    private float maxVolumeDecibel = 0f;

    [SerializeField, Tooltip("Bouton pour commencer")]
    private Button boutonJouer;


    [Header("Partie")]
    [SerializeField, Tooltip("Texte du compte a rebours")]
    private TextMeshProUGUI texteCompteARebours;

    [SerializeField, Tooltip("Texte du chrono")]
    private TextMeshProUGUI texteChrono;

    [SerializeField, Tooltip("Temps maximum de la partie en secondes")]
    private float tempsMaximum = 120f;


    [Header("Fin")]
    [SerializeField, Tooltip("Panneau de fin")]
    private GameObject panneauFin;

    [SerializeField, Tooltip("Texte des resultats")]
    private TextMeshProUGUI texteResultat;

    [SerializeField, Tooltip("Bouton pour rejouer")]
    private Button boutonRejouer;

    // static, je garde la valeur quand la scene se recharge (chute ou rejouer)
    private static bool partieDejaLancee = false;
    private static string nomJoueur = "Joueur";

    private static float volumeSauvegarde = 1f;

    private EtatJeu etatPrecedent;
    private EtatJeu prochainEtat;

    public ZoneArrivee ZoneArrivee
    {
        get { return zoneArrivee; }
    }

    public Button BoutonJouer
    {
        get { return boutonJouer; }
    }

    public Slider SliderVolume
    {
        get { return sliderVolume; }
    }

    public Button BoutonRejouer
    {
        get { return boutonRejouer; }
    }

    public float TempsMaximum
    {
        get { return tempsMaximum; }
    }

    /// <summary>
    /// Cache l'interface, bloque le joueur et choisit le premier etat.
    /// </summary>
    private void Start()
    {
        // le temps est global: on le remet a la normale a chaque chargement de la scene
        Time.timeScale = 1f;
        panneauMenu.SetActive(false);
        panneauFin.SetActive(false);
        texteCompteARebours.gameObject.SetActive(false);
        texteChrono.gameObject.SetActive(false);
        ActiverJoueur(false);
        ChangerVolume(volumeSauvegarde);
        etatPrecedent = null;
        texteMessage.gameObject.SetActive(false);

        // apres une chute ou rejouer, on ne repasse pas par le menu
        if (partieDejaLancee == true)
        {
            prochainEtat = new EtatCompteARebours();
        }
        else
        {
            prochainEtat = new EtatMenu();
        }
    }

    /// <summary>
    /// Fait rouler la machine a etats a chaque frame.
    /// </summary>
    private void Update()
    {
        if (etatPrecedent  != prochainEtat)
        {
            prochainEtat.OnEntrer(this);
        }

        etatPrecedent = prochainEtat;
        prochainEtat = prochainEtat.OnExecuter(this);      

        if (etatPrecedent != prochainEtat)
        {
            etatPrecedent.OnSortir(this);
        }
    }

    /// <summary>
    /// Active ou bloque le joueur. Bloque la souris pendant la partie, la libere sinon.
    /// </summary>
    /// <param name="actif">true = le joueur peut bouger</param>
    public void ActiverJoueur(bool actif)
    {
        joueur.enabled = actif;

        if (actif == true)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }

    /// <summary>
    /// Affiche le menu avec le dernier nom et le volume actuel, et fige le jeu derriere.
    /// </summary>
    public void AfficherMenu()
    {
        panneauMenu.SetActive(true);
        champNom.text = nomJoueur;
        sliderVolume.value = volumeSauvegarde;
        // figer tout le jeu derriere le menu
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Cache le menu, garde le nom entre, note que la partie est lancee et relance le temps.
    /// </summary>
    public void CacherMenu()
    {
        if(champNom.text == "")
        {
            nomJoueur = "Joueur";
        }
        else
        {
            nomJoueur = champNom.text;
        }

        partieDejaLancee = true;
        panneauMenu.SetActive(false);
        // le jeu reprend
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Change le volume general du jeu avec l'AudioMixer.
    /// Aidé par Claude pour relier le slider a l'AudioMixer.
    /// </summary>
    /// <param name="valeur">Position du slider entre 0 et 1</param>
    public void ChangerVolume(float valeur)
    {
        volumeSauvegarde = valeur;
        audioMixer.SetFloat("VolumeGeneral", ConvertirLineaireVersExponentiel(valeur));
    }

    /// <summary>
    /// Convertit le pourcentage linéaire du bouton vers le bon niveau de décibels afin que l'effet du contrôle
    /// corresponde au volume entendu.
    /// Code emprunté des notes de cours sur le son.
    /// </summary>
    /// <param name="volumeLineaire">Le pourcentage de puissance sonore à affecter.</param>
    /// <returns>Le nombre de décibels qui correspond à cet effet.</returns>
    private float ConvertirLineaireVersExponentiel(float volumeLineaire)
    {
        float minDb = minVolumeDecibel / 10.0f - 12.0f;
        float maxDb = maxVolumeDecibel / 10.0f - 12.0f;
        float etenduDb = maxDb - minDb;
        float echelleExponentielle = Mathf.Lerp(1.0f, Mathf.Pow(3.321928f, etenduDb), volumeLineaire);
        float pourcentageLog = Mathf.Log(echelleExponentielle, 3.321928f) / etenduDb;
        float volumeDB = Mathf.Lerp(minVolumeDecibel, maxVolumeDecibel, pourcentageLog);

        return volumeDB;
    }

    /// <summary>
    /// Affiche un texte au centre de l'ecran (3, 2, 1, GO).
    /// </summary>
    /// <param name="texte">Le texte a afficher</param>
    public void AfficherCompteARebours(string texte)
    {
        texteCompteARebours.gameObject.SetActive(true);
        texteCompteARebours.text = texte;
    }

    /// <summary>
    /// Cache le texte du compte a rebours.
    /// </summary>
    public void CacherCompteARebours()
    {
        texteCompteARebours.gameObject.SetActive(false);
    }

    /// <summary>
    /// Affiche le temps restant en secondes.
    /// RoundToInt suggéré par Claude pour arrondir le temps restant dans le chrono.
    /// Exemple: 119.6 → 120, 119.3 → 119.
    /// </summary>
    /// <param name="tempsRestant">Temps restant en secondes</param>
    public void AfficherChrono(float tempsRestant)
    {
        texteChrono.gameObject.SetActive(true);
        texteChrono.text = "Temps: " + Mathf.RoundToInt(tempsRestant);
    }

    /// <summary>
    /// Affiche l'ecran de fin avec le nom, le temps et les points, et fige le jeu.
    /// </summary>
    /// <param name="reussi">true si le joueur a atteint l'arrivee</param>
    /// <param name="tempsUtilise">Temps de la partie en secondes</param>
    public void AfficherFin(bool reussi, float tempsUtilise)
    {
        panneauFin.SetActive(true);
        if(reussi == true)
        {
            texteResultat.text = "Bravo " + nomJoueur + "\nTemps: " + Mathf.RoundToInt(tempsUtilise) + " s" + 
                "\nPoints: " + compteurPieces.Points;
        }
        else
        {
            texteResultat.text = "Temps ecoulé, " + nomJoueur + "\nPoints: " + compteurPieces.Points;
        }
        // figer tout le jeu derriere l'ecran de fin
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Vrai si le joueur a assez de points pour reussir.
    /// </summary>
    public bool AssezDePoints()
    {
        return compteurPieces.AssezDePoints;
    }

    /// <summary>
    /// Affiche combien de points il manque au joueur.
    /// </summary>
    public void AfficherPointsManquants()
    {
        StartCoroutine(AfficherMessage("Il te manque " + compteurPieces.PointsManquants + " points !"));
    }

    /// <summary>
    /// Affiche un message pendant 2 secondes, puis le cache.
    /// </summary>
    /// <param name="message">Le message a afficher</param>
    private IEnumerator AfficherMessage(string message)
    {
        texteMessage.text = message;
        texteMessage.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        texteMessage.gameObject.SetActive(false);
    }

    /// <summary>
    /// Recharge la scene pour rejouer.
    /// </summary>
    public void Rejouer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
