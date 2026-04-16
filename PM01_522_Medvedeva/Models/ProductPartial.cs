using System;
using System.IO;

namespace PM01_522_Medvedeva
{
    public partial class Products
    {
        public bool IsDiscount
        {
            get
            {
                return DiscountProcent > 10;
            }
        }

        public decimal PriceWithDiscount
        {
            get
            {
                if (DiscountProcent <= 0)
                    return Price;

                return Math.Round(Price * (100 - DiscountProcent) / 100m, 2);
            }
        }

        public string DisplayImagePath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ImagePath) || !File.Exists(ImagePath))
                    return "/Resourse/picture.png";

                return ImagePath;
            }
        }
    }
}