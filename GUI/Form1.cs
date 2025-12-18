using Jeu_Projet;
using System.Windows.Forms;
namespace GUI
{
    public partial class Form1 : Form
    {

        private Plateau.TypeDeFichier typechoisi;
        //
        //---------------------------------------------------------------------------------------------------------------------------- CHOIX DES CHEMINS ICI --------------------------------------------------------------------------------------
        //
        string cheminPlateauExemple = "C:\\VotreChemin\\Test1.csv";
        string cheminPlateauLettres = "C:\\VotreChemin\\Lettre.txt";
        string cheminDictionnaire = "C:\\VotreChemin\\Mots_Français.txt";
        string cheminPartieEnregistree = "C:\\VotreChemin\\Partie_enregistree.txt";
        int taille = 8;
        Jeu monjeu = new Jeu("a", "b", "C:\\VotreChemin\\Mots_Français.txt");
        //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        Label[,] labels = new Label[8, 8];
        int tempsrestant = 30;
        int tempschoisi = 0;
        bool joueuractuel1 = true;
        int menu = 0;
        int tour = 0;
        public Form1()
        {
            InitializeComponent();
            // code  copié collé depuis l'IA : permet d'empecher le fond de mes elements de clignoter en blanc à chaque chargement
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
            //fin du copié collé

            //
            // Section dédiée aux image de fond des labels, non gérées par le l'outils de conception elles sont éffacées à chque initialisation. Je vais les forcer en les écrivant après.
            //
            labelSaisieNoms.BackgroundImage = Properties.Resources.Insigne_de_texte_3;
            labelNomJoueur1.BackgroundImage = Properties.Resources.panneau1;
            labelNomJoueur2.BackgroundImage = Properties.Resources.panneau1;
            label1.BackgroundImage = Properties.Resources.Insigne_de_texte_5;
            SaisirMot.BackgroundImage = Properties.Resources.Insigne_de_texte_5;
            CestTourDe.BackgroundImage = Properties.Resources.Insigne_de_texte_4;
            LabelTemps.BackgroundImage = Properties.Resources.Insigne_de_texte_3;
            labelScore.BackgroundImage = Properties.Resources.Insigne_de_texte_2;
            labelScoreJoueur1.BackgroundImage = Properties.Resources.fond_score_1;
            labelScoreJoueur2.BackgroundImage = Properties.Resources.fond_score_2;
            labelfinPartie.BackgroundImage = Properties.Resources.Insigne_de_texte_3;
            labelText2.BackgroundImage = Properties.Resources.Insigne_de_texte_3;
            //
            //
            //
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
            Debut();
        }

        //-------------------------------------------------------------------------
        //
        //              METHODES DE FONCTIONNEMENT
        //
        //-------------------------------------------------------------------------
        public void InitialiserLePlateau(int taille, char[,] plat)
        {
            tableLayoutPanel1.Controls.Clear();
            for (int li = 0; li < taille; li++) //Je viens de découvrir que je n'ai pas besoin de mettre les acolades ? surprenant
                for (int col = 0; col < taille; col++)
                {
                    Label l = new Label();           //Un label c'est un text en gros. Pas une boite de texte car l'utilisateur n'interragi pas avec
                    l.Text = (plat[li, col]).ToString();      //Là, je dis que le texte de mon label sera le contenu de cette case de la matrice
                    l.Dock = DockStyle.Fill; //Pour que l'image comble la case
                    l.Margin = new Padding(0); // j'enlève la marge entre les colonnes;
                    l.TextAlign = ContentAlignment.MiddleCenter;
                    labels[li, col] = l;
                    labels[li, col].BackgroundImage = Properties.Resources.fondImage;
                    labels[li, col].BackgroundImageLayout = ImageLayout.Stretch;
                    tableLayoutPanel1.Controls.Add(l, col, li); //Là j'ajoute le label à sa position. Je ne fais aucun autre changement alignements police etc car je l'ai fais dans les propriétés.
                }
        }
        public void RafraichirAffichagePlateau(char[,] plat)
        {
            for (int li = 0; li < taille; li++)
            {
                for (int col = 0; col < taille; col++)
                {
                    labels[li, col].Text = (plat[li, col]).ToString();
                }
            }
        }
        public void Rafraichir() //permet de changer de tour
        {
            tempsrestant = tempschoisi;
            LabelTemps.Text = "Temps restant : " + tempsrestant.ToString();
            if (joueuractuel1) CestTourDe.Text = $"C'est au tour de {monjeu.Joueur1.Nom} !";
            else CestTourDe.Text = $"C'est au tour de {monjeu.Joueur2.Nom} !";
            TextboxSaisieMot.Clear();
            if (joueuractuel1) joueuractuel1 = false;
            else joueuractuel1 = true;
            tour++;
            if (tour == 9) FinDePartie(); //--------------------------------5 = 2 tour chahcun + l'initialisation---------------------------------------------------------------------------------------------------------- Choisir le nombre de tour par partie ----------------------------------------------------------------------
        }
        public void RafraichirScore()
        {
            labelScore.Text = $"Score:\n{monjeu.Joueur1.Nom}\n{monjeu.Joueur2.Nom}";
            labelScoreJoueur1.Text = (monjeu.Joueur1.Score).ToString();
            labelScoreJoueur2.Text = (monjeu.Joueur2.Score).ToString();
        }

        public void MenuPause()
        {
            timer1.Stop();
            buttonQuitter.BringToFront();
            buttonSauvegarde.BringToFront();
            buttonReprendreLaPartie.BringToFront();
            buttonQuitter.Visible = true;
            if (menu == 2) buttonSauvegarde.Visible = true;
            buttonReprendreLaPartie.Visible = true;
            if (buttonValiderMot.Visible)              //Pour éviter la triche, je désactive les boutons de validation dans le menu de pause.
            {
                buttonValiderMot.Visible = false;
                menu = 2;
            }
            if (ValidationNoms.Visible)              //Pour éviter la triche, je désactive les boutons de validation dans le menu de pause.
            {
                ValidationNoms.Visible = false;
                menu = 1;
            }
        }
        public bool PlateauVideouPlein()
        {
            return monjeu.PlateauVide();
        }
        public void FinDePartie()
        {
            Debut(); //ça m'évite de tout recopier
            BoutonDepart.Visible = false;
            buttonQuitter.Visible = true;
            if (monjeu.Joueur1.Score > monjeu.Joueur2.Score) labelfinPartie.Text = $"{monjeu.Joueur1.Nom} gagne la partie avec un score de {monjeu.Joueur1.Score} contre {monjeu.Joueur2.Score} pour {monjeu.Joueur2.Nom} !";
            else if (monjeu.Joueur1.Score < monjeu.Joueur2.Score) labelfinPartie.Text =  $"{monjeu.Joueur2.Nom} gagne la partie avec un score de {monjeu.Joueur2.Score} contre {monjeu.Joueur1.Score} pour {monjeu.Joueur1.Nom} !";
            else labelfinPartie.Text = $"Aucun gagnant, vous êtes à égalité avec un score de {monjeu.Joueur1.Score} !";
            labelfinPartie.Visible = true;
        }
        public void Debut()
        {
            tour = 0;
            BoutonDepart.Visible = true;
            NouvellePartie.Visible = false;
            AncienJeu.Visible = false;
            ChoisirGrilleExemple.Visible = false;
            ChoisirGrilleAleatoire.Visible = false;
            textBox1.Visible = false;
            textBox2.Visible = false;
            ValidationNoms.Visible = false;
            label1.Visible = false;
            labelText2.Visible = false;
            labelSaisieNoms.Visible = false; // label saisir les noms
            labelNomJoueur1.Visible = false; //Label Joueur 1 :  au dessus de la texte box
            labelNomJoueur2.Visible = false; //Label Joueur 2 :  au dessus de la texte box
            tableLayoutPanel1.Visible = false; //le plateau (la grille rose)
            labelScore.Visible = false;
            labelScoreJoueur1.Visible = false;
            labelScoreJoueur2.Visible = false;
            SaisirMot.Visible = false;
            TextboxSaisieMot.Visible = false;
            buttonValiderMot.Visible = false;
            CestTourDe.Visible = false;
            LabelTemps.Visible = false;
            buttonseconde30.Visible = false;
            buttonseconde60.Visible = false;
            secondebutton45.Visible = false;
            pictureBoxFondGrille.Visible = false;
            timer1.Stop();
            buttonQuitter.Visible = false;
            buttonSauvegarde.Visible = false;
            buttonReprendreLaPartie.Visible = false;
            labelfinPartie.Visible = false;
        }

        //-------------------------------------------------------------------------
        //
        //              METHODES DE BOUTONS INTERFACE ETC
        //
        //-------------------------------------------------------------------------

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) // permet de lire à tout moment si la touche echap est cliquée
            {
                MenuPause();
            }
        }
        private void BoutonDepart_Click(object sender, EventArgs e)
        {
            BoutonDepart.Visible = false;
            NouvellePartie.Visible = true;
            AncienJeu.Visible = true;
            //fini
        }

        private void NouvellePartie_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            labelScoreJoueur1.Text = "";
            labelScoreJoueur2.Text = "";
            NouvellePartie.Visible = false;
            AncienJeu.Visible = false;
            ChoisirGrilleExemple.Visible = true;
            ChoisirGrilleAleatoire.Visible = true;
            labelText2.Visible = true; // choisir une grille ou en generer  une ?
            //fini
        }

        private void AncienJeu_Click(object sender, EventArgs e) //àfinir
        {
            menu = 2;
            if (monjeu.PartieExiste(cheminPartieEnregistree))
            {
               /* for (int i = 0; i < taille; i++)
                {
                    for (int j = 0; j < taille; j++)
                    {
                        monjeu.MonPlateau.Grille[i, j] = ' ';
                    }
                }*/
                monjeu.LancerJeuEnregistre(cheminPartieEnregistree, cheminDictionnaire);
                InitialiserLePlateau(taille, monjeu.MonPlateau.Grille);
                MessageBox.Show("Les parties enregistrées se lancent avec un timer de 45 sec !");
                tempschoisi = 45;
                Rafraichir();
                RafraichirScore();
                NouvellePartie.Visible = false;
                AncienJeu.Visible = false;
                tableLayoutPanel1.Visible = true;
                labelScore.Visible = true;
                labelScoreJoueur1.Visible = true;
                labelScoreJoueur2.Visible = true;
                SaisirMot.Visible = true;
                TextboxSaisieMot.Visible = true;
                buttonValiderMot.Visible = true;
                CestTourDe.Visible = true;
                LabelTemps.Visible = true;
                LabelTemps.BringToFront();
                timer1.Start();
                labelScoreJoueur1.Visible = true;
                labelScoreJoueur2.Visible = true;
            }
            else
            {
                MessageBox.Show("Aucune partie enregistrée ! Jouez en une nouvelle ;D");
                return;
            }

        }

        private void ChoisirGrilleExemple_Click(object sender, EventArgs e)
        {
            ChoisirGrilleExemple.Visible = false;
            ChoisirGrilleAleatoire.Visible = false;
            labelText2.Visible = false;
            labelSaisieNoms.Visible = true; // label saisir les noms
            textBox1.Visible = true; //tesxt boxe du premier nom
            textBox2.Visible = true; //texte box du deuxieme nom
            labelNomJoueur1.Visible = true; //Label Joueur 1 :  au dessus de la texte box
            labelNomJoueur2.Visible = true; //Label Joueur 2 :  au dessus de la texte box
            buttonseconde30.Visible = true;
            buttonseconde60.Visible = true;
            secondebutton45.Visible = true;
            typechoisi = Plateau.TypeDeFichier.Grille;

        }

        private void ChoisirGrilleAleatoire_Click(object sender, EventArgs e)
        {
            ChoisirGrilleExemple.Visible = false;
            ChoisirGrilleAleatoire.Visible = false;
            labelText2.Visible = false;
            labelSaisieNoms.Visible = true; // label saisir les noms
            textBox1.Visible = true; //tesxt boxe du premier nom
            textBox2.Visible = true; //texte box du deuxieme nom
            labelNomJoueur1.Visible = true; //Label Joueur 1 :  au dessus de la texte box
            labelNomJoueur2.Visible = true; //Label Joueur 2 :  au dessus de la texte box
            buttonseconde30.Visible = true;
            buttonseconde60.Visible = true;
            secondebutton45.Visible = true;
            typechoisi = Plateau.TypeDeFichier.Lettres;

        }

        private void ValidationNoms_Click(object sender, EventArgs e)
        {
            string nom1 = textBox1.Text.Trim(); // trim permet d'enlever les espaces.
            string nom2 = textBox2.Text.Trim(); // récupère le texte dans les deux texte boxes
            if (nom1 == "" || nom2 == "")
            {
                MessageBox.Show("Veuillez saisir des noms !");
                return;
            }
            if (nom1 == nom2)
            {
                nom1 += " 1";
                nom2 += " 2";
            }
            labelScore.Text = $"Score :\n{nom1} : \n{nom2} : ";
            if (typechoisi == Plateau.TypeDeFichier.Grille)
            {
                monjeu = new Jeu(nom1, nom2, cheminDictionnaire, cheminPlateauExemple, typechoisi);
                InitialiserLePlateau(taille, monjeu.MonPlateau.Grille);
            }
            else
            {
                monjeu = new Jeu(nom1, nom2, cheminDictionnaire, cheminPlateauLettres, typechoisi);//modifier chemin pleau en fct type choisis
                InitialiserLePlateau(taille, monjeu.MonPlateau.Grille);
            }
            Rafraichir();
            menu = 2;
            //------------------Affichage-------------------
            buttonseconde30.Visible = false;
            buttonseconde60.Visible = false;
            secondebutton45.Visible = false;
            label1.Visible = true;
            labelText2.Visible = false;
            labelSaisieNoms.Visible = false; // label saisir les noms
            textBox1.Visible = false; //tesxt boxe du premier nom
            textBox2.Visible = false; //texte box du deuxieme nom
            labelNomJoueur1.Visible = false; //Label Joueur 1 :  au dessus de la texte box
            labelNomJoueur2.Visible = false; //Label Joueur 2 :  au dessus de la texte box
            ValidationNoms.Visible = false;
            tableLayoutPanel1.Visible = true;
            pictureBoxFondGrille.Visible = true;
            labelScore.Visible = true;
            labelScoreJoueur1.Visible = true;
            labelScoreJoueur2.Visible = true;
            SaisirMot.Visible = true;
            TextboxSaisieMot.Visible = true;
            buttonValiderMot.Visible = true;
            CestTourDe.Visible = true;
            LabelTemps.Visible = true;
            labelScoreJoueur1.Visible = true;
            labelScoreJoueur2.Visible = true;
            timer1.Start();
        }

        private void buttonValiderMot_Click(object sender, EventArgs e)
        {
            string mot = TextboxSaisieMot.Text.Trim();
            if (mot.Length == 0)
            {
                MessageBox.Show("Votre mot est vide !");
            }
            else if (!monjeu.Dico.MotValide(mot.ToUpper()))
            {
                MessageBox.Show("Votre mot est n'existe pas dans le dictionnaire !");
            }
            else
            {
                if (joueuractuel1)
                {
                    if (!monjeu.Joueur1.Contient(mot))
                    {
                        monjeu.ChangerLePlateau(mot, monjeu.Joueur1, cheminPlateauLettres);
                        RafraichirAffichagePlateau(monjeu.MonPlateau.Grille);
                        RafraichirScore();
                    }
                    else MessageBox.Show("Vous avez déjà trouvé ce mot !");
                }
                else
                {
                    if (!monjeu.Joueur2.Contient(mot))
                    {
                        monjeu.ChangerLePlateau(mot, monjeu.Joueur2, cheminPlateauLettres);
                        RafraichirAffichagePlateau(monjeu.MonPlateau.Grille);
                        RafraichirScore();
                    }
                    else MessageBox.Show("Vous avez déjà trouvé ce mot !");
                }
            }
            TextboxSaisieMot.Clear();   //vide la boxe de saisie du mot
            if (PlateauVideouPlein()) FinDePartie();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tempsrestant--;
            LabelTemps.Text = "Temps restant : " + tempsrestant.ToString();
            if (tempsrestant <= 0)
            {
                Rafraichir();
                tempsrestant = tempschoisi;
            }
        }

        private void buttonseconde30_Click(object sender, EventArgs e)
        {
            tempschoisi = 30;
            ValidationNoms.Visible = true;
        }

        private void secondebutton45_Click(object sender, EventArgs e)
        {
            tempschoisi = 45;
            ValidationNoms.Visible = true;
        }

        private void buttonseconde60_Click(object sender, EventArgs e)
        {
            tempschoisi = 60;
            ValidationNoms.Visible = true;
        }

        private void buttonReprendreLaPartie_Click(object sender, EventArgs e)
        {
            timer1.Start();
            if (menu == 2) buttonValiderMot.Visible = true;
            if (menu == 1) ValidationNoms.Visible = true;
            //---------------------------------
            buttonQuitter.Visible = false;
            buttonSauvegarde.Visible = false;
            buttonReprendreLaPartie.Visible = false;

        }

        private void buttonSauvegarde_Click(object sender, EventArgs e)
        {
            monjeu.EnregistrerPartie(cheminPartieEnregistree);
        }

        private void buttonQuitter_Click(object sender, EventArgs e)
        {
            Debut();
            monjeu = new Jeu("a", "b", "C:\\VotreChemin\\Mots_Français.txt");
        }
    }
}
