namespace GestionHotelera
{
    partial class FormReserva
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
            this.comboBoxHabitaciones = new System.Windows.Forms.ComboBox();
            this.dateTimePickerEntrada = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerSalida = new System.Windows.Forms.DateTimePicker();
            this.buttonReservare = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // comboBoxHabitaciones
            // 
            this.comboBoxHabitaciones.FormattingEnabled = true;
            this.comboBoxHabitaciones.Location = new System.Drawing.Point(84, 78);
            this.comboBoxHabitaciones.Name = "comboBoxHabitaciones";
            this.comboBoxHabitaciones.Size = new System.Drawing.Size(121, 28);
            this.comboBoxHabitaciones.TabIndex = 0;
            // 
            // dateTimePickerEntrada
            // 
            this.dateTimePickerEntrada.Location = new System.Drawing.Point(84, 125);
            this.dateTimePickerEntrada.Name = "dateTimePickerEntrada";
            this.dateTimePickerEntrada.Size = new System.Drawing.Size(200, 26);
            this.dateTimePickerEntrada.TabIndex = 1;
            // 
            // dateTimePickerSalida
            // 
            this.dateTimePickerSalida.Location = new System.Drawing.Point(290, 125);
            this.dateTimePickerSalida.Name = "dateTimePickerSalida";
            this.dateTimePickerSalida.Size = new System.Drawing.Size(200, 26);
            this.dateTimePickerSalida.TabIndex = 2;
            // 
            // buttonReservare
            // 
            this.buttonReservare.Location = new System.Drawing.Point(525, 125);
            this.buttonReservare.Name = "buttonReservare";
            this.buttonReservare.Size = new System.Drawing.Size(116, 26);
            this.buttonReservare.TabIndex = 3;
            this.buttonReservare.Text = "Reservar";
            this.buttonReservare.UseVisualStyleBackColor = true;
            // 
            // FormReserva
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonReservare);
            this.Controls.Add(this.dateTimePickerSalida);
            this.Controls.Add(this.dateTimePickerEntrada);
            this.Controls.Add(this.comboBoxHabitaciones);
            this.Name = "FormReserva";
            this.Text = "FormReserva";
            this.Load += new System.EventHandler(this.FormReserva_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxHabitaciones;
        private System.Windows.Forms.DateTimePicker dateTimePickerEntrada;
        private System.Windows.Forms.DateTimePicker dateTimePickerSalida;
        private System.Windows.Forms.Button buttonReservare;
    }
}