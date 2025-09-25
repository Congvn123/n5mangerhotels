using BusinessLayer;
using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppHotelManager
{
    public partial class ServiceUsageForm : Form
    {
        private List<Service> services;
        private int roomHistoryId;
        public ServiceUsageForm(int historyId)
        {
            InitializeComponent();
            roomHistoryId = historyId;
        }
        private void LoadServices()
        {
            var db = new DatabaseHelper();
            // Ví dụ load từ database vào services
            string query = "SELECT ServiceId, ServiceName, Description, Price, Unit FROM Services";
            var dt = db.ExecuteQuery(query);

            services = new List<Service>();

            foreach (DataRow row in dt.Rows)
            {
                services.Add(new Service
                {
                    ServiceId = Convert.ToInt32(row["ServiceId"]),
                    ServiceName = row["ServiceName"].ToString(),
                    Description = row["Description"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    Unit = row["Unit"].ToString()
                });
            }

            comboBoxServices.DataSource = services;
            comboBoxServices.DisplayMember = "ServiceName";
            comboBoxServices.ValueMember = "ServiceId";
        }
        private void ServiceUsageForm_Load(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void comboBoxServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxServices.SelectedItem is Service selectedService)
            {
                lblServiceInfo.Text =
      $"Dịch vụ: {selectedService.ServiceName}\n" +
      $"Mô tả: {selectedService.Description}\n" +
      $"Giá: {selectedService.Price:#,##0} đ\n" +
      $"Đơn vị: {selectedService.Unit}";

            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnreservation_Click(object sender, EventArgs e)
        {

            if (comboBoxServices.SelectedItem is Service selectedService)
            {
                int currentRoomHistoryId = roomHistoryId; // Biến roomHistoryId phải được định nghĩa trong class

                int quantity = 1; // Hoặc bạn có thể lấy giá trị từ input người dùng

                string insertServiceUsageQuery = @"
            INSERT INTO RoomServices (RoomHistoryId, ServiceId, Quantity)
            VALUES (@RoomHistoryId, @ServiceId, @Quantity)";

                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@RoomHistoryId", currentRoomHistoryId),
            new SqlParameter("@ServiceId", selectedService.ServiceId),
            new SqlParameter("@Quantity", quantity)
                };

                DatabaseHelper db = new DatabaseHelper();
                int rowsAffected = db.ExecuteNonQuery(insertServiceUsageQuery, parameters);

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm dịch vụ thành công!");
                }
                else
                {
                    MessageBox.Show("Thêm dịch vụ thất bại!");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dịch vụ để thêm.");
            }

        }
    }
}
