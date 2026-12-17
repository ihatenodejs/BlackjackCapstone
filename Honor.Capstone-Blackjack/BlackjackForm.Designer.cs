namespace Honor.Capstone.Blackjack
{
    partial class BlackjackForm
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
            grpDealer = new GroupBox();
            pnlDealerCards = new FlowLayoutPanel();
            lblDealerTotal = new Label();
            grpPlayer = new GroupBox();
            pnlPlayerCards = new FlowLayoutPanel();
            lblPlayerTotal = new Label();
            lblTitle = new Label();
            lblMessage = new Label();
            btnNewGame = new Button();
            btnHit = new Button();
            btnStay = new Button();
            btnExit = new Button();
            grpDealer.SuspendLayout();
            pnlDealerCards.SuspendLayout();
            grpPlayer.SuspendLayout();
            pnlPlayerCards.SuspendLayout();
            SuspendLayout();
            // 
            // grpDealer
            // 
            grpDealer.BackColor = Color.Transparent;
            grpDealer.Controls.Add(lblDealerTotal);
            grpDealer.Controls.Add(pnlDealerCards);
            grpDealer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpDealer.ForeColor = Color.White;
            grpDealer.Location = new Point(90, 80);
            grpDealer.Name = "grpDealer";
            grpDealer.Size = new Size(780, 190);
            grpDealer.TabIndex = 1;
            grpDealer.TabStop = false;
            grpDealer.Text = "DEALER";
            // 
            // pnlDealerCards
            // 
            pnlDealerCards.BackColor = Color.Transparent;
            pnlDealerCards.Location = new Point(298, 24);
            pnlDealerCards.Name = "pnlDealerCards";
            pnlDealerCards.Size = new Size(184, 124);
            pnlDealerCards.TabIndex = 0;
            pnlDealerCards.WrapContents = false;
            // 
            // lblDealerTotal
            // 
            lblDealerTotal.AutoSize = false;
            lblDealerTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDealerTotal.ForeColor = Color.White;
            lblDealerTotal.Location = new Point(0, 152);
            lblDealerTotal.Name = "lblDealerTotal";
            lblDealerTotal.Size = new Size(780, 28);
            lblDealerTotal.TabIndex = 1;
            lblDealerTotal.Text = "Total: --";
            lblDealerTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpPlayer
            // 
            grpPlayer.BackColor = Color.Transparent;
            grpPlayer.Controls.Add(lblPlayerTotal);
            grpPlayer.Controls.Add(pnlPlayerCards);
            grpPlayer.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            grpPlayer.ForeColor = Color.White;
            grpPlayer.Location = new Point(90, 325);
            grpPlayer.Name = "grpPlayer";
            grpPlayer.Size = new Size(780, 190);
            grpPlayer.TabIndex = 3;
            grpPlayer.TabStop = false;
            grpPlayer.Text = "PLAYER";
            // 
            // pnlPlayerCards
            // 
            pnlPlayerCards.BackColor = Color.Transparent;
            pnlPlayerCards.Location = new Point(298, 24);
            pnlPlayerCards.Name = "pnlPlayerCards";
            pnlPlayerCards.Size = new Size(184, 124);
            pnlPlayerCards.TabIndex = 0;
            pnlPlayerCards.WrapContents = false;
            // 
            // lblPlayerTotal
            // 
            lblPlayerTotal.AutoSize = false;
            lblPlayerTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPlayerTotal.ForeColor = Color.White;
            lblPlayerTotal.Location = new Point(0, 152);
            lblPlayerTotal.Name = "lblPlayerTotal";
            lblPlayerTotal.Size = new Size(780, 28);
            lblPlayerTotal.TabIndex = 1;
            lblPlayerTotal.Text = "Total: --";
            lblPlayerTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(960, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BLACKJACK";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMessage
            // 
            lblMessage.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblMessage.ForeColor = Color.FromArgb(240, 220, 150);
            lblMessage.Location = new Point(90, 278);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(780, 32);
            lblMessage.TabIndex = 2;
            lblMessage.Text = "Press New Game to deal";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNewGame
            // 
            btnNewGame.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnNewGame.Location = new Point(90, 545);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(150, 60);
            btnNewGame.TabIndex = 4;
            btnNewGame.Text = "NEW GAME";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // btnHit
            // 
            btnHit.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnHit.Location = new Point(330, 545);
            btnHit.Name = "btnHit";
            btnHit.Size = new Size(140, 60);
            btnHit.Enabled = false;
            btnHit.TabIndex = 5;
            btnHit.Text = "HIT";
            btnHit.UseVisualStyleBackColor = true;
            btnHit.Click += btnHit_Click;
            // 
            // btnStay
            // 
            btnStay.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnStay.Location = new Point(490, 545);
            btnStay.Name = "btnStay";
            btnStay.Size = new Size(140, 60);
            btnStay.Enabled = false;
            btnStay.TabIndex = 6;
            btnStay.Text = "STAY";
            btnStay.UseVisualStyleBackColor = true;
            btnStay.Click += btnStay_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.Location = new Point(720, 545);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(150, 60);
            btnExit.TabIndex = 7;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // BlackjackForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(9, 74, 40);
            ClientSize = new Size(960, 640);
            Controls.Add(btnExit);
            Controls.Add(btnStay);
            Controls.Add(btnHit);
            Controls.Add(btnNewGame);
            Controls.Add(lblMessage);
            Controls.Add(grpPlayer);
            Controls.Add(grpDealer);
            Controls.Add(lblTitle);
            Name = "BlackjackForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Blackjack";
            grpDealer.ResumeLayout(false);
            grpDealer.PerformLayout();
            pnlDealerCards.ResumeLayout(false);
            grpPlayer.ResumeLayout(false);
            grpPlayer.PerformLayout();
            pnlPlayerCards.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDealer;
        private FlowLayoutPanel pnlDealerCards;
        private Label lblDealerTotal;
        private GroupBox grpPlayer;
        private FlowLayoutPanel pnlPlayerCards;
        private Label lblPlayerTotal;
        private Label lblTitle;
        private Label lblMessage;
        private Button btnNewGame;
        private Button btnHit;
        private Button btnStay;
        private Button btnExit;
    }
}
