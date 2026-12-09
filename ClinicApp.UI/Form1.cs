using System;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IDoctorRepository _repo = new DoctorRepository();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSpecialties();
            LoadDoctors();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            LoadSpecialties();
            LoadDoctors();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void LoadSpecialties()
        {
            comboBox1.DataSource = _repo.GetSpecialties();
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "SpecialtyId";
        }

        private void LoadDoctors()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _repo.GetAll();

            if (dataGridView1.Columns["DoctorId"] != null) dataGridView1.Columns["DoctorId"].Visible = false;
            if (dataGridView1.Columns["SpecialtyId"] != null) dataGridView1.Columns["SpecialtyId"].Visible = false;
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.DataBoundItem is Doctor selected)
            {
                textBox1.Text = selected.FullName;
                textBox2.Text = selected.Fee.ToString();
                textBox3.Text = selected.Experience.ToString();
                comboBox1.SelectedValue = selected.SpecialtyId;
            }
        }

        private bool ValidateInputs(out decimal fee, out int experience)
        {
            fee = 0;
            experience = 0;

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Bütün xanaları doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(textBox2.Text.Trim(), out fee) || fee <= 0)
            {
                MessageBox.Show("Qonorar 0-dan böyük düzgün ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(textBox3.Text.Trim(), out experience) || experience < 0)
            {
                MessageBox.Show("Təcrübə 0 və ya müsbət tam ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal fee, out int experience)) return;

            try
            {
                Doctor doc = new Doctor
                {
                    FullName = textBox1.Text.Trim(),
                    Fee = fee,
                    Experience = experience,
                    SpecialtyId = (int)comboBox1.SelectedValue
                };

                _repo.Add(doc);
                MessageBox.Show("Həkim uğurla əlavə edildi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDoctors();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || !(dataGridView1.CurrentRow.DataBoundItem is Doctor selected))
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal fee, out int experience)) return;

            try
            {
                selected.FullName = textBox1.Text.Trim();
                selected.Fee = fee;
                selected.Experience = experience;
                selected.SpecialtyId = (int)comboBox1.SelectedValue;

                _repo.Update(selected);
                MessageBox.Show("Həkim məlumatları yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDoctors();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || !(dataGridView1.CurrentRow.DataBoundItem is Doctor selected))
            {
                MessageBox.Show("Silmək üçün cədvəldən həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult res = MessageBox.Show($"{selected.FullName} adlı həkimi silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(selected.DoctorId);
                    MessageBox.Show("Həkim siyahıdan silindi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDoctors();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}