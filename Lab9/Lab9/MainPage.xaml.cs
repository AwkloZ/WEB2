using SQLite;

namespace Lab9
{
    public partial class MainPage : ContentPage
    {
        SQLiteConnection conn;


        public MainPage()
        {
            InitializeComponent();
         
            var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "entities.db");
            conn = new SQLiteConnection(dbPath);

            conn.CreateTable<Appointment>(); // Create the table if it does not exist
            var bb = conn.Table<Appointment>();
            myListView.ItemsSource = bb; // to display the appointment table content 

        }

        private void add_Clicked(object sender, EventArgs e)
        {
            var newAppointment = new Appointment();

            newAppointment.Title = txt1.Text;
            newAppointment.Description = txt2.Text;
            newAppointment.Time = tpick.Time;
            newAppointment.Day = dpick.Date;
            conn.Insert(newAppointment);

            txt1.Text = "";
            txt2.Text = "";
            tpick.Time = new TimeSpan(0, 00, 00);
            dpick.Date = DateTime.Now;

            var bb = conn.Table<Appointment>();
            myListView.ItemsSource = bb; // to display the new appointment table content 
        }


        private void SwipeItem_Invoked_2(object sender, EventArgs e)
        {
            var selectedPt = sender as SwipeItem;
            var app = selectedPt.BindingContext as Appointment;
            var cc = conn.Delete<Appointment>(app.Id); // Id is the primary key

            var bb = conn.Table<Appointment>();
            myListView.ItemsSource = bb;
        }
        private void SwipeItem_Invoked_1(object sender, EventArgs e)
        {
            var selectedPt = sender as SwipeItem;
            var app = selectedPt.BindingContext as Appointment;
            lbl.Text = Convert.ToString(app.Id); // getting the appointment id
            txt1.Text = app.Title;                         // showing all appointment content 
            txt2.Text = app.Description;
            tpick.Time = app.Time;
            dpick.Date = app.Day;
            btn1.IsVisible = false;
            btn2.IsVisible = true;

        }
        private void update_Clicked2(object sender, EventArgs e)
        {
            var pt = new Appointment();
            pt.Id = Convert.ToInt16(lbl.Text);
            pt.Title = txt1.Text;                // update the appointment content
            pt.Description = txt2.Text;
            pt.Time = tpick.Time;
            pt.Day = dpick.Date;

            conn.Update(pt);
            var bb = conn.Table<Appointment>();
            myListView.ItemsSource = bb;

            btn1.IsVisible = true;
            btn2.IsVisible = false;

            txt1.Text = "";
            txt2.Text = "";
            tpick.Time = new TimeSpan(0, 00, 00);
            dpick.Date = DateTime.Now;
        }

    }
}
