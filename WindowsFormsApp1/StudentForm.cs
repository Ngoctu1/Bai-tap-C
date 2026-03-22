using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class StudentForm : Form
    {
        private DB_SinhVienDataSet _dataSet;
        private DB_SinhVienDataSetTableAdapters.SVienTableAdapter _adapter;
        public StudentForm()
        {
            

            
            

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            InitializeComponent();
            Load += StudentForm_Load;
            
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {
            try
            {
                _dataSet = new DB_SinhVienDataSet();
                _adapter = new DB_SinhVienDataSetTableAdapters.SVienTableAdapter();

                // Fill Class table first (lookup) then students
                var classAdapter = new DB_SinhVienDataSetTableAdapters.ClassTableAdapter();
                classAdapter.Fill(_dataSet.Class);
                // bind comboBoxClass on left panel to Class lookup
                comboBoxClass.DisplayMember = "classname";
                comboBoxClass.ValueMember = "id";
                comboBoxClass.DataSource = _dataSet.Class;

                // Disable constraint enforcement while filling students if DB may contain
                // rows that temporarily violate the typed DataSet constraints
                _dataSet.EnforceConstraints = false;
                // Fill students dataset
                _adapter.Fill(_dataSet.SVien);

                // Try to enable constraints after fill to detect issues
                try
                {
                    _dataSet.EnforceConstraints = true;
                }
                catch (System.Data.ConstraintException cex)
                {
                    // Keep constraints disabled to allow viewing data, and inform user
                    _dataSet.EnforceConstraints = false;
                    MessageBox.Show("Dữ liệu trong database vi phạm ràng buộc schema của ứng dụng:\n" + cex.Message,
                        "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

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
                {
                    // Replace the existing text column with a ComboBox column so the grid
                    // displays the classname from the Class table while storing classid.
                    int idx = dataGridViewStudents.Columns["colClass"].Index;
                    var combo = new DataGridViewComboBoxColumn();
                    combo.Name = "colClass";
                    combo.HeaderText = dataGridViewStudents.Columns["colClass"].HeaderText;
                    combo.DataPropertyName = "classid";
                    combo.DataSource = _dataSet.Class;
                    combo.ValueMember = "id";
                    combo.DisplayMember = "classname";
                    combo.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    // remove old column and insert combo at same position
                    dataGridViewStudents.Columns.RemoveAt(idx);
                    dataGridViewStudents.Columns.Insert(idx, combo);
                }

                
                dataGridViewStudents.CellFormatting += DataGridViewStudents_CellFormatting;

                dataGridViewStudents.AutoGenerateColumns = false;
                dataGridViewStudents.DataSource = _dataSet.SVien;

                // wire up events for selection and add button
                dataGridViewStudents.SelectionChanged += DataGridViewStudents_SelectionChanged;
                this.button1.Click += Button1_Click; // Thêm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể load dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow == null) return;
            var drv = dataGridViewStudents.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            textBoxStudentId.Text = drv["msv"]?.ToString() ?? string.Empty;
            textBoxFullName.Text = drv["name"]?.ToString() ?? string.Empty;
            try { dateTimePickerDob.Value = drv["birth"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(drv["birth"]); } catch { dateTimePickerDob.Value = DateTime.Today; }
            // set gender combobox: treat 1 as Nam
            var g = drv["gender"]?.ToString() ?? string.Empty;
            comboBoxGender.SelectedIndex = (g == "1" || g.Equals("Nam", StringComparison.OrdinalIgnoreCase)) ? 0 : 1;
            if (drv["classid"] != DBNull.Value)
                comboBoxClass.SelectedValue = Convert.ToInt32(drv["classid"]);
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                // read values from left panel
                var msv = textBoxStudentId.Text.Trim();
                var name = textBoxFullName.Text.Trim();
                byte gender = (byte)(comboBoxGender.SelectedIndex == 0 ? 1 : 0);
                var birth = dateTimePickerDob.Value;
                int classId = (comboBoxClass.SelectedValue != null) ? Convert.ToInt32(comboBoxClass.SelectedValue) : 0;

                // validate
                if (string.IsNullOrEmpty(msv) || string.IsNullOrEmpty(name) || classId == 0)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Mã SV, Họ tên và chọn lớp.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // insert into database via table adapter (typed signature expects DateTime and int)
                _adapter.Insert(msv, name, gender, birth, classId);
                // refresh dataset
                _dataSet.SVien.Clear();
                _adapter.Fill(_dataSet.SVien);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewStudents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                var grid = sender as DataGridView;
                if (grid == null) return;

                if (grid.Columns[e.ColumnIndex].Name == "colGender")
                {
                    if (e.Value == null || e.Value == DBNull.Value)
                    {
                        e.Value = string.Empty;
                        e.FormattingApplied = true;
                        return;
                    }
                    // handle numeric and boolean values
                    var val = e.Value;
                    int numeric;
                    if (val is int || val is long || val is short || val is byte || val is decimal)
                    {
                        numeric = Convert.ToInt32(val);
                        e.Value = (numeric == 1) ? "Nam" : "Nữ";
                        e.FormattingApplied = true;
                        return;
                    }
                    if (val is bool)
                    {
                        e.Value = ((bool)val) ? "Nam" : "Nữ";
                        e.FormattingApplied = true;
                        return;
                    }

                    var raw = e.Value.ToString();
                    if (raw == "1" || raw.Equals("Nam", StringComparison.OrdinalIgnoreCase))
                    {
                        e.Value = "Nam";
                        e.FormattingApplied = true;
                        return;
                    }
                    if (raw == "0" || raw.Equals("Nu", StringComparison.OrdinalIgnoreCase) || raw.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                    {
                        e.Value = "Nữ";
                        e.FormattingApplied = true;
                        return;
                    }

                    // fallback: map common letter codes
                    if (raw.Equals("M", StringComparison.OrdinalIgnoreCase))
                    {
                        e.Value = "Nam";
                        e.FormattingApplied = true;
                        return;
                    }
                    if (raw.Equals("F", StringComparison.OrdinalIgnoreCase))
                    {
                        e.Value = "Nữ";
                        e.FormattingApplied = true;
                        return;
                    }
                }
            }
            catch
            {
                // ignore formatting errors
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            ClassForm main = new ClassForm();
            main.ShowDialog();
            this.Close();
        }
    }
}