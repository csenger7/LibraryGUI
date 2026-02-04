using LibraryGUI.data;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LibraryGUI.Views
{
    /// <summary>
    /// Interaction logic for ShowData.xaml
    /// </summary>
    public partial class ShowData : Page
    {

        Read Read = new Read();
        public ShowData()
        {
            InitializeComponent();
        }

        private void authors_Click(object sender, RoutedEventArgs e)
        {
            dataGrid1.ItemsSource = Read.Readauthors();
        }

        private void books_Click(object sender, RoutedEventArgs e)
        {
            dataGrid1.ItemsSource = Read.ReadBooks();
        }

        private void categories_Click(object sender, RoutedEventArgs e)
        {
            dataGrid1.ItemsSource = Read.Readcategories();
        }
    }
}

