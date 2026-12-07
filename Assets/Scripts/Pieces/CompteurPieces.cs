using UnityEngine;
using TMPro;

/// <summary>
/// Compte les pieces ramassees et les affiche.
/// Inspire de mes exercices precedents.
/// </summary>
public class CompteurPieces : MonoBehaviour
{
    [Header("Références")]
    [SerializeField, Tooltip("Objet qui contient toutes les pieces")]
    private Transform parentPieces;

    [SerializeField, Tooltip("Texte qui affiche les pieces")]
    private TextMeshProUGUI textePieces;

    [SerializeField, Tooltip("Texte qui affiche les points")]
    private TextMeshProUGUI textePoints;

    [SerializeField, Tooltip("Points a obtenir pour reussir (0 = aucune piece exigee)")]
    private int pointsRequis = 0;

    [SerializeField, Tooltip("Son joue quand une piece est ramassee")]
    private AudioSource sonPiece;

    private int nombreRamassees = 0;
    private int points = 0;
    private int nombreTotal = 0;

    /// <summary>
    /// Points ramasses (lus par l'ecran de fin).
    /// </summary>
    public int Points => points;

    /// <summary>
    /// Vrai si le joueur a assez de points pour reussir.
    /// </summary>
    public bool AssezDePoints => points >= pointsRequis;

    /// <summary>
    /// Nombre de points qu'il manque pour reussir.
    /// </summary>
    public int PointsManquants => pointsRequis - points;

    /// <summary>
    /// Ecoute chaque piece et compte combien il y en a.
    /// </summary>
    private void Start()
    {
        foreach (Transform enfant in parentPieces)
        {
            Piece piece = enfant.GetComponent<Piece>();

            if (piece != null)
            {
                piece.PieceRamassee += AjouterPiece;
                nombreTotal++;
            }
        }
        AfficherTexte();
    }

    /// <summary>
    /// Une piece est ramassee : on la compte et on ajoute ses points.
    /// </summary>
    /// <param name="piece">La piece ramassee</param>
    private void AjouterPiece(Piece piece)
    {
        // arreter d'ecouter cette piece avant qu'elle soit detruite
        piece.PieceRamassee -= AjouterPiece;

        nombreRamassees++;
        points = points + piece.Valeur;
        AfficherTexte();
        sonPiece.Play();
    }

    /// <summary>
    /// Affiche les pieces ramassees, les points requis et le total des points.
    /// </summary>
    private void AfficherTexte()
    {
        textePieces.text = "Pieces: " + nombreRamassees + " / " + nombreTotal;
        textePoints.text = "Points: " + points + " / " + pointsRequis;
    }
}
 