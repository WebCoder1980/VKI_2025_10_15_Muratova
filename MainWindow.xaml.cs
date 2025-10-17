using Microsoft.EntityFrameworkCore;
using Smagin_2025_10_15.Models;
using Smagin_2025_10_15.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Smagin_2025_10_15
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<ProductModelView> Products { get; set; }
        public MainWindow()
        {
            InitializeComponent();

            using (SmaginMuratova20251015Context db = new SmaginMuratova20251015Context())
            {
                Products = db.Products
                .Select(i => new ProductModelView(i))
                .ToList();
            }

            listBoxProducts.ItemsSource = Products;

            Draw(Products);
        }

        private void Draw(List<ProductModelView> listBoxProducts)
        {
            foreach (ProductModelView i in listBoxProducts)
            {
                i.Draw();
            }
        }
    }
}