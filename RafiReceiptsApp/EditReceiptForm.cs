using RafiReceiptsApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RafiReceiptsApp
{
    public partial class EditReceiptForm : Form
    {

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Check for F2 to submit
            if (keyData == Keys.F2)
            {
                // Perform the click for the save/generate button.
                btnSave.PerformClick();
                return true;
            }
            // Check for F3 to cancel
            else if (keyData == Keys.Escape)
            {
                btnCancel.PerformClick();
                return true;
            }
            // Check for del to cancel
            else if (keyData == Keys.Delete)
            {
                btnDelete.PerformClick();
                return true;
            }


            // Check if Enter is pressed (ignore if it's a multiline textbox)
            if (keyData == Keys.Enter && !(this.ActiveControl is TextBox tb && tb.Multiline))
            {
                // Move focus to the next control.
                this.SelectNextControl(this.ActiveControl, true, true, true, true);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private Receipt _receipt;

        public EditReceiptForm(Receipt receipt)
        {
            InitializeComponent();
            _receipt = receipt;

            // Prepopulate fields with _receipt values.
            txtPatientName.Text = _receipt.PatientName;
            txtAddress.Text = _receipt.Address;
            // Since we previously hid Mobile for all, skip it.
            txtTemperature.Text = _receipt.Temperature;
            txtBP.Text = _receipt.BloodPressure;
            txtFee.Text = _receipt.Fee.ToString("F2");
            txtDoctorName.Text = _receipt.DoctorName;

            if (_receipt.TokenType == "USG" || _receipt.TokenType == "CTScan" || _receipt.TokenType == "X-Ray")
            {
                cmbUSGType.Visible = true;
                lblUSGType.Visible = true;
                lblUSGType.Text = _receipt.TokenType switch
                {
                    "CTScan" => "CT Type",
                    "X-Ray" => "X-Ray Type",
                    _ => "USG Type"
                };

                using (var context = new ApplicationDbContext())
                {
                    var scanTypes = context.PriceSettings
                                           .Where(p => p.Category == _receipt.TokenType)
                                           .OrderBy(p => p.Id)
                                           .Select(p => p.SubType)
                                           .ToList();
                    cmbUSGType.Items.Clear();
                    foreach (var type in scanTypes)
                        cmbUSGType.Items.Add(type);
                }

                if (!string.IsNullOrWhiteSpace(_receipt.USGType))
                {
                    cmbUSGType.SelectedItem = _receipt.USGType;
                }
            }
        
        }

        private bool ConfirmUpdate()
        {
            // Create a tiny modal form at runtime (no designer, no extra files)
            using (Form prompt = new Form())
            {
                prompt.Width = 380;
                prompt.Height = 140;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MinimizeBox = false;
                prompt.MaximizeBox = false;
                prompt.ShowInTaskbar = false;
                prompt.Text = "Confirm Update";

                Label textLabel = new Label() { Left = 12, Top = 12, Width = 340, Text = "Enter the Updation password:" };
                TextBox inputBox = new TextBox() { Left = 12, Top = 36, Width = 340 };

                // MAKE IT MASKED
                inputBox.UseSystemPasswordChar = true; // -> hides characters / shows bullets

                Button okButton = new Button() { Text = "OK", Left = 190, Width = 80, Top = 70, DialogResult = DialogResult.OK };
                Button cancelButton = new Button() { Text = "Cancel", Left = 272, Width = 80, Top = 70, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(okButton);
                prompt.Controls.Add(cancelButton);

                prompt.AcceptButton = okButton;
                prompt.CancelButton = cancelButton;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    string password = inputBox.Text ?? string.Empty;

                    // compare securely (still avoiding plaintext storage in production)
                    if (string.Equals(password, "321321", StringComparison.Ordinal))
                        return true;

                    MessageBox.Show("Incorrect password. Update aborted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else
                {
                    // Cancel pressed
                    return false;
                }
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!ConfirmUpdate())
                return;

            // Validate and update _receipt with new values.
            _receipt.PatientName = txtPatientName.Text.Trim();
            _receipt.Address = txtAddress.Text.Trim();
            _receipt.Temperature = txtTemperature.Text.Trim();
            _receipt.BloodPressure = txtBP.Text.Trim();
            _receipt.DoctorName = txtDoctorName.Text.Trim();
            _receipt.Fee = decimal.Parse(txtFee.Text);

            // If USG, you might update _receipt.USGType accordingly.
            if (cmbUSGType.Visible && cmbUSGType.SelectedItem is string selectedSubType)
            {
                _receipt.USGType = selectedSubType;
            }

            try
            {
                using (var context = new ApplicationDbContext())
                {
                    // Attach and mark the entity as modified.
                    context.Receipts.Update(_receipt);
                    context.SaveChanges();
                }
                MessageBox.Show("Record updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ConfirmDelete()
        {
            // Create a tiny modal form at runtime (no designer, no extra files)
            using (Form prompt = new Form())
            {
                prompt.Width = 380;
                prompt.Height = 140;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MinimizeBox = false;
                prompt.MaximizeBox = false;
                prompt.ShowInTaskbar = false;
                prompt.Text = "Confirm Delete";

                Label textLabel = new Label() { Left = 12, Top = 12, Width = 340, Text = "Enter the Deletion password:" };
                TextBox inputBox = new TextBox() { Left = 12, Top = 36, Width = 340 };

                // MAKE IT MASKED
                inputBox.UseSystemPasswordChar = true; // -> hides characters / shows bullets

                Button okButton = new Button() { Text = "OK", Left = 190, Width = 80, Top = 70, DialogResult = DialogResult.OK };
                Button cancelButton = new Button() { Text = "Cancel", Left = 272, Width = 80, Top = 70, DialogResult = DialogResult.Cancel };

                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(okButton);
                prompt.Controls.Add(cancelButton);

                prompt.AcceptButton = okButton;
                prompt.CancelButton = cancelButton;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    string password = inputBox.Text ?? string.Empty;

                    // compare securely (still avoiding plaintext storage in production)
                    if (string.Equals(password, "Ghost@RMC", StringComparison.Ordinal))
                        return true;

                    MessageBox.Show("Incorrect password. Delete aborted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else
                {
                    // Cancel pressed
                    return false;
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ConfirmDelete())
                return;

            try
            {
                using (var context = new ApplicationDbContext())
                {
                    context.Receipts.Remove(_receipt);
                    context.SaveChanges();
                }
                MessageBox.Show("Record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
