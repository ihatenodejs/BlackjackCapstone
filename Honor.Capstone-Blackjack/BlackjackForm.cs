using System;

namespace Honor.Capstone.Blackjack
{
    public partial class BlackjackForm : Form
    {
        private BlackjackGame _game = new BlackjackGame();

        public BlackjackForm()
        {
            InitializeComponent();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            _game.startNewHand();
            showTable(true);
            lblMessage.Text = "Hit or stay?";
            btnHit.Enabled = true;
            btnStay.Enabled = true;
        }

        private void btnHit_Click(object sender, EventArgs e)
        {
            _game.hit();

            if (_game.getPlayerHand().isBust())
            {
                finishHand("Bust! " + _game.determineResult());
            }
            else
            {
                showTable(true);
            }
        }

        private void btnStay_Click(object sender, EventArgs e)
        {
            _game.stay();
            _game.playDealerTurn();
            finishHand(_game.determineResult());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void finishHand(String message)
        {
            showTable(false);
            lblMessage.Text = message;
            btnHit.Enabled = false;
            btnStay.Enabled = false;
        }

        private void showTable(bool hideDealerFirstCard)
        {
            Hand currentHand = _game.getPlayerHand();
            showHand(pnlPlayerCards, currentHand, false);
            lblPlayerTotal.Text = "Total: " + currentHand.calculateTotal();

            Hand dealerHand = _game.getDealerHand();
            showHand(pnlDealerCards, dealerHand, hideDealerFirstCard);

            if (hideDealerFirstCard)
                lblDealerTotal.Text = "Total: ?";
            else
                lblDealerTotal.Text = "Total: " + dealerHand.calculateTotal();
        }

        private void showHand(FlowLayoutPanel panel, Hand hand, bool hideFirstCard)
        {
            //remove the old cards so the hand redraws from scratch after every hit
            for (int n = panel.Controls.Count - 1; n >= 0; n--)
            {
                panel.Controls[n].Dispose();
            }

            Card[] dealtCards = hand.getCards();

            //the cards were being drawn too small when i was testing on windows, so i added this to scale them up to the correct size
            //since the form scales with the display, the cards made in code need the same scale
            float scale = DeviceDpi / 96f;

            for (int n = 0; n < dealtCards.Length; n++)
            {
                CardView view = new CardView(scale);

                if (!(hideFirstCard && n == 0))
                {
                    view.showCard(dealtCards[n]);
                }

                panel.Controls.Add(view);
            }

            panel.Width = (int)(dealtCards.Length * 92 * scale);
            panel.Height = (int)(124 * scale);
            panel.Left = (panel.Parent.ClientSize.Width - panel.Width) / 2;
        }
    }
}
