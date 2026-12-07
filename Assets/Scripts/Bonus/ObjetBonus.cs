using UnityEngine;

/// <summary>
/// Objet bonus a ramasser. Son effet vient de ses donnees.
/// Inspire des notes de cours sur les Scriptable Objects.
/// Inspire des exemples du prof.
/// </summary>
public class ObjetBonus : MonoBehaviour
{
    [SerializeField, Tooltip("Type de bonus (ex. BoostVitesse ou SuperSaut)")]
    private DonneesBonus donnees;

    [SerializeField, Tooltip("Rendu du visuel du bonus")]
    private MeshRenderer visuel;
    private Animator animator;
    private bool dejaRamasse = false;

    /// <summary>
    /// Prend l'Animator du bonus.
    /// </summary>
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Applique la couleur du type de bonus au debut du jeu.
    /// </summary>
    private void Start()
    {
        AppliquerDonnees(donnees);
    }

    /// <summary>
    /// Garde le type de bonus et change le materiau du visuel.
    /// </summary>
    /// <param name="donnees">Type de bonus a appliquer</param>
    private void AppliquerDonnees(DonneesBonus donnees)
    {
        this.donnees = donnees;
        visuel.material = donnees.Materiau;
    }

    /// <summary>
    /// Le joueur touche le bonus : il le recoit et le bonus joue son animation.
    /// </summary>
    /// <param name="other">Le collider qui touche le bonus</param>
    private void OnTriggerEnter(Collider other)
    {
        if(dejaRamasse == true)
        {
            return;
        }

        ControlerJoueur joueur = other.GetComponent<ControlerJoueur>();
        if(joueur != null)
        {
            dejaRamasse = true;
            joueur.RecevoirBonus(donnees);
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
