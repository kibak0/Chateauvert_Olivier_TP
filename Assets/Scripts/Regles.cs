using System.Collections.Generic;

public enum TypeBalle { Blanche, Pleine, Rayee, Huit }
public enum Groupe { Aucun, Pleines, Rayees }
public enum Faute { Aucune, BlancheEmpochee, AucuneBalleTouchee }

// Infos du tir
public class Tir
{
    public bool BalleTouchee;
    public bool BlancheEmpochee;
    public readonly List<TypeBalle> Empochees = new List<TypeBalle>();
}

// Resultat du tir
public struct ResultatTir
{
    public Faute Faute;
    public bool GroupesAssignes;
    public bool ReplacerHuit;
    public string RaisonFin;
}

// Regles
public class Regles
{
    private const int BallesParGroupe = 7;

    public int JoueurActif { get; private set; }
    public int Gagnant { get; private set; } = -1;
    public bool PartieTerminee => Gagnant >= 0;

    private bool casseFaite;
    private readonly Groupe[] groupes = new Groupe[2];
    private readonly int[] restantes = { 0, BallesParGroupe, BallesParGroupe };

    public Groupe GroupeDe(int joueur) => groupes[joueur];
    public int Restantes(Groupe groupe) => restantes[(int)groupe];
    public bool SurLaHuit(int joueur) => groupes[joueur] != Groupe.Aucun && Restantes(groupes[joueur]) == 0;

    public ResultatTir Evaluer(Tir tir)
    {
        ResultatTir resultat = new ResultatTir();
        bool casse = !casseFaite;
        bool surLaHuit = SurLaHuit(JoueurActif); // Avant ce tir
        casseFaite = true;

        foreach (TypeBalle type in tir.Empochees)
        {
            Groupe groupe = GroupeDuType(type);
            if (groupe != Groupe.Aucun)
                restantes[(int)groupe]--;
        }

        if (tir.BlancheEmpochee)
            resultat.Faute = Faute.BlancheEmpochee;
        else if (!tir.BalleTouchee)
            resultat.Faute = Faute.AucuneBalleTouchee;

        bool sansFaute = resultat.Faute == Faute.Aucune;
        bool huitEmpochee = tir.Empochees.Contains(TypeBalle.Huit);

        // La 8 finit la partie sauf a la casse
        if (huitEmpochee && !casse)
        {
            bool victoire = surLaHuit && sansFaute;
            Gagnant = victoire ? JoueurActif : 1 - JoueurActif;

            if (victoire)
                resultat.RaisonFin = "La 8 est empochée.";
            else if (!surLaHuit)
                resultat.RaisonFin = "La 8 a été empochée trop tôt.";
            else
                resultat.RaisonFin = "La 8 a été empochée avec une faute.";
            return resultat;
        }
        resultat.ReplacerHuit = huitEmpochee;

        if (sansFaute && !casse && groupes[JoueurActif] == Groupe.Aucun)
            resultat.GroupesAssignes = AssignerGroupes(tir);

        bool rejoue = sansFaute && (casse ? tir.Empochees.Count > 0 : EmpocheSonGroupe(tir));
        if (!rejoue)
            JoueurActif = 1 - JoueurActif;

        return resultat;
    }

    // Assigner les groupes
    private bool AssignerGroupes(Tir tir)
    {
        foreach (TypeBalle type in tir.Empochees)
        {
            Groupe groupe = GroupeDuType(type);
            if (groupe == Groupe.Aucun)
                continue;

            groupes[JoueurActif] = groupe;
            groupes[1 - JoueurActif] = groupe == Groupe.Pleines ? Groupe.Rayees : Groupe.Pleines;
            return true;
        }
        return false;
    }

    private bool EmpocheSonGroupe(Tir tir)
    {
        Groupe groupe = groupes[JoueurActif];
        if (groupe == Groupe.Aucun)
            return false;

        foreach (TypeBalle type in tir.Empochees)
        {
            if (GroupeDuType(type) == groupe)
                return true;
        }
        return false;
    }

    private static Groupe GroupeDuType(TypeBalle type)
    {
        if (type == TypeBalle.Pleine)
            return Groupe.Pleines;
        if (type == TypeBalle.Rayee)
            return Groupe.Rayees;
        return Groupe.Aucun;
    }
}
