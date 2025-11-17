namespace Quasar.Server.Forms
{
    public static class FrmPhoneControl_Designer_Part1
    {
        public static void InitializeForm(FrmPhoneControl form, System.ComponentModel.IContainer components)
        {
            form.SuspendLayout();
            form.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            form.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            form.ClientSize = new System.Drawing.Size(900, 700);
            form.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            form.MinimumSize = new System.Drawing.Size(600, 500);
            form.Name = "FrmPhoneControl";
            form.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            form.Text = "Levi RAT - Contrôle Téléphone";
            form.FormClosing += form.FrmPhoneControl_FormClosing;
        }
    }
}

