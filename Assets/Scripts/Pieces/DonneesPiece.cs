using UnityEngine;

/// <summary>
/// Type de piece a collecter (bronze, or).
/// Inspire des notes de cours sur Scriptable Objects.
/// </summary>
[CreateAssetMenu(fileName = "DonneesPiece", menuName = "Jeu/Piece")]
public class DonneesPiece : ScriptableObject
{
    [SerializeField, Tooltip("Nom du type de piece")]
    private string nom;
    public string Nom => nom;

    [SerializeField, Tooltip("Points donnes au joueur")]
    private int valeur;
    public int Valeur => valeur;

    [SerializeField, Tooltip("Materiau (couleur) de la piece")]
    private Material materiau;
    public Material Materiau => materiau;
}
