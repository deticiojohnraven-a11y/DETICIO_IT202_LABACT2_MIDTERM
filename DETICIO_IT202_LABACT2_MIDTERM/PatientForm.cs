namespace DETICIO_IT202_LABACT2_MIDTERM;

public partial class PatientForm : Form
{
    public PatientForm()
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

        MessageBox.Show("Patient record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtPatientName.Clear();
        txtAge.Clear();
        txtAddress.Clear();
        txtDiagnosis.Clear();
        txtPatientName.Focus();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
