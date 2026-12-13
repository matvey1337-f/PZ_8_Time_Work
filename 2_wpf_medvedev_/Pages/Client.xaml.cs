using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using _2_wpf_medvedev_.Models;

namespace _2_wpf_medvedev_.Pages
{
    public partial class Client : Page
    {
        private User _currentUser;
        private string _currentRole;
        private DispatcherTimer _timer;

        public Client(User user, string role)
        {
            InitializeComponent();
            _currentUser = user;
            _currentRole = role;

            TxtRole.Text = $"Роль: {_currentRole}";

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            UpdateGreeting();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan endOfDay = new TimeSpan(19, 0, 1); // 19:00:01

            if (now >= endOfDay)
            {
                _timer.Stop();
                MessageBox.Show("Рабочий день окончен. Сеанс завершен", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.Navigate(new Autho());
                return;
            }

            UpdateGreeting();

            TimeSpan timeLeft = new TimeSpan(19, 0, 0) - now;
            TxtTimer.Text = $"До конца смены: {timeLeft.Hours:D2}:{timeLeft.Minutes:D2}:{timeLeft.Seconds:D2}";
        }

        private void UpdateGreeting()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            string greeting = "";
            string fio = "Гость";
            if (_currentUser != null)
            {
                fio = string.Join(" ", new[] { _currentUser.LastName, _currentUser.FirstName, _currentUser.Patronymic }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));
            }

            if (now >= new TimeSpan(10, 0, 0) && now <= new TimeSpan(12, 0, 59))
                greeting = "Доброе утро";
            else if (now >= new TimeSpan(12, 1, 0) && now <= new TimeSpan(17, 0, 59))
                greeting = "Добрый день";
            else if (now >= new TimeSpan(17, 1, 0) && now <= new TimeSpan(19, 0, 0))
                greeting = "Добрый вечер";
            else
                greeting = "Здравствуйте";

            TxtGreeting.Text = $"{greeting}, {fio}!";
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            NavigationService?.Navigate(new Autho());
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _timer?.Stop();
        }
    }
}