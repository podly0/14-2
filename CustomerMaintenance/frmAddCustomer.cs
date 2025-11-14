namespace CustomerMaintenance
{
    public partial class frmAddCustomer : Form
    {
        public frmAddCustomer()
        {
            InitializeComponent();
        }

        private Customer customer = null!;

        public Customer GetNewCustomer()
        {
            this.ShowDialog();
            return customer;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                customer = new(txtFirstName.Text, txtLastName.Text, txtEmail.Text);
                this.Close();
            }

            if (rbRetail.Checked)
            {
                //RetailCustomer retailCustomer = new(txtFirstName.Text, txtLastName.Text, txtEmail.Text, txtCompanyOrPhone.Text);
                customer = new RetailCustomer(txtFirstName.Text, txtLastName.Text, txtEmail.Text, txtCompanyOrPhone.Text);
            }

            if (rbWholesale.Checked)
            {
                customer = new WholesaleCustomer(txtFirstName.Text, txtLastName.Text, txtEmail.Text, txtCompanyOrPhone.Text);

            }

        }
        private bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += Validator.IsPresent(txtFirstName.Text, "First Name");
            errorMessage += Validator.IsPresent(txtLastName.Text, "Last Name");
            errorMessage += Validator.IsValidEmail(txtEmail.Text, "Email");
            errorMessage += Validator.IsPresent(lblCompanyOrPhone.Text, lblCompanyOrPhone.Text.TrimEnd(':'));

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbRetail_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRetail.Checked)
            {
                lblCompanyOrPhone.Text = "Home Phone:";
            }
            else
            {
                lblCompanyOrPhone.Text = "Company:";
            }
        }
    }

}
