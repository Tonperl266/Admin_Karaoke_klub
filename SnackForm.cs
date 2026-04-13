using Microsoft.Data.SqlClient;

namespace Admin_Karaoke_klub
{
    public class SnackForm : StyledForm
    {
        private readonly int _id;
        private TextBox txtName = null!, txtQty = null!, txtUnit = null!, txtPrice = null!;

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
            Text       = _id == 0 ? "Добавить закуску" : "Редактировать закуску";
            ClientSize = new Size(360, 248);

            int lx = 15, fx = 140, fw = 195, y = 18, gap = 44;

            MakeLabel("Название:",    lx, y); txtName  = MakeTextBox(fx, y, fw); y += gap;
            MakeLabel("Количество:",  lx, y); txtQty   = MakeTextBox(fx, y, 90); y += gap;
            MakeLabel("Ед. изм.:",    lx, y); txtUnit  = MakeTextBox(fx, y, 90); y += gap;
            MakeLabel("Цена (руб.):", lx, y); txtPrice = MakeTextBox(fx, y, 90); y += gap;

            AddSeparator(y - 6);

            var btnOk     = MakeSaveButton(fx, y);
            var btnCancel = MakeCancelButton(fx + 120, y);
            btnOk.Click  += BtnOk_Click;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите название."); return; }
            if (!int.TryParse(txtQty.Text, out int qty)) { MessageBox.Show("Количество должно быть числом."); return; }
            if (!decimal.TryParse(txtPrice.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal price))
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
