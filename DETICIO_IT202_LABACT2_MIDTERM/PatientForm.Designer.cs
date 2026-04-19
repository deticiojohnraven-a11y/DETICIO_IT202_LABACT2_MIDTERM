namespace DETICIO_IT202_LABACT2_MIDTERM;

partial class PatientForm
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
        lblFormTitle = new Label();
        lblFormIcon = new Label();
        panelBody = new Panel();
        lblPatientName = new Label();
        txtPatientName = new TextBox();
        lblAge = new Label();
        txtAge = new TextBox();
        lblAddress = new Label();
        txtAddress = new TextBox();
        lblDiagnosis = new Label();
        txtDiagnosis = new TextBox();
        panelButtons = new Panel();
        btnSave = new Button();
        btnClear = new Button();
        btnClose = new Button();
        lblPatientId = new Label();
        txtPatientId = new TextBox();
        lblDate = new Label();
        txtDate = new TextBox();

        panelTitle.SuspendLayout();
        panelBody.SuspendLayout();
        panelButtons.SuspendLayout();
        this.SuspendLayout();

        
        panelTitle.BackColor = Color.FromArgb(0, 102, 153);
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
        lblFormIcon.Text = "🧑‍⚕️";

        
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.White;
        lblFormTitle.Location = new Point(55, 18);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Text = "Patient Record Form";

        
        panelBody.BackColor = Color.FromArgb(240, 250, 255);
        panelBody.Dock = DockStyle.Fill;
        panelBody.Name = "panelBody";
        panelBody.Padding = new Padding(20);

        
        lblPatientId.AutoSize = true;
        lblPatientId.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblPatientId.ForeColor = Color.FromArgb(0, 80, 130);
        lblPatientId.Location = new Point(20, 20);
        lblPatientId.Name = "lblPatientId";
        lblPatientId.Text = "Patient ID:";

        
        txtPatientId.BackColor = Color.FromArgb(220, 240, 255);
        txtPatientId.BorderStyle = BorderStyle.FixedSingle;
        txtPatientId.Font = new Font("Segoe UI", 10f);
        txtPatientId.Location = new Point(110, 17);
        txtPatientId.Name = "txtPatientId";
        txtPatientId.ReadOnly = true;
        txtPatientId.Size = new Size(120, 23);
        txtPatientId.Text = "P-" + DateTime.Now.ToString("yyyyMMddHHmm");

        
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblDate.ForeColor = Color.FromArgb(0, 80, 130);
        lblDate.Location = new Point(260, 20);
        lblDate.Name = "lblDate";
        lblDate.Text = "Date:";

        
        txtDate.BackColor = Color.FromArgb(220, 240, 255);
        txtDate.BorderStyle = BorderStyle.FixedSingle;
        txtDate.Font = new Font("Segoe UI", 10f);
        txtDate.Location = new Point(305, 17);
        txtDate.Name = "txtDate";
        txtDate.ReadOnly = true;
        txtDate.Size = new Size(160, 23);
        txtDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");

        
        lblPatientName.AutoSize = true;
        lblPatientName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblPatientName.ForeColor = Color.FromArgb(0, 80, 130);
        lblPatientName.Location = new Point(20, 60);
        lblPatientName.Name = "lblPatientName";
        lblPatientName.Text = "Patient Name:";

        
        txtPatientName.BorderStyle = BorderStyle.FixedSingle;
        txtPatientName.Font = new Font("Segoe UI", 10f);
        txtPatientName.Location = new Point(140, 57);
        txtPatientName.Name = "txtPatientName";
        txtPatientName.Size = new Size(320, 25);
        txtPatientName.BackColor = Color.White;

        
        lblAge.AutoSize = true;
        lblAge.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblAge.ForeColor = Color.FromArgb(0, 80, 130);
        lblAge.Location = new Point(20, 105);
        lblAge.Name = "lblAge";
        lblAge.Text = "Age:";

        
        txtAge.BorderStyle = BorderStyle.FixedSingle;
        txtAge.Font = new Font("Segoe UI", 10f);
        txtAge.Location = new Point(140, 102);
        txtAge.Name = "txtAge";
        txtAge.Size = new Size(100, 25);
        txtAge.BackColor = Color.White;

        
        lblAddress.AutoSize = true;
        lblAddress.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblAddress.ForeColor = Color.FromArgb(0, 80, 130);
        lblAddress.Location = new Point(20, 150);
        lblAddress.Name = "lblAddress";
        lblAddress.Text = "Address:";

        
        txtAddress.BorderStyle = BorderStyle.FixedSingle;
        txtAddress.Font = new Font("Segoe UI", 10f);
        txtAddress.Location = new Point(140, 147);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(320, 25);
        txtAddress.BackColor = Color.White;

        
        lblDiagnosis.AutoSize = true;
        lblDiagnosis.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblDiagnosis.ForeColor = Color.FromArgb(0, 80, 130);
        lblDiagnosis.Location = new Point(20, 195);
        lblDiagnosis.Name = "lblDiagnosis";
        lblDiagnosis.Text = "Diagnosis:";

        
        txtDiagnosis.BorderStyle = BorderStyle.FixedSingle;
        txtDiagnosis.Font = new Font("Segoe UI", 10f);
        txtDiagnosis.Location = new Point(140, 192);
        txtDiagnosis.Multiline = true;
        txtDiagnosis.Name = "txtDiagnosis";
        txtDiagnosis.ScrollBars = ScrollBars.Vertical;
        txtDiagnosis.Size = new Size(320, 70);
        txtDiagnosis.BackColor = Color.White;

        panelBody.Controls.Add(lblPatientId);
        panelBody.Controls.Add(txtPatientId);
        panelBody.Controls.Add(lblDate);
        panelBody.Controls.Add(txtDate);
        panelBody.Controls.Add(lblPatientName);
        panelBody.Controls.Add(txtPatientName);
        panelBody.Controls.Add(lblAge);
        panelBody.Controls.Add(txtAge);
        panelBody.Controls.Add(lblAddress);
        panelBody.Controls.Add(txtAddress);
        panelBody.Controls.Add(lblDiagnosis);
        panelBody.Controls.Add(txtDiagnosis);

        
        panelButtons.BackColor = Color.FromArgb(0, 86, 140);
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
        this.BackColor = Color.FromArgb(240, 250, 255);
        this.ClientSize = new Size(520, 370);
        this.Controls.Add(panelBody);
        this.Controls.Add(panelTitle);
        this.Controls.Add(panelButtons);
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.MinimumSize = new Size(500, 350);
        this.Name = "PatientForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Patient Record";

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
    private Label lblPatientName;
    private TextBox txtPatientName;
    private Label lblAge;
    private TextBox txtAge;
    private Label lblAddress;
    private TextBox txtAddress;
    private Label lblDiagnosis;
    private TextBox txtDiagnosis;
    private Panel panelButtons;
    private Button btnSave;
    private Button btnClear;
    private Button btnClose;
    private Label lblPatientId;
    private TextBox txtPatientId;
    private Label lblDate;
    private TextBox txtDate;
}
