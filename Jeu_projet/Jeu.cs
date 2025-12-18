using Jeu_projet;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Jeu_Projet
{
    public class Jeu
    {
        Joueur joueur1;
        Joueur joueur2;
        Dictionnaire dico;
        Plateau monplateau;
        static int taille = 8;
        public Jeu(string nom1, string nom2, string cheminDico)
        {
            joueur1 = new Joueur(nom1);
            joueur2 = new Joueur(nom2);
            dico = new Dictionnaire(cheminDico);
            monplateau = new Plateau();
        }
        public Jeu(string nom1, string nom2, string cheminDico, string cheminPlateau, Plateau.TypeDeFichier type)
        {
            joueur1 = new Joueur(nom1);
            joueur2 = new Joueur(nom2);
            dico = new Dictionnaire(cheminDico);
            monplateau = new Plateau(cheminPlateau,type);
        }
        public Plateau MonPlateau
        {
            get { return monplateau; }
            set { monplateau = value; }
        }
        public Joueur Joueur1
        {
            get { return joueur1; } set { joueur1 = value; }
        }
        public Joueur Joueur2
        {
            get { return joueur2; }
            set { joueur2 = value; }
        }
        public Dictionnaire Dico
        {
            get { return dico; }
            set { dico = value; }
        }

        //--------------------------------------------
        //              Méthodes
        //-------------------------------------------
        public void ChangerDeTour(Joueur j)
        {
            while(true) //modifier : tant que le timer n'est pas à 0
            {
                
            }
        }
        public bool PartieExiste(string chemin)
        {
            
            foreach(string ligne in File.ReadLines(chemin))
            {
                string[] chaqueligne= ligne.Split(' ');
                if (chaqueligne[0] == "CeFichierEstVideAucunePartieEnregistree") return false; 
            }
            return true;

        }
        public void EnregistrerPartie(string chemin)
        {
            using (StreamWriter writer = new StreamWriter(chemin, false))
            {
                writer.Write($"{joueur1}\n{joueur2}\n");
                //writer.Close(); pas nécéssaire grâce au using.
            }
            monplateau.ToFile(chemin);
        }
        public void LancerJeuEnregistre(string chemin, string chemindico)
        {
            if (PartieExiste(chemin))
            {
                
                List<string> maPartie = new List<string>();
                foreach (string ligne in File.ReadLines(chemin))
                {
                    maPartie.Add(ligne);
                }
                int a = maPartie.Count;
                string[] laligne = maPartie[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                joueur1.Nom = laligne[0];
                joueur1.Score = int.Parse(laligne[1]);
                for (int i = 2; i < laligne.GetLength(0); i++)
                {
                    joueur1.MotTrouve.Add(laligne[i]);
                }
                laligne = maPartie[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                joueur2.Nom = laligne[0];
                joueur2.Score = int.Parse(laligne[1]);
                for (int i = 2; i < laligne.GetLength(0); i++)
                {
                    joueur2.MotTrouve.Add(laligne[i]);
                }
                a -= 2;
                int e = 0;
                for (int i = 2; i < 10; i++)
                {
                    laligne = maPartie[i].Split(';', StringSplitOptions.RemoveEmptyEntries);
                    for (int j = 0; j < 8; j++)
                    {
                        monplateau.Grille[e, j] = char.Parse(laligne[j]);
                    }
                    e++;
                } //pas besoin des autres éléments de la classe plateau car on ne créer pas la matrice.
                dico = new Dictionnaire(chemindico);
            }
        }
        public void ChangerLePlateau(string mot, Joueur j, string cheminLettres)
        {    
            monplateau.Maj_Plateau(mot,j, cheminLettres);
        }
        public bool PlateauVide()
        {
            return MonPlateau.VerifGrilleVide();
        }
    }
}
