using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_ALGEBRA_1
{
    public partial class Form1 : Form
    {
        int n = 3; 

        public Form1()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbDimension.Items.Add("2x2");
            cmbDimension.Items.Add("3x3");
            cmbDimension.SelectedIndex = 1;
            ConfigurarDGV(dgvA);
            ConfigurarDGV(dgvB);
            ConfigurarDGV(dgvC);
        }

        private void ConfigurarDGV(DataGridView dgv)
        {
         
            dgv.Columns.Clear();
            dgv.Rows.Clear();

        
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

           
            for (int j = 0; j < n; j++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.HeaderText = "";
                col.Name = $"col{j}";
                dgv.Columns.Add(col);
            }

           
            for (int i = 0; i < n; i++)
            {
                dgv.Rows.Add(); 
            }

       
            if (dgv.Rows.Count >= n && dgv.Columns.Count >= n)
            {
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        dgv.Rows[i].Cells[j].Value = 0d;
            }
        }

        private double[,] LeerMatriz(DataGridView dgv)
        {
            double[,] M = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    string texto = dgv[j, i].Value?.ToString() ?? "0";
                    double.TryParse(texto, out M[i, j]);
                }
            return M;
        }

        private void MostrarMatriz(double[,] M)
        {
            dgvC.ColumnCount = n;
            dgvC.RowCount = n;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    dgvC.Rows[i].Cells[j].Value = M[i, j];
        }

        
        private void btnSumar_Click(object sender, EventArgs e)
        {
            var A = LeerMatriz(dgvA);
            var B = LeerMatriz(dgvB);
            var C = new double[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    C[i, j] = A[i, j] + B[i, j];

            MostrarMatriz(C);
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            var A = LeerMatriz(dgvA);
            var B = LeerMatriz(dgvB);
            var C = new double[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    C[i, j] = A[i, j] - B[i, j];

            MostrarMatriz(C);
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            var A = LeerMatriz(dgvA);
            var B = LeerMatriz(dgvB);
            var C = new double[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    for (int k = 0; k < n; k++)
                        C[i, j] += A[i, k] * B[k, j];

            MostrarMatriz(C);
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            var A = LeerMatriz(dgvA);
            var B = LeerMatriz(dgvB);
            var C = new double[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    if (B[i, j] == 0)
                        C[i, j] = 0;
                    else
                        C[i, j] = A[i, j] / B[i, j];
                }

            MostrarMatriz(C);
        }

        
        private void cmbDimension_SelectedIndexChanged(object sender, EventArgs e)
        {
            n = cmbDimension.SelectedIndex == 0 ? 2 : 3;
            ConfigurarDGV(dgvA);
            ConfigurarDGV(dgvB);
            ConfigurarDGV(dgvC);
        }

       
        private void btnGraficar_Click(object sender, EventArgs e)
        {
            using (Graphics g = panelGrafico.CreateGraphics())
            {
                g.Clear(Color.White);

                Pen ejes = new Pen(Color.Gray, 1);
                Pen vectorA = new Pen(Color.Blue, 2);
                Pen vectorB = new Pen(Color.Red, 2);

                int w = panelGrafico.Width;
                int h = panelGrafico.Height;
                int ox = w / 2;
                int oy = h / 2;

               
                g.DrawLine(ejes, 0, oy, w, oy);
                g.DrawLine(ejes, ox, 0, ox, h);

                var A = LeerMatriz(dgvA);
                var B = LeerMatriz(dgvB);

                if (n == 2)
                {
                   
                    g.DrawLine(vectorA, ox, oy, ox + (float)A[0, 0] * 25, oy - (float)A[1, 0] * 25);
                    g.DrawLine(vectorB, ox, oy, ox + (float)B[0, 0] * 25, oy - (float)B[1, 0] * 25);
                }
                else
                {
                   
                    g.DrawString("Proyección 3D (X,Y,Z)", new Font("Arial", 9), Brushes.Black, 5, 5);

                    float PX(double x, double y, double z) => ox + (float)(x * 20 + z * 10);
                    float PY(double x, double y, double z) => oy - (float)(y * 20 - z * 10);

                    g.DrawLine(vectorA, ox, oy,
                        PX(A[0, 0], A[1, 0], A[2, 0]),
                        PY(A[0, 0], A[1, 0], A[2, 0]));

                    g.DrawLine(vectorB, ox, oy,
                        PX(B[0, 0], B[1, 0], B[2, 0]),
                        PY(B[0, 0], B[1, 0], B[2, 0]));
                }
            }
        }
    }
}