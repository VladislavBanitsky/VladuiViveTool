namespace WinFormsApp1
{
    partial class VladuiViveTool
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VladuiViveTool));
            closeButton = new Button();
            minimizeButton = new Button();
            label1 = new Label();
            label2 = new Label();
            viveToolPathBox = new TextBox();
            refreshButton = new Button();
            enableButton = new Button();
            disableButton = new Button();
            listPanel = new Panel();
            SuspendLayout();
            // 
            // closeButton
            // 
            closeButton.BackColor = Color.Black;
            closeButton.BackgroundImageLayout = ImageLayout.None;
            closeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            closeButton.ForeColor = Color.Transparent;
            closeButton.Location = new Point(761, 4);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(35, 35);
            closeButton.TabIndex = 0;
            closeButton.Text = "X";
            closeButton.UseVisualStyleBackColor = false;
            closeButton.Click += closeButton_Click;
            // 
            // minimizeButton
            // 
            minimizeButton.BackColor = Color.Black;
            minimizeButton.BackgroundImageLayout = ImageLayout.None;
            minimizeButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            minimizeButton.ForeColor = Color.Transparent;
            minimizeButton.Location = new Point(729, 4);
            minimizeButton.Name = "minimizeButton";
            minimizeButton.Size = new Size(35, 35);
            minimizeButton.TabIndex = 1;
            minimizeButton.Text = "—";
            minimizeButton.UseVisualStyleBackColor = false;
            minimizeButton.Click += minimizeButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 4);
            label1.Name = "label1";
            label1.Size = new Size(148, 30);
            label1.TabIndex = 2;
            label1.Text = "VladuiViveTool";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.White;
            label2.Location = new Point(3, 60);
            label2.Name = "label2";
            label2.Size = new Size(180, 25);
            label2.TabIndex = 3;
            label2.Text = "Путь к ViveTool.exe:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // viveToolPathBox
            // 
            viveToolPathBox.BackColor = Color.Black;
            viveToolPathBox.BorderStyle = BorderStyle.FixedSingle;
            viveToolPathBox.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            viveToolPathBox.ForeColor = Color.White;
            viveToolPathBox.Location = new Point(189, 57);
            viveToolPathBox.Name = "viveToolPathBox";
            viveToolPathBox.Size = new Size(607, 33);
            viveToolPathBox.TabIndex = 4;
            viveToolPathBox.Text = "C:\\ViveTool\\ViVeTool.exe";
            viveToolPathBox.Click += viveToolPathBox_Click;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.Black;
            refreshButton.BackgroundImageLayout = ImageLayout.None;
            refreshButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            refreshButton.ForeColor = Color.Transparent;
            refreshButton.Location = new Point(3, 101);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(135, 35);
            refreshButton.TabIndex = 5;
            refreshButton.Text = "⟳ Обновить";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Click += RefreshButton_Click;
            // 
            // enableButton
            // 
            enableButton.BackColor = Color.Black;
            enableButton.BackgroundImageLayout = ImageLayout.None;
            enableButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            enableButton.ForeColor = Color.Transparent;
            enableButton.Location = new Point(144, 101);
            enableButton.Name = "enableButton";
            enableButton.Size = new Size(135, 35);
            enableButton.TabIndex = 6;
            enableButton.Text = "✓ Включить";
            enableButton.UseVisualStyleBackColor = false;
            enableButton.Click += EnableButton_Click;
            // 
            // disableButton
            // 
            disableButton.BackColor = Color.Black;
            disableButton.BackgroundImageLayout = ImageLayout.None;
            disableButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            disableButton.ForeColor = Color.Transparent;
            disableButton.Location = new Point(285, 101);
            disableButton.Name = "disableButton";
            disableButton.Size = new Size(135, 35);
            disableButton.TabIndex = 7;
            disableButton.Text = "✗ Выключить";
            disableButton.UseVisualStyleBackColor = false;
            disableButton.Click += DisableButton_Click;
            // 
            // listPanel
            // 
            listPanel.BackColor = Color.Black;
            listPanel.ForeColor = Color.White;
            listPanel.Location = new Point(3, 142);
            listPanel.Name = "listPanel";
            listPanel.Size = new Size(793, 267);
            listPanel.TabIndex = 8;
            // 
            // VladuiViveTool
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listPanel);
            Controls.Add(disableButton);
            Controls.Add(enableButton);
            Controls.Add(refreshButton);
            Controls.Add(viveToolPathBox);
            Controls.Add(label2);
            Controls.Add(minimizeButton);
            Controls.Add(closeButton);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "VladuiViveTool";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VladuiViveTool";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button closeButton;
        private Button minimizeButton;
        private Label label1;
        private Label label2;
        private TextBox viveToolPathBox;
        private Button refreshButton;
        private Button enableButton;
        private Button disableButton;
        private Panel listPanel;
    }
}
