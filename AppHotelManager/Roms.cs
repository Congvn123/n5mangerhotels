using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataLayer;
using System.Security.Cryptography;
using System.Runtime.CompilerServices;
using System.Data.SqlClient;

namespace AppHotelManager
{
    public partial class Roms : Form
    {
        private List<Rooms> rooms = new List<Rooms>();
        private DatabaseHelper dbHelper = new DatabaseHelper();
        bool _them;
        int _id = -1;
        int roomId = -1;
        public Roms()
        {
            InitializeComponent();
        }

        private void Roms_Load(object sender, EventArgs e)
        {
            LoadRooms();
            showHide(true);
        }
        void showHide(bool kt)
        {
            toolSave.Enabled = !kt; toolCancel.Enabled = !kt; toolAdd.Enabled = kt; toolEdit.Enabled = kt; toolDelete.Enabled = kt; toolPrint.Enabled = kt;
            txtRoomNumber.Enabled = !kt; cbxType.Enabled = txtCapaity.Enabled  = txtPrice.Enabled = !kt;  datepickerUpdate.Enabled = cbxFoor.Enabled = !kt;
        }
        private void LoadRooms()
        {
            string query = "SELECT RoomId, RoomNumber, Floor, Type, Capacity, Price, Status, CheckInTime FROM Rooms";

            DataTable dt = dbHelper.ExecuteQuery(query);

            rooms.Clear();
            foreach (DataRow row in dt.Rows)
            {
                rooms.Add(new Rooms
                {
                    RoomId = Convert.ToInt32(row["RoomId"]),
                    RoomNumber = Convert.ToInt32(row["RoomNumber"]),
                    Floor = Convert.ToInt32(row["Floor"]),
                    Type = row["Type"].ToString(),
                    Capacity = Convert.ToInt32(row["Capacity"]),
                    Price = Convert.ToDecimal(row["Price"]),
                });
            }

            dgvRooms.DataSource = rooms.Select(r => new
            {
                r.RoomId,
                r.RoomNumber,
                r.Floor,
                r.Type,
                r.Capacity,
                r.Price,
            }).ToList();
        }
        void selIndex()
        {
            roomId = Convert.ToInt32(dgvRooms.Rows[_id].Cells["RoomId"].Value);
            txtRoomNumber.Text = dgvRooms.Rows[_id].Cells["RoomNumber"].Value?.ToString() ?? "";
            cbxFoor.Text = dgvRooms.Rows[_id].Cells["Floor"].Value?.ToString() ?? "";
            cbxType.Text = dgvRooms.Rows[_id].Cells["Type"].Value?.ToString() ?? "";
            txtCapaity.Text = dgvRooms.Rows[_id].Cells["Capacity"].Value?.ToString() ?? "";
            txtPrice.Text = dgvRooms.Rows[_id].Cells["Price"].Value?.ToString() ?? "";
        }
        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _id = e.RowIndex;

            if (_id >= 0)
            {
                selIndex();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn đúng dòng cần lấy", "Xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolAdd_Click(object sender, EventArgs e)
        {
            _them = true;
            showHide(false);
            txtRoomNumber.Text = string.Empty;
            cbxFoor.Text = string.Empty;
            cbxType.Text = string.Empty;
            txtCapaity.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtRoomNumber.Focus();
        }

        private void toolSave_Click(object sender, EventArgs e)
        {
            saveData();
            LoadRooms();
            _them = false;
            showHide(true);
        }
        void saveData()
        {
            if (_them)
            {
                var newRoom = new Rooms
                {
                    RoomNumber = int.Parse(txtRoomNumber.Text),
                    Floor = int.Parse(cbxFoor.Text),
                    Type = cbxType.Text,
                    Capacity = int.Parse(txtCapaity.Text),
                    Price = decimal.Parse(txtPrice.Text),
                    Status = RoomStatus.Empty,
                    DateCreate = DateTime.Now,
                };

                AddRoomToDatabase(newRoom);
                MessageBox.Show("Đã thêm phòng mới.");
            }
            else
            {
                var editedRoom = new Rooms
                {
                    RoomId = roomId, 
                    RoomNumber = int.Parse(txtRoomNumber.Text),
                    Floor = int.Parse(cbxFoor.Text),
                    Type = cbxType.Text,
                    Capacity = int.Parse(txtCapaity.Text),
                    Price = decimal.Parse(txtPrice.Text),
                    Status = 0,
                    DateCreate = DateTime.Now,
                };

                UpdateRoomInDatabase(editedRoom);
                MessageBox.Show("Cập nhật phòng thành công.");
            }
        }

        private void AddRoomToDatabase(Rooms newRoom)
        {
            string query = @"INSERT INTO Rooms (RoomNumber, Floor, Type, Capacity, Price, Status, CheckInTime)
                     VALUES (@RoomNumber, @Floor, @Type, @Capacity, @Price, @Status, @DateCreate)";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@RoomNumber", newRoom.RoomNumber),
        new SqlParameter("@Floor", newRoom.Floor),
        new SqlParameter("@Type", newRoom.Type),
        new SqlParameter("@Capacity", newRoom.Capacity),
        new SqlParameter("@Price", newRoom.Price),
        new SqlParameter("@Status", (int)newRoom.Status),
        new SqlParameter("@DateCreate", (object)newRoom.DateCreate ?? DBNull.Value)
            };

            try
            {
                dbHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm phòng mới: {ex.Message}");
            }
        }
        private void UpdateRoomInDatabase(Rooms room)
        {
            string query = @"UPDATE Rooms SET 
                        RoomNumber = @RoomNumber,
                        Floor = @Floor,
                        Type = @Type,
                        Capacity = @Capacity,
                        Price = @Price,
                        Status = @Status,
                        DateCreate = @DateCreate
                     WHERE RoomId = @RoomId";

            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@RoomId", room.RoomId),
        new SqlParameter("@RoomNumber", room.RoomNumber),
        new SqlParameter("@Floor", room.Floor),
        new SqlParameter("@Type", room.Type),
        new SqlParameter("@Capacity", room.Capacity),
        new SqlParameter("@Price", room.Price),
        new SqlParameter("@Status", (int)room.Status),
        new SqlParameter("@DateCreate", (object)room.DateCreate ?? DBNull.Value)
            };

            dbHelper.ExecuteNonQuery(query, parameters);
        }

        private void toolEdit_Click(object sender, EventArgs e)
        {      
            _them = false;        
            showHide(false);
        }

        private void toolDelete_Click(object sender, EventArgs e)
        {
            if (_id < 0 || _id >= dgvRooms.Rows.Count)
            {
                MessageBox.Show("Vui lòng chọn phòng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phòng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    // Giả sử bạn có hàm DeleteRoomInDatabase(int roomId) để xóa phòng trong DB
                    DeleteRoomInDatabase(roomId);

                    MessageBox.Show("Xóa phòng thành công.");

                    LoadRooms(); // Tải lại danh sách phòng
                    _id = -1;

                    // Clear form
                    txtRoomNumber.Text = "";
                    cbxFoor.Text = "";
                    cbxType.Text = "";
                    txtCapaity.Text = "";
                    txtPrice.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa phòng: " + ex.Message);
                }
            }

        }
        public void DeleteRoomInDatabase(int roomId)
        {
            string sql = "DELETE FROM Rooms WHERE RoomId = @RoomId";
            SqlParameter param = new SqlParameter("@RoomId", roomId);

            int affectedRows = dbHelper.ExecuteNonQuery(sql, param);
            if (affectedRows == 0)
            {
                throw new Exception($"Không tìm thấy phòng với RoomId = {roomId} để xóa.");
            }
        }

    }
}
