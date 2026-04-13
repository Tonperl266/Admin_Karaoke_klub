using Microsoft.Data.SqlClient;

namespace Admin_Karaoke_klub
{
    public class PromotionForm : Form
    {
        private readonly int _id;
        private TextBox txtTitle = null!, txtDesc = null!, txtDiscount = null!;
        private ComboBox cmbTarget = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;
        private CheckBox chkActive = null!;

        private static readonly Color Beige   = Color.FromArgb(245, 235, 220);
        private static readonly Color Ivory   = Color.FromArgb(255, 250, 240);
        private static readonly Color BtnPink = Color.FromArgb(240, 190, 190);
        private static readonly Color TextDark = Color.FromArgb(80, 60, 50);

        public PromotionForm(int id = 0)
        {
            _id = id;
            BuildUI();
            if (_id > 0) LoadData();
        }

        private void LoadData()
        {
            var dt = Database.ExecuteQuery("SELECT * FROM Promotions WHERE PromotionId=@id",
                [new SqlParameter("@id", _id)]);
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtTitle.Text    = row["Title"].ToString()!;
            txtDesc.Text     = row["Description"].ToString()!;
            txtDiscount.Text = row["Discount"].ToString()!;
            cmbTarget.SelectedItem = row["TargetType"].ToString();
            dtpStart.Value   = Convert.ToDateTime(row["StartDate"]);
            dtpEnd.Value     = Convert.ToDateTime(row["EndDate"]);
            chkActive.Checked = (bool)row["IsActive"];
        }

        private void BuildUI()
        {
            Text = _id == 0 ? "Новая акция" : "Редактировать акцию";
            ClientSize = new System.Drawing.Size(420, 370);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Beige;
            Font = new System.Drawing.Font("Segoe UI", 9.5f);

            int y = 15, gap = 44;

            txtTitle    = AddField("Название:",   y, 270); y += gap;
            cmbTarget   = AddCombo("Категория:",  y);      y += gap;
            txtDiscount = AddField("Скидка (%):", y, 80);  y += gap;

            AddLabel("Начало:", y);
            dtpStart = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy", Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(140, 28), Value = DateTime.Today, BackColor = Ivory };
            Controls.Add(dtpStart); y += gap;

            AddLabel("Конец:", y);
            dtpEnd = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy", Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(140, 28), Value = DateTime.Today.AddMonths(1), BackColor = Ivory };
            Controls.Add(dtpEnd); y += gap;

            AddLabel("Описание:", y);
            txtDesc = new TextBox { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(270, 55), Multiline = true, BackColor = Ivory };
            Controls.Add(txtDesc); y += 62;

            chkActive = new CheckBox { Text = "Акция активна", AutoSize = true, Location = new System.Drawing.Point(130, y), ForeColor = TextDark, Checked = true };
            Controls.Add(chkActive); y += 32;

            var btnOk = new Button { Text = "Сохранить", Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(110, 30), BackColor = BtnPink, ForeColor = TextDark, FlatStyle = FlatStyle.Flat };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(255, y), Size = new System.Drawing.Size(110, 30), FlatStyle = FlatStyle.Flat };
            Controls.AddRange([btnOk, btnCancel]);
        }

        private void AddLabel(string text, int y) =>
            Controls.Add(new Label { Text = text, Location = new System.Drawing.Point(15, y + 4), AutoSize = true, ForeColor = TextDark });

        private TextBox AddField(string label, int y, int width = 270)
        {
            AddLabel(label, y);
            var tb = new TextBox { Location = new System.Drawing.Point(130, y), Size = new System.Drawing.Size(width, 28), BackColor = Ivory };
            Controls.Add(tb);
            return tb;
        }

        private ComboBox AddCombo(string label, int y)
        {
            AddLabel(label, y);
            var cb = new ComboBox
            {
                Location = new System.Drawing.Point(130, y),
                Size = new System.Drawing.Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Ivory
            };
            cb.Items.AddRange(["Комната", "Закуска", "Любая"]);
            cb.SelectedIndex = 0;
            Controls.Add(cb);
            return cb;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Введите название акции."); return; }
            if (!int.TryParse(txtDiscount.Text, out int disc) || disc < 0 || disc > 100)
            { MessageBox.Show("Скидка должна быть числом от 0 до 100."); return; }
            if (dtpEnd.Value < dtpStart.Value) { MessageBox.Show("Дата окончания не может быть раньше начала."); return; }

            if (_id == 0)
                Database.ExecuteNonQuery(
                    "INSERT INTO Promotions (Title,Description,TargetType,Discount,StartDate,EndDate,IsActive) VALUES (@t,@d,@tt,@disc,@s,@e,@a)",
                    [new SqlParameter("@t",    txtTitle.Text.Trim()),
                     new SqlParameter("@d",    txtDesc.Text.Trim()),
                     new SqlParameter("@tt",   cmbTarget.SelectedItem!.ToString()!),
                     new SqlParameter("@disc", disc),
                     new SqlParameter("@s",    dtpStart.Value.Date),
                     new SqlParameter("@e",    dtpEnd.Value.Date),
                     new SqlParameter("@a",    chkActive.Checked)]);
            else
                Database.ExecuteNonQuery(
                    "UPDATE Promotions SET Title=@t,Description=@d,TargetType=@tt,Discount=@disc,StartDate=@s,EndDate=@e,IsActive=@a WHERE PromotionId=@id",
                    [new SqlParameter("@t",    txtTitle.Text.Trim()),
                     new SqlParameter("@d",    txtDesc.Text.Trim()),
                     new SqlParameter("@tt",   cmbTarget.SelectedItem!.ToString()!),
                     new SqlParameter("@disc", disc),
                     new SqlParameter("@s",    dtpStart.Value.Date),
                     new SqlParameter("@e",    dtpEnd.Value.Date),
                     new SqlParameter("@a",    chkActive.Checked),
                     new SqlParameter("@id",   _id)]);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
