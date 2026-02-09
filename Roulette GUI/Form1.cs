using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

// markera bets to delete next time

namespace Roulette_GUI
{
    public partial class Form1 : MaterialForm
    {
        public delegate void UpdateBetNumber(String txt);
        public UpdateBetNumber updateBetNumber;

        MaterialSkinManager manager;

        int Balance = 250;

        string inputtedBalance = string.Empty;
        List<string> inputtedBet = new List<string>();

        bool betting = false;

        public Form1()
        {
            InitializeComponent();

            manager = MaterialSkinManager.Instance;

            manager.AddFormToManage(this);
            manager.Theme = MaterialSkinManager.Themes.DARK;
            manager.ColorScheme = new ColorScheme(
                Primary.Pink700,
                Primary.Pink800,
                Primary.Pink500,
                Accent.Green700,
                TextShade.WHITE
            );

            BalanceText.BackColor = manager.ColorScheme.DarkPrimaryColor;

            List<MaterialButton> buttons = new List<MaterialButton>();

            foreach (MaterialButton button in GetButtons(this))
            {
                buttons.Add(button);
            }

            foreach (MaterialButton button in buttons)
            {
                try
                {
                    if (button.Tag != null)
                    {
                        if (button.Tag.ToString() == "NumberBet")
                        {
                            int value = Convert.ToInt32(button.Text);

                            button.Click += NumberBetFunction;

                            if (value % 2 == 0)
                            {
                                button.UseAccentColor = true;
                            }
                        }
                    }
                }
                catch
                {

                }
            }

            updateBetNumber = new UpdateBetNumber(UpdateResultText);
        }

        private void UpdateResultText(string text)
        {
            ResultText.Text = text;
        }

        private void NumberBetFunction(object sender, EventArgs e)
        {
            Button but = (Button)sender;

            if (inputtedBet.Contains(but.Text))
            {
                inputtedBet.Remove(but.Text);
            }
            else
            {
                inputtedBet.Add(but.Text);
            }
        }

        private IEnumerable<MaterialButton> GetButtons(Control control)
        {
            foreach (Control ctrl in control.Controls)
            {
                if (ctrl is MaterialButton)
                {
                    yield return (MaterialButton)ctrl;
                }

                if (ctrl.HasChildren)
                {
                    foreach (MaterialButton btn in GetButtons(ctrl))
                    {
                        yield return btn;
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void materialTextBox1_TextChanged(object sender, EventArgs e)
        {
            MaterialTextBox box = (MaterialTextBox)sender;

            try
            {
                int number = Convert.ToInt32(box.Text);

                if (number <= Balance && number >= 0)
                {
                    inputtedBalance = number.ToString();
                } else
                {
                    box.Text = inputtedBalance;
                }
            } catch
            {
                box.Text = inputtedBalance;
            }
        }

        private void materialButton34_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("even"))
            {
                inputtedBet.Remove("even");
            }
            else
            {
                inputtedBet.Add("even");
            }
        }

        private void UpdateBalance_Tick(object sender, EventArgs e)
        {
            BalanceText.Text = "Balance: $" + Balance;
            inputtedBalance = AmountInput.Text;
        }

        private void UpdatePayout_Tick(object sender, EventArgs e)
        {
            try
            {
                if (inputtedBet.Count == 1)
                {
                    if (inputtedBet[0] == "1st" || inputtedBet[0] == "2nd" || inputtedBet[0] == "3rd")
                    {
                        PayoutBox.Text = "1.7x";
                    }
                    else if (inputtedBet[0] == "1 to 18" || inputtedBet[0] == "19 to 36")
                    {
                        PayoutBox.Text = "1.35x";
                    }
                    else if (inputtedBet[0] == "even" || inputtedBet[0] == "odd")
                    {
                        PayoutBox.Text = "1.35x";
                    }
                    else if (inputtedBet[0] == "accent" || inputtedBet[0] == "noaccent")
                    {
                        PayoutBox.Text = "1.35x";
                    }
                    else if (string.IsNullOrEmpty(inputtedBet[0]))
                    {
                        PayoutBox.Text = "1.00x";
                    }
                    else
                    {
                        PayoutBox.Text = "26.00x";
                    }
                } else if (inputtedBet.Count <= 0)
                {
                    PayoutBox.Text = "1.00x";
                } else if (inputtedBet.Count > 1)
                {
                    PayoutBox.Text = "Multiple bets";
                }
            }
            catch
            {

            }
        }

        private void BettingAnimation()
        {
            Balance -= Convert.ToInt32(inputtedBalance);

            Random random = new Random();
            int waitTime = 1;

            int winningNumber = random.Next(0, 37);

            for (int i = 0; i < 50; i++)
            {
                if (winningNumber >= 36)
                {
                    winningNumber = 0;
                } else
                {
                    winningNumber++;
                }

                Invoke(updateBetNumber, winningNumber.ToString());
                Thread.Sleep(waitTime);

                waitTime += 6;
            }

            int amountWon = 0;

            foreach (string item in inputtedBet)
            {
                switch (item)
                {
                    case "1st":
                        if (winningNumber >= 1 && winningNumber <= 12)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.7));
                        }

                        break;

                    case "2nd":
                        if (winningNumber >= 13 && winningNumber <= 24)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.7));
                        }

                        break;

                    case "3rd":
                        if (winningNumber >= 25 && winningNumber <= 36)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.7));
                        }

                        break;

                    case "1 to 18":
                        if (winningNumber >= 1 && winningNumber <= 18)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.35));
                        }

                        break;

                    case "19 to 36":
                        if (winningNumber >= 19 && winningNumber <= 36)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.35));
                        }

                        break;

                    case "even":
                        if (winningNumber % 2 == 0)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.35));
                        }

                        break;

                    case "odd":
                        if (winningNumber % 2 != 0)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.35));
                        }

                        break;

                    case "accent":
                        if (winningNumber % 2 == 0)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.35));
                        }

                        break;

                    case "noaccent":
                        if (winningNumber % 2 != 0)
                        {
                            amountWon += Convert.ToInt32(Math.Round((Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 1.35));
                        }

                        break;

                    default:
                        if (winningNumber == Convert.ToInt32(item))
                        {
                            amountWon += (Convert.ToInt32(inputtedBalance) / inputtedBet.Count) * 26;
                        }

                        break;
                }
            }

            inputtedBet.Clear();

            Balance += amountWon;

            betting = false;

            MessageBox.Show($"You won ${amountWon}", $"{winningNumber}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PlaceBetButton_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Count > 0 && !betting)
            {
                betting = true;
                Thread thread = new Thread(BettingAnimation);

                thread.Start();
            }
            else
            {
                MessageBox.Show("No inputted bet or already betting!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FirstButton_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("1st"))
            {
                inputtedBet.Remove("1st");
            }
            else
            {
                inputtedBet.Add("1st");
            }
        }

        private void SecondButton_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("2nd"))
            {
                inputtedBet.Remove("2nd");
            }
            else
            {
                inputtedBet.Add("2nd");
            }
        }

        private void ThirdButton_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("3rd"))
            {
                inputtedBet.Remove("3rd");
            }
            else
            {
                inputtedBet.Add("3rd");
            }
        }

        private void materialButton33_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("1 to 18"))
            {
                inputtedBet.Remove("1 to 18");
            }
            else
            {
                inputtedBet.Add("1 to 18");
            }
        }

        private void OddButton_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("odd"))
            {
                inputtedBet.Remove("odd");
            }
            else
            {
                inputtedBet.Add("odd");
            }
        }

        private void materialButton36_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("19 to 36"))
            {
                inputtedBet.Remove("19 to 36");
            }
            else
            {
                inputtedBet.Add("19 to 36");
            }
        }

        private void materialButton35_Click(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("accent"))
            {
                inputtedBet.Remove("accent");
            }
            else
            {
                inputtedBet.Add("accent");
            }
        }

        private void materialButton34_Click_1(object sender, EventArgs e)
        {
            if (inputtedBet.Contains("noaccent"))
            {
                inputtedBet.Remove("noaccent");
            }
            else
            {
                inputtedBet.Add("noaccent");
            }
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {
            AmountInput.Text = Balance.ToString();
        }

        private void materialButton2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(AmountInput.Text))
            {
                int num = Convert.ToInt32(AmountInput.Text);

                if (num * 2 <= Balance)
                {
                    AmountInput.Text = (num * 2).ToString();
                }
            }
        }

        private void ForceBalanceButton_Click(object sender, EventArgs e)
        {
            try
            {
                Balance = Convert.ToInt32(materialTextBox1.Text);
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}