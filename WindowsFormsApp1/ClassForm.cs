using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ClassForm : Form
    {
        public ClassForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            
           
            
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            // wire up event for "Quản lý sinh viên" button
            this.btn_nextform.Click += Button3_Click;
            // wire up event for "Tìm" button
            this.button4.Click += Button4_Click;
        }

        private void ClassForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dB_SinhVienDataSet.Class' table. You can move, or remove it, as needed.
            this.classTableAdapter.Fill(this.dB_SinhVienDataSet.Class);

        }

        private void Button4_Click(object sender, EventArgs e)
        {
            try
            {
                var q = textBox3.Text?.Trim() ?? string.Empty;

                // ensure dataset is filled
                if (this.dB_SinhVienDataSet == null)
                    this.dB_SinhVienDataSet = new DB_SinhVienDataSet();
                this.classTableAdapter.Fill(this.dB_SinhVienDataSet.Class);

                if (string.IsNullOrEmpty(q))
                {
                    // reset filter
                    this.classBindingSource.DataSource = this.dB_SinhVienDataSet.Class;
                }
                else
                {
                    // escape single quotes for RowFilter
                    var esc = q.Replace("'", "''");
                    var dv = new DataView(this.dB_SinhVienDataSet.Class)
                    {
                        RowFilter = string.Format("classname LIKE '%{0}%'", esc)
                    };
                    this.classBindingSource.DataSource = dv;
                }

                this.dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm lớp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            // Open StudentForm. Hide this form while the student form is shown as a dialog.
            this.Hide();
            StudentForm main = new StudentForm();
            main.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var classname = textBox1.Text.Trim();
                var note = textBox2.Text.Trim();

                if (string.IsNullOrEmpty(classname))
                {
                    MessageBox.Show("Vui lòng nhập Mã lớp học.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (classname.Length > 10)
                {
                    MessageBox.Show("Mã lớp học không được vượt quá 10 ký tự.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // generate next id (max id + 1)
                int nextId = 1;
                if (this.dB_SinhVienDataSet != null && this.dB_SinhVienDataSet.Class != null && this.dB_SinhVienDataSet.Class.Count > 0)
                {
                    try
                    {
                        nextId = this.dB_SinhVienDataSet.Class.Max(r => r.id) + 1;
                    }
                    catch
                    {
                        nextId = 1;
                    }
                }

                // insert into database
                this.classTableAdapter.Insert(nextId, classname, string.IsNullOrEmpty(note) ? null : note);

                // refresh local dataset and grid
                this.classTableAdapter.Fill(this.dB_SinhVienDataSet.Class);

                MessageBox.Show("Thêm lớp học thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBox1.Clear();
                textBox2.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm lớp học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
