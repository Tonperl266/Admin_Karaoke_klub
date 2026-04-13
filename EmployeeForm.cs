using Microsoft.Data.SqlClient;

namespace Admin_Karaoke_klub
{
    public class EmployeeForm : StyledForm
    {
        private readonly int _id;
        private TextBox txtName = null!, txtPosition = null!, txtPhone = null!;
        private PinkCheckBox chkWorking = null!;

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
            txtName.Text       = row["FullName"].ToString();
            txtPosition.Text   = row["Position"].ToString();
            txtPhone.Text      = row["Phone"].ToString();
            chkWorking.Checked = (bool)row["IsWorking"];
        }

        private void BuildUI()
        {
            Text       = _id == 0 ? "Добавить сотрудника" : "Редактировать сотрудника";
            ClientSize = new Size(360, 252);

            int lx = 15, fx = 140, fw = 195, y = 18, gap = 44;

            MakeLabel("ФИО:",       lx, y); txtName     = MakeTextBox(fx, y, fw); y += gap;
            MakeLabel("Должность:", lx, y); txtPosition = MakeTextBox(fx, y, fw); y += gap;
            MakeLabel("Телефон:",   lx, y); txtPhone    = MakeTextBox(fx, y, fw); y += gap;

            chkWorking = MakeCheck("Сейчас на смене", fx, y); y += gap;

            AddSeparator(y - 6);

            var btnOk     = MakeSaveButton(fx, y);
            var btnCancel = MakeCancelButton(fx + 120, y);
            btnOk.Click  += BtnOk_Click;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))     { MessageBox.Show("Введите ФИО.");       return; }
            if (string.IsNullOrWhiteSpace(txtPosition.Text)) { MessageBox.Show("Введите должность."); return; }

            if (_id == 0)
                Database.ExecuteNonQuery(
                    "INSERT INTO Employees (FullName,Position,Phone,IsWorking) VALUES (@n,@pos,@ph,@w)",
                    [new SqlParameter("@n",   txtName.Text.Trim()),
                     new SqlParameter("@pos", txtPosition.Text.Trim()),
                     new SqlParameter("@ph",  txtPhone.Text.Trim()),
                     new SqlParameter("@w",   chkWorking.Checked)]);
            else
                Database.ExecuteNonQuery(
                    "UPDATE Employees SET FullName=@n,Position=@pos,Phone=@ph,IsWorking=@w WHERE EmployeeId=@id",
                    [new SqlParameter("@n",   txtName.Text.Trim()),
                     new SqlParameter("@pos", txtPosition.Text.Trim()),
                     new SqlParameter("@ph",  txtPhone.Text.Trim()),
                     new SqlParameter("@w",   chkWorking.Checked),
                     new SqlParameter("@id",  _id)]);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
