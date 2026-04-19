namespace DETICIO_IT202_LABACT2_MIDTERM;

partial class HospitalDashboard
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        menuStrip1 = new MenuStrip();
        fileToolStripMenuItem = new ToolStripMenuItem();
        newPatientToolStripMenuItem = new ToolStripMenuItem();
        newDoctorToolStripMenuItem = new ToolStripMenuItem();
        newBillingToolStripMenuItem = new ToolStripMenuItem();
        toolStripSeparator1 = new ToolStripSeparator();
        exitToolStripMenuItem = new ToolStripMenuItem();
        windowToolStripMenuItem = new ToolStripMenuItem();
        cascadeToolStripMenuItem = new ToolStripMenuItem();
        tileHorizontalToolStripMenuItem = new ToolStripMenuItem();
        tileVerticalToolStripMenuItem = new ToolStripMenuItem();

        toolStrip1 = new ToolStrip();
        btnPatient = new ToolStripButton();
        toolStripSeparator2 = new ToolStripSeparator();
        btnDoctor = new ToolStripButton();
        toolStripSeparator3 = new ToolStripSeparator();
        btnBilling = new ToolStripButton();
        toolStripSeparator4 = new ToolStripSeparator();
        btnArrange = new ToolStripButton();

        contextMenuStrip1 = new ContextMenuStrip(components);
        openPatientFormToolStripMenuItem = new ToolStripMenuItem();
        openDoctorFormToolStripMenuItem = new ToolStripMenuItem();
        toolStripSeparator5 = new ToolStripSeparator();
        closeAllWindowsToolStripMenuItem = new ToolStripMenuItem();

        statusStrip1 = new StatusStrip();
        toolStripStatusLabel1 = new ToolStripStatusLabel();

        panelHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();

        menuStrip1.SuspendLayout();
        toolStrip1.SuspendLayout();
        contextMenuStrip1.SuspendLayout();
        statusStrip1.SuspendLayout();
        panelHeader.SuspendLayout();
        this.SuspendLayout();

        // menuStrip1
        menuStrip1.BackColor = Color.FromArgb(0, 86, 140);
        menuStrip1.ForeColor = Color.White;
        menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, windowToolStripMenuItem });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Padding = new Padding(8, 2, 0, 2);
        menuStrip1.Size = new Size(1200, 28);
        menuStrip1.TabIndex = 0;
        menuStrip1.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        // fileToolStripMenuItem
        fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            newPatientToolStripMenuItem,
            newDoctorToolStripMenuItem,
            newBillingToolStripMenuItem,
            toolStripSeparator1,
            exitToolStripMenuItem });
        fileToolStripMenuItem.ForeColor = Color.White;
        fileToolStripMenuItem.Name = "fileToolStripMenuItem";
        fileToolStripMenuItem.Text = "File";

        // newPatientToolStripMenuItem
        newPatientToolStripMenuItem.Name = "newPatientToolStripMenuItem";
        newPatientToolStripMenuItem.Text = "New Patient";
        newPatientToolStripMenuItem.Click += new EventHandler(newPatientToolStripMenuItem_Click);

        // newDoctorToolStripMenuItem
        newDoctorToolStripMenuItem.Name = "newDoctorToolStripMenuItem";
        newDoctorToolStripMenuItem.Text = "New Doctor";
        newDoctorToolStripMenuItem.Click += new EventHandler(newDoctorToolStripMenuItem_Click);

        // newBillingToolStripMenuItem
        newBillingToolStripMenuItem.Name = "newBillingToolStripMenuItem";
        newBillingToolStripMenuItem.Text = "New Billing";
        newBillingToolStripMenuItem.Click += new EventHandler(newBillingToolStripMenuItem_Click);

        // toolStripSeparator1
        toolStripSeparator1.Name = "toolStripSeparator1";

        // exitToolStripMenuItem
        exitToolStripMenuItem.Name = "exitToolStripMenuItem";
        exitToolStripMenuItem.Text = "Exit";
        exitToolStripMenuItem.Click += new EventHandler(exitToolStripMenuItem_Click);

        // windowToolStripMenuItem
        windowToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            cascadeToolStripMenuItem,
            tileHorizontalToolStripMenuItem,
            tileVerticalToolStripMenuItem });
        windowToolStripMenuItem.ForeColor = Color.White;
        windowToolStripMenuItem.Name = "windowToolStripMenuItem";
        windowToolStripMenuItem.Text = "Window";

        // cascadeToolStripMenuItem
        cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
        cascadeToolStripMenuItem.Text = "Cascade";
        cascadeToolStripMenuItem.Click += new EventHandler(cascadeToolStripMenuItem_Click);

        // tileHorizontalToolStripMenuItem
        tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
        tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
        tileHorizontalToolStripMenuItem.Click += new EventHandler(tileHorizontalToolStripMenuItem_Click);

        // tileVerticalToolStripMenuItem
        tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
        tileVerticalToolStripMenuItem.Text = "Tile Vertical";
        tileVerticalToolStripMenuItem.Click += new EventHandler(tileVerticalToolStripMenuItem_Click);

        // toolStrip1
        toolStrip1.BackColor = Color.FromArgb(0, 120, 180);
        toolStrip1.Items.AddRange(new ToolStripItem[] {
            btnPatient,
            toolStripSeparator2,
            btnDoctor,
            toolStripSeparator3,
            btnBilling,
            toolStripSeparator4,
            btnArrange });
        toolStrip1.Location = new Point(0, 28);
        toolStrip1.Name = "toolStrip1";
        toolStrip1.Size = new Size(1200, 40);
        toolStrip1.TabIndex = 1;
        toolStrip1.Padding = new Padding(5, 2, 5, 2);

        // btnPatient
        btnPatient.BackColor = Color.FromArgb(0, 153, 204);
        btnPatient.ForeColor = Color.White;
        btnPatient.Name = "btnPatient";
        btnPatient.Size = new Size(110, 34);
        btnPatient.Text = "Patient Form";
        btnPatient.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnPatient.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnPatient.Padding = new Padding(6, 0, 6, 0);
        btnPatient.Click += new EventHandler(btnPatient_Click);

        toolStripSeparator2.Name = "toolStripSeparator2";

        // btnDoctor
        btnDoctor.BackColor = Color.FromArgb(0, 153, 204);
        btnDoctor.ForeColor = Color.White;
        btnDoctor.Name = "btnDoctor";
        btnDoctor.Size = new Size(110, 34);
        btnDoctor.Text = "Doctor Form";
        btnDoctor.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnDoctor.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnDoctor.Padding = new Padding(6, 0, 6, 0);
        btnDoctor.Click += new EventHandler(btnDoctor_Click);

        toolStripSeparator3.Name = "toolStripSeparator3";

        // btnBilling
        btnBilling.BackColor = Color.FromArgb(0, 153, 204);
        btnBilling.ForeColor = Color.White;
        btnBilling.Name = "btnBilling";
        btnBilling.Size = new Size(110, 34);
        btnBilling.Text = "Billing Form";
        btnBilling.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnBilling.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnBilling.Padding = new Padding(6, 0, 6, 0);
        btnBilling.Click += new EventHandler(btnBilling_Click);

        toolStripSeparator4.Name = "toolStripSeparator4";

        // btnArrange
        btnArrange.BackColor = Color.FromArgb(255, 140, 0);
        btnArrange.ForeColor = Color.White;
        btnArrange.Name = "btnArrange";
        btnArrange.Size = new Size(130, 34);
        btnArrange.Text = "Arrange Windows";
        btnArrange.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        btnArrange.DisplayStyle = ToolStripItemDisplayStyle.Text;
        btnArrange.Padding = new Padding(6, 0, 6, 0);
        btnArrange.Click += new EventHandler(btnArrange_Click);

        // contextMenuStrip1
        contextMenuStrip1.Items.AddRange(new ToolStripItem[] {
            openPatientFormToolStripMenuItem,
            openDoctorFormToolStripMenuItem,
            toolStripSeparator5,
            closeAllWindowsToolStripMenuItem });
        contextMenuStrip1.Name = "contextMenuStrip1";
        contextMenuStrip1.Size = new Size(185, 76);

        // openPatientFormToolStripMenuItem
        openPatientFormToolStripMenuItem.Name = "openPatientFormToolStripMenuItem";
        openPatientFormToolStripMenuItem.Text = "Open Patient Form";
        openPatientFormToolStripMenuItem.Click += new EventHandler(openPatientFormToolStripMenuItem_Click);

        // openDoctorFormToolStripMenuItem
        openDoctorFormToolStripMenuItem.Name = "openDoctorFormToolStripMenuItem";
        openDoctorFormToolStripMenuItem.Text = "Open Doctor Form";
        openDoctorFormToolStripMenuItem.Click += new EventHandler(openDoctorFormToolStripMenuItem_Click);

        toolStripSeparator5.Name = "toolStripSeparator5";

        // closeAllWindowsToolStripMenuItem
        closeAllWindowsToolStripMenuItem.Name = "closeAllWindowsToolStripMenuItem";
        closeAllWindowsToolStripMenuItem.Text = "Close All Windows";
        closeAllWindowsToolStripMenuItem.Click += new EventHandler(closeAllWindowsToolStripMenuItem_Click);

        // statusStrip1
        statusStrip1.BackColor = Color.FromArgb(0, 86, 140);
        statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
        statusStrip1.Location = new Point(0, 750);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(1200, 22);
        statusStrip1.TabIndex = 2;

        // toolStripStatusLabel1
        toolStripStatusLabel1.ForeColor = Color.White;
        toolStripStatusLabel1.Name = "toolStripStatusLabel1";
        toolStripStatusLabel1.Text = "Hospital Management System  |  Right-click on the workspace for quick options";
        toolStripStatusLabel1.Font = new Font("Segoe UI", 8.5f);

        // panelHeader
        panelHeader.BackColor = Color.FromArgb(0, 60, 100);
        panelHeader.Controls.Add(lblTitle);
        panelHeader.Controls.Add(lblSubtitle);
        panelHeader.Dock = DockStyle.None;
        panelHeader.Location = new Point(0, 68);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(1200, 80);
        panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20f, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "🏥  HOSPITAL MANAGEMENT SYSTEM";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
        lblSubtitle.ForeColor = Color.FromArgb(180, 220, 255);
        lblSubtitle.Location = new Point(24, 48);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "Manage Patients · Doctors · Billing  |  Use the Menu or Toolbar to open forms";

        // HospitalDashboard
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(230, 245, 255);
        this.ClientSize = new Size(1200, 772);
        this.ContextMenuStrip = contextMenuStrip1;
        this.Controls.Add(panelHeader);
        this.Controls.Add(toolStrip1);
        this.Controls.Add(menuStrip1);
        this.Controls.Add(statusStrip1);
        this.IsMdiContainer = true;
        this.MainMenuStrip = menuStrip1;
        this.MinimumSize = new Size(900, 600);
        this.Name = "HospitalDashboard";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Hospital Management System — Dashboard";
        this.WindowState = FormWindowState.Maximized;

        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        toolStrip1.ResumeLayout(false);
        toolStrip1.PerformLayout();
        contextMenuStrip1.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private MenuStrip menuStrip1;
    private ToolStripMenuItem fileToolStripMenuItem;
    private ToolStripMenuItem newPatientToolStripMenuItem;
    private ToolStripMenuItem newDoctorToolStripMenuItem;
    private ToolStripMenuItem newBillingToolStripMenuItem;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripMenuItem exitToolStripMenuItem;
    private ToolStripMenuItem windowToolStripMenuItem;
    private ToolStripMenuItem cascadeToolStripMenuItem;
    private ToolStripMenuItem tileHorizontalToolStripMenuItem;
    private ToolStripMenuItem tileVerticalToolStripMenuItem;
    private ToolStrip toolStrip1;
    private ToolStripButton btnPatient;
    private ToolStripSeparator toolStripSeparator2;
    private ToolStripButton btnDoctor;
    private ToolStripSeparator toolStripSeparator3;
    private ToolStripButton btnBilling;
    private ToolStripSeparator toolStripSeparator4;
    private ToolStripButton btnArrange;
    private ContextMenuStrip contextMenuStrip1;
    private ToolStripMenuItem openPatientFormToolStripMenuItem;
    private ToolStripMenuItem openDoctorFormToolStripMenuItem;
    private ToolStripSeparator toolStripSeparator5;
    private ToolStripMenuItem closeAllWindowsToolStripMenuItem;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel toolStripStatusLabel1;
    private Panel panelHeader;
    private Label lblTitle;
    private Label lblSubtitle;
}
