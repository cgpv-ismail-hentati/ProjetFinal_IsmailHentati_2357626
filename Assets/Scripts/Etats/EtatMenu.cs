/// <summary>
/// Etat du menu: le joueur entre son nom, regle le volume et clique sur Jouer.
/// </summary>
public class EtatMenu : EtatJeu
{
    private bool demandeJouer = false;

    /// <summary>
    /// Affiche le menu et ecoute le bouton Jouer et le slider du volume.
    /// </summary>
    /// <param name="jeu">Le jeu qui entre dans le menu.</param>
    public override void OnEntrer(Jeu jeu)
    {
        jeu.ActiverJoueur(false);
        jeu.AfficherMenu();

        demandeJouer = false;
        jeu.BoutonJouer.onClick.AddListener(Jouer);
        jeu.SliderVolume.onValueChanged.AddListener(jeu.ChangerVolume);

    }

    /// <summary>
    /// Passe au compte a rebours quand le joueur clique sur Jouer.
    /// </summary>
    /// <param name="jeu">Le jeu qui est dans le menu</param>
    /// <returns>L'etat du jeu a la prochaine frame</returns>
    public override EtatJeu OnExecuter(Jeu jeu)
    {
        if (demandeJouer == true)
        {
            return new EtatCompteARebours();
        }
        return this;
    }

    /// <summary>
    /// Cache le menu et se desabonne du bouton et du slider.
    /// </summary>
    /// <param name="jeu">Le jeu qui sort du menu</param>
    public override void OnSortir(Jeu jeu)
    {
        jeu.CacherMenu();

        jeu.BoutonJouer.onClick.RemoveListener(Jouer);
        jeu.SliderVolume.onValueChanged.RemoveListener(jeu.ChangerVolume);
    }


    /// <summary>
    /// Note que le joueur a clique sur Jouer.
    /// </summary>
    private void Jouer()
    {
        demandeJouer = true;
    }
}
