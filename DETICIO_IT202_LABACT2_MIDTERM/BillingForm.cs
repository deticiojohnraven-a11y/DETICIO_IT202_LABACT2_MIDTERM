namespace DETICIO_IT202_LABACT2_MIDTERM;

public partial class BillingForm : Form
{
    public BillingForm()
    {
        InitializeComponent();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtPatientName.Text))
        {
            MessageBox.Show("Please enter the patient name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtAmount.Text))
        {
            MessageBox.Show("Please enter the billing amount.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Billing record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtPatientName.Clear();
        txtAmount.Clear();
        cmbPaymentStatus.SelectedIndex = 0;
        txtPatientName.Focus();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
