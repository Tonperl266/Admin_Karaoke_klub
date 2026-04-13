using Microsoft.Data.SqlClient;

namespace Admin_Karaoke_klub
{
    public class EmployeeForm : Form
    {
        private readonly int _id;
        private TextBox txtName = null!, txtPosition = null!, txtPhone = null!;
        private CheckBox chkWorking = null!;

        public EmployeeForm(int id = 0)
        {
            _id = id;
            BuildUI();
            if (_id > 0) LoadData();
        }

        private void LoadData()
        {
            var dt = Database.ExecuteQuery("SELECT * FROM Employees WHERE EmployeeId=@id",
                [new SqlParameter("@id", _id)]);
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtName.Text     = row["FullName"].ToString();
            txtPosition.Text = row["Position"].ToString();
            txtPhone.Text    = row["Phone"].ToString();
            chkWorking.Checked = (bool)row["IsWorking"];
        }

        private void BuildUI()
        {
            Text = _id == 0 ? "Добавить сотрудника" : "Редактировать сотрудника";
            ClientSize = new System.Drawing.Size(340, 240);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int y = 15, gap = 42;
            txtName     = AddField("ФИО:",        y); y += gap;
            txtPosition = AddField("Должность:",  y); y += gap;
            txtPhone    = AddField("Телефон:",     y); y += gap;

            chkWorking = new CheckBox { Text = "Сейчас на смене", Location = new System.Drawing.Point(130, y), AutoSize = true };
            Controls.Add(chkWorking); y += gap;

            var btnOk = new Button { Text = "Сохранить", Location = new System.Drawing.Point(100, y), Size = new System.Drawing.Size(100, 30), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(215, y), Size = new System.Drawing.Size(100, 30), FlatStyle = FlatStyle.Flat };
            Controls.AddRange([btnOk, btnCancel]);
        }

        private TextBox AddField(string label, int y)
        {
            Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(15, y + 3), AutoSize = true });
            var tb = new TextBox { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(185, 25) };
            Controls.Add(tb);
            return tb;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите ФИО."); return; }
            if (string.IsNullOrWhiteSpace(txtPosition.Text)) { MessageBox.Show("Введите должность."); return; }

            if (_id == 0)
                Database.ExecuteNonQuery(
                    "INSERT INTO Employees (FullName,Position,Phone,IsWorking) VALUES (@n,@pos,@ph,@w)",
                    [new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@pos", txtPosition.Text.Trim()),
                     new SqlParameter("@ph", txtPhone.Text.Trim()), new SqlParameter("@w", chkWorking.Checked)]);
            else
                Database.ExecuteNonQuery(
                    "UPDATE Employees SET FullName=@n,Position=@pos,Phone=@ph,IsWorking=@w WHERE EmployeeId=@id",
                    [new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@pos", txtPosition.Text.Trim()),
                     new SqlParameter("@ph", txtPhone.Text.Trim()), new SqlParameter("@w", chkWorking.Checked),
                     new SqlParameter("@id", _id)]);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
