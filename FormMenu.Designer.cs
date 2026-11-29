namespace GestionHotelera
{
    partial class FormMenu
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
            this.buttonverHabitacion = new System.Windows.Forms.Button();
            this.buttonReservar = new System.Windows.Forms.Button();
            this.buttonPagar = new System.Windows.Forms.Button();
            this.buttonCalificar = new System.Windows.Forms.Button();
            this.buttonSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonverHabitacion
            // 
            this.buttonverHabitacion.Location = new System.Drawing.Point(490, 77);
            this.buttonverHabitacion.Name = "buttonverHabitacion";
            this.buttonverHabitacion.Size = new System.Drawing.Size(166, 39);
            this.buttonverHabitacion.TabIndex = 0;
            this.buttonverHabitacion.Text = "Ver Habitaciones";
            this.buttonverHabitacion.UseVisualStyleBackColor = true;
            this.buttonverHabitacion.Click += new System.EventHandler(this.buttonverHabitacion_Click);
            // 
            // buttonReservar
            // 
            this.buttonReservar.Location = new System.Drawing.Point(490, 122);
            this.buttonReservar.Name = "buttonReservar";
            this.buttonReservar.Size = new System.Drawing.Size(166, 39);
            this.buttonReservar.TabIndex = 1;
            this.buttonReservar.Text = "Reservar";
            this.buttonReservar.UseVisualStyleBackColor = true;
            // 
            // buttonPagar
            // 
            this.buttonPagar.Location = new System.Drawing.Point(490, 167);
            this.buttonPagar.Name = "buttonPagar";
            this.buttonPagar.Size = new System.Drawing.Size(166, 39);
            this.buttonPagar.TabIndex = 2;
            this.buttonPagar.Text = "Pagar";
            this.buttonPagar.UseVisualStyleBackColor = true;
            // 
            // buttonCalificar
            // 
            this.buttonCalificar.Location = new System.Drawing.Point(490, 212);
            this.buttonCalificar.Name = "buttonCalificar";
            this.buttonCalificar.Size = new System.Drawing.Size(166, 39);
            this.buttonCalificar.TabIndex = 3;
            this.buttonCalificar.Text = "Calificar";
            this.buttonCalificar.UseVisualStyleBackColor = true;
            // 
            // buttonSalir
            // 
            this.buttonSalir.Location = new System.Drawing.Point(490, 257);
            this.buttonSalir.Name = "buttonSalir";
            this.buttonSalir.Size = new System.Drawing.Size(166, 39);
            this.buttonSalir.TabIndex = 4;
            this.buttonSalir.Text = "Salir";
            this.buttonSalir.UseVisualStyleBackColor = true;
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonSalir);
            this.Controls.Add(this.buttonCalificar);
            this.Controls.Add(this.buttonPagar);
            this.Controls.Add(this.buttonReservar);
            this.Controls.Add(this.buttonverHabitacion);
            this.Name = "FormMenu";
            this.Text = "FormMenu";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonverHabitacion;
        private System.Windows.Forms.Button buttonReservar;
        private System.Windows.Forms.Button buttonPagar;
        private System.Windows.Forms.Button buttonCalificar;
        private System.Windows.Forms.Button buttonSalir;
    }
}