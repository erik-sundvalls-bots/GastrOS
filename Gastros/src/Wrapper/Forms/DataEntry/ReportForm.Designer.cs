namespace GastrOs.Wrapper.Forms.DataEntry
{
    partial class ReportForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.toolbarPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.reportBox = new System.Windows.Forms.RichTextBox();
            this.toolbarPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // toolbarPanel
            //
            this.toolbarPanel.Controls.Add(this.btnCopy);
            this.toolbarPanel.Controls.Add(this.btnSave);
            this.toolbarPanel.Controls.Add(this.btnClose);
            this.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbarPanel.Height = 36;
            this.toolbarPanel.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            //
            // btnCopy
            //
            this.btnCopy.Text = "Copy Text";
            this.btnCopy.AutoSize = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            //
            // btnSave
            //
            this.btnSave.Text = "Save .txt...";
            this.btnSave.AutoSize = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnClose
            //
            this.btnClose.Text = "Close";
            this.btnClose.AutoSize = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // reportBox
            //
            this.reportBox.BackColor = System.Drawing.Color.White;
            this.reportBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportBox.ReadOnly = true;
            this.reportBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.reportBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // ReportForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 620);
            this.Controls.Add(this.reportBox);
            this.Controls.Add(this.toolbarPanel);
            this.Name = "ReportForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GastrOS Report";
            this.Load += new System.EventHandler(this.ReportForm_Load);
            this.toolbarPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel toolbarPanel;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.RichTextBox reportBox;
    }
}
