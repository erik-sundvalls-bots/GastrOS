using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using GastrOs.Wrapper.DataObjects;

namespace GastrOs.Wrapper.Forms.DataEntry
{
    public partial class ReportForm : Form
    {
        private readonly ReportExam exRpt;

        public ReportForm(ReportExam exRpt)
        {
            InitializeComponent();
            this.exRpt = exRpt;
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            RenderReport();
        }

        private void AppendHeading(string text)
        {
            reportBox.SelectionFont = new Font("DejaVu Sans", 11F, FontStyle.Bold);
            reportBox.SelectionColor = Color.FromArgb(30, 58, 95);
            reportBox.AppendText(text + Environment.NewLine);
        }

        private void AppendField(string label, string value)
        {
            reportBox.SelectionFont = new Font("DejaVu Sans", 9.5F, FontStyle.Bold);
            reportBox.SelectionColor = Color.Black;
            reportBox.AppendText(label + ": ");
            reportBox.SelectionFont = new Font("DejaVu Sans", 9.5F, FontStyle.Regular);
            reportBox.AppendText((value ?? "") + Environment.NewLine);
        }

        private void AppendBody(string text)
        {
            reportBox.SelectionFont = new Font("DejaVu Sans", 9.5F, FontStyle.Regular);
            reportBox.SelectionColor = Color.Black;
            reportBox.AppendText((text ?? "") + Environment.NewLine);
        }

        private void RenderReport()
        {
            reportBox.Clear();
            if (exRpt == null) return;

            reportBox.SelectionFont = new Font("DejaVu Sans", 14F, FontStyle.Bold);
            reportBox.SelectionColor = Color.FromArgb(20, 45, 80);
            reportBox.AppendText("GastrOS Endoscopy Report" + Environment.NewLine);
            reportBox.SelectionFont = new Font("DejaVu Sans", 8.5F, FontStyle.Regular);
            reportBox.SelectionColor = Color.Gray;
            reportBox.AppendText("--------------------------------------------------------------------------------" + Environment.NewLine);

            AppendHeading("Patient & Examination Details");
            AppendField("Patient Name", exRpt.RepName);
            AppendField("Patient ID", exRpt.RepPatientID);
            AppendField("Age / Gender", (exRpt.RepAge ?? "") + " / " + (exRpt.RepGender ?? ""));
            AppendField("Examination ID", exRpt.ID.ToString());
            AppendField("Date", exRpt.EndoscopyDate.ToShortDateString());
            AppendField("Endoscopist", exRpt.Doctor);
            AppendField("Device", exRpt.RepDevice);
            AppendField("Premedication", exRpt.Premedication);
            reportBox.AppendText(Environment.NewLine);

            AppendHeading("Findings");
            AppendBody(string.IsNullOrEmpty(exRpt.ReportText) ? "(No findings recorded)" : exRpt.ReportText);
            reportBox.AppendText(Environment.NewLine);

            AppendHeading("Diagnoses");
            AppendBody(string.IsNullOrEmpty(exRpt.DiagnosesText) ? "(No diagnoses recorded)" : exRpt.DiagnosesText);
            reportBox.AppendText(Environment.NewLine);

            StringBuilder signout = new StringBuilder();
            if (!string.IsNullOrEmpty(exRpt.RepSignoutText1)) signout.AppendLine(exRpt.RepSignoutText1);
            if (!string.IsNullOrEmpty(exRpt.RepSignoutText2)) signout.AppendLine(exRpt.RepSignoutText2);
            if (!string.IsNullOrEmpty(exRpt.RepSignoutText3)) signout.AppendLine(exRpt.RepSignoutText3);
            if (!string.IsNullOrEmpty(exRpt.RepSignoutText4)) signout.AppendLine(exRpt.RepSignoutText4);
            if (signout.Length > 0)
            {
                AppendHeading("Sign-out");
                AppendBody(signout.ToString());
            }

            reportBox.SelectionStart = 0;
            reportBox.ScrollToCaret();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(reportBox.Text))
                Clipboard.SetText(reportBox.Text);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                dlg.FileName = "GastrOS-Report-" + (exRpt != null ? exRpt.ID.ToString() : "0") + ".txt";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    File.WriteAllText(dlg.FileName, reportBox.Text, Encoding.UTF8);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
