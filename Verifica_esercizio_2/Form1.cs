using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Verifica_esercizio_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btnSpostaDx_Click(object sender, EventArgs e)
        {
            if (lst1.SelectedItem != null)
            {
                lst2.Items.Add(lst1.SelectedItem);
                lst1.Items.Remove(lst1.SelectedItem);
            }
            else
            {
                MessageBox.Show("Errore: nessun elemento selezionato.");
            }
        }
        public void SpostaElemento(ListBox lstSorgente, ListBox lstDestinazione)
        {
            if (lstSorgente.SelectedItem != null)
            {
                lstDestinazione.Items.Add(lstSorgente.SelectedItem);
                lstSorgente.Items.Remove(lstSorgente.SelectedItem);
            }
            else
            {
                MessageBox.Show("Errore: nessun elemento selezionato.");
            }
        }

        private void btnSpostaSx_Click(object sender, EventArgs e)
        {
            SpostaElemento(lst2, lst1);
        }
    }
}

