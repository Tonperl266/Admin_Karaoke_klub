using Microsoft.Data.SqlClient;
using System.Data;

namespace Admin_Karaoke_klub
{
    public class BookingForm : Form
    {
        private ComboBox cmbRoom = null!;
        private TextBox txtClient = null!, txtPhone = null!;
        private DateTimePicker dtpStart = null!, dtpEnd = null!;

        public BookingForm()
        {
            BuildUI();
            LoadRooms();
        }

        private void LoadRooms()
        {
            var dt = Database.ExecuteQuery("SELECT RoomId, RoomName FROM Rooms ORDER BY RoomName");
            cmbRoom.DataSource = dt;
            cmbRoom.DisplayMember = "RoomName";
            cmbRoom.ValueMember = "RoomId";
        }

        private void BuildUI()
        {
            Text = "Новая запись";
            ClientSize = new System.Drawing.Size(380, 280);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int y = 15, gap = 45;

            cmbRoom = AddField("Комната:", y); y += gap;
            txtClient = (TextBox)AddField("Клиент:", y); y += gap;
            txtPhone = (TextBox)AddField("Телефон:", y); y += gap;

            AddLabel("Начало:", y);
            dtpStart = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm", ShowUpDown = true, Location = new System.Drawing.Point(120, y), Size = new System.Drawing.Size(230, 25), Value = DateTime.Now };
            Controls.Add(dtpStart); y += gap;

            AddLabel("Конец:", y);
            dtpEnd = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm", ShowUpDown = true, Location = new System.Drawing.Point(120, y), Size = new System.Drawing.Size(230, 25), Value = DateTime.Now.AddHours(2) };
            Controls.Add(dtpEnd); y += gap;

            var btnOk = new Button { Text = "Сохранить", DialogResult = DialogResult.None, Location = new System.Drawing.Point(120, y), Size = new System.Drawing.Size(100, 30), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;

            var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(235, y), Size = new System.Drawing.Size(100, 30), FlatStyle = FlatStyle.Flat };
            Controls.AddRange([btnOk, btnCancel]);
        }

        private void AddLabel(string text, int y) =>
            Controls.Add(new Label { Text = text, Location = new System.Drawing.Point(15, y + 3), AutoSize = true });

        private dynamic AddField(string label, int y)
        {
            AddLabel(label, y);
            if (label.StartsWith("Комната"))
            {
                cmbRoom = new ComboBox { Location = new System.Drawing.Point(120, y), Size = new System.Drawing.Size(230, 25), DropDownStyle = ComboBoxStyle.DropDownList };
                Controls.Add(cmbRoom);
                return cmbRoom;
            }
            var tb = new TextBox { Location = new System.Drawing.Point(120, y), Size = new System.Drawing.Size(230, 25) };
            Controls.Add(tb);
            return tb;
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClient.Text)) { MessageBox.Show("Введите имя клиента."); return; }
            if (dtpEnd.Value <= dtpStart.Value) { MessageBox.Show("Время окончания должно быть позже начала."); return; }

            Database.ExecuteNonQuery(
                "INSERT INTO Bookings (RoomId,ClientName,Phone,StartTime,EndTime,Status) VALUES (@r,@c,@p,@s,@e,N'Активна')",
                [
                    new SqlParameter("@r", cmbRoom.SelectedValue!),
                    new SqlParameter("@c", txtClient.Text.Trim()),
                    new SqlParameter("@p", txtPhone.Text.Trim()),
                    new SqlParameter("@s", dtpStart.Value),
                    new SqlParameter("@e", dtpEnd.Value)
                ]);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
