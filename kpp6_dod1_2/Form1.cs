using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kpp6_dod1_2
{
    public partial class Form1 : Form
    {
        int N = 1; // розмірність системи
        int i = 0;
        int j = 0;
        int Change;
        double[,] A = new double[6, 6]; // матриця А
        double[,] A_copy = new double[6, 6]; // копія матриці А для методу Гауса
        double[] B = new double[6]; // вектор правої частини СЛАР
        double[] B_copy = new double[6]; // копія вектора B для методу Гауса
        double[] X = new double[6]; // вектор розв'язку СЛАР

        public Form1()
        {
            InitializeComponent();
        }

        private void Decomp(int N, ref int Change)
        {
            int i, j, k;
            double R;
            Change = 1;

            double max = Math.Abs(A[1, 1]);
            int maxRow = 1;

            for (i = 2; i <= N; i++)
            {
                if (Math.Abs(A[i, 1]) > max)
                {
                    max = Math.Abs(A[i, 1]);
                    maxRow = i;
                }
            }

            if (maxRow != 1)
            {
                Change = maxRow;
                for (j = 1; j <= N; j++)
                {
                    double temp = A[1, j];
                    A[1, j] = A[maxRow, j];
                    A[maxRow, j] = temp;
                }
            }

            for (i = 2; i <= N; i++)
            {
                A[1, i] = A[1, i] / A[1, 1];
            }

            for (i = 2; i <= N; i++)
            {
 
                for (k = i; k <= N; k++)
                {
                    R = 0;
                    for (j = 1; j < i; j++)
                    {
                        R += A[k, j] * A[j, i];
                    }
                    A[k, i] = A[k, i] - R;
                }

                for (k = i + 1; k <= N; k++)
                {
                    R = 0;
                    for (j = 1; j < i; j++)
                    {
                        R += A[i, j] * A[j, k];
                    }
                    A[i, k] = (A[i, k] - R) / A[i, i];
                }
            }

            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    C_matrix_dgv.Rows[i].Cells[j].Value = A[i + 1, j + 1].ToString("F4");
                }
        }

        private void Solve(int Change, int N)
        {
            int i, j;
            double R;

            if (Change != 1)
            {
                double temp = B[1];
                B[1] = B[Change];
                B[Change] = temp;
            }

            B[1] = B[1] / A[1, 1];

            for (i = 2; i <= N; i++)
            {
                R = 0;
                for (j = 1; j < i; j++)
                {
                    R += A[i, j] * B[j];
                }
                B[i] = (B[i] - R) / A[i, i];
            }

            X[N] = B[N];

            for (i = N - 1; i >= 1; i--)
            {
                R = 0;
                for (j = i + 1; j <= N; j++)
                {
                    R += A[i, j] * X[j];
                }
                X[i] = B[i] - R;
            }
        }

        private void GaussMethod(int N)
        {
            int i, j, k;
            double max, temp;
            int maxRow;

            for (i = 1; i <= N; i++)
            {
                B_copy[i] = B[i];
                for (j = 1; j <= N; j++)
                {
                    A_copy[i, j] = A[i, j];
                }
            }

            for (k = 1; k <= N - 1; k++)
            {

                max = Math.Abs(A_copy[k, k]);
                maxRow = k;

                for (i = k + 1; i <= N; i++)
                {
                    if (Math.Abs(A_copy[i, k]) > max)
                    {
                        max = Math.Abs(A_copy[i, k]);
                        maxRow = i;
                    }
                }

                if (maxRow != k)
                {
                    for (j = k; j <= N; j++)
                    {
                        temp = A_copy[k, j];
                        A_copy[k, j] = A_copy[maxRow, j];
                        A_copy[maxRow, j] = temp;
                    }
                    temp = B_copy[k];
                    B_copy[k] = B_copy[maxRow];
                    B_copy[maxRow] = temp;
                }

                if (Math.Abs(A_copy[k, k]) < 1e-10)
                {
                    MessageBox.Show("Матриця вироджена");
                    return;
                }

                for (i = k + 1; i <= N; i++)
                {
                    double factor = A_copy[i, k] / A_copy[k, k];
                    for (j = k; j <= N; j++)
                    {
                        A_copy[i, j] = A_copy[i, j] - factor * A_copy[k, j];
                    }
                    B_copy[i] = B_copy[i] - factor * B_copy[k];
                }
            }

            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    C_matrix_dgv.Rows[i].Cells[j].Value = A_copy[i + 1, j + 1].ToString("F4");
                }

            X[N] = B_copy[N] / A_copy[N, N];

            for (i = N - 1; i >= 1; i--)
            {
                double sum = 0;
                for (j = i + 1; j <= N; j++)
                {
                    sum += A_copy[i, j] * X[j];
                }
                X[i] = (B_copy[i] - sum) / A_copy[i, i];
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            X_vector_dgv.ReadOnly = true; // заборона введення даних у стовпець розв'язків
            C_matrix_dgv.ReadOnly = true; // заборона введення даних у матрицю C

            // Заборона додавати рядки у гріди матриці А та векторів В та Х.
            A_matrix_dgv.AllowUserToAddRows = false;
            B_vector_dgv.AllowUserToAddRows = false;
            X_vector_dgv.AllowUserToAddRows = false;
            C_matrix_dgv.AllowUserToAddRows = false;

            A_matrix_dgv.ColumnCount = 1;
            A_matrix_dgv.RowCount = 1;
            X_vector_dgv.ColumnCount = 1;
            X_vector_dgv.RowCount = 1;
            B_vector_dgv.ColumnCount = 1;
            B_vector_dgv.RowCount = 1;
            C_matrix_dgv.ColumnCount = 1;
            C_matrix_dgv.RowCount = 1;

            comboBox1.Items.Add("Метод LU-перетворення");
            comboBox1.Items.Add("Метод Гауса");
            comboBox1.SelectedIndex = 0;
        }

        private void NUD_rozmir_ValueChanged(object sender, EventArgs e)
        {
            N = Convert.ToInt16(NUD_rozmir.Value);
            A_matrix_dgv.RowCount = N;
            A_matrix_dgv.ColumnCount = N;
            X_vector_dgv.RowCount = N;
            B_vector_dgv.RowCount = N;
            C_matrix_dgv.RowCount = N;
            C_matrix_dgv.ColumnCount = N;
        }

        private void BСreateGrid_Click(object sender, EventArgs e)
        {
            bool exc_A = false;
            bool exc_B = false;

            // Зчитування матриці A
            for (i = 1; i <= N; i++)
                for (j = 1; j <= N; j++)
                {
                    try
                    {
                        if (A_matrix_dgv[j - 1, i - 1].Value == null ||
                            string.IsNullOrWhiteSpace(A_matrix_dgv[j - 1, i - 1].Value.ToString()))
                        {
                            A_matrix_dgv[j - 1, i - 1].Style.ForeColor = Color.Red;
                            exc_A = true;
                        }
                        else
                        {
                            A[i, j] = Convert.ToDouble(A_matrix_dgv[j - 1, i - 1].Value);
                        }
                    }
                    catch
                    {
                        A_matrix_dgv[j - 1, i - 1].Style.ForeColor = Color.Red;
                        exc_A = true;
                    }
                }

            // Зчитування вектора B
            for (j = 0; j < N; j++)
            {
                try
                {
                    if (B_vector_dgv[0, j].Value == null ||
                        string.IsNullOrWhiteSpace(B_vector_dgv[0, j].Value.ToString()))
                    {
                        B_vector_dgv[0, j].Style.ForeColor = Color.Red;
                        exc_B = true;
                    }
                    else
                    {
                        B[j + 1] = Convert.ToDouble(B_vector_dgv[0, j].Value);
                    }
                }
                catch
                {
                    B_vector_dgv[0, j].Style.ForeColor = Color.Red;
                    exc_B = true;
                }
            }

            if (exc_A || exc_B)
            {
                MessageBox.Show("Помилка введення!");
                return;
            }
            if (comboBox1.SelectedIndex == 0)
            {
                Decomp(N, ref Change);
                Solve(Change, N);
                MessageBox.Show("Розв'язок знайдено методом LU-перетворення");
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                GaussMethod(N);
                MessageBox.Show("Розв'язок знайдено методом Гауса");
            }
            for (i = 0; i < N; i++)
                X_vector_dgv[0, i].Value = X[i + 1].ToString("F4");
        }

        private void BClear_Click(object sender, EventArgs e)
        {
            for (i = 0; i < N; i++)
                for (j = 0; j < N; j++)
                {
                    A_matrix_dgv[j, i].Value = "";
                    A_matrix_dgv[j, i].Style.ForeColor = Color.Black;
                    C_matrix_dgv[j, i].Value = "";
                }
            for (j = 0; j < N; j++)
            {
                B_vector_dgv[0, j].Value = "";
                B_vector_dgv[0, j].Style.ForeColor = Color.Black;
                X_vector_dgv[0, j].Value = "";
            }
        }

        private void BClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void A_matrix_dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                A_matrix_dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = Color.Black;
        }

        private void B_vector_dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                B_vector_dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = Color.Black;
        }
    }
}
