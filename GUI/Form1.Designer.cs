namespace GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            BoutonDepart = new Button();
            NouvellePartie = new Button();
            AncienJeu = new Button();
            ChoisirGrilleExemple = new Button();
            ChoisirGrilleAleatoire = new Button();
            labelText2 = new Label();
            labelSaisieNoms = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            labelNomJoueur1 = new Label();
            labelNomJoueur2 = new Label();
            ValidationNoms = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            labelScore = new Label();
            labelScoreJoueur1 = new Label();
            labelScoreJoueur2 = new Label();
            SaisirMot = new Label();
            TextboxSaisieMot = new TextBox();
            buttonValiderMot = new Button();
            CestTourDe = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            LabelTemps = new Label();
            buttonseconde30 = new Button();
            secondebutton45 = new Button();
            buttonseconde60 = new Button();
            pictureBoxFondGrille = new PictureBox();
            label1 = new Label();
            buttonReprendreLaPartie = new Button();
            buttonSauvegarde = new Button();
            buttonQuitter = new Button();
            labelfinPartie = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFondGrille).BeginInit();
            SuspendLayout();
            // 
            // BoutonDepart
            // 
            BoutonDepart.BackColor = Color.Transparent;
            BoutonDepart.BackgroundImage = (Image)resources.GetObject("BoutonDepart.BackgroundImage");
            BoutonDepart.BackgroundImageLayout = ImageLayout.Stretch;
            BoutonDepart.Cursor = Cursors.Hand;
            BoutonDepart.FlatAppearance.BorderSize = 0;
            BoutonDepart.FlatAppearance.MouseDownBackColor = Color.Transparent;
            BoutonDepart.FlatAppearance.MouseOverBackColor = Color.Transparent;
            BoutonDepart.FlatStyle = FlatStyle.Flat;
            BoutonDepart.Font = new Font("Segoe Print", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BoutonDepart.ForeColor = SystemColors.ButtonHighlight;
            BoutonDepart.Location = new Point(300, 186);
            BoutonDepart.Margin = new Padding(6, 5, 6, 5);
            BoutonDepart.Name = "BoutonDepart";
            BoutonDepart.Size = new Size(400, 167);
            BoutonDepart.TabIndex = 0;
            BoutonDepart.Text = "Jouer !";
            BoutonDepart.UseVisualStyleBackColor = false;
            BoutonDepart.Click += BoutonDepart_Click;
            // 
            // NouvellePartie
            // 
            NouvellePartie.BackColor = Color.Transparent;
            NouvellePartie.BackgroundImage = (Image)resources.GetObject("NouvellePartie.BackgroundImage");
            NouvellePartie.BackgroundImageLayout = ImageLayout.Stretch;
            NouvellePartie.FlatAppearance.BorderSize = 0;
            NouvellePartie.FlatAppearance.MouseDownBackColor = Color.Transparent;
            NouvellePartie.FlatAppearance.MouseOverBackColor = Color.Transparent;
            NouvellePartie.FlatStyle = FlatStyle.Flat;
            NouvellePartie.Font = new Font("Segoe Print", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NouvellePartie.ForeColor = Color.FromArgb(128, 64, 64);
            NouvellePartie.Location = new Point(159, 216);
            NouvellePartie.Name = "NouvellePartie";
            NouvellePartie.Size = new Size(213, 137);
            NouvellePartie.TabIndex = 1;
            NouvellePartie.Text = "Nouvelle partie";
            NouvellePartie.UseVisualStyleBackColor = false;
            NouvellePartie.Click += NouvellePartie_Click;
            // 
            // AncienJeu
            // 
            AncienJeu.BackColor = Color.Transparent;
            AncienJeu.BackgroundImage = (Image)resources.GetObject("AncienJeu.BackgroundImage");
            AncienJeu.BackgroundImageLayout = ImageLayout.Stretch;
            AncienJeu.Cursor = Cursors.Hand;
            AncienJeu.FlatAppearance.BorderSize = 0;
            AncienJeu.FlatAppearance.MouseDownBackColor = Color.Transparent;
            AncienJeu.FlatAppearance.MouseOverBackColor = Color.Transparent;
            AncienJeu.FlatStyle = FlatStyle.Flat;
            AncienJeu.Font = new Font("Segoe Print", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AncienJeu.ForeColor = Color.FromArgb(128, 64, 64);
            AncienJeu.Location = new Point(528, 216);
            AncienJeu.Name = "AncienJeu";
            AncienJeu.Size = new Size(213, 137);
            AncienJeu.TabIndex = 2;
            AncienJeu.Text = "Reprendre la partie";
            AncienJeu.UseVisualStyleBackColor = false;
            AncienJeu.Click += AncienJeu_Click;
            // 
            // ChoisirGrilleExemple
            // 
            ChoisirGrilleExemple.BackColor = Color.Transparent;
            ChoisirGrilleExemple.BackgroundImage = Properties.Resources.button_back_4;
            ChoisirGrilleExemple.BackgroundImageLayout = ImageLayout.Stretch;
            ChoisirGrilleExemple.Cursor = Cursors.Cross;
            ChoisirGrilleExemple.FlatAppearance.BorderSize = 0;
            ChoisirGrilleExemple.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ChoisirGrilleExemple.FlatAppearance.MouseOverBackColor = Color.Transparent;
            ChoisirGrilleExemple.FlatStyle = FlatStyle.Flat;
            ChoisirGrilleExemple.ForeColor = Color.FromArgb(64, 0, 0);
            ChoisirGrilleExemple.Location = new Point(149, 216);
            ChoisirGrilleExemple.Name = "ChoisirGrilleExemple";
            ChoisirGrilleExemple.Size = new Size(223, 100);
            ChoisirGrilleExemple.TabIndex = 5;
            ChoisirGrilleExemple.Text = "Grille Enregistrée";
            ChoisirGrilleExemple.UseVisualStyleBackColor = false;
            ChoisirGrilleExemple.Click += ChoisirGrilleExemple_Click;
            // 
            // ChoisirGrilleAleatoire
            // 
            ChoisirGrilleAleatoire.BackColor = Color.Transparent;
            ChoisirGrilleAleatoire.BackgroundImage = Properties.Resources.button_back_4;
            ChoisirGrilleAleatoire.BackgroundImageLayout = ImageLayout.Stretch;
            ChoisirGrilleAleatoire.Cursor = Cursors.Cross;
            ChoisirGrilleAleatoire.FlatAppearance.BorderSize = 0;
            ChoisirGrilleAleatoire.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ChoisirGrilleAleatoire.FlatAppearance.MouseOverBackColor = Color.Transparent;
            ChoisirGrilleAleatoire.FlatStyle = FlatStyle.Flat;
            ChoisirGrilleAleatoire.ForeColor = Color.FromArgb(64, 0, 0);
            ChoisirGrilleAleatoire.Location = new Point(645, 216);
            ChoisirGrilleAleatoire.Name = "ChoisirGrilleAleatoire";
            ChoisirGrilleAleatoire.Size = new Size(213, 100);
            ChoisirGrilleAleatoire.TabIndex = 6;
            ChoisirGrilleAleatoire.Text = "Grille Aléatoire";
            ChoisirGrilleAleatoire.UseVisualStyleBackColor = false;
            ChoisirGrilleAleatoire.Click += ChoisirGrilleAleatoire_Click;
            // 
            // labelText2
            // 
            labelText2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelText2.BackColor = Color.Transparent;
            labelText2.BackgroundImageLayout = ImageLayout.Stretch;
            labelText2.Font = new Font("Segoe Print", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelText2.ForeColor = Color.Beige;
            labelText2.Location = new Point(0, 0);
            labelText2.Name = "labelText2";
            labelText2.Padding = new Padding(100, 40, 100, 30);
            labelText2.Size = new Size(960, 161);
            labelText2.TabIndex = 8;
            labelText2.Text = "Souhaitez vous jouer depuis une grille enregistrée ou depuis une grille générée aléatoirement ?";
            // 
            // labelSaisieNoms
            // 
            labelSaisieNoms.BackColor = Color.Transparent;
            labelSaisieNoms.BackgroundImageLayout = ImageLayout.Stretch;
            labelSaisieNoms.Font = new Font("Segoe Print", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSaisieNoms.ForeColor = SystemColors.Desktop;
            labelSaisieNoms.Location = new Point(0, 0);
            labelSaisieNoms.Name = "labelSaisieNoms";
            labelSaisieNoms.Size = new Size(599, 130);
            labelSaisieNoms.TabIndex = 9;
            labelSaisieNoms.Text = "Veuillez sasisir le nom des deux joueurs...";
            labelSaisieNoms.TextAlign = ContentAlignment.MiddleCenter;
            labelSaisieNoms.Visible = false;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(0, 64, 64);
            textBox1.BackgroundImageLayout = ImageLayout.Stretch;
            textBox1.Font = new Font("Segoe Print", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(87, 248);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 41);
            textBox1.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(0, 64, 64);
            textBox2.BackgroundImage = Properties.Resources.barre_de_saisie_3;
            textBox2.BackgroundImageLayout = ImageLayout.Stretch;
            textBox2.Font = new Font("Segoe Print", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.White;
            textBox2.Location = new Point(597, 248);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(150, 41);
            textBox2.TabIndex = 11;
            // 
            // labelNomJoueur1
            // 
            labelNomJoueur1.BackColor = Color.Transparent;
            labelNomJoueur1.BackgroundImageLayout = ImageLayout.Stretch;
            labelNomJoueur1.Font = new Font("Segoe Print", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNomJoueur1.ForeColor = Color.FromArgb(255, 224, 192);
            labelNomJoueur1.Location = new Point(72, 186);
            labelNomJoueur1.Name = "labelNomJoueur1";
            labelNomJoueur1.Size = new Size(181, 52);
            labelNomJoueur1.TabIndex = 12;
            labelNomJoueur1.Text = "Joueur 1 :";
            labelNomJoueur1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelNomJoueur2
            // 
            labelNomJoueur2.BackColor = Color.Transparent;
            labelNomJoueur2.BackgroundImageLayout = ImageLayout.Stretch;
            labelNomJoueur2.Font = new Font("Segoe Print", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelNomJoueur2.ForeColor = Color.FromArgb(255, 224, 192);
            labelNomJoueur2.Location = new Point(581, 186);
            labelNomJoueur2.Name = "labelNomJoueur2";
            labelNomJoueur2.Size = new Size(181, 52);
            labelNomJoueur2.TabIndex = 13;
            labelNomJoueur2.Text = "Joueur 2 :";
            labelNomJoueur2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ValidationNoms
            // 
            ValidationNoms.BackColor = Color.Transparent;
            ValidationNoms.BackgroundImage = (Image)resources.GetObject("ValidationNoms.BackgroundImage");
            ValidationNoms.BackgroundImageLayout = ImageLayout.Stretch;
            ValidationNoms.Cursor = Cursors.Hand;
            ValidationNoms.FlatAppearance.BorderSize = 0;
            ValidationNoms.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ValidationNoms.FlatAppearance.MouseOverBackColor = Color.Transparent;
            ValidationNoms.FlatStyle = FlatStyle.Flat;
            ValidationNoms.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ValidationNoms.Location = new Point(406, 484);
            ValidationNoms.Name = "ValidationNoms";
            ValidationNoms.Size = new Size(188, 79);
            ValidationNoms.TabIndex = 14;
            ValidationNoms.Text = "Valider";
            ValidationNoms.UseVisualStyleBackColor = false;
            ValidationNoms.Click += ValidationNoms_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.BackgroundImageLayout = ImageLayout.Stretch;
            tableLayoutPanel1.ColumnCount = 8;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 7);
            tableLayoutPanel1.Cursor = Cursors.Cross;
            tableLayoutPanel1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tableLayoutPanel1.ForeColor = Color.FromArgb(0, 64, 0);
            tableLayoutPanel1.Location = new Point(45, 117);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 8;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.Size = new Size(400, 400);
            tableLayoutPanel1.TabIndex = 15;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(3, 353);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(44, 44);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // labelScore
            // 
            labelScore.BackColor = Color.Transparent;
            labelScore.BackgroundImageLayout = ImageLayout.Stretch;
            labelScore.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelScore.ForeColor = Color.FromArgb(255, 224, 192);
            labelScore.Location = new Point(498, 186);
            labelScore.Name = "labelScore";
            labelScore.Size = new Size(249, 167);
            labelScore.TabIndex = 16;
            labelScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelScoreJoueur1
            // 
            labelScoreJoueur1.BackColor = Color.Transparent;
            labelScoreJoueur1.BackgroundImageLayout = ImageLayout.Stretch;
            labelScoreJoueur1.Font = new Font("Segoe Print", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelScoreJoueur1.ForeColor = Color.White;
            labelScoreJoueur1.Location = new Point(780, 285);
            labelScoreJoueur1.Name = "labelScoreJoueur1";
            labelScoreJoueur1.Size = new Size(55, 45);
            labelScoreJoueur1.TabIndex = 17;
            labelScoreJoueur1.Text = "0";
            labelScoreJoueur1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelScoreJoueur2
            // 
            labelScoreJoueur2.BackColor = Color.Transparent;
            labelScoreJoueur2.BackgroundImageLayout = ImageLayout.Stretch;
            labelScoreJoueur2.Font = new Font("Segoe Print", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelScoreJoueur2.ForeColor = Color.White;
            labelScoreJoueur2.Location = new Point(780, 216);
            labelScoreJoueur2.Name = "labelScoreJoueur2";
            labelScoreJoueur2.Size = new Size(55, 51);
            labelScoreJoueur2.TabIndex = 17;
            labelScoreJoueur2.Text = "0";
            labelScoreJoueur2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SaisirMot
            // 
            SaisirMot.BackColor = Color.Transparent;
            SaisirMot.BackgroundImageLayout = ImageLayout.Stretch;
            SaisirMot.Font = new Font("Segoe Print", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaisirMot.ForeColor = Color.FromArgb(64, 0, 0);
            SaisirMot.Location = new Point(528, 342);
            SaisirMot.Name = "SaisirMot";
            SaisirMot.Size = new Size(405, 86);
            SaisirMot.TabIndex = 19;
            SaisirMot.Text = "Veuillez saisir un mot :";
            SaisirMot.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TextboxSaisieMot
            // 
            TextboxSaisieMot.BackColor = Color.FromArgb(0, 64, 64);
            TextboxSaisieMot.Font = new Font("Sitka Text", 15.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TextboxSaisieMot.ForeColor = Color.White;
            TextboxSaisieMot.Location = new Point(545, 438);
            TextboxSaisieMot.Name = "TextboxSaisieMot";
            TextboxSaisieMot.Size = new Size(230, 34);
            TextboxSaisieMot.TabIndex = 20;
            // 
            // buttonValiderMot
            // 
            buttonValiderMot.BackColor = Color.Transparent;
            buttonValiderMot.BackgroundImage = (Image)resources.GetObject("buttonValiderMot.BackgroundImage");
            buttonValiderMot.BackgroundImageLayout = ImageLayout.Stretch;
            buttonValiderMot.Cursor = Cursors.Hand;
            buttonValiderMot.FlatAppearance.BorderSize = 0;
            buttonValiderMot.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonValiderMot.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonValiderMot.FlatStyle = FlatStyle.Flat;
            buttonValiderMot.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonValiderMot.Location = new Point(555, 475);
            buttonValiderMot.Name = "buttonValiderMot";
            buttonValiderMot.Size = new Size(192, 64);
            buttonValiderMot.TabIndex = 21;
            buttonValiderMot.Text = "Valider";
            buttonValiderMot.UseVisualStyleBackColor = false;
            buttonValiderMot.Click += buttonValiderMot_Click;
            // 
            // CestTourDe
            // 
            CestTourDe.BackColor = Color.Transparent;
            CestTourDe.BackgroundImageLayout = ImageLayout.Stretch;
            CestTourDe.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CestTourDe.ForeColor = Color.FromArgb(64, 64, 64);
            CestTourDe.Location = new Point(522, 31);
            CestTourDe.Name = "CestTourDe";
            CestTourDe.Size = new Size(450, 105);
            CestTourDe.TabIndex = 22;
            CestTourDe.Text = " ";
            CestTourDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // LabelTemps
            // 
            LabelTemps.BackColor = Color.Transparent;
            LabelTemps.BackgroundImageLayout = ImageLayout.Stretch;
            LabelTemps.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelTemps.ForeColor = Color.White;
            LabelTemps.Location = new Point(555, 136);
            LabelTemps.Name = "LabelTemps";
            LabelTemps.Size = new Size(349, 51);
            LabelTemps.TabIndex = 23;
            LabelTemps.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonseconde30
            // 
            buttonseconde30.BackColor = Color.Transparent;
            buttonseconde30.BackgroundImage = (Image)resources.GetObject("buttonseconde30.BackgroundImage");
            buttonseconde30.BackgroundImageLayout = ImageLayout.Stretch;
            buttonseconde30.Cursor = Cursors.Hand;
            buttonseconde30.FlatAppearance.BorderSize = 0;
            buttonseconde30.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonseconde30.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonseconde30.FlatStyle = FlatStyle.Flat;
            buttonseconde30.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonseconde30.Location = new Point(166, 380);
            buttonseconde30.Name = "buttonseconde30";
            buttonseconde30.Size = new Size(169, 92);
            buttonseconde30.TabIndex = 0;
            buttonseconde30.Text = "30 sec";
            buttonseconde30.UseVisualStyleBackColor = false;
            buttonseconde30.Click += buttonseconde30_Click;
            // 
            // secondebutton45
            // 
            secondebutton45.BackColor = Color.Transparent;
            secondebutton45.BackgroundImage = (Image)resources.GetObject("secondebutton45.BackgroundImage");
            secondebutton45.BackgroundImageLayout = ImageLayout.Stretch;
            secondebutton45.Cursor = Cursors.Hand;
            secondebutton45.FlatAppearance.BorderSize = 0;
            secondebutton45.FlatAppearance.MouseDownBackColor = Color.Transparent;
            secondebutton45.FlatAppearance.MouseOverBackColor = Color.Transparent;
            secondebutton45.FlatStyle = FlatStyle.Flat;
            secondebutton45.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            secondebutton45.Location = new Point(416, 380);
            secondebutton45.Name = "secondebutton45";
            secondebutton45.Size = new Size(169, 92);
            secondebutton45.TabIndex = 24;
            secondebutton45.Text = "45 sec";
            secondebutton45.UseVisualStyleBackColor = false;
            secondebutton45.Click += secondebutton45_Click;
            // 
            // buttonseconde60
            // 
            buttonseconde60.BackColor = Color.Transparent;
            buttonseconde60.BackgroundImage = (Image)resources.GetObject("buttonseconde60.BackgroundImage");
            buttonseconde60.BackgroundImageLayout = ImageLayout.Stretch;
            buttonseconde60.Cursor = Cursors.Hand;
            buttonseconde60.FlatAppearance.BorderSize = 0;
            buttonseconde60.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonseconde60.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonseconde60.FlatStyle = FlatStyle.Flat;
            buttonseconde60.Font = new Font("Segoe Print", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonseconde60.Location = new Point(666, 380);
            buttonseconde60.Name = "buttonseconde60";
            buttonseconde60.Size = new Size(169, 92);
            buttonseconde60.TabIndex = 25;
            buttonseconde60.Text = "60 sec";
            buttonseconde60.UseVisualStyleBackColor = false;
            buttonseconde60.Click += buttonseconde60_Click;
            // 
            // pictureBoxFondGrille
            // 
            pictureBoxFondGrille.BackColor = Color.Transparent;
            pictureBoxFondGrille.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxFondGrille.Cursor = Cursors.Cross;
            pictureBoxFondGrille.Image = (Image)resources.GetObject("pictureBoxFondGrille.Image");
            pictureBoxFondGrille.Location = new Point(9, 79);
            pictureBoxFondGrille.Name = "pictureBoxFondGrille";
            pictureBoxFondGrille.Size = new Size(475, 472);
            pictureBoxFondGrille.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxFondGrille.TabIndex = 26;
            pictureBoxFondGrille.TabStop = false;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.BackgroundImageLayout = ImageLayout.Stretch;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe Print", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(64, 25, 0);
            label1.Location = new Point(0, 0);
            label1.MaximumSize = new Size(500, 100);
            label1.Name = "label1";
            label1.Size = new Size(500, 100);
            label1.TabIndex = 27;
            label1.Text = "Vous avez lancé une nouvelle partie !";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonReprendreLaPartie
            // 
            buttonReprendreLaPartie.BackColor = Color.Transparent;
            buttonReprendreLaPartie.BackgroundImage = Properties.Resources.button_back_5;
            buttonReprendreLaPartie.BackgroundImageLayout = ImageLayout.Stretch;
            buttonReprendreLaPartie.Cursor = Cursors.Hand;
            buttonReprendreLaPartie.FlatAppearance.BorderSize = 0;
            buttonReprendreLaPartie.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonReprendreLaPartie.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonReprendreLaPartie.FlatStyle = FlatStyle.Flat;
            buttonReprendreLaPartie.Font = new Font("Segoe Print", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonReprendreLaPartie.ForeColor = SystemColors.ButtonHighlight;
            buttonReprendreLaPartie.Location = new Point(125, 250);
            buttonReprendreLaPartie.Margin = new Padding(6, 5, 6, 5);
            buttonReprendreLaPartie.Name = "buttonReprendreLaPartie";
            buttonReprendreLaPartie.Size = new Size(250, 100);
            buttonReprendreLaPartie.TabIndex = 28;
            buttonReprendreLaPartie.Text = "Reprendre";
            buttonReprendreLaPartie.UseVisualStyleBackColor = false;
            buttonReprendreLaPartie.Click += buttonReprendreLaPartie_Click;
            // 
            // buttonSauvegarde
            // 
            buttonSauvegarde.BackColor = Color.Transparent;
            buttonSauvegarde.BackgroundImage = Properties.Resources.button_back_5;
            buttonSauvegarde.BackgroundImageLayout = ImageLayout.Stretch;
            buttonSauvegarde.Cursor = Cursors.Hand;
            buttonSauvegarde.FlatAppearance.BorderSize = 0;
            buttonSauvegarde.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonSauvegarde.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonSauvegarde.FlatStyle = FlatStyle.Flat;
            buttonSauvegarde.Font = new Font("Segoe Print", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSauvegarde.ForeColor = SystemColors.ButtonHighlight;
            buttonSauvegarde.Location = new Point(375, 250);
            buttonSauvegarde.Margin = new Padding(6, 5, 6, 5);
            buttonSauvegarde.Name = "buttonSauvegarde";
            buttonSauvegarde.Size = new Size(250, 100);
            buttonSauvegarde.TabIndex = 29;
            buttonSauvegarde.Text = "Sauvegarder";
            buttonSauvegarde.UseVisualStyleBackColor = false;
            buttonSauvegarde.Click += buttonSauvegarde_Click;
            // 
            // buttonQuitter
            // 
            buttonQuitter.BackColor = Color.Transparent;
            buttonQuitter.BackgroundImage = Properties.Resources.button_back_5;
            buttonQuitter.BackgroundImageLayout = ImageLayout.Stretch;
            buttonQuitter.Cursor = Cursors.Hand;
            buttonQuitter.FlatAppearance.BorderSize = 0;
            buttonQuitter.FlatAppearance.MouseDownBackColor = Color.Transparent;
            buttonQuitter.FlatAppearance.MouseOverBackColor = Color.Transparent;
            buttonQuitter.FlatStyle = FlatStyle.Flat;
            buttonQuitter.Font = new Font("Segoe Print", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonQuitter.ForeColor = SystemColors.ButtonHighlight;
            buttonQuitter.Location = new Point(625, 250);
            buttonQuitter.Margin = new Padding(6, 5, 6, 5);
            buttonQuitter.Name = "buttonQuitter";
            buttonQuitter.Size = new Size(250, 100);
            buttonQuitter.TabIndex = 30;
            buttonQuitter.Text = "Quitter";
            buttonQuitter.UseVisualStyleBackColor = false;
            buttonQuitter.Click += buttonQuitter_Click;
            // 
            // labelfinPartie
            // 
            labelfinPartie.BackColor = Color.Transparent;
            labelfinPartie.BackgroundImageLayout = ImageLayout.Stretch;
            labelfinPartie.FlatStyle = FlatStyle.Flat;
            labelfinPartie.ForeColor = Color.White;
            labelfinPartie.Location = new Point(45, 207);
            labelfinPartie.Margin = new Padding(10);
            labelfinPartie.Name = "labelfinPartie";
            labelfinPartie.Padding = new Padding(50, 0, 50, 0);
            labelfinPartie.Size = new Size(554, 170);
            labelfinPartie.TabIndex = 31;
            labelfinPartie.Text = "label2";
            labelfinPartie.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(984, 561);
            Controls.Add(labelText2);
            Controls.Add(SaisirMot);
            Controls.Add(textBox1);
            Controls.Add(buttonSauvegarde);
            Controls.Add(buttonseconde60);
            Controls.Add(secondebutton45);
            Controls.Add(buttonseconde30);
            Controls.Add(ValidationNoms);
            Controls.Add(LabelTemps);
            Controls.Add(CestTourDe);
            Controls.Add(buttonValiderMot);
            Controls.Add(TextboxSaisieMot);
            Controls.Add(labelScoreJoueur2);
            Controls.Add(labelScoreJoueur1);
            Controls.Add(labelNomJoueur1);
            Controls.Add(labelNomJoueur2);
            Controls.Add(textBox2);
            Controls.Add(AncienJeu);
            Controls.Add(BoutonDepart);
            Controls.Add(label1);
            Controls.Add(labelSaisieNoms);
            Controls.Add(buttonReprendreLaPartie);
            Controls.Add(buttonQuitter);
            Controls.Add(ChoisirGrilleAleatoire);
            Controls.Add(labelScore);
            Controls.Add(labelfinPartie);
            Controls.Add(ChoisirGrilleExemple);
            Controls.Add(NouvellePartie);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pictureBoxFondGrille);
            Font = new Font("Segoe Print", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(6, 5, 6, 5);
            MaximumSize = new Size(1000, 600);
            MinimumSize = new Size(1000, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Jeu des mots glissés de Théo et Laure !";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFondGrille).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BoutonDepart; //Bouton bleu du debut
        private Button NouvellePartie; // bouton canard de la deuxieme page
        private Button AncienJeu;//bouton canard de la deuxieme page
        private Button ChoisirGrilleExemple;//bouton rose de nouvelle partie
        private Button ChoisirGrilleAleatoire;//bouton rose de nouvelle partie
        private Label labelText2; // label voulez vous choisir une grille ou en generer une ?
        private Label labelSaisieNoms; // label saisir les noms
        private TextBox textBox1; //tesxt boxe du premier nom
        private TextBox textBox2; //texte box du deuxieme nom
        private Label labelNomJoueur1; //Label Joueur 1 :  au dessus de la texte box
        private Label labelNomJoueur2; //Label Joueur 2 :  au dessus de la texte box
        private Button ValidationNoms;// valider les noms
        private TableLayoutPanel tableLayoutPanel1; //plateau
        private Label labelScore; // score : blabla
        private Label labelScoreJoueur1; //socre du joueur 1
        private Label labelScoreJoueur2; // score joueur 2
        private Label SaisirMot;        //Veuillez saisir le mot
        private TextBox TextboxSaisieMot;   //texte box pour saisir le mot
        private Button buttonValiderMot;    //valider le mot
        private Label CestTourDe;           //c'est le tour de .. nom
        private System.Windows.Forms.Timer timer1;          // LE timer ! je suis fière de celui ci
        private Label LabelTemps;                       //le label qui affiche le temps
        private Button buttonseconde30;
        private Button secondebutton45;
        private Button buttonseconde60;
        private PictureBox pictureBoxFondGrille;
        private PictureBox pictureBox1;
        private Label label1;
        private Button buttonReprendreLaPartie;
        private Button buttonSauvegarde;
        public Button buttonQuitter;
        private Button Quitter;
        private Label labelfinPartie;
    }
}
