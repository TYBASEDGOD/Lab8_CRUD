using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab8_CRUD
{
    public partial class Form1 : Form
    {
        // Если база на LocalDB, замени на: @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Integrated Security=True;"
        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=StudentDB;Integrated Security=True;";

        private DataTable studentsTable = new DataTable();
        private int selectedStudentId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitSearchBox();
            LoadStudents("Готово");
        }
        private void InitSearchBox()
        {
            Label labelSearch = new Label
            {
                AutoSize = true,
                Location = new Point(18, 16),
                Text = "Поиск по ФИО:"
            };

            TextBox textBoxSearch = new TextBox
            {
                Location = new Point(125, 12),
                Size = new Size(320, 23)
            };

            textBoxSearch.TextChanged += (s, args) =>
            {
                if (studentsTable == null || studentsTable.Columns.Count == 0)
                    return;

                string text = textBoxSearch.Text.Trim()
                    .Replace("'", "''").Replace("[", "[[]")
                    .Replace("%", "[%]").Replace("*", "[*]");

                studentsTable.DefaultView.RowFilter = string.IsNullOrEmpty(text)
                    ? string.Empty
                    : $"FullName LIKE '%{text}%'";

                labelStatus.Text = $"Показано: {studentsTable.DefaultView.Count} | Всего студентов: {studentsTable.Rows.Count}";
            };

            this.Controls.Add(labelSearch);
            this.Controls.Add(textBoxSearch);
        }
        // READ: загрузка всех студентов из БД и обновление счётчика в статус-баре
        private void LoadStudents(string statusMessage = "Готово", int? selectId = null)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sql = "SELECT Id, FullName, Age, GroupName, AverageGrade FROM Students ORDER BY Id";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
                    {
                        studentsTable = new DataTable();
                        adapter.Fill(studentsTable);
                    }
                }

                dataGridViewStudents.DataSource = studentsTable;
                ConfigureGridHeaders();

                if (selectId.HasValue)
                {
                    SelectRowById(selectId.Value);
                }
                else if (dataGridViewStudents.Rows.Count == 0)
                {
                    ClearFields();
                }

                UpdateStatusBar(statusMessage);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Ошибка при загрузке данных из БД:\n" + ex.Message,
                    "Ошибка БД",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                labelStatus.Text = "Ошибка подключения к БД";
            }
        }

        private void ConfigureGridHeaders()
        {
            if (dataGridViewStudents.Columns.Contains("Id"))
                dataGridViewStudents.Columns["Id"].HeaderText = "ID";
            if (dataGridViewStudents.Columns.Contains("FullName"))
                dataGridViewStudents.Columns["FullName"].HeaderText = "ФИО";
            if (dataGridViewStudents.Columns.Contains("Age"))
                dataGridViewStudents.Columns["Age"].HeaderText = "Возраст";
            if (dataGridViewStudents.Columns.Contains("GroupName"))
                dataGridViewStudents.Columns["GroupName"].HeaderText = "Группа";
            if (dataGridViewStudents.Columns.Contains("AverageGrade"))
            {
                dataGridViewStudents.Columns["AverageGrade"].HeaderText = "Средний балл";
                dataGridViewStudents.Columns["AverageGrade"].DefaultCellStyle.Format = "N2";
            }
        }

        private void UpdateStatusBar(string message)
        {
            int count = studentsTable != null ? studentsTable.Rows.Count : 0;
            labelStatus.Text = $"{message} | Всего студентов: {count}";
        }

        private void SelectRowById(int id)
        {
            foreach (DataGridViewRow row in dataGridViewStudents.Rows)
            {
                if (row.Cells["Id"].Value != null &&
                    Convert.ToInt32(row.Cells["Id"].Value) == id)
                {
                    dataGridViewStudents.ClearSelection();
                    row.Selected = true;
                    dataGridViewStudents.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите ФИО студента.", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxGroup.Text))
            {
                MessageBox.Show("Введите название учебной группы.", "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxGroup.Focus();
                return false;
            }

            return true;
        }

        private bool StudentExistsByName(string fullName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM Students WHERE FullName = @name";
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@name", fullName);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        private void dataGridViewStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow == null ||
                dataGridViewStudents.CurrentRow.Index < 0)
            {
                return;
            }

            DataGridViewRow row = dataGridViewStudents.CurrentRow;
            if (row.Cells["Id"].Value == null || row.Cells["Id"].Value == DBNull.Value)
                return;

            selectedStudentId = Convert.ToInt32(row.Cells["Id"].Value);
            textBoxName.Text = row.Cells["FullName"].Value.ToString();
            numericAge.Value = Math.Max(numericAge.Minimum,
                Math.Min(numericAge.Maximum, Convert.ToDecimal(row.Cells["Age"].Value)));
            textBoxGroup.Text = row.Cells["GroupName"].Value.ToString();
            numericGrade.Value = Math.Max(numericGrade.Minimum,
                Math.Min(numericGrade.Maximum, Convert.ToDecimal(row.Cells["AverageGrade"].Value)));
        }

        // CREATE: добавление нового студента
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            string fullName = textBoxName.Text.Trim();
            int age = (int)numericAge.Value;
            string groupName = textBoxGroup.Text.Trim();
            double averageGrade = (double)numericGrade.Value;

            try
            {
                if (StudentExistsByName(fullName))
                {
                    MessageBox.Show(
                        $"Студент с ФИО «{fullName}» уже существует в базе данных.",
                        "Проверка дубликата",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    UpdateStatusBar("Добавление отменено: найден дубликат ФИО");
                    return;
                }

                int newId;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"INSERT INTO Students (FullName, Age, GroupName, AverageGrade)
                                   VALUES (@name, @age, @group, @grade);
                                   SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", fullName);
                        command.Parameters.AddWithValue("@age", age);
                        command.Parameters.AddWithValue("@group", groupName);
                        command.Parameters.AddWithValue("@grade", averageGrade);

                        newId = Convert.ToInt32(command.ExecuteScalar());
                    }
                }

                LoadStudents("Студент успешно добавлен", newId);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ошибка при добавлении студента:\n" + ex.Message,
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE: редактирование выбранного студента
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("Выберите студента в таблице для редактирования.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"UPDATE Students
                                   SET FullName = @name,
                                       Age = @age,
                                       GroupName = @group,
                                       AverageGrade = @grade
                                   WHERE Id = @id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
                        command.Parameters.AddWithValue("@age", (int)numericAge.Value);
                        command.Parameters.AddWithValue("@group", textBoxGroup.Text.Trim());
                        command.Parameters.AddWithValue("@grade", (double)numericGrade.Value);
                        command.Parameters.AddWithValue("@id", selectedStudentId);

                        int affected = command.ExecuteNonQuery();
                        if (affected > 0)
                            LoadStudents("Данные студента обновлены", selectedStudentId);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ошибка при обновлении данных:\n" + ex.Message,
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DELETE: удаление выбранного студента с подтверждением
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("Выберите студента в таблице для удаления.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string studentName = textBoxName.Text.Trim();
            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить студента «{studentName}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Students WHERE Id = @id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", selectedStudentId);
                        command.ExecuteNonQuery();
                    }
                }

                selectedStudentId = -1;
                ClearFields();
                LoadStudents("Студент удалён");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ошибка при удалении студента:\n" + ex.Message,
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedStudentId = -1;
            textBoxName.Clear();
            textBoxGroup.Clear();
            numericAge.Value = numericAge.Minimum;
            numericGrade.Value = 0;
            dataGridViewStudents.ClearSelection();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            UpdateStatusBar("Поля очищены");
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            int? idToKeep = selectedStudentId != -1 ? (int?)selectedStudentId : null;
            LoadStudents("Изменения отменены, таблица перезагружена", idToKeep);
        }

        private void buttonExportCsv_Click(object sender, EventArgs e)
        {
            if (studentsTable == null || studentsTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Экспорт в CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                saveDialog.FileName = $"students_export_{DateTime.Now:yyyy-MM-dd}.csv";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("ID;ФИО;Возраст;Группа;Средний балл");

                    foreach (DataRow row in studentsTable.Rows)
                    {
                        string id = row["Id"].ToString();
                        string name = row["FullName"].ToString().Replace(";", ",");
                        string age = row["Age"].ToString();
                        string group = row["GroupName"].ToString().Replace(";", ",");
                        string grade = Convert.ToDouble(row["AverageGrade"]).ToString("F2");
                        sb.AppendLine($"{id};{name};{age};{group};{grade}");
                    }

                    File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                    UpdateStatusBar("Экспорт в CSV выполнен");
                    MessageBox.Show("Данные сохранены в файл:\n" + saveDialog.FileName,
                        "Экспорт в CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении CSV:\n" + ex.Message,
                        "Ошибка экспорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}