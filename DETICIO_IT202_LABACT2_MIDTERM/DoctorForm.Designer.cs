namespace DETICIO_IT202_LABACT2_MIDTERM;

partial class DoctorForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelTitle = new Panel();
        lblFormIcon = new Label();
        lblFormTitle = new Label();
        panelBody = new Panel();
        lblDoctorId = new Label();
        txtDoctorId = new TextBox();
        lblDate = new Label();
        txtDate = new TextBox();
        lblDoctorName = new Label();
        txtDoctorName = new TextBox();
        lblSpecialization = new Label();
        txtSpecialization = new TextBox();
        lblDepartment = new Label();
        txtDepartment = new TextBox();
        lblContact = new Label();
        txtContact = new TextBox();
        panelButtons = new Panel();
        btnSave = new Button();
        btnClear = new Button();
        btnClose = new Button();

        panelTitle.SuspendLayout();
        panelBody.SuspendLayout();
        panelButtons.SuspendLayout();
        this.SuspendLayout();

        
        panelTitle.BackColor = Color.FromArgb(0, 80, 100);
        panelTitle.Controls.Add(lblFormIcon);
        panelTitle.Controls.Add(lblFormTitle);
        panelTitle.Dock = DockStyle.Top;
        panelTitle.Height = 60;
        panelTitle.Name = "panelTitle";

        
        lblFormIcon.AutoSize = true;
        lblFormIcon.Font = new Font("Segoe UI", 20f);
        lblFormIcon.ForeColor = Color.White;
        lblFormIcon.Location = new Point(12, 12);
        lblFormIcon.Name = "lblFormIcon";
        lblFormIcon.Text = "👨‍⚕️";

        
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.White;
        lblFormTitle.Location = new Point(55, 18);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Text = "Doctor Profile Form";

        
        panelBody.BackColor = Color.FromArgb(240, 252, 255);
        panelBody.Dock = DockStyle.Fill;
        panelBody.Name = "panelBody";

        
        lblDoctorId.AutoSize = true;
        lblDoctorId.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblDoctorId.ForeColor = Color.FromArgb(0, 80, 130);
        lblDoctorId.Location = new Point(20, 20);
        lblDoctorId.Name = "lblDoctorId";
        lblDoctorId.Text = "Doctor ID:";

        
        txtDoctorId.BackColor = Color.FromArgb(215, 245, 255);
        txtDoctorId.BorderStyle = BorderStyle.FixedSingle;
        txtDoctorId.Font = new Font("Segoe UI", 10f);
        txtDoctorId.Location = new Point(120, 17);
        txtDoctorId.Name = "txtDoctorId";
        txtDoctorId.ReadOnly = true;
        txtDoctorId.Size = new Size(130, 23);
        txtDoctorId.Text = "D-" + DateTime.Now.ToString("yyyyMMddHHmm");

        
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblDate.ForeColor = Color.FromArgb(0, 80, 130);
        lblDate.Location = new Point(275, 20);
        lblDate.Name = "lblDate";
        lblDate.Text = "Date:";

        
        txtDate.BackColor = Color.FromArgb(215, 245, 255);
        txtDate.BorderStyle = BorderStyle.FixedSingle;
        txtDate.Font = new Font("Segoe UI", 10f);
        txtDate.Location = new Point(315, 17);
        txtDate.Name = "txtDate";
        txtDate.ReadOnly = true;
        txtDate.Size = new Size(160, 23);
        txtDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");

        
        lblDoctorName.AutoSize = true;
        lblDoctorName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblDoctorName.ForeColor = Color.FromArgb(0, 80, 130);
        lblDoctorName.Location = new Point(20, 60);
        lblDoctorName.Name = "lblDoctorName";
        lblDoctorName.Text = "Doctor Name:";

        
        txtDoctorName.BackColor = Color.White;
        txtDoctorName.BorderStyle = BorderStyle.FixedSingle;
        txtDoctorName.Font = new Font("Segoe UI", 10f);
        txtDoctorName.Location = new Point(140, 57);
        txtDoctorName.Name = "txtDoctorName";
        txtDoctorName.Size = new Size(330, 25);

        
        lblSpecialization.AutoSize = true;
        lblSpecialization.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblSpecialization.ForeColor = Color.FromArgb(0, 80, 130);
        lblSpecialization.Location = new Point(20, 105);
        lblSpecialization.Name = "lblSpecialization";
        lblSpecialization.Text = "Specialization:";

        
        txtSpecialization.BackColor = Color.White;
        txtSpecialization.BorderStyle = BorderStyle.FixedSingle;
        txtSpecialization.Font = new Font("Segoe UI", 10f);
        txtSpecialization.Location = new Point(140, 102);
        txtSpecialization.Name = "txtSpecialization";
        txtSpecialization.Size = new Size(330, 25);

        
        lblDepartment.AutoSize = true;
        lblDepartment.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblDepartment.ForeColor = Color.FromArgb(0, 80, 130);
        lblDepartment.Location = new Point(20, 150);
        lblDepartment.Name = "lblDepartment";
        lblDepartment.Text = "Department:";

        
        txtDepartment.BackColor = Color.White;
        txtDepartment.BorderStyle = BorderStyle.FixedSingle;
        txtDepartment.Font = new Font("Segoe UI", 10f);
        txtDepartment.Location = new Point(140, 147);
        txtDepartment.Name = "txtDepartment";
        txtDepartment.Size = new Size(330, 25);

        
        lblContact.AutoSize = true;
        lblContact.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblContact.ForeColor = Color.FromArgb(0, 80, 130);
        lblContact.Location = new Point(20, 195);
        lblContact.Name = "lblContact";
        lblContact.Text = "Contact No.:";

        
        txtContact.BackColor = Color.White;
        txtContact.BorderStyle = BorderStyle.FixedSingle;
        txtContact.Font = new Font("Segoe UI", 10f);
        txtContact.Location = new Point(140, 192);
        txtContact.Name = "txtContact";
        txtContact.Size = new Size(200, 25);

        panelBody.Controls.Add(lblDoctorId);
        panelBody.Controls.Add(txtDoctorId);
        panelBody.Controls.Add(lblDate);
        panelBody.Controls.Add(txtDate);
        panelBody.Controls.Add(lblDoctorName);
        panelBody.Controls.Add(txtDoctorName);
        panelBody.Controls.Add(lblSpecialization);
        panelBody.Controls.Add(txtSpecialization);
        panelBody.Controls.Add(lblDepartment);
        panelBody.Controls.Add(txtDepartment);
        panelBody.Controls.Add(lblContact);
        panelBody.Controls.Add(txtContact);

        
        panelButtons.BackColor = Color.FromArgb(0, 80, 100);
        panelButtons.Dock = DockStyle.Bottom;
        panelButtons.Height = 55;
        panelButtons.Name = "panelButtons";
        panelButtons.Controls.Add(btnSave);
        panelButtons.Controls.Add(btnClear);
        panelButtons.Controls.Add(btnClose);

        
        btnSave.BackColor = Color.FromArgb(0, 180, 90);
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(15, 12);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(110, 32);
        btnSave.Text = "💾  Save";
        btnSave.Click += new EventHandler(btnSave_Click);

        
        btnClear.BackColor = Color.FromArgb(255, 140, 0);
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnClear.ForeColor = Color.White;
        btnClear.Location = new Point(140, 12);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(110, 32);
        btnClear.Text = "🗑  Clear";
        btnClear.Click += new EventHandler(btnClear_Click);

       
        btnClose.BackColor = Color.FromArgb(200, 40, 40);
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(265, 12);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(110, 32);
        btnClose.Text = "✖  Close";
        btnClose.Click += new EventHandler(btnClose_Click);

        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(240, 252, 255);
        this.ClientSize = new Size(530, 340);
        this.Controls.Add(panelBody);
        this.Controls.Add(panelTitle);
        this.Controls.Add(panelButtons);
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.MinimumSize = new Size(510, 320);
        this.Name = "DoctorForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Doctor Profile";

        panelTitle.ResumeLayout(false);
        panelTitle.PerformLayout();
        panelBody.ResumeLayout(false);
        panelBody.PerformLayout();
        panelButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private Panel panelTitle;
    private Label lblFormTitle;
    private Label lblFormIcon;
    private Panel panelBody;
    private Label lblDoctorId;
    private TextBox txtDoctorId;
    private Label lblDate;
    private TextBox txtDate;
    private Label lblDoctorName;
    private TextBox txtDoctorName;
    private Label lblSpecialization;
    private TextBox txtSpecialization;
    private Label lblDepartment;
    private TextBox txtDepartment;
    private Label lblContact;
    private TextBox txtContact;
    private Panel panelButtons;
    private Button btnSave;
    private Button btnClear;
    private Button btnClose;
}
