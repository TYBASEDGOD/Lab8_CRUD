using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab8_CRUD
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dataGridViewStudents;
        private GroupBox groupBoxEdit;
        private Label labelName;
        private TextBox textBoxName;
        private Label labelAge;
        private NumericUpDown numericAge;
        private Label labelGroup;
        private TextBox textBoxGroup;
        private Label labelGrade;
        private NumericUpDown numericGrade;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonClear;
        private Button buttonCancel;
        private Button buttonExportCsv;
        private Label labelStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewStudents = new DataGridView();
            this.groupBoxEdit = new GroupBox();
            this.labelName = new Label();
            this.textBoxName = new TextBox();
            this.labelAge = new Label();
            this.numericAge = new NumericUpDown();
            this.labelGroup = new Label();
            this.textBoxGroup = new TextBox();
            this.labelGrade = new Label();
            this.numericGrade = new NumericUpDown();
            this.buttonAdd = new Button();
            this.buttonUpdate = new Button();
            this.buttonDelete = new Button();
            this.buttonClear = new Button();
            this.buttonCancel = new Button();
            this.buttonExportCsv = new Button();
            this.labelStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).BeginInit();
            this.groupBoxEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericGrade)).BeginInit();
            this.SuspendLayout();

            // dataGridViewStudents
            this.dataGridViewStudents.AllowUserToAddRows = false;
            this.dataGridViewStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewStudents.Location = new Point(18, 46);
            this.dataGridViewStudents.Name = "dataGridViewStudents";
            this.dataGridViewStudents.ReadOnly = true;
            this.dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStudents.Size = new Size(948, 270);
            this.dataGridViewStudents.SelectionChanged += new EventHandler(this.dataGridViewStudents_SelectionChanged);

            // groupBoxEdit
            this.groupBoxEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.groupBoxEdit.Controls.Add(this.numericGrade);
            this.groupBoxEdit.Controls.Add(this.labelGrade);
            this.groupBoxEdit.Controls.Add(this.textBoxGroup);
            this.groupBoxEdit.Controls.Add(this.labelGroup);
            this.groupBoxEdit.Controls.Add(this.numericAge);
            this.groupBoxEdit.Controls.Add(this.labelAge);
            this.groupBoxEdit.Controls.Add(this.textBoxName);
            this.groupBoxEdit.Controls.Add(this.labelName);
            this.groupBoxEdit.Location = new Point(18, 328);
            this.groupBoxEdit.Name = "groupBoxEdit";
            this.groupBoxEdit.Size = new Size(948, 126);
            this.groupBoxEdit.TabStop = false;
            this.groupBoxEdit.Text = "Редактирование данных студента";

            // labelName
            this.labelName.AutoSize = true;
            this.labelName.Location = new Point(20, 32);
            this.labelName.Name = "labelName";
            this.labelName.Text = "ФИО:";

            // textBoxName
            this.textBoxName.Location = new Point(125, 28);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new Size(410, 23);

            // labelGroup
            this.labelGroup.AutoSize = true;
            this.labelGroup.Location = new Point(575, 32);
            this.labelGroup.Name = "labelGroup";
            this.labelGroup.Text = "Группа:";

            // textBoxGroup
            this.textBoxGroup.Location = new Point(685, 28);
            this.textBoxGroup.Name = "textBoxGroup";
            this.textBoxGroup.Size = new Size(240, 23);

            // labelAge
            this.labelAge.AutoSize = true;
            this.labelAge.Location = new Point(20, 76);
            this.labelAge.Name = "labelAge";
            this.labelAge.Text = "Возраст:";

            // numericAge
            this.numericAge.Location = new Point(125, 72);
            this.numericAge.Minimum = 15;
            this.numericAge.Maximum = 100;
            this.numericAge.Value = 18;
            this.numericAge.Name = "numericAge";
            this.numericAge.Size = new Size(140, 23);

            // labelGrade
            this.labelGrade.AutoSize = true;
            this.labelGrade.Location = new Point(575, 76);
            this.labelGrade.Name = "labelGrade";
            this.labelGrade.Text = "Средний балл:";

            // numericGrade
            this.numericGrade.DecimalPlaces = 2;
            this.numericGrade.Increment = 0.1M;
            this.numericGrade.Location = new Point(685, 72);
            this.numericGrade.Minimum = 0;
            this.numericGrade.Maximum = 5;
            this.numericGrade.Name = "numericGrade";
            this.numericGrade.Size = new Size(140, 23);

            // buttonAdd
            this.buttonAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonAdd.Location = new Point(18, 470);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new Size(148, 32);
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.Click += new EventHandler(this.buttonAdd_Click);

            // buttonUpdate
            this.buttonUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonUpdate.Location = new Point(178, 470);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new Size(148, 32);
            this.buttonUpdate.Text = "Обновить";
            this.buttonUpdate.Click += new EventHandler(this.buttonUpdate_Click);

            // buttonDelete
            this.buttonDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonDelete.Location = new Point(338, 470);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new Size(148, 32);
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.Click += new EventHandler(this.buttonDelete_Click);

            // buttonClear
            this.buttonClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonClear.Location = new Point(498, 470);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new Size(148, 32);
            this.buttonClear.Text = "Очистить";
            this.buttonClear.Click += new EventHandler(this.buttonClear_Click);

            // buttonCancel
            this.buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonCancel.Location = new Point(658, 470);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new Size(148, 32);
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            // buttonExportCsv
            this.buttonExportCsv.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.buttonExportCsv.Location = new Point(818, 470);
            this.buttonExportCsv.Name = "buttonExportCsv";
            this.buttonExportCsv.Size = new Size(148, 32);
            this.buttonExportCsv.Text = "Экспорт в CSV";
            this.buttonExportCsv.Click += new EventHandler(this.buttonExportCsv_Click);

            // labelStatus
            this.labelStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new Point(18, 524);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Text = "Готово";

            // Form1
            this.ClientSize = new Size(984, 561);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonExportCsv);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonUpdate);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.groupBoxEdit);
            this.Controls.Add(this.dataGridViewStudents);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа №8 — CRUD";
            this.Load += new EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStudents)).EndInit();
            this.groupBoxEdit.ResumeLayout(false);
            this.groupBoxEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericGrade)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}