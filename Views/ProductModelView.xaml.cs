using Smagin_2025_10_15.Models;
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

namespace Smagin_2025_10_15.Views
{
    /// <summary>
    /// Логика взаимодействия для ProductModelView.xaml
    /// </summary>
    public partial class ProductModelView : UserControl
    {
        public int IdProduct { get; set; }

        public string ArticleProduct { get; set; } = null!;

        public string NameProduct { get; set; } = null!;

        public string? UnitOfMeasurementProduct { get; set; }

        public decimal PriceProduct { get; set; }

        public int? CurrentDiscountProduct { get; set; }

        public int? QuantityInStockProduct { get; set; }

        public string? DescriptionProduct { get; set; }

        public string? PhotoProduct { get; set; }

        public int? IdSupplier { get; set; }

        public int? IdManufacturer { get; set; }

        public int? IdProductCategory { get; set; }

        public int? IdWarehouse { get; set; }

        public virtual Manufacturer? IdManufacturerNavigation { get; set; }

        public virtual ProductCategory? IdProductCategoryNavigation { get; set; }

        public virtual Supplier? IdSupplierNavigation { get; set; }

        public virtual PickUpPpoint? IdWarehouseNavigation { get; set; }

        public ProductModelView(Product source)
        {
            InitializeComponent();
            
            IdProduct = source.IdProduct;
            ArticleProduct = source.ArticleProduct;
            NameProduct = source.NameProduct;
            UnitOfMeasurementProduct = source.UnitOfMeasurementProduct;
            PriceProduct = source.PriceProduct;
            CurrentDiscountProduct = source.CurrentDiscountProduct;
            QuantityInStockProduct = source.QuantityInStockProduct;
            DescriptionProduct = source.DescriptionProduct;
            PhotoProduct = source.PhotoProduct;
            IdSupplier = source.IdSupplier;
            IdManufacturer = source.IdManufacturer;
            IdProductCategory = source.IdProductCategory;
            IdWarehouse = source.IdWarehouse;

            IdManufacturerNavigation = source.IdManufacturerNavigation;
            IdProductCategoryNavigation = source.IdProductCategoryNavigation;
            IdSupplierNavigation = source.IdSupplierNavigation;
            IdWarehouseNavigation = source.IdWarehouseNavigation;

            Draw();
        }

        public void Draw()
        {
            if (CurrentDiscountProduct >= 15)
            {
                Back.Background = new SolidColorBrush(Color.FromRgb(46, 139, 87));
            }
            if (CurrentDiscountProduct != 0)
            {
                Price.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                Price.TextDecorations = TextDecorations.Strikethrough;
                PriceCurrent.Text = " " + ((float)(PriceProduct -
                    (PriceProduct * CurrentDiscountProduct / 100.0m))).ToString();
            }
            if (QuantityInStockProduct == 0)
            {
                Back.Background = new SolidColorBrush(Color.FromRgb(0, 191, 255));
            }
        }
    }
}
