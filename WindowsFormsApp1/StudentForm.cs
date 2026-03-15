using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class StudentForm : Form
    {
        private DB_SinhVienDataSet _dataSet;
        private DB_SinhVienDataSetTableAdapters.SVienTableAdapter _adapter;
        public StudentForm()
        {
            InitializeComponent();
            Load += StudentForm_Load;
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            try
            {
                _dataSet = new DB_SinhVienDataSet();
                _adapter = new DB_SinhVienDataSetTableAdapters.SVienTableAdapter();

                // Fill dataset from database
                _adapter.Fill(_dataSet.SVien);

                // Map DataPropertyName for existing columns (ensure correct binding)
                if (dataGridViewStudents.Columns.Contains("colStudentId"))
                    dataGridViewStudents.Columns["colStudentId"].DataPropertyName = "msv";
                if (dataGridViewStudents.Columns.Contains("colFullName"))
                    dataGridViewStudents.Columns["colFullName"].DataPropertyName = "name";
                if (dataGridViewStudents.Columns.Contains("colGender"))
                    dataGridViewStudents.Columns["colGender"].DataPropertyName = "gender";
                if (dataGridViewStudents.Columns.Contains("colDob"))
                    dataGridViewStudents.Columns["colDob"].DataPropertyName = "birth";
                if (dataGridViewStudents.Columns.Contains("colClass"))
                    dataGridViewStudents.Columns["colClass"].DataPropertyName = "class";

                dataGridViewStudents.AutoGenerateColumns = false;
                dataGridViewStudents.DataSource = _dataSet.SVien;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể load dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}