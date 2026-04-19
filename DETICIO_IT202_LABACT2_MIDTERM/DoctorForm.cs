namespace DETICIO_IT202_LABACT2_MIDTERM;

public partial class DoctorForm : Form
{
    public DoctorForm()
    {
        InitializeComponent();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDoctorName.Text))
        {
            MessageBox.Show("Please enter the doctor name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Doctor profile saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtDoctorName.Clear();
        txtSpecialization.Clear();
        txtDoctorName.Focus();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
