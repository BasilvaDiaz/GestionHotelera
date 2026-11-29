using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionHotelera
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void buttonverHabitacion_Click(object sender, EventArgs e)
        {
            FormHabitaciones habitaciones = new FormHabitaciones();
            habitaciones.ShowDialog();
        }
    }
}
