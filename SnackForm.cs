using Microsoft.Data.SqlClient;

namespace Admin_Karaoke_klub
{
    public class SnackForm : Form
    {
        private readonly int _id;
        private TextBox txtName = null!, txtUnit = null!, txtQty = null!, txtPrice = null!;

        public SnackForm(int id = 0)
        {
            _id = id;
            BuildUI();
            if (_id > 0) LoadData();
        }

        private void LoadData()
        {
            var dt = Database.ExecuteQuery("SELECT * FROM Snacks WHERE SnackId=@id",
                [new SqlParameter("@id", _id)]);
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtName.Text  = row["Name"].ToString();
            txtQty.Text   = row["Quantity"].ToString();
            txtUnit.Text  = row["Unit"].ToString();
            txtPrice.Text = row["Price"].ToString();
        }

        private void BuildUI()
        {
            Text = _id == 0 ? "Добавить закуску" : "Редактировать закуску";
            ClientSize = new System.Drawing.Size(340, 230);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int y = 15, gap = 42;
            txtName  = AddField("Название:",    y); y += gap;
            txtQty   = AddField("Количество:",  y); y += gap;
            txtUnit  = AddField("Ед. изм.:",    y); y += gap;
            txtPrice = AddField("Цена (руб.):", y); y += gap;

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
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите название."); return; }
            if (!int.TryParse(txtQty.Text, out int qty)) { MessageBox.Show("Количество должно быть числом."); return; }
            if (!decimal.TryParse(txtPrice.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
            { MessageBox.Show("Цена должна быть числом."); return; }

            if (_id == 0)
                Database.ExecuteNonQuery(
                    "INSERT INTO Snacks (Name,Quantity,Unit,Price) VALUES (@n,@q,@u,@p)",
                    [new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@q", qty),
                     new SqlParameter("@u", txtUnit.Text.Trim()), new SqlParameter("@p", price)]);
            else
                Database.ExecuteNonQuery(
                    "UPDATE Snacks SET Name=@n,Quantity=@q,Unit=@u,Price=@p WHERE SnackId=@id",
                    [new SqlParameter("@n", txtName.Text.Trim()), new SqlParameter("@q", qty),
                     new SqlParameter("@u", txtUnit.Text.Trim()), new SqlParameter("@p", price),
                     new SqlParameter("@id", _id)]);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
