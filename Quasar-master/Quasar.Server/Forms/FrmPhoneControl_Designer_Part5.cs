namespace Quasar.Server.Forms
{
    public static class FrmPhoneControl_Designer_Part5
    {
        public static void InitializeCallsPanel(FrmPhoneControl form)
        {
            form.lstCalls = new System.Windows.Forms.ListView();
            form.lstCalls.Location = new System.Drawing.Point(450, 80);
            form.lstCalls.Size = new System.Drawing.Size(400, 200);
            form.lstCalls.Name = "lstCalls";
            form.lstCalls.View = System.Windows.Forms.View.Details;
            form.lstCalls.FullRowSelect = true;
            form.lstCalls.GridLines = true;
            form.lstCalls.Columns.Add("Numéro", 120);
            form.lstCalls.Columns.Add("Nom", 120);
            form.lstCalls.Columns.Add("Date", 120);
            form.lstCalls.Columns.Add("Durée", 80);
            form.lstCalls.Columns.Add("Type", 80);

            form.btnGetCalls = new System.Windows.Forms.Button();
            form.btnGetCalls.Location = new System.Drawing.Point(450, 50);
            form.btnGetCalls.Size = new System.Drawing.Size(120, 25);
            form.btnGetCalls.Name = "btnGetCalls";
            form.btnGetCalls.Text = "Récupérer Appels";
            form.btnGetCalls.UseVisualStyleBackColor = true;
            form.btnGetCalls.Click += form.btnGetCalls_Click;

            form.btnMakeCall = new System.Windows.Forms.Button();
            form.btnMakeCall.Location = new System.Drawing.Point(660, 320);
            form.btnMakeCall.Size = new System.Drawing.Size(100, 25);
            form.btnMakeCall.Name = "btnMakeCall";
            form.btnMakeCall.Text = "Appeler";
            form.btnMakeCall.UseVisualStyleBackColor = true;
            form.btnMakeCall.Click += form.btnMakeCall_Click;
        }
    }
}

