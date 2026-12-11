
using System;
using System.Windows.Forms;
using SchoolApp.Data;
using SchoolApp.Business;

namespace SchoolApp.UI
{
    public partial class Form1 : Form
    {
        GradeService service = new GradeService();

        int selectedGradeId = 0;

        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnAverage.Click += btnAverage_Click;
            dgvGrades.CellClick += dgvGrades_CellClick;

            LoadData();
        }

       
        private void LoadData()
        {
            try
            {
                cmbStudent.DataSource = service.GetStudents();
                cmbStudent.DisplayMember = "FullName";
                cmbStudent.ValueMember = "StudentId";
                cmbStudent.SelectedIndex = -1;

                cmbCourse.DataSource = service.GetCourses();
                cmbCourse.DisplayMember = "CourseName";
                cmbCourse.ValueMember = "CourseId";
                cmbCourse.SelectedIndex = -1;

                dgvGrades.DataSource = null;
                dgvGrades.DataSource = service.GetAllWithDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStudent.SelectedIndex == -1 ||
                    cmbCourse.SelectedIndex == -1)
                {
                    MessageBox.Show("Telebe ve fen secin!");
                    return;
                }

                int score;

                if (!int.TryParse(txtScore.Text, out score))
                {
                    MessageBox.Show("Duzgun qiymet daxil edin!");
                    return;
                }

                Grade grade = new Grade();

                grade.StudentId = Convert.ToInt32(cmbStudent.SelectedValue);
                grade.CourseId = Convert.ToInt32(cmbCourse.SelectedValue);
                grade.Score = score;

                service.AddGrade(grade);

                MessageBox.Show("Qiymet ugurla elave edildi!");

                LoadData();

                txtScore.Clear();
                selectedGradeId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

     
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedGradeId == 0)
                {
                    MessageBox.Show("Evvelce cedvelden qiymet secin!");
                    return;
                }

                if (cmbStudent.SelectedIndex == -1 ||
                    cmbCourse.SelectedIndex == -1)
                {
                    MessageBox.Show("Telebe ve fen secin!");
                    return;
                }

                int score;

                if (!int.TryParse(txtScore.Text, out score))
                {
                    MessageBox.Show("Duzgun qiymet daxil edin!");
                    return;
                }

                Grade grade = new Grade();

                grade.GradeId = selectedGradeId;
                grade.StudentId = Convert.ToInt32(cmbStudent.SelectedValue);
                grade.CourseId = Convert.ToInt32(cmbCourse.SelectedValue);
                grade.Score = score;

                service.UpdateGrade(grade);

                MessageBox.Show("Qiymet yenilendi!");

                LoadData();

                txtScore.Clear();
                selectedGradeId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedGradeId == 0)
                {
                    MessageBox.Show("Evvelce cedvelden qiymet secin!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bu qiymeti silmek isteyirsiniz?",
                    "Silme",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    service.DeleteGrade(selectedGradeId);

                    MessageBox.Show("Qiymet silindi!");

                    LoadData();

                    txtScore.Clear();
                    selectedGradeId = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

     
        private void btnAverage_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStudent.SelectedIndex == -1)
                {
                    MessageBox.Show("Telebe secin!");
                    return;
                }

                int studentId =
                    Convert.ToInt32(cmbStudent.SelectedValue);

                decimal? average =
                    service.GetAverageByStudent(studentId);

                if (average == null)
                {
                    lblAverage.Text = "Orta bal: Qiymet yoxdur";
                }
                else
                {
                    lblAverage.Text =
                        "Orta bal: " + average.Value.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        private void dgvGrades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Grade grade =
                    dgvGrades.Rows[e.RowIndex].DataBoundItem as Grade;

                if (grade != null)
                {
                    selectedGradeId = grade.GradeId;

                    cmbStudent.SelectedValue = grade.StudentId;
                    cmbCourse.SelectedValue = grade.CourseId;

                    txtScore.Text = grade.Score.ToString();
                }
            }
        }
    }
}
