using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vektorrechner
{
    public partial class Form1 : Form
    {
        private List<Vektor> Vektoren=new List<Vektor>();
        private Vektor vektor1=new Vektor(0,0,0);
        private Vektor vektor2 = new Vektor(0, 0, 0);
        private Vektor vektorRes = new Vektor(0, 0, 0);

        internal Vektor Vektor1
        {
            get
            {
                vektor1.X = Convert.ToDouble(this.textBoxXV1.Text);
                vektor1.Y = Convert.ToDouble(this.textBoxYV1.Text);
                vektor1.Z = Convert.ToDouble(this.textBoxZV1.Text);

                return vektor1;
            }
            set
            {
                vektor1 = value;
            }
        }
        internal Vektor Vektor2
        {
            get
            {
                vektor2.X = Convert.ToDouble(this.textBoxXV2.Text);
                vektor2.Y = Convert.ToDouble(this.textBoxYV2.Text);
                vektor2.Z = Convert.ToDouble(this.textBoxZV2.Text);

                return vektor2;
            }
            set => vektor2 = value;
        }
        internal Vektor VektorRes
        {
            get => vektorRes;
            set
            {
                vektorRes = value;
                textBoxXVErg.Text=value.X.ToString();
                textBoxYVErg.Text=value.Y.ToString();
                textBoxZVErg.Text=value.Z.ToString();
            }
        }

       
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLaengeBerechnenV1_Click(object sender, EventArgs e)
        {
           textBoxLaengeV1.Text= Vektor.GetLength(Vektor1).ToString();
        }

        private void buttonLaengeBerechnenV2_Click(object sender, EventArgs e)
        {
            textBoxLaengeV2.Text = Vektor.GetLength(Vektor2).ToString();
        }

        private void buttonLaengeBerechnenVErg_Click(object sender, EventArgs e)
        {
            textBoxLaengeVErg.Text = Vektor.GetLength(VektorRes).ToString();
        }



        private void buttonGetAngel_Click(object sender, EventArgs e)
        {
           textBoxAngle.Text=Vektor.GetAngle(Vektor1,Vektor2).ToString();
        }

        private void buttonAddieren_Click(object sender, EventArgs e)
        {
           VektorRes = Vektor1 + Vektor2;
        }

        private void buttonScalarProduct_Click(object sender, EventArgs e)
        {
            textBoxScalarProduct.Text= 
                Vektor.GetScalarProduct(Vektor1,Vektor2).ToString();
        }

        
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxXV1.Text = string.Empty;
            textBoxYV1.Text = string.Empty;
            textBoxZV1.Text = string.Empty;

            textBoxXV2.Text = string.Empty;
            textBoxYV2.Text = string.Empty;
            textBoxZV2.Text = string.Empty;

            textBoxXVErg.Text = string.Empty;
            textBoxYVErg.Text = string.Empty;
            textBoxZVErg.Text = string.Empty;

            textBoxXV1.Text = string.Empty;
            textBoxYV1.Text = string.Empty;
            textBoxZV1.Text = string.Empty;

            textBoxLaengeV1.Text = string.Empty;
            textBoxLaengeV2.Text = string.Empty;
            textBoxLaengeVErg.Text = string.Empty;

            textBoxAngle.Text = string.Empty;
            textBoxScalarProduct.Text = string.Empty;
        }
    }
}
