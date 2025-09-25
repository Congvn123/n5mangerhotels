using BusinessLayer;
using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppHotelManager
{
    public partial class BookingForm : Form
    {
        private Rooms room;
        private RoomHistory history;
        public BookingForm(Rooms selectedRoom, RoomHistory currentHistory)
        {
            InitializeComponent();
            room = selectedRoom;
            history = currentHistory;

            LoadRoomInfo();
            LoadBookingTypes();
            LoadCurrentCustomer();

        }
        private void LoadRoomInfo()
        {

            // Hiển thị thông tin phòng
            lblRoomNumber.Text = $"Số phòng: {room.RoomNumber}";
            lblType.Text = $"Loại phòng: {room.Type}";
            lblCapacity.Text = $"Số người/phòng: {room.Capacity} người";
            lblPrice.Text = $"Giá phòng: {room.Price:#,##0}đ";

            // Hiển thị trạng thái phòng với switch cho rõ ràng

            string statusText = "Không rõ";

            if (room.Status == RoomStatus.Empty)
                statusText = "Trống";
            else if (room.Status == RoomStatus.Booked)
                statusText = "Đã đặt trước";
            else if (room.Status == RoomStatus.Occupied)
                statusText = "Đang ở";


            lblStatus.Text = $"Trạng thái: {statusText}";


            // Hiển thị giờ check-in nếu có
            lblCheckInTime.Text = history != null
                ? $"Giờ check-in: {history.CheckInTime:HH:mm dd/MM/yyyy}"
                : "Chưa nhận phòng";
        }
        private void LoadCurrentCustomer()
        {
            string query = @"
            SELECT TOP 1 c.*, rh.Notes
            FROM RoomHistory rh
            JOIN Customers c ON rh.CustomerId = c.CustomerId
            WHERE rh.RoomId = @RoomId AND rh.CheckOutTime IS NULL
            ORDER BY rh.CheckInTime DESC";

            var parameters = new SqlParameter[]
            {
        new SqlParameter("@RoomId", room.RoomId)
            };

            var db = new DatabaseHelper();
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                txtFullName.Text = row["FullName"].ToString();
                txtPhoneNumber.Text = row["PhoneNumber"].ToString();
                txtIdentityNumber.Text = row["IdentityNumber"].ToString();

                // Note phải lấy từ RoomHistory, không phải Customers
                txtNotes.Text = row["Notes"].ToString();
            }
        }


        private void BookingForm_Load(object sender, EventArgs e)
        {

        }
        private void LoadBookingTypes()
        {
            var bookingTypes = new List<KeyValuePair<int, string>>
            {
                new KeyValuePair<int, string>(1, "Đặt trước"),
                new KeyValuePair<int, string>(2, "Vào ở luôn")
            };

            chkStayNow.DataSource = new BindingSource(bookingTypes, null);
            chkStayNow.DisplayMember = "Value";
            chkStayNow.ValueMember = "Key";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnreservation_Click(object sender, EventArgs e)
        {
            string customerName = txtFullName.Text.Trim();
            string phone = txtPhoneNumber.Text.Trim();
            string identity = txtIdentityNumber.Text.Trim();
            string note = txtNotes.Text.Trim();

            if (string.IsNullOrEmpty(customerName) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var db = new DatabaseHelper();

            // 1. Thêm khách hàng và lấy ID mới
            string insertCustomerQuery = @"
    INSERT INTO Customers (FullName, PhoneNumber, IdentityNumber)
    VALUES (@FullName, @PhoneNumber, @IdentityNumber);
    SELECT SCOPE_IDENTITY();";

            SqlParameter[] customerParams =
            {
    new SqlParameter("@FullName", customerName),
    new SqlParameter("@PhoneNumber", phone),
    new SqlParameter("@IdentityNumber", identity)
};

            object result = db.ExecuteScalar(insertCustomerQuery, customerParams);
            int customerId = Convert.ToInt32(result); // Ensure ID is returned

            // 2. Tạo lịch sử đặt phòng
            string insertHistoryQuery = @"
    INSERT INTO RoomHistory (RoomId, CustomerId, CheckInTime, Notes, CreatedAt)
    VALUES (@RoomId, @CustomerId, @CheckInTime, @Notes, @CreatedAt)";

            SqlParameter[] historyParams =
            {
    new SqlParameter("@RoomId", room.RoomId),
    new SqlParameter("@CustomerId", customerId),
    new SqlParameter("@CheckInTime", DateTime.Now),
    new SqlParameter("@Notes", note),
    new SqlParameter("@CreatedAt", DateTime.Now)
};

            db.ExecuteNonQuery(insertHistoryQuery, historyParams);


            int newStatus = chkStayNow.SelectedIndex == 1 ? 2 : 1;

            string updateRoomStatusQuery = "UPDATE Rooms SET Status = @Status WHERE RoomId = @RoomId";
            var statusParams = new SqlParameter[]
            {
    new SqlParameter("@Status", newStatus),
    new SqlParameter("@RoomId", room.RoomId)
            };

            db.ExecuteNonQuery(updateRoomStatusQuery, statusParams);

            // 4. Thông báo
            MessageBox.Show("Đặt phòng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            MessageBox.Show("Đặt phòng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();

        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            if (history == null)
            {
                MessageBox.Show("Phòng chưa có lịch sử đặt phòng.");
                return;
            }

            // Sử dụng history ở đây
            ServiceUsageForm form = new ServiceUsageForm(history.Id);
            form.ShowDialog();
        }
    }
}
