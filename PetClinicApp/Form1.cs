using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PetClinicApp
{
    public partial class Form1 : Form
    {
        // سطر الاتصال الخاص بك
        string connString = @"Data Source=DESKTOP-9CR3607;Initial Catalog=libaray;Integrated Security=True;TrustServerCertificate=True";

        // العناصر الرئيسية
        Panel sidebar, mainBody;
        DataGridView dgView;
        TextBox txtID, txtName, txtType, txtOwner, txtContact;

        public Form1()
        {
            InitializeComponent();
            // تشغيل بناء الواجهة عند التحميل
            this.Load += (s, e) => BuildMainLayout();
        }

        private void BuildMainLayout()
        {
            this.Size = new Size(1200, 800);
            this.BackColor = Color.FromArgb(242, 235, 222); // اللون الكريمي من صورتك
            this.Text = "Pet Clinic Management System";
            this.Controls.Clear();

            // 1. القائمة الجانبية (Sidebar)
            sidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(232, 222, 202) };
            Label logo = new Label { Text = "🐾 PetCare", ForeColor = Color.FromArgb(45, 66, 91), Font = new Font("Segoe UI", 22, FontStyle.Bold), Location = new Point(25, 30), AutoSize = true };
            sidebar.Controls.Add(logo);

            // أزرار التنقل
            string[] menuItems = { "Dashboard", "Patients", "Appointments", "Billing", "Inventory" };
            for (int i = 0; i < menuItems.Length; i++)
            {
                string page = menuItems[i];
                Button btn = new Button
                {
                    Text = page,
                    Top = 120 + (i * 50),
                    Left = 10,
                    Width = 210,
                    Height = 40,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.FromArgb(45, 66, 91),
                    Font = new Font("Segoe UI", 10)
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => ShowPage(page); // برمجة الزرار لفتح الصفحة
                sidebar.Controls.Add(btn);
            }

            // 2. الحاوية الرئيسية (المكان اللي الصفحات بتفتح فيه)
            mainBody = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            this.Controls.Add(mainBody);
            this.Controls.Add(sidebar);

            ShowPage("Dashboard"); // فتح الداشبورد كصفحة أولى
        }

        private void ShowPage(string pageName)
        {
            mainBody.Controls.Clear(); // مسح الصفحة الحالية

            if (pageName == "Dashboard")
            {
                RenderDashboard();
            }
            else
            {
                Label lbl = new Label { Text = "Welcome to " + pageName + " Page", Font = new Font("Segoe UI", 25, FontStyle.Bold), Location = new Point(50, 50), AutoSize = true, ForeColor = Color.Gray };
                mainBody.Controls.Add(lbl);
            }
        }

        private void RenderDashboard()
        {
            // رسم الكروت الإحصائية
            AddStatCard("Upcoming Appointments", "15", 30, 150);
            AddStatCard("New Patients This Week", "8", 310, 150);
            AddStatCard("Stock Alerts", "3", 590, 150);

            // عنوان الصفحة
            Label lblTitle = new Label { Text = "Dashboard", Font = new Font("Segoe UI", 20, FontStyle.Bold), Location = new Point(30, 20), AutoSize = true };
            mainBody.Controls.Add(lblTitle);

            // منطقة الإدخال (Inputs)
            txtID = CreateInput("ID", 30, 100, 60);
            txtName = CreateInput("Patient Name", 100, 100, 150);
            txtType = CreateInput("Type", 260, 100, 100);
            txtOwner = CreateInput("Owner", 370, 100, 120);
            txtContact = CreateInput("Contact", 500, 100, 120);

            Button btnSave = new Button
            {
                Text = "Save Data",
                Location = new Point(640, 96),
                Width = 110,
                Height = 35,
                BackColor = Color.FromArgb(43, 144, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnSave.Click += (s, e) => AddToSQL();

            // الجدول
            dgView = new DataGridView
            {
                Location = new Point(30, 320),
                Size = new Size(850, 400),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            dgView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 66, 91);
            dgView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgView.EnableHeadersVisualStyles = false;

            mainBody.Controls.Add(dgView);
            mainBody.Controls.Add(btnSave);
            mainBody.Controls.AddRange(new Control[] { txtID, txtName, txtType, txtOwner, txtContact });

            LoadDataFromSQL();
        }

        // دالة المساعدة للكروت
        private void AddStatCard(string title, string value, int x, int y)
        {
            Panel card = new Panel { Location = new Point(x, y), Size = new Size(250, 130), BackColor = Color.White };
            Label l1 = new Label { Text = title, Font = new Font("Segoe UI", 9), Location = new Point(10, 10), AutoSize = true };
            Label l2 = new Label { Text = value, Font = new Font("Segoe UI", 25, FontStyle.Bold), Location = new Point(80, 50), AutoSize = true, ForeColor = Color.Teal };
            card.Controls.Add(l1); card.Controls.Add(l2);
            mainBody.Controls.Add(card);
        }

        private TextBox CreateInput(string p, int x, int y, int w) => new TextBox { Location = new Point(x, y), Width = w, PlaceholderText = p };

        public void LoadDataFromSQL()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Table_1", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgView.DataSource = dt;
                }
                catch { }
            }
        }

        public void AddToSQL()
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                try
                {
                    string q = "INSERT INTO Table_1 (ID, [Patient Name], Type, [Last Visit], Owner, Contact) VALUES (@id, @n, @t, GETDATE(), @o, @c)";
                    SqlCommand cmd = new SqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@t", txtType.Text);
                    cmd.Parameters.AddWithValue("@o", txtOwner.Text);
                    cmd.Parameters.AddWithValue("@c", txtContact.Text);
                    conn.Open(); cmd.ExecuteNonQuery(); conn.Close();
                    LoadDataFromSQL();
                    MessageBox.Show("تم الحفظ بنجاح!");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}