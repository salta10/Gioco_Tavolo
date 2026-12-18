using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gioco_Tavolo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            if (imageList1.Images.Count > 0)
            {
                pictureBox2.Image = imageList1.Images[indice1];
                pictureBox3.Image = imageList1.Images[indice2];

                // Nascondi Player 3 e Player 4 all'avvio
                label3.Visible = false;
                pictureBox4.Visible = false;
                btn_indietro3.Visible = false;
                btn_avanti3.Visible = false;

                label4.Visible = false;
                pictureBox5.Visible = false;
                btn_indietro4.Visible = false;
                btn_avanti4.Visible = false;
            }
        }
               
         
        }
      
        int indice1, indice2;
        int numeroPlayer = 1;


        private void btn_avanti_Click(object sender, EventArgs e)
        {
                indice1++;
                // Se arriva alla fine, ricomincia dalla prima
                if (indice1 >= imageList1.Images.Count)
                    indice1 = 0;

                pictureBox2.Image = imageList1.Images[indice1];
                


        }

        private void btn_indietro_Click(object sender, EventArgs e)
            {
                indice1--;
                // Se va prima della prima, torna all'ultima
                if (indice1 < 0)
                    indice1 = imageList1.Images.Count - 1;

                pictureBox2.Image = imageList1.Images[indice1];
         

          
        }

        

        private void btn_avanti2_Click(object sender, EventArgs e)
        {
            indice2++;
            // Se arriva alla fine, ricomincia dalla prima
            if (indice2 >= imageList1.Images.Count)
                indice2 = 0;

            pictureBox3.Image = imageList1.Images[indice2];
        }

            private void btn_indietro2_Click(object sender, EventArgs e)
        {
            indice2--;
            // Se va prima della prima, torna all'ultima
            if (indice2 < 0)
                indice2 = imageList1.Images.Count - 1;

            pictureBox3.Image = imageList1.Images[indice2];
        }

       

        private void button3_Click(object sender, EventArgs e)
        {
         
            if (numeroPlayer == 1)
            {
                numeroPlayer = 2;

                // Mostriamo tutti i controlli del Player 2
                label2.Visible = true;
                pictureBox3.Visible = true;
                btn_indietro2.Visible = true;
                btn_avanti2.Visible = true;

                // Assegniamo l'immagine alla pictureBox3
                if (imageList1.Images.Count > 0)
                {
                    // Se hai almeno 2 immagini usa indice2 (1), altrimenti indice 0
                    if (imageList1.Images.Count > indice2)
                        pictureBox3.Image = imageList1.Images[indice2];
                    else
                        pictureBox3.Image = imageList1.Images[0];
                }

                // Disabilitiamo il pulsante perché si è raggiunto il massimo di 2
                button3.Enabled = false;
                button3.Text = "Max player raggiunti";
            }
            else
            {
                MessageBox.Show("Puoi aggiungere al massimo 2 giocatori!");
            }
        }
        

    
    }
    }

    

