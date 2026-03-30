using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Zachet_Mirzaeva.Models;

namespace Zachet_Mirzaeva.Windows
{
    /// <summary>
    /// Логика взаимодействия для EventsWindow.xaml
    /// </summary>
    public partial class EventsWindow : Window
    {
        List<Events> _events;
        public EventsWindow()
        {
            InitializeComponent();
            LoadEvents();
        }

        private void LoadEvents()
        {
            _events = App.context.Events.ToList();
            DataGridItems.ItemsSource = _events;
        }
       

        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_events == null)
                return;
            string text = SearchTb.Text.ToLower();

            var FilteredUsers = _events.Where(u => u.EventName.ToLower().Contains(text) || u.EventDate.ToString().Contains(text) || u.Location.ToLower().Contains(text)).ToList();
            DataGridItems.ItemsSource = FilteredUsers;
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridItems.SelectedItem is Events selectedEvents)
            {
                App.context.Events.Remove(selectedEvents);
                App.context.SaveChanges();
                LoadEvents();
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTb.Text) || string.IsNullOrWhiteSpace(DateTb.Text) || string.IsNullOrWhiteSpace(LocationTb.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }
            else
            {
                var newEvents = new Events
                {
                    EventName = NameTb.Text,
                    EventDate = Convert.ToDateTime(DateTb.Text), 
                    Location = LocationTb.Text
                };
                App.context.Events.Add(newEvents);
                App.context.SaveChanges();

                LoadEvents();
            }
        }
    }
}
