namespace Quasar.Server.Forms
{
    public static class FrmPhoneControl_Designer_Part3
    {
        public static void InitializeContactsPanel(FrmPhoneControl form)
        {
            form.lstContacts = new System.Windows.Forms.ListView();
            form.lstContacts.Location = new System.Drawing.Point(20, 80);
            form.lstContacts.Size = new System.Drawing.Size(400, 200);
            form.lstContacts.Name = "lstContacts";
            form.lstContacts.View = System.Windows.Forms.View.Details;
            form.lstContacts.FullRowSelect = true;
            form.lstContacts.GridLines = true;
            form.lstContacts.Columns.Add("Nom", 150);
            form.lstContacts.Columns.Add("Téléphone", 150);
            form.lstContacts.Columns.Add("Email", 200);

            form.btnGetContacts = new System.Windows.Forms.Button();
            form.btnGetContacts.Location = new System.Drawing.Point(20, 50);
            form.btnGetContacts.Size = new System.Drawing.Size(120, 25);
            form.btnGetContacts.Name = "btnGetContacts";
            form.btnGetContacts.Text = "Récupérer Contacts";
            form.btnGetContacts.UseVisualStyleBackColor = true;
            form.btnGetContacts.Click += form.btnGetContacts_Click;
        }
    }
}

