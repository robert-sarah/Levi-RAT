namespace Quasar.Server.Forms
{
    public static class FrmPhoneControl_Designer_Part2
    {
        public static void InitializeConnectionPanel(FrmPhoneControl form)
        {
            form.txtPhoneIp = new System.Windows.Forms.TextBox();
            form.txtPhoneIp.Location = new System.Drawing.Point(100, 20);
            form.txtPhoneIp.Size = new System.Drawing.Size(200, 22);
            form.txtPhoneIp.Name = "txtPhoneIp";
            form.txtPhoneIp.PlaceholderText = "Adresse IP du téléphone";

            form.txtPhonePort = new System.Windows.Forms.TextBox();
            form.txtPhonePort.Location = new System.Drawing.Point(310, 20);
            form.txtPhonePort.Size = new System.Drawing.Size(80, 22);
            form.txtPhonePort.Name = "txtPhonePort";
            form.txtPhonePort.Text = "5555";

            form.cmbPhoneType = new System.Windows.Forms.ComboBox();
            form.cmbPhoneType.Location = new System.Drawing.Point(400, 20);
            form.cmbPhoneType.Size = new System.Drawing.Size(100, 22);
            form.cmbPhoneType.Name = "cmbPhoneType";
            form.cmbPhoneType.Items.AddRange(new object[] { "Android", "iOS" });
            form.cmbPhoneType.SelectedIndex = 0;

            form.btnConnectPhone = new System.Windows.Forms.Button();
            form.btnConnectPhone.Location = new System.Drawing.Point(510, 19);
            form.btnConnectPhone.Size = new System.Drawing.Size(100, 25);
            form.btnConnectPhone.Name = "btnConnectPhone";
            form.btnConnectPhone.Text = "Connecter";
            form.btnConnectPhone.UseVisualStyleBackColor = true;
            form.btnConnectPhone.Click += form.btnConnectPhone_Click;
        }
    }
}

