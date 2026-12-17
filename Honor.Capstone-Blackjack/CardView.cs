using System;

namespace Honor.Capstone.Blackjack
{
    public class CardView : Panel
    {
        private Panel _backPanel = new Panel();
        private Label _rankLabel = new Label();
        private Label _suitLabel = new Label();

        //cards are code so the form passes in its display scale to size the card
        public CardView(float scale)
        {
            Size = new Size((int)(80 * scale), (int)(112 * scale));
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding((int)(6 * scale));

            _backPanel.BackColor = Color.FromArgb(24, 46, 98);
            _backPanel.BorderStyle = BorderStyle.FixedSingle;
            _backPanel.Dock = DockStyle.Fill;

            _rankLabel.AutoSize = true;
            _rankLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            _rankLabel.Location = new Point((int)(5 * scale), (int)(3 * scale));
            _rankLabel.Visible = false;

            _suitLabel.AutoSize = true;
            _suitLabel.Font = new Font("Segoe UI", 8F);
            _suitLabel.Location = new Point((int)(5 * scale), (int)(30 * scale));
            _suitLabel.Visible = false;

            Controls.Add(_backPanel);
            Controls.Add(_rankLabel);
            Controls.Add(_suitLabel);
        }

        //turns the card face up and shows its rank and suit
        public void showCard(Card c)
        {
            _backPanel.Visible = false;
            _rankLabel.Text = c.getRank();
            _suitLabel.Text = c.getSuit();

            bool isRedSuit = c.getSuit() == "Hearts" || c.getSuit() == "Diamonds";
            Color cardText = isRedSuit ? Color.Firebrick : Color.Black;

            _rankLabel.ForeColor = cardText;
            _suitLabel.ForeColor = cardText;
            _rankLabel.Visible = true;
            _suitLabel.Visible = true;
        }
    }
}
