namespace RaicesdePolinomios
{
    partial class NewRapshon
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.data = new System.Windows.Forms.DataGridView();
            this.btncalcular = new System.Windows.Forms.Button();
            this.lblxo = new System.Windows.Forms.Label();
            this.lblerror = new System.Windows.Forms.Label();
            this.lblfx = new System.Windows.Forms.Label();
            this.txtxo = new System.Windows.Forms.TextBox();
            this.txterror = new System.Windows.Forms.TextBox();
            this.txtfx = new System.Windows.Forms.TextBox();
            this.MNR = new System.Windows.Forms.Label();
            this.btnregresar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.data)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Tai Le", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(325, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 29);
            this.label1.TabIndex = 23;
            this.label1.Text = "Tabla de iteraciones";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.Silver;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnLimpiar.Location = new System.Drawing.Point(157, 198);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(102, 39);
            this.btnLimpiar.TabIndex = 22;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // data
            // 
            this.data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.data.Location = new System.Drawing.Point(124, 253);
            this.data.Name = "data";
            this.data.RowHeadersWidth = 51;
            this.data.RowTemplate.Height = 24;
            this.data.Size = new System.Drawing.Size(584, 169);
            this.data.TabIndex = 20;
            // 
            // btncalcular
            // 
            this.btncalcular.BackColor = System.Drawing.Color.Silver;
            this.btncalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncalcular.Location = new System.Drawing.Point(590, 198);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(102, 39);
            this.btncalcular.TabIndex = 21;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = false;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // lblxo
            // 
            this.lblxo.AutoSize = true;
            this.lblxo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblxo.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblxo.Location = new System.Drawing.Point(597, 83);
            this.lblxo.Name = "lblxo";
            this.lblxo.Size = new System.Drawing.Size(37, 20);
            this.lblxo.TabIndex = 19;
            this.lblxo.Text = "Xo:";
            // 
            // lblerror
            // 
            this.lblerror.AutoSize = true;
            this.lblerror.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblerror.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblerror.Location = new System.Drawing.Point(347, 83);
            this.lblerror.Name = "lblerror";
            this.lblerror.Size = new System.Drawing.Size(52, 20);
            this.lblerror.TabIndex = 18;
            this.lblerror.Text = "Error";
            // 
            // lblfx
            // 
            this.lblfx.AutoSize = true;
            this.lblfx.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfx.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblfx.Location = new System.Drawing.Point(96, 83);
            this.lblfx.Name = "lblfx";
            this.lblfx.Size = new System.Drawing.Size(59, 20);
            this.lblfx.TabIndex = 17;
            this.lblfx.Text = "F(xo):";
            // 
            // txtxo
            // 
            this.txtxo.Location = new System.Drawing.Point(592, 128);
            this.txtxo.Name = "txtxo";
            this.txtxo.Size = new System.Drawing.Size(100, 22);
            this.txtxo.TabIndex = 16;
            // 
            // txterror
            // 
            this.txterror.Location = new System.Drawing.Point(351, 128);
            this.txterror.Name = "txterror";
            this.txterror.Size = new System.Drawing.Size(100, 22);
            this.txterror.TabIndex = 15;
            // 
            // txtfx
            // 
            this.txtfx.Location = new System.Drawing.Point(92, 128);
            this.txtfx.Name = "txtfx";
            this.txtfx.Size = new System.Drawing.Size(100, 22);
            this.txtfx.TabIndex = 14;
            // 
            // MNR
            // 
            this.MNR.AutoSize = true;
            this.MNR.Font = new System.Drawing.Font("Microsoft Tai Le", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MNR.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.MNR.Location = new System.Drawing.Point(250, 28);
            this.MNR.Name = "MNR";
            this.MNR.Size = new System.Drawing.Size(352, 35);
            this.MNR.TabIndex = 13;
            this.MNR.Text = "MÉTODO NEW RAPSHON";
            // 
            // btnregresar
            // 
            this.btnregresar.BackColor = System.Drawing.Color.Silver;
            this.btnregresar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnregresar.Location = new System.Drawing.Point(705, 24);
            this.btnregresar.Name = "btnregresar";
            this.btnregresar.Size = new System.Drawing.Size(102, 39);
            this.btnregresar.TabIndex = 24;
            this.btnregresar.Text = "Regresar";
            this.btnregresar.UseVisualStyleBackColor = false;
            this.btnregresar.Click += new System.EventHandler(this.btnregresar_Click);
            // 
            // NewRapshon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(819, 453);
            this.Controls.Add(this.btnregresar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.data);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.lblxo);
            this.Controls.Add(this.lblerror);
            this.Controls.Add(this.lblfx);
            this.Controls.Add(this.txtxo);
            this.Controls.Add(this.txterror);
            this.Controls.Add(this.txtfx);
            this.Controls.Add(this.MNR);
            this.Name = "NewRapshon";
            this.Text = "NewRapshon";
            ((System.ComponentModel.ISupportInitialize)(this.data)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView data;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Label lblxo;
        private System.Windows.Forms.Label lblerror;
        private System.Windows.Forms.Label lblfx;
        private System.Windows.Forms.TextBox txtxo;
        private System.Windows.Forms.TextBox txterror;
        private System.Windows.Forms.TextBox txtfx;
        private System.Windows.Forms.Label MNR;
        private System.Windows.Forms.Button btnregresar;
    }
}