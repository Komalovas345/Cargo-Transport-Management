using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CargoTransportApp1
{
    public partial class Form1 : Form
    {
        // ⚠️ ИЗМЕНИТЕ СТРОКУ ПОДКЛЮЧЕНИЯ ПОД ВАШ SQL SERVER
        string connectionString = @"Server=localhost;Database=CargoTransport;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadClientsToCombo();
            LoadDriversToCombo();
            LoadOrders();
            // Если есть клиент по умолчанию, загрузить его адреса
            if (cmbClients.Items.Count > 0)
                LoadAddressesForClient();
        }

        // -------------------- ЗАГРУЗКА СПРАВОЧНИКОВ --------------------
        private void LoadClientsToCombo()
        {
            string query = "SELECT ClientID, Name FROM Clients";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbClients.DisplayMember = "Name";
                cmbClients.ValueMember = "ClientID";
                cmbClients.DataSource = dt;
            }
        }

        private void LoadDriversToCombo()
        {
            string query = "SELECT DriverID, FullName FROM Drivers";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbDrivers.DisplayMember = "FullName";
                cmbDrivers.ValueMember = "DriverID";
                cmbDrivers.DataSource = dt;
            }
        }

        // -------------------- ЗАГРУЗКА АДРЕСОВ ДЛЯ ВЫБРАННОГО КЛИЕНТА --------------------
        private void LoadAddressesForClient()
        {
            if (!(cmbClients.SelectedValue is int clientId)) return;
            string query = @"
                SELECT DISTINCT PickupAddress AS Address FROM Orders WHERE ClientID = @ClientID AND PickupAddress IS NOT NULL AND PickupAddress != ''
                UNION
                SELECT DISTINCT DeliveryAddress FROM Orders WHERE ClientID = @ClientID AND DeliveryAddress IS NOT NULL AND DeliveryAddress != ''";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@ClientID", clientId);
                da.Fill(dt);
            }
            cmbPickup.Items.Clear();
            cmbDelivery.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                string addr = row["Address"].ToString();
                if (!string.IsNullOrWhiteSpace(addr))
                {
                    cmbPickup.Items.Add(addr);
                    cmbDelivery.Items.Add(addr);
                }
            }
            // Очищаем текущий текст
            cmbPickup.Text = "";
            cmbDelivery.Text = "";
        }

        // -------------------- ЗАГРУЗКА ЗАКАЗОВ --------------------
        private void LoadOrders()
        {
            string query = @"
        SELECT o.OrderID, 
               c.Name AS Client, 
               d.FullName AS Driver,
               d.Phone AS DriverPhone,
               d.LicenseNumber AS DriverLicense,
               c.Phone AS ClientPhone,
               c.Email AS ClientEmail,
               o.CargoDescription, 
               o.WeightKg, 
               o.PickupAddress, 
               o.DeliveryAddress, 
               o.CreatedDate
        FROM Orders o
        INNER JOIN Clients c ON o.ClientID = c.ClientID
        LEFT JOIN Drivers d ON o.DriverID = d.DriverID
        ORDER BY o.CreatedDate DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Нумерация строк
                if (!dt.Columns.Contains("RowNumber"))
                    dt.Columns.Add("RowNumber", typeof(int));
                for (int i = 0; i < dt.Rows.Count; i++)
                    dt.Rows[i]["RowNumber"] = i + 1;

                dgvOrders.DataSource = dt;

                // Скрываем реальный OrderID
                if (dgvOrders.Columns["OrderID"] != null)
                    dgvOrders.Columns["OrderID"].Visible = false;

                // ========== НАСТРОЙКА ОТОБРАЖЕНИЯ КОЛОНОК (БЕЗ ОБРЕЗАНИЯ) ==========
                // 1. Автоматическая ширина по содержимому ячеек (текст не обрезается)
                dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                // 2. Русские заголовки
                if (dgvOrders.Columns["RowNumber"] != null)
                    dgvOrders.Columns["RowNumber"].HeaderText = "№";
                if (dgvOrders.Columns["Client"] != null)
                    dgvOrders.Columns["Client"].HeaderText = "Клиент";
                if (dgvOrders.Columns["Driver"] != null)
                    dgvOrders.Columns["Driver"].HeaderText = "Водитель";
                if (dgvOrders.Columns["DriverPhone"] != null)
                    dgvOrders.Columns["DriverPhone"].HeaderText = "Тел. водителя";
                if (dgvOrders.Columns["DriverLicense"] != null)
                    dgvOrders.Columns["DriverLicense"].HeaderText = "Номер прав";
                if (dgvOrders.Columns["ClientPhone"] != null)
                    dgvOrders.Columns["ClientPhone"].HeaderText = "Тел. клиента";
                if (dgvOrders.Columns["ClientEmail"] != null)
                    dgvOrders.Columns["ClientEmail"].HeaderText = "Email клиента";
                if (dgvOrders.Columns["CargoDescription"] != null)
                    dgvOrders.Columns["CargoDescription"].HeaderText = "Груз";
                if (dgvOrders.Columns["WeightKg"] != null)
                    dgvOrders.Columns["WeightKg"].HeaderText = "Вес (кг)";
                if (dgvOrders.Columns["PickupAddress"] != null)
                    dgvOrders.Columns["PickupAddress"].HeaderText = "Адрес погрузки";
                if (dgvOrders.Columns["DeliveryAddress"] != null)
                    dgvOrders.Columns["DeliveryAddress"].HeaderText = "Адрес доставки";
                if (dgvOrders.Columns["CreatedDate"] != null)
                    dgvOrders.Columns["CreatedDate"].HeaderText = "Дата создания";

                // 3. Порядок колонок (чтобы номер был первым)
                if (dgvOrders.Columns["RowNumber"] != null)
                    dgvOrders.Columns["RowNumber"].DisplayIndex = 0;
            }
        }

        private void ClearFields()
        {
            txtCargo.Text = "";
            txtWeight.Text = "";
            cmbPickup.Text = "";
            cmbDelivery.Text = "";
            cmbClients.SelectedIndex = -1;
            cmbDrivers.SelectedIndex = -1;
            this.Tag = null;
        }

        // -------------------- КНОПКИ ДЛЯ АДРЕСОВ --------------------
        private void btnRefreshAddresses_Click(object sender, EventArgs e)
        {
            LoadAddressesForClient();
        }

        private void btnClearAddresses_Click(object sender, EventArgs e)
        {
            cmbPickup.Text = "";
            cmbDelivery.Text = "";
        }

        // -------------------- ОБРАБОТЧИК СМЕНЫ КЛИЕНТА --------------------
        private void cmbClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAddressesForClient();
        }

        // -------------------- CRUD ЗАКАЗОВ --------------------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbClients.SelectedValue == null || string.IsNullOrWhiteSpace(txtCargo.Text))
            {
                MessageBox.Show("Выберите клиента и укажите груз!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            object driverIdValue = cmbDrivers.SelectedValue ?? DBNull.Value;
            string query = @"
                INSERT INTO Orders (ClientID, DriverID, CargoDescription, WeightKg, PickupAddress, DeliveryAddress)
                VALUES (@ClientID, @DriverID, @Cargo, @Weight, @Pickup, @Delivery)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ClientID", (int)cmbClients.SelectedValue);
                cmd.Parameters.AddWithValue("@DriverID", driverIdValue);
                cmd.Parameters.AddWithValue("@Cargo", txtCargo.Text);
                cmd.Parameters.AddWithValue("@Weight", decimal.TryParse(txtWeight.Text, out decimal w) ? w : 0);
                cmd.Parameters.AddWithValue("@Pickup", cmbPickup.Text);
                cmd.Parameters.AddWithValue("@Delivery", cmbDelivery.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadOrders();
            ClearFields();
            MessageBox.Show("Заказ добавлен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Выберите заказ в таблице!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int orderId = (int)this.Tag;
            object driverIdValue = cmbDrivers.SelectedValue ?? DBNull.Value;
            string query = @"
                UPDATE Orders 
                SET ClientID = @ClientID, 
                    DriverID = @DriverID,
                    CargoDescription = @Cargo, 
                    WeightKg = @Weight,
                    PickupAddress = @Pickup,
                    DeliveryAddress = @Delivery
                WHERE OrderID = @OrderID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.Parameters.AddWithValue("@ClientID", (int)cmbClients.SelectedValue);
                cmd.Parameters.AddWithValue("@DriverID", driverIdValue);
                cmd.Parameters.AddWithValue("@Cargo", txtCargo.Text);
                cmd.Parameters.AddWithValue("@Weight", decimal.TryParse(txtWeight.Text, out decimal w) ? w : 0);
                cmd.Parameters.AddWithValue("@Pickup", cmbPickup.Text);
                cmd.Parameters.AddWithValue("@Delivery", cmbDelivery.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadOrders();
            ClearFields();
            MessageBox.Show("Заказ обновлён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (this.Tag == null)
            {
                MessageBox.Show("Выберите заказ для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int orderId = (int)this.Tag;
            DialogResult result = MessageBox.Show("Удалить заказ? Связанная доставка также удалится.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Orders WHERE OrderID = @OrderID", conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                LoadOrders();
                ClearFields();
                MessageBox.Show("Заказ удалён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // -------------------- УПРАВЛЕНИЕ КЛИЕНТАМИ --------------------
        private void btnAddClient_Click(object sender, EventArgs e)
        {
            Form clientForm = new Form();
            clientForm.Text = "Добавление нового клиента";
            clientForm.Size = new System.Drawing.Size(380, 280);
            clientForm.StartPosition = FormStartPosition.CenterParent;
            clientForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            clientForm.MaximizeBox = false;
            clientForm.MinimizeBox = false;

            Label lblName = new Label() { Text = "Имя клиента:*", Location = new System.Drawing.Point(15, 20), Size = new System.Drawing.Size(100, 25) };
            TextBox txtName = new TextBox() { Location = new System.Drawing.Point(130, 18), Size = new System.Drawing.Size(210, 20) };
            Label lblPhone = new Label() { Text = "Телефон:", Location = new System.Drawing.Point(15, 55), Size = new System.Drawing.Size(100, 25) };
            TextBox txtPhone = new TextBox() { Location = new System.Drawing.Point(130, 53), Size = new System.Drawing.Size(210, 20), Text = "+7" };
            Label lblEmail = new Label() { Text = "Email:", Location = new System.Drawing.Point(15, 90), Size = new System.Drawing.Size(100, 25) };
            TextBox txtEmail = new TextBox() { Location = new System.Drawing.Point(130, 88), Size = new System.Drawing.Size(210, 20), Text = "@" };
            Button btnSave = new Button() { Text = "Сохранить", Location = new System.Drawing.Point(130, 140), Size = new System.Drawing.Size(120, 35), BackColor = System.Drawing.Color.LightGreen };
            Button btnCancel = new Button() { Text = "Отмена", Location = new System.Drawing.Point(260, 140), Size = new System.Drawing.Size(80, 35), BackColor = System.Drawing.Color.LightCoral };

            btnCancel.Click += (s, ev) => clientForm.Close();
            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите имя клиента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string checkQuery = "SELECT COUNT(*) FROM Clients WHERE Name = @Name";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Name", txtName.Text);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Клиент с таким именем уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                string query = "INSERT INTO Clients (Name, Phone, Email) VALUES (@Name, @Phone, @Email)";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Клиент успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClientsToCombo();
                clientForm.Close();
            };

            clientForm.Controls.Add(lblName);
            clientForm.Controls.Add(txtName);
            clientForm.Controls.Add(lblPhone);
            clientForm.Controls.Add(txtPhone);
            clientForm.Controls.Add(lblEmail);
            clientForm.Controls.Add(txtEmail);
            clientForm.Controls.Add(btnSave);
            clientForm.Controls.Add(btnCancel);
            clientForm.ShowDialog();
        }

        private void btnEditClient_Click(object sender, EventArgs e)
        {
            if (cmbClients.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int clientId = (int)cmbClients.SelectedValue;
            string clientName = cmbClients.Text;
            string currentPhone = "", currentEmail = "";
            string loadQuery = "SELECT Phone, Email FROM Clients WHERE ClientID = @ClientID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(loadQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        currentPhone = reader["Phone"]?.ToString() ?? "";
                        currentEmail = reader["Email"]?.ToString() ?? "";
                    }
                }
            }
            Form editForm = new Form();
            editForm.Text = $"Редактирование клиента: {clientName}";
            editForm.Size = new System.Drawing.Size(450, 320);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.MinimizeBox = false;

            Label lblNameTitle = new Label() { Text = "Клиент:", Location = new System.Drawing.Point(15, 20), Size = new System.Drawing.Size(100, 25) };
            Label lblNameValue = new Label() { Text = clientName, Location = new System.Drawing.Point(130, 20), Size = new System.Drawing.Size(270, 25), Font = new System.Drawing.Font("Microsoft Sans Serif", 9, System.Drawing.FontStyle.Bold) };
            Label lblPhone = new Label() { Text = "Телефон:", Location = new System.Drawing.Point(15, 60), Size = new System.Drawing.Size(100, 25) };
            TextBox txtPhone = new TextBox() { Location = new System.Drawing.Point(130, 58), Size = new System.Drawing.Size(270, 20), Text = currentPhone };
            Label lblEmail = new Label() { Text = "Email:", Location = new System.Drawing.Point(15, 95), Size = new System.Drawing.Size(100, 25) };
            TextBox txtEmail = new TextBox() { Location = new System.Drawing.Point(130, 93), Size = new System.Drawing.Size(270, 20), Text = currentEmail };
            Button btnSave = new Button() { Text = "Сохранить", Location = new System.Drawing.Point(50, 150), Size = new System.Drawing.Size(100, 35), BackColor = System.Drawing.Color.LightGreen };
            Button btnDelete = new Button() { Text = "Удалить", Location = new System.Drawing.Point(170, 150), Size = new System.Drawing.Size(100, 35), BackColor = System.Drawing.Color.LightCoral };
            Button btnCancel = new Button() { Text = "Отмена", Location = new System.Drawing.Point(290, 150), Size = new System.Drawing.Size(100, 35), BackColor = System.Drawing.Color.LightGray };

            btnCancel.Click += (s, ev) => editForm.Close();
            btnSave.Click += (s, ev) =>
            {
                string updateQuery = "UPDATE Clients SET Phone = @Phone, Email = @Email WHERE ClientID = @ClientID";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Данные клиента обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClientsToCombo();
                LoadOrders();
                editForm.Close();
            };
            btnDelete.Click += (s, ev) =>
            {
                int ordersCount = 0;
                string countQuery = "SELECT COUNT(*) FROM Orders WHERE ClientID = @ClientID";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(countQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        ordersCount = (int)cmd.ExecuteScalar();
                    }
                }
                string warningMessage = ordersCount > 0
                    ? $"Клиент имеет {ordersCount} заказ(ов). При удалении клиента все его заказы и связанные доставки будут также удалены.\n\nВы уверены, что хотите удалить клиента «{clientName}»?"
                    : $"Вы действительно хотите удалить клиента «{clientName}»?";
                DialogResult result = MessageBox.Show(warningMessage, "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    string deleteQuery = "DELETE FROM Clients WHERE ClientID = @ClientID";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ClientID", clientId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show($"Клиент «{clientName}» удалён.", "Удаление выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClientsToCombo();
                    LoadOrders();
                    editForm.Close();
                }
            };
            editForm.Controls.Add(lblNameTitle);
            editForm.Controls.Add(lblNameValue);
            editForm.Controls.Add(lblPhone);
            editForm.Controls.Add(txtPhone);
            editForm.Controls.Add(lblEmail);
            editForm.Controls.Add(txtEmail);
            editForm.Controls.Add(btnSave);
            editForm.Controls.Add(btnDelete);
            editForm.Controls.Add(btnCancel);
            editForm.ShowDialog();
        }

        // -------------------- УПРАВЛЕНИЕ ВОДИТЕЛЯМИ --------------------
        private void btnAddDriver_Click(object sender, EventArgs e)
        {
            Form driverForm = new Form();
            driverForm.Text = "Добавление нового водителя";
            driverForm.Size = new System.Drawing.Size(400, 320);
            driverForm.StartPosition = FormStartPosition.CenterParent;
            driverForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            driverForm.MaximizeBox = false;
            driverForm.MinimizeBox = false;

            Label lblName = new Label() { Text = "ФИО водителя:*", Location = new System.Drawing.Point(15, 20), Size = new System.Drawing.Size(100, 25) };
            TextBox txtName = new TextBox() { Location = new System.Drawing.Point(130, 18), Size = new System.Drawing.Size(230, 20) };
            Label lblLicense = new Label() { Text = "Номер прав:", Location = new System.Drawing.Point(15, 55), Size = new System.Drawing.Size(100, 25) };
            TextBox txtLicense = new TextBox() { Location = new System.Drawing.Point(130, 53), Size = new System.Drawing.Size(230, 20) };
            Label lblPhone = new Label() { Text = "Телефон:", Location = new System.Drawing.Point(15, 90), Size = new System.Drawing.Size(100, 25) };
            TextBox txtPhone = new TextBox() { Location = new System.Drawing.Point(130, 88), Size = new System.Drawing.Size(230, 20), Text = "+7" };
            Button btnSave = new Button() { Text = "Сохранить", Location = new System.Drawing.Point(130, 140), Size = new System.Drawing.Size(120, 35), BackColor = System.Drawing.Color.LightGreen };
            Button btnCancel = new Button() { Text = "Отмена", Location = new System.Drawing.Point(260, 140), Size = new System.Drawing.Size(80, 35), BackColor = System.Drawing.Color.LightCoral };

            btnCancel.Click += (s, ev) => driverForm.Close();
            btnSave.Click += (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите ФИО водителя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string checkQuery = "SELECT COUNT(*) FROM Drivers WHERE FullName = @Name";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Name", txtName.Text);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Водитель с таким ФИО уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                string query = "INSERT INTO Drivers (FullName, LicenseNumber, Phone) VALUES (@Name, @License, @Phone)";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@License", txtLicense.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Водитель успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDriversToCombo();
                driverForm.Close();
            };

            driverForm.Controls.Add(lblName);
            driverForm.Controls.Add(txtName);
            driverForm.Controls.Add(lblLicense);
            driverForm.Controls.Add(txtLicense);
            driverForm.Controls.Add(lblPhone);
            driverForm.Controls.Add(txtPhone);
            driverForm.Controls.Add(btnSave);
            driverForm.Controls.Add(btnCancel);
            driverForm.ShowDialog();
        }

        private void btnEditDriver_Click(object sender, EventArgs e)
        {
            if (cmbDrivers.SelectedValue == null)
            {
                MessageBox.Show("Выберите водителя для редактирования!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int driverId = (int)cmbDrivers.SelectedValue;
            string driverName = cmbDrivers.Text;
            string currentLicense = "", currentPhone = "";
            string loadQuery = "SELECT LicenseNumber, Phone FROM Drivers WHERE DriverID = @DriverID";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(loadQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@DriverID", driverId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        currentLicense = reader["LicenseNumber"]?.ToString() ?? "";
                        currentPhone = reader["Phone"]?.ToString() ?? "";
                    }
                }
            }
            Form editForm = new Form();
            editForm.Text = $"Редактирование водителя: {driverName}";
            editForm.Size = new System.Drawing.Size(450, 340);
            editForm.StartPosition = FormStartPosition.CenterParent;
            editForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            editForm.MaximizeBox = false;
            editForm.MinimizeBox = false;

            Label lblNameTitle = new Label() { Text = "Водитель:", Location = new System.Drawing.Point(15, 20), Size = new System.Drawing.Size(100, 25) };
            Label lblNameValue = new Label() { Text = driverName, Location = new System.Drawing.Point(130, 20), Size = new System.Drawing.Size(270, 25), Font = new System.Drawing.Font("Microsoft Sans Serif", 9, System.Drawing.FontStyle.Bold) };
            Label lblLicense = new Label() { Text = "Номер прав:", Location = new System.Drawing.Point(15, 60), Size = new System.Drawing.Size(100, 25) };
            TextBox txtLicense = new TextBox() { Location = new System.Drawing.Point(130, 58), Size = new System.Drawing.Size(270, 20), Text = currentLicense };
            Label lblPhone = new Label() { Text = "Телефон:", Location = new System.Drawing.Point(15, 95), Size = new System.Drawing.Size(100, 25) };
            TextBox txtPhone = new TextBox() { Location = new System.Drawing.Point(130, 93), Size = new System.Drawing.Size(270, 20), Text = currentPhone };
            Button btnSave = new Button() { Text = "Сохранить", Location = new System.Drawing.Point(50, 150), Size = new System.Drawing.Size(100, 35), BackColor = System.Drawing.Color.LightGreen };
            Button btnDelete = new Button() { Text = "Удалить", Location = new System.Drawing.Point(170, 150), Size = new System.Drawing.Size(100, 35), BackColor = System.Drawing.Color.LightCoral };
            Button btnCancel = new Button() { Text = "Отмена", Location = new System.Drawing.Point(290, 150), Size = new System.Drawing.Size(100, 35), BackColor = System.Drawing.Color.LightGray };

            btnCancel.Click += (s, ev) => editForm.Close();
            btnSave.Click += (s, ev) =>
            {
                string updateQuery = "UPDATE Drivers SET LicenseNumber = @License, Phone = @Phone WHERE DriverID = @DriverID";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@DriverID", driverId);
                    cmd.Parameters.AddWithValue("@License", txtLicense.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Данные водителя обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDriversToCombo();
                LoadOrders();
                editForm.Close();
            };
            btnDelete.Click += (s, ev) =>
            {
                int ordersCount = 0;
                string countQuery = "SELECT COUNT(*) FROM Orders WHERE DriverID = @DriverID";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(countQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@DriverID", driverId);
                        ordersCount = (int)cmd.ExecuteScalar();
                    }
                }
                string warningMessage = ordersCount > 0
                    ? $"Водитель назначен на {ordersCount} заказ(ов). При удалении в этих заказах водитель будет сброшен (NULL).\n\nВы уверены, что хотите удалить водителя «{driverName}»?"
                    : $"Вы действительно хотите удалить водителя «{driverName}»?";
                DialogResult result = MessageBox.Show(warningMessage, "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    string deleteQuery = "DELETE FROM Drivers WHERE DriverID = @DriverID";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@DriverID", driverId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show($"Водитель «{driverName}» удалён.", "Удаление выполнено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDriversToCombo();
                    LoadOrders();
                    editForm.Close();
                }
            };
            editForm.Controls.Add(lblNameTitle);
            editForm.Controls.Add(lblNameValue);
            editForm.Controls.Add(lblLicense);
            editForm.Controls.Add(txtLicense);
            editForm.Controls.Add(lblPhone);
            editForm.Controls.Add(txtPhone);
            editForm.Controls.Add(btnSave);
            editForm.Controls.Add(btnDelete);
            editForm.Controls.Add(btnCancel);
            editForm.ShowDialog();
        }

        // -------------------- ВЫБОР СТРОКИ В ТАБЛИЦЕ --------------------
        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
                this.Tag = row.Cells["OrderID"].Value;

                // Клиент
                string clientName = row.Cells["Client"].Value.ToString();
                foreach (DataRowView item in cmbClients.Items)
                {
                    if (item["Name"].ToString() == clientName)
                    {
                        cmbClients.SelectedValue = item["ClientID"];
                        break;
                    }
                }

                // Водитель
                if (row.Cells["Driver"].Value != DBNull.Value)
                {
                    string driverName = row.Cells["Driver"].Value.ToString();
                    foreach (DataRowView item in cmbDrivers.Items)
                    {
                        if (item["FullName"].ToString() == driverName)
                        {
                            cmbDrivers.SelectedValue = item["DriverID"];
                            break;
                        }
                    }
                }
                else
                {
                    cmbDrivers.SelectedIndex = -1;
                }

                txtCargo.Text = row.Cells["CargoDescription"].Value.ToString();
                txtWeight.Text = row.Cells["WeightKg"].Value.ToString();
                cmbPickup.Text = row.Cells["PickupAddress"].Value.ToString();
                cmbDelivery.Text = row.Cells["DeliveryAddress"].Value.ToString();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}