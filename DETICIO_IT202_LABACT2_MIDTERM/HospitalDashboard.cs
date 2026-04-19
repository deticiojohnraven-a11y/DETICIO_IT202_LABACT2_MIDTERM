namespace DETICIO_IT202_LABACT2_MIDTERM;

public partial class HospitalDashboard : Form
{
    public HospitalDashboard()
    {
        InitializeComponent();
    }

    private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
    {
        PatientForm pf = new PatientForm();
        pf.MdiParent = this;
        pf.Show();
    }

    private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
    {
        DoctorForm df = new DoctorForm();
        df.MdiParent = this;
        df.Show();
    }

    private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
    {
        BillingForm bf = new BillingForm();
        bf.MdiParent = this;
        bf.Show();
    }

    private void exitToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
    {
        this.LayoutMdi(MdiLayout.Cascade);
    }

    private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
    {
        this.LayoutMdi(MdiLayout.TileHorizontal);
    }

    private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
    {
        this.LayoutMdi(MdiLayout.TileVertical);
    }

    private void btnPatient_Click(object sender, EventArgs e)
    {
        PatientForm pf = new PatientForm();
        pf.MdiParent = this;
        pf.Show();
    }

    private void btnDoctor_Click(object sender, EventArgs e)
    {
        DoctorForm df = new DoctorForm();
        df.MdiParent = this;
        df.Show();
    }

    private void btnBilling_Click(object sender, EventArgs e)
    {
        BillingForm bf = new BillingForm();
        bf.MdiParent = this;
        bf.Show();
    }

    private void btnArrange_Click(object sender, EventArgs e)
    {
        this.LayoutMdi(MdiLayout.Cascade);
    }

    private void openPatientFormToolStripMenuItem_Click(object sender, EventArgs e)
    {
        PatientForm pf = new PatientForm();
        pf.MdiParent = this;
        pf.Show();
    }

    private void openDoctorFormToolStripMenuItem_Click(object sender, EventArgs e)
    {
        DoctorForm df = new DoctorForm();
        df.MdiParent = this;
        df.Show();
    }

    private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        foreach (Form child in this.MdiChildren)
        {
            child.Close();
        }
    }
}
