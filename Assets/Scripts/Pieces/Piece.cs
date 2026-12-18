using UnityEngine;

/// <summary>
/// Piece a collecter. Son apparence vient de ses donnees.
/// Utilisation de Claude (IA) pour l'amélioration des commentaires et l'organisation du code.
/// Inspire aussi de mes exercices precedents.
/// </summary>
public class Piece : MonoBehaviour
{
    /// <summary>
    /// La piece vient d'etre ramassee. Elle s'envoie elle-meme.
    /// </summary>
    public event System.Action<Piece> PieceRamassee;

    [SerializeField, Tooltip("Type de piece (ex. PieceBronze ou PieceOr)")]
    private DonneesPiece donnees;

    [SerializeField, Tooltip("Rendu du visuel de la piece")]
    private MeshRenderer visuel;

    private Animator animator;
    private bool dejaRamassee = false;

    /// <summary>
    /// Nombre de points donnes au joueur quand il ramasse la piece.
    /// </summary>
    public int Valeur => donnees.Valeur;

    /// <summary>
    /// Prend l'Animator de la piece.
    /// </summary>
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Applique la couleur de la piece au debut du jeu.
    /// </summary>
    private void Start()
    {
        AppliquerDonnees(donnees);
    }

    /// <summary>
    /// Applique un type de piece: garde ses donnees et change le materiau du visuel.
    /// </summary>
    /// <param name="donnees">Type de piece a appliquer</param>
    private void AppliquerDonnees(DonneesPiece donnees)
    {
        this.donnees = donnees;
        visuel.material = donnees.Materiau;
    }

    /// <summary>
    /// Le joueur touche la piece: elle previent et joue son animation.
    /// </summary>
    /// <param name="other">Le collider qui touche la piece</param>
    private void OnTriggerEnter(Collider other)
    {
        if (dejaRamassee == true)
        {
            return;
        }
        if (other.CompareTag("Player"))
        {
            dejaRamassee = true;
            PieceRamassee?.Invoke(this);
            animator.SetTrigger("Ramassee");
        }
    }

    /// <summary>
    /// Appelee a la fin de l'animation PieceRamassee (Animation Event).
    /// </summary>
    public void Detruire()
    {
        Destroy(gameObject);
    }
}
