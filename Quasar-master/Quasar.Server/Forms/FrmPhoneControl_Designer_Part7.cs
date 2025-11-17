namespace Quasar.Server.Forms
{
    public static class FrmPhoneControl_Designer_Part7
    {
        public static void InitializeCameraPanel(FrmPhoneControl form)
        {
            form.picCamera = new System.Windows.Forms.PictureBox();
            form.picCamera.Location = new System.Drawing.Point(450, 540);
            form.picCamera.Size = new System.Drawing.Size(400, 300);
            form.picCamera.Name = "picCamera";
            form.picCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            form.picCamera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            form.btnTakePicture = new System.Windows.Forms.Button();
            form.btnTakePicture.Location = new System.Drawing.Point(450, 850);
            form.btnTakePicture.Size = new System.Drawing.Size(120, 25);
            form.btnTakePicture.Name = "btnTakePicture";
            form.btnTakePicture.Text = "Prendre Photo";
            form.btnTakePicture.UseVisualStyleBackColor = true;
            form.btnTakePicture.Click += form.btnTakePicture_Click;

            form.btnRecordCall = new System.Windows.Forms.Button();
            form.btnRecordCall.Location = new System.Drawing.Point(580, 850);
            form.btnRecordCall.Size = new System.Drawing.Size(120, 25);
            form.btnRecordCall.Name = "btnRecordCall";
            form.btnRecordCall.Text = "Enregistrer Appel";
            form.btnRecordCall.UseVisualStyleBackColor = true;
            form.btnRecordCall.Click += form.btnRecordCall_Click;
        }
    }
}

