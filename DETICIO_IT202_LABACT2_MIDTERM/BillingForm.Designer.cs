namespace DETICIO_IT202_LABACT2_MIDTERM;

partial class BillingForm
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
        lblBillingId = new Label();
        txtBillingId = new TextBox();
        lblDate = new Label();
        txtDate = new TextBox();
        lblPatientName = new Label();
        txtPatientName = new TextBox();
        lblAmount = new Label();
        txtAmount = new TextBox();
        lblPaymentStatus = new Label();
        cmbPaymentStatus = new ComboBox();
        lblService = new Label();
        txtService = new TextBox();
        panelButtons = new Panel();
        btnSave = new Button();
        btnClear = new Button();
        btnClose = new Button();

        panelTitle.SuspendLayout();
        panelBody.SuspendLayout();
        panelButtons.SuspendLayout();
        this.SuspendLayout();

        // panelTitle
        panelTitle.BackColor = Color.FromArgb(20, 80, 60);
        panelTitle.Controls.Add(lblFormIcon);
        panelTitle.Controls.Add(lblFormTitle);
        panelTitle.Dock = DockStyle.Top;
        panelTitle.Height = 60;
        panelTitle.Name = "panelTitle";

        // lblFormIcon
        lblFormIcon.AutoSize = true;
        lblFormIcon.Font = new Font("Segoe UI", 20f);
        lblFormIcon.ForeColor = Color.White;
        lblFormIcon.Location = new Point(12, 12);
        lblFormIcon.Name = "lblFormIcon";
        lblFormIcon.Text = "💳";

        // lblFormTitle
        lblFormTitle.AutoSize = true;
        lblFormTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        lblFormTitle.ForeColor = Color.White;
        lblFormTitle.Location = new Point(55, 18);
        lblFormTitle.Name = "lblFormTitle";
        lblFormTitle.Text = "Billing & Payment Form";

        // panelBody
        panelBody.BackColor = Color.FromArgb(240, 255, 248);
        panelBody.Dock = DockStyle.Fill;
        panelBody.Name = "panelBody";

        // lblBillingId
        lblBillingId.AutoSize = true;
        lblBillingId.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblBillingId.ForeColor = Color.FromArgb(20, 80, 60);
        lblBillingId.Location = new Point(20, 20);
        lblBillingId.Name = "lblBillingId";
        lblBillingId.Text = "Billing ID:";

        // txtBillingId
        txtBillingId.BackColor = Color.FromArgb(210, 245, 230);
        txtBillingId.BorderStyle = BorderStyle.FixedSingle;
        txtBillingId.Font = new Font("Segoe UI", 10f);
        txtBillingId.Location = new Point(110, 17);
        txtBillingId.Name = "txtBillingId";
        txtBillingId.ReadOnly = true;
        txtBillingId.Size = new Size(130, 23);
        txtBillingId.Text = "B-" + DateTime.Now.ToString("yyyyMMddHHmm");

        // lblDate
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblDate.ForeColor = Color.FromArgb(20, 80, 60);
        lblDate.Location = new Point(265, 20);
        lblDate.Name = "lblDate";
        lblDate.Text = "Date:";

        // txtDate
        txtDate.BackColor = Color.FromArgb(210, 245, 230);
        txtDate.BorderStyle = BorderStyle.FixedSingle;
        txtDate.Font = new Font("Segoe UI", 10f);
        txtDate.Location = new Point(305, 17);
        txtDate.Name = "txtDate";
        txtDate.ReadOnly = true;
        txtDate.Size = new Size(160, 23);
        txtDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");

        // lblPatientName
        lblPatientName.AutoSize = true;
        lblPatientName.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblPatientName.ForeColor = Color.FromArgb(20, 80, 60);
        lblPatientName.Location = new Point(20, 60);
        lblPatientName.Name = "lblPatientName";
        lblPatientName.Text = "Patient Name:";

        // txtPatientName
        txtPatientName.BackColor = Color.White;
        txtPatientName.BorderStyle = BorderStyle.FixedSingle;
        txtPatientName.Font = new Font("Segoe UI", 10f);
        txtPatientName.Location = new Point(140, 57);
        txtPatientName.Name = "txtPatientName";
        txtPatientName.Size = new Size(320, 25);

        // lblService
        lblService.AutoSize = true;
        lblService.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblService.ForeColor = Color.FromArgb(20, 80, 60);
        lblService.Location = new Point(20, 105);
        lblService.Name = "lblService";
        lblService.Text = "Service:";

        // txtService
        txtService.BackColor = Color.White;
        txtService.BorderStyle = BorderStyle.FixedSingle;
        txtService.Font = new Font("Segoe UI", 10f);
        txtService.Location = new Point(140, 102);
        txtService.Name = "txtService";
        txtService.Size = new Size(320, 25);

        // lblAmount
        lblAmount.AutoSize = true;
        lblAmount.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblAmount.ForeColor = Color.FromArgb(20, 80, 60);
        lblAmount.Location = new Point(20, 150);
        lblAmount.Name = "lblAmount";
        lblAmount.Text = "Amount (₱):";

        // txtAmount
        txtAmount.BackColor = Color.White;
        txtAmount.BorderStyle = BorderStyle.FixedSingle;
        txtAmount.Font = new Font("Segoe UI", 10f);
        txtAmount.Location = new Point(140, 147);
        txtAmount.Name = "txtAmount";
        txtAmount.Size = new Size(180, 25);

        // lblPaymentStatus
        lblPaymentStatus.AutoSize = true;
        lblPaymentStatus.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblPaymentStatus.ForeColor = Color.FromArgb(20, 80, 60);
        lblPaymentStatus.Location = new Point(20, 195);
        lblPaymentStatus.Name = "lblPaymentStatus";
        lblPaymentStatus.Text = "Payment Status:";

        // cmbPaymentStatus
        cmbPaymentStatus.BackColor = Color.White;
        cmbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentStatus.Font = new Font("Segoe UI", 10f);
        cmbPaymentStatus.FlatStyle = FlatStyle.Flat;
        cmbPaymentStatus.Items.AddRange(new object[] { "Pending", "Paid", "Partial", "Overdue" });
        cmbPaymentStatus.Location = new Point(140, 192);
        cmbPaymentStatus.Name = "cmbPaymentStatus";
        cmbPaymentStatus.SelectedIndex = 0;
        cmbPaymentStatus.Size = new Size(180, 25);

        panelBody.Controls.Add(lblBillingId);
        panelBody.Controls.Add(txtBillingId);
        panelBody.Controls.Add(lblDate);
        panelBody.Controls.Add(txtDate);
        panelBody.Controls.Add(lblPatientName);
        panelBody.Controls.Add(txtPatientName);
        panelBody.Controls.Add(lblService);
        panelBody.Controls.Add(txtService);
        panelBody.Controls.Add(lblAmount);
        panelBody.Controls.Add(txtAmount);
        panelBody.Controls.Add(lblPaymentStatus);
        panelBody.Controls.Add(cmbPaymentStatus);

        // panelButtons
        panelButtons.BackColor = Color.FromArgb(20, 80, 60);
        panelButtons.Dock = DockStyle.Bottom;
        panelButtons.Height = 55;
        panelButtons.Name = "panelButtons";
        panelButtons.Controls.Add(btnSave);
        panelButtons.Controls.Add(btnClear);
        panelButtons.Controls.Add(btnClose);

        // btnSave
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

        // btnClear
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

        // btnClose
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

        // BillingForm
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(240, 255, 248);
        this.ClientSize = new Size(530, 330);
        this.Controls.Add(panelBody);
        this.Controls.Add(panelTitle);
        this.Controls.Add(panelButtons);
        this.FormBorderStyle = FormBorderStyle.Sizable;
        this.MinimumSize = new Size(510, 310);
        this.Name = "BillingForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Billing & Payment";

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
    private Label lblBillingId;
    private TextBox txtBillingId;
    private Label lblDate;
    private TextBox txtDate;
    private Label lblPatientName;
    private TextBox txtPatientName;
    private Label lblAmount;
    private TextBox txtAmount;
    private Label lblPaymentStatus;
    private ComboBox cmbPaymentStatus;
    private Label lblService;
    private TextBox txtService;
    private Panel panelButtons;
    private Button btnSave;
    private Button btnClear;
    private Button btnClose;
}
