namespace Quasar.Server.Forms
{
    public static class FrmPhoneControl_Designer_Part6
    {
        public static void InitializeLocationPanel(FrmPhoneControl form)
        {
            form.lblLocation = new System.Windows.Forms.Label();
            form.lblLocation.Location = new System.Drawing.Point(20, 540);
            form.lblLocation.Size = new System.Drawing.Size(400, 60);
            form.lblLocation.Name = "lblLocation";
            form.lblLocation.Text = "Localisation: Non disponible";
            form.lblLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            form.btnGetLocation = new System.Windows.Forms.Button();
            form.btnGetLocation.Location = new System.Drawing.Point(20, 610);
            form.btnGetLocation.Size = new System.Drawing.Size(120, 25);
            form.btnGetLocation.Name = "btnGetLocation";
            form.btnGetLocation.Text = "Obtenir Localisation";
            form.btnGetLocation.UseVisualStyleBackColor = true;
            form.btnGetLocation.Click += form.btnGetLocation_Click;
        }
    }
}

