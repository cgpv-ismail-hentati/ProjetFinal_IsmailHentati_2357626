/// <summary>
/// Etat de fin : affiche les resultats et attend le clic sur Rejouer.
/// Utilisation de Claude pour clarifier et ameliorer le code.
/// </summary>
public class EtatFin : EtatJeu
{
    private bool reussi;
    private float tempsUtilise;

    /// <summary>
    /// Cree l'etat de fin avec les resultats de la partie.
    /// </summary>
    /// <param name="reussi">true si le joueur a atteint l'arrivee</param>
    /// <param name="tempsUtilise">Temps de la partie en secondes</param>
    public EtatFin(bool reussi, float tempsUtilise)
    {
        this.reussi = reussi;
        this.tempsUtilise = tempsUtilise;
    }

    /// <summary>
    /// Affiche l'ecran de fin et ecoute le bouton Rejouer.
    /// </summary>
    /// <param name="jeu">Le jeu qui se termine</param>
    public override void OnEntrer(Jeu jeu)
    {
        jeu.ActiverJoueur(false);
        jeu.AfficherFin(reussi, tempsUtilise);
        jeu.BoutonRejouer.onClick.AddListener(jeu.Rejouer);
    }

    // OnExecuter n'est pas redefini: on reste dans cet etat jusqu'au clic sur rejouer
    // (rejouer recharge la scene, donc pas besoin de OnSortir) 
}
