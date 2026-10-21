namespace KuruTemizlemeTakip;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        anaYerlesim = new TableLayoutPanel();
        baslikLabel = new Label();
        aciklamaLabel = new Label();
        adimLabel = new Label();
        denemeButton = new Button();
        durumLabel = new Label();
        anaYerlesim.SuspendLayout();
        SuspendLayout();
        //
        // anaYerlesim
        //
        anaYerlesim.ColumnCount = 1;
        anaYerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        anaYerlesim.Controls.Add(baslikLabel, 0, 0);
        anaYerlesim.Controls.Add(aciklamaLabel, 0, 1);
        anaYerlesim.Controls.Add(adimLabel, 0, 2);
        anaYerlesim.Controls.Add(denemeButton, 0, 3);
        anaYerlesim.Controls.Add(durumLabel, 0, 4);
        anaYerlesim.Dock = DockStyle.Fill;
        anaYerlesim.Name = "anaYerlesim";
        anaYerlesim.Padding = new Padding(32);
        anaYerlesim.RowCount = 5;
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        anaYerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        anaYerlesim.TabIndex = 0;
        //
        // baslikLabel
        //
        baslikLabel.AutoSize = true;
        baslikLabel.Dock = DockStyle.Fill;
        baslikLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        baslikLabel.ForeColor = Color.FromArgb(26, 71, 92);
        baslikLabel.Margin = new Padding(0, 0, 0, 16);
        baslikLabel.Name = "baslikLabel";
        baslikLabel.Text = "Kuru Temizleme Takip";
        //
        // aciklamaLabel
        //
        aciklamaLabel.AutoSize = true;
        aciklamaLabel.Dock = DockStyle.Fill;
        aciklamaLabel.Margin = new Padding(0, 0, 0, 20);
        aciklamaLabel.Name = "aciklamaLabel";
        aciklamaLabel.Text = "Müşterilerinizi, hizmetlerinizi ve siparişlerinizi tek yerden takip edin.";
        //
        // adimLabel
        //
        adimLabel.AutoSize = true;
        adimLabel.Dock = DockStyle.Fill;
        adimLabel.Margin = new Padding(0, 0, 0, 20);
        adimLabel.Name = "adimLabel";
        adimLabel.Text = "Müşteri bilgilerini ekleyin, arayın ve güncelleyin.";
        //
        // denemeButton
        //
        denemeButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        denemeButton.AutoSize = true;
        denemeButton.BackColor = Color.FromArgb(26, 71, 92);
        denemeButton.FlatStyle = FlatStyle.Flat;
        denemeButton.ForeColor = Color.White;
        denemeButton.Margin = new Padding(0);
        denemeButton.MinimumSize = new Size(200, 48);
        denemeButton.Name = "denemeButton";
        denemeButton.Padding = new Padding(16, 8, 16, 8);
        denemeButton.TabIndex = 0;
        denemeButton.Text = "Müşterileri yönet";
        denemeButton.UseVisualStyleBackColor = false;
        denemeButton.Click += MusterilerButton_Click;
        //
        // durumLabel
        //
        durumLabel.AutoSize = true;
        durumLabel.Dock = DockStyle.Fill;
        durumLabel.ForeColor = Color.FromArgb(80, 88, 95);
        durumLabel.Margin = new Padding(0, 20, 0, 0);
        durumLabel.Name = "durumLabel";
        durumLabel.Text = "Müşteri kayıtları kullanıma hazır.";
        //
        // AnaForm
        //
        AcceptButton = denemeButton;
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(860, 440);
        Controls.Add(anaYerlesim);
        Font = new Font("Segoe UI", 11F);
        MinimumSize = new Size(700, 420);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kuru Temizleme Takip";
        anaYerlesim.ResumeLayout(false);
        anaYerlesim.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel anaYerlesim;
    private Label baslikLabel;
    private Label aciklamaLabel;
    private Label adimLabel;
    private Button denemeButton;
    private Label durumLabel;
}
