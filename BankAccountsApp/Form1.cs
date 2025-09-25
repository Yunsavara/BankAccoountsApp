namespace BankAccountsApp
{
    public partial class Form1 : Form
    {
        // global variable use pascal case
        List<BankAccount> BankAccountsList = new List<BankAccount>();

        public Form1()
        {
            InitializeComponent();
        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(OwnerTxt.Text))
            {
                MessageBox.Show("Owner can't be empty!");
                return;
            }

            if (InterestRateNum.Value > 0)
            {
                // if true then make an boject from child class (the inheritance)
                SavingsAccount savingsAccount = new SavingsAccount(OwnerTxt.Text, InterestRateNum.Value);
                BankAccountsList.Add(savingsAccount);
            }
            else
            {
                BankAccount bankAccount = new BankAccount(OwnerTxt.Text);
                BankAccountsList.Add(bankAccount);
            }

            RefreshGrid();
            OwnerTxt.Text = string.Empty;
            InterestRateNum.Value = 0;
        }

        private void RefreshGrid()
        {
            BankAccountsGrid.DataSource = null;
            BankAccountsGrid.DataSource = BankAccountsList;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountsGrid.SelectedRows.Count == 1)
            {
                BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;

                string message = selectedBankAccount.Deposit(AmountNum.Value);
                MessageBox.Show(message);

                RefreshGrid();
                AmountNum.Value = 0;
            }
        }

        private void WithdrawBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountsGrid.SelectedRows.Count == 1)
            {
                BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;

                string message = selectedBankAccount.Withdraw(AmountNum.Value);
                MessageBox.Show(message);

                RefreshGrid();
                AmountNum.Value = 0;
            }
        }
    }
}
