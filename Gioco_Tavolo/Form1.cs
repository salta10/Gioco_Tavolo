using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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
            }
               
         
        }
      
            int indice1, indice2;
            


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

        private void btn_indieto2_Click(object sender, EventArgs e)
        {
            indice2--;
            // Se va prima della prima, torna all'ultima
            if (indice2 < 0)
                indice2 = imageList1.Images.Count - 1;

            pictureBox3.Image = imageList1.Images[indice2];
        }
    }
    }

    

