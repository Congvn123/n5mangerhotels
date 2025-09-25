using BusinessLayer;
using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppHotelManager
{
    public partial class Menu : Form
    {
        public event EventHandler login;
        private List<Rooms> rooms = new List<Rooms>();
        List<RoomHistory> roomHistories = new List<RoomHistory>();
        public Menu()
        {
            InitializeComponent();
            roomHistories = LoadRoomHistories();
            InitializeRoomData();
            InitializeFloors();
        }
        private void OnDataUpdated()
        {
            login?.Invoke(this, EventArgs.Empty);
        }
        private void RoomButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton?.Tag is Rooms selectedRoom)
            {

                var currentHistory = roomHistories
                    .Where(h => h.RoomId == selectedRoom.RoomId && h.CheckOutTime == null)
                    .OrderByDescending(h => h.CheckInTime)
                    .FirstOrDefault();

                BookingForm form = new BookingForm(selectedRoom, currentHistory);
                form.ShowDialog();

                roomHistories = LoadRoomHistories();  
                InitializeFloors();                  
            }
        }

        private void Menu_Load(object sender, EventArgs e)
        {



        }
        private List<RoomHistory> LoadRoomHistories()
        {
            var histories = new List<RoomHistory>();
            var db = new DatabaseHelper();

            string query = "SELECT * FROM RoomHistory";

            DataTable dt = db.ExecuteQuery(query);

            // Lấy danh sách cột từ DataTable
            var columns = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();

            foreach (DataRow row in dt.Rows)
            {
                var history = new RoomHistory();

                if (columns.Contains("Id"))
                    history.Id = Convert.ToInt32(row["Id"]);

                if (columns.Contains("RoomId"))
                    history.RoomId = Convert.ToInt32(row["RoomId"]);

                if (columns.Contains("CustomerId"))
                    history.CustomerId = Convert.ToInt32(row["CustomerId"]);

                if (columns.Contains("CheckInTime"))
                    history.CheckInTime = Convert.ToDateTime(row["CheckInTime"]);

                if (columns.Contains("CheckOutTime"))
                    history.CheckOutTime = row["CheckOutTime"] == DBNull.Value
                        ? (DateTime?)null
                        : Convert.ToDateTime(row["CheckOutTime"]);

                if (columns.Contains("Note"))
                    history.Note = row["Note"]?.ToString();

                if (columns.Contains("DateCreate"))
                    history.DateCreate = Convert.ToDateTime(row["DateCreate"]);

                histories.Add(history);
            }

            return histories;
        }


        private void InitializeFloors()
        {
            tabControlFloors.TabPages.Clear();

            var groupedByFloor = rooms.GroupBy(r => r.Floor).OrderBy(f => f.Key);

            // Load icon 1 lần ngoài vòng lặp
            string appPath = Application.StartupPath;
            string imagePath = Path.Combine(appPath, "images", "bed_room.png");
            Image resizedIcon = null;
            if (File.Exists(imagePath))
            {
                using (var roomIcon = Image.FromFile(imagePath))
                {
                    resizedIcon = new Bitmap(roomIcon, new Size(32, 32));
                }
            }

            foreach (var floorGroup in groupedByFloor)
            {
                var tabPage = new TabPage($"Tầng {floorGroup.Key}");

                FlowLayoutPanel flowPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true,
                    Padding = new Padding(50, 8, 0, 0),
                };

                foreach (var room in floorGroup)
                {
                    var latestHistory = roomHistories
                       .Where(h => h.RoomId == room.RoomId && h.CheckOutTime == null)
                       .OrderByDescending(h => h.CheckInTime)
                       .FirstOrDefault();

                    string checkInText = latestHistory != null
                        ? $"Đang ở từ: {latestHistory.CheckInTime:HH:mm dd/MM/yyyy}"
                        : "Chưa nhận phòng";

                    var roomButton = new Button
                    {
                        Width = 200,
                        Height = 120,
                        Margin = new Padding(20),
                        BackColor = GetRoomColor(room.Status),
                        ForeColor = Color.FromArgb(54, 69, 79),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
                        TextAlign = ContentAlignment.TopLeft,
                        Image = resizedIcon,
                        ImageAlign = ContentAlignment.TopRight,
                        TextImageRelation = TextImageRelation.TextBeforeImage,
                        Text = $"Phòng {room.RoomNumber}\n" +
                               $"Loại: {room.Type}\n" +
                               $"Giá: {room.Price:#,##0}đ\n" +
                               $"Sức chứa: {room.Capacity} người\n" +
                               checkInText
                    };

                    roomButton.FlatAppearance.BorderColor = Color.FromArgb(176, 190, 197);
                    roomButton.FlatAppearance.BorderSize = 1;

                    var tooltip = new ToolTip();
                    tooltip.SetToolTip(roomButton,
                        $"Phòng {room.RoomNumber}\n" +
                        $"Loại phòng: {room.Type}\n" +
                        $"Giá tiền: {room.Price:#,##0}đ\n" +
                        $"Sức chứa: {room.Capacity} người\n" +
                        checkInText);

                    roomButton.Tag = room;
                    roomButton.Click += RoomButton_Click;

                    flowPanel.Controls.Add(roomButton);
                }

                tabPage.Controls.Add(flowPanel);
                tabControlFloors.TabPages.Add(tabPage);
            }
        }

        private void InitializeRoomData()
        {
            rooms = new List<Rooms>();
            var db = new DatabaseHelper();

            string query = "SELECT RoomId, RoomNumber, Floor, Type, Capacity, Price, Status, DateCreate FROM Rooms";

            DataTable dt = db.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                var room = new Rooms
                {
                    RoomId = Convert.ToInt32(row["RoomId"]),
                    RoomNumber = Convert.ToInt32(row["RoomNumber"]),
                    Floor = Convert.ToInt32(row["Floor"]),
                    Type = row["Type"].ToString(),
                    Capacity = Convert.ToInt32(row["Capacity"]),
                    Price = Convert.ToDecimal(row["Price"]),
                    Status = (RoomStatus)Convert.ToInt32(row["Status"]),
                   
                };

                rooms.Add(room);
            }
        }



        private void RoomButton_Click(object sender, EventArgs e, Rooms room)
        {
            string statusText = room.Status.ToString();

            string checkInText = "";
            string checkOutText = "";

            if (room.CurrentHistory != null)
            {
                checkInText = $"Đã nhận lúc: {room.CurrentHistory.CheckInTime:HH:mm dd/MM}";
                checkOutText = room.CurrentHistory.CheckOutTime.HasValue
                    ? $"\nTrả phòng lúc: {room.CurrentHistory.CheckOutTime.Value:HH:mm dd/MM}"
                    : "\nChưa trả phòng";
            }
            else
            {
                checkInText = "Chưa nhận phòng";
            }

            string message = $"Phòng {room.RoomNumber} - {room.Type}\n" +
                             $"Trạng thái: {statusText}\n" +
                             $"Giá: {room.Price:#,##0}đ\n" +
                             $"Sức chứa: {room.Capacity} người\n" +
                             $"{checkInText}{checkOutText}\n\n" +
                             (room.Status == RoomStatus.Empty
                                ? "Bạn có muốn đặt phòng này?"
                                : "Phòng không sẵn sàng để đặt.");

            DialogResult result = MessageBox.Show(message, "Thông tin phòng", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes && room.Status == RoomStatus.Empty)
            {
                room.Status = RoomStatus.Booked;

                // Tạo lịch sử mới
                var newHistory = new RoomHistory
                {
                    RoomId = room.RoomId,
                    CustomerId = 1, // hoặc chọn từ màn đặt phòng
                    CheckInTime = DateTime.Now,
                    CheckOutTime = null,
                    Note = "Đặt trực tiếp từ UI"
                };

                // TODO: Lưu vào DB nếu cần
                room.CurrentHistory = newHistory;

                MessageBox.Show("Đặt phòng thành công!");
                InitializeFloors();
            }
        }




        private Color GetRoomColor(RoomStatus status)
        {
            switch (status)
            {
                case RoomStatus.Empty:
                    return Color.FromArgb(200, 230, 201);
                case RoomStatus.Booked:
                    return Color.FromArgb(255, 204, 203);
                case RoomStatus.Occupied:
                    return Color.FromArgb(255, 249, 196);
                default:
                    return Color.FromArgb(224, 224, 224);
            }
        }

        private void Menu_FormClosing(object sender, FormClosingEventArgs e)
        {
            OnDataUpdated();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                // Nếu bỏ trống, hiện tất cả phòng
                InitializeFloors();
            }
            else
            {
                // Lọc danh sách phòng theo mã phòng chứa chuỗi nhập
                int roomNumberFilter;
                bool isNumber = int.TryParse(searchText, out roomNumberFilter);

                var filteredRooms = new List<Rooms>();

                if (isNumber)
                {
                    // Tìm phòng có RoomNumber bằng với số nhập (hoặc chứa số đó)
                    filteredRooms = rooms.Where(r => r.RoomNumber.ToString().Contains(searchText)).ToList();
                }
                else
                {
                    // Nếu nhập không phải số, có thể bỏ qua hoặc clear danh sách
                    filteredRooms = new List<Rooms>();
                }

                // Cập nhật lại giao diện với danh sách phòng đã lọc
                UpdateFloorsWithFilteredRooms(filteredRooms);
                txtSearch.Focus();
            }
        }

        // Tạo hàm mới để cập nhật tabControlFloors với danh sách phòng truyền vào
        private void UpdateFloorsWithFilteredRooms(List<Rooms> filteredRooms)
        {
            tabControlFloors.TabPages.Clear();

            var groupedByFloor = filteredRooms.GroupBy(r => r.Floor).OrderBy(f => f.Key);

            foreach (var floorGroup in groupedByFloor)
            {
                var tabPage = new TabPage($"Tầng {floorGroup.Key}");

                FlowLayoutPanel flowPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true,
                    Padding = new Padding(50, 8, 0, 0),
                };

                foreach (var room in floorGroup)
                {
                    // Tạo button phòng giống như InitializeFloors (copy code tạo button)
                    string appPath = Application.StartupPath;
                    string imagePath = Path.Combine(appPath, "images", "bed_room.png");
                    Image roomIcon = Image.FromFile(imagePath);
                    Image resizedIcon = new Bitmap(roomIcon, new Size(32, 32));

                    // Lấy thông tin check-in từ CurrentHistory nếu có
                    string checkInText = room.CurrentHistory != null
                        ? $"Vào: {room.CurrentHistory.CheckInTime:HH:mm dd/MM/yyyy}"
                        : "Chưa nhận phòng";

                    var roomButton = new Button
                    {
                        Width = 200,
                        Height = 120,
                        Margin = new Padding(20),
                        BackColor = GetRoomColor(room.Status),
                        ForeColor = Color.FromArgb(54, 69, 79),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
                        TextAlign = ContentAlignment.TopLeft,
                        Image = resizedIcon,
                        ImageAlign = ContentAlignment.TopRight,
                        TextImageRelation = TextImageRelation.TextBeforeImage,
                        Text = $"Phòng {room.RoomNumber}\n" +
                               $"Loại: {room.Type}\n" +
                               $"Giá: {room.Price:#,##0}đ\n" +
                               $"Sức chứa: {room.Capacity} người\n" +
                               checkInText
                    };

                    roomButton.FlatAppearance.BorderColor = Color.FromArgb(176, 190, 197);
                    roomButton.FlatAppearance.BorderSize = 1;

                    var tooltip = new ToolTip();
                    tooltip.SetToolTip(roomButton,
                        $"Phòng {room.RoomNumber}\nLoại phòng: {room.Type}\nGiá tiền: {room.Price:#,##0}đ\nSức chứa: {room.Capacity} người\n" +
                        checkInText);

                    roomButton.Tag = room;
                    roomButton.Click += RoomButton_Click;

                    flowPanel.Controls.Add(roomButton);
                }
                tabPage.Controls.Add(flowPanel);
                tabControlFloors.TabPages.Add(tabPage);
            }
        }

        private void ShowRooms(List<Rooms> filteredRooms)
        {
            tabControlFloors.TabPages.Clear();

            var groupedByFloor = filteredRooms.GroupBy(r => r.Floor).OrderBy(g => g.Key);

            foreach (var floorGroup in groupedByFloor)
            {
                var tabPage = new TabPage($"Tầng {floorGroup.Key}");

                FlowLayoutPanel flowPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true,
                    Padding = new Padding(50, 8, 0, 0),
                };

                // Load icon một lần ngoài vòng lặp
                string appPath = Application.StartupPath;
                string imagePath = Path.Combine(appPath, "images", "bed_room.png");
                Image roomIcon = Image.FromFile(imagePath);
                Image resizedIcon = new Bitmap(roomIcon, new Size(32, 32));

                foreach (var room in floorGroup)
                {
                    // Lấy thời gian check-in nếu có trong lịch sử chưa trả phòng
                    string checkInText = (room.CurrentHistory != null && room.CurrentHistory.CheckInTime != null)
                     ? $"Vào: {room.CurrentHistory.CheckInTime:HH:mm dd/MM/yyyy}"
                     : "Chưa nhận phòng";


                    var roomButton = new Button
                    {
                        Width = 200,
                        Height = 120,
                        Margin = new Padding(20),
                        BackColor = GetRoomColor(room.Status),
                        ForeColor = Color.FromArgb(54, 69, 79),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold),
                        TextAlign = ContentAlignment.TopLeft,
                        Image = resizedIcon,
                        ImageAlign = ContentAlignment.TopRight,
                        TextImageRelation = TextImageRelation.TextBeforeImage,
                        Text = $"Phòng {room.RoomNumber}\nLoại: {room.Type}\nGiá: {room.Price:#,##0}đ\nSức chứa: {room.Capacity} người\n" + checkInText
                    };

                    roomButton.FlatAppearance.BorderColor = Color.FromArgb(176, 190, 197);
                    roomButton.FlatAppearance.BorderSize = 1;

                    var tooltip = new ToolTip();
                    tooltip.SetToolTip(roomButton,
                        $"Phòng {room.RoomNumber}\nLoại phòng: {room.Type}\nGiá tiền: {room.Price:#,##0}đ\nSức chứa: {room.Capacity} người\n" + checkInText);

                    roomButton.Tag = room;
                    roomButton.Click += RoomButton_Click;

                    flowPanel.Controls.Add(roomButton);
                }


                tabPage.Controls.Add(flowPanel);
                tabControlFloors.TabPages.Add(tabPage);
            }
        }


        private void cbxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedStatus = cbxStatus.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedStatus))
                return;

            List<Rooms> filteredRooms;


            switch (selectedStatus)
            {
                case "Phòng trống":
                    filteredRooms = rooms.Where(r => (int)r.Status == 0).ToList();
                    break;

                case "Chuẩn bị đến":
                    filteredRooms = rooms.Where(r => (int)r.Status == 1).ToList();
                    break;

                case "Đang ở":
                    filteredRooms = rooms.Where(r => (int)r.Status == 2).ToList();
                    break;

                case "Tất cả":
                default:
                    filteredRooms = rooms;
                    break;
            }

            ShowRooms(filteredRooms);
        }

        private void managerRoomsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Roms roms = new Roms(); 
            roms.ShowDialog();
        }
    }

}
