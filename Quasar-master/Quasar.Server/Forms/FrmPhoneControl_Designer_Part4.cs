namespace Quasar.Server.Forms
{
    public static class FrmPhoneControl_Designer_Part4
    {
        public static void InitializeSmsPanel(FrmPhoneControl form)
        {
            form.lstSms = new System.Windows.Forms.ListView();
            form.lstSms.Location = new System.Drawing.Point(20, 320);
            form.lstSms.Size = new System.Drawing.Size(400, 200);
            form.lstSms.Name = "lstSms";
            form.lstSms.View = System.Windows.Forms.View.Details;
            form.lstSms.FullRowSelect = true;
            form.lstSms.GridLines = true;
            form.lstSms.Columns.Add("Expéditeur", 120);
            form.lstSms.Columns.Add("Message", 200);
            form.lstSms.Columns.Add("Date", 120);
            form.lstSms.Columns.Add("Type", 80);

            form.btnGetSms = new System.Windows.Forms.Button();
            form.btnGetSms.Location = new System.Drawing.Point(20, 290);
            form.btnGetSms.Size = new System.Drawing.Size(120, 25);
            form.btnGetSms.Name = "btnGetSms";
            form.btnGetSms.Text = "Récupérer SMS";
            form.btnGetSms.UseVisualStyleBackColor = true;
            form.btnGetSms.Click += form.btnGetSms_Click;

            form.txtPhoneNumber = new System.Windows.Forms.TextBox();
            form.txtPhoneNumber.Location = new System.Drawing.Point(450, 320);
            form.txtPhoneNumber.Size = new System.Drawing.Size(200, 22);
            form.txtPhoneNumber.Name = "txtPhoneNumber";
            form.txtPhoneNumber.PlaceholderText = "Numéro de téléphone";

            form.txtSmsMessage = new System.Windows.Forms.TextBox();
            form.txtSmsMessage.Location = new System.Drawing.Point(450, 350);
            form.txtSmsMessage.Size = new System.Drawing.Size(200, 100);
            form.txtSmsMessage.Name = "txtSmsMessage";
            form.txtSmsMessage.Multiline = true;
            form.txtSmsMessage.PlaceholderText = "Message SMS";

            form.btnSendSms = new System.Windows.Forms.Button();
            form.btnSendSms.Location = new System.Drawing.Point(450, 460);
            form.btnSendSms.Size = new System.Drawing.Size(100, 25);
            form.btnSendSms.Name = "btnSendSms";
            form.btnSendSms.Text = "Envoyer SMS";
            form.btnSendSms.UseVisualStyleBackColor = true;
            form.btnSendSms.Click += form.btnSendSms_Click;
        }
    }
}

