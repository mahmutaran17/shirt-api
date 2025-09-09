using System;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication1.Models.Repositories
{
    public static class ShirtRepository
    {
        private static List<Shirt> shirts = new List<Shirt>()
        {
            new Shirt{ShirtId = 1, Brand="Nike", Color= "Blue", Gender="Men", Price =500, Size = 10},
            new Shirt{ShirtId = 2, Brand="Adidas", Color= "Black", Gender="Men", Price =750, Size = 12},
            new Shirt{ShirtId = 3, Brand="MyBrand", Color= "White", Gender="Women", Price =300, Size = 8},
            new Shirt{ShirtId = 4, Brand="Puma", Color= "Red", Gender="Women", Price =450, Size = 10},
        };

        public static List<Shirt> GetShirts() => shirts;

        public static bool ShirtExist(int id) => shirts.Any(x => x.ShirtId == id);

        public static Shirt? GetShirtById(int id)
        {
            // id = 0 veya negatifse null dön
            if (id <= 0) return null;
            return shirts.FirstOrDefault(x => x.ShirtId == id);
        }

        public static Shirt? GetShirtByProperties(string? brand, string? gender, string? color, int? size)
        {
            return shirts.FirstOrDefault(x =>
                (brand == null || x.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase)) &&
                (gender == null || x.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase)) &&
                (color == null || x.Color.Equals(color, StringComparison.OrdinalIgnoreCase)) &&
                (size == null || x.Size == size)
            );
        }

        public static void AddShirt(Shirt shirt)
        {
            int maxId = shirts.Any() ? shirts.Max(x => x.ShirtId) : 0;
            shirt.ShirtId = maxId + 1;
            shirts.Add(shirt);
        }

        public static bool UpdateShirt(int id, Shirt updatedShirt)
        {
            var shirt = GetShirtById(id);
            if (shirt == null) return false;

            shirt.Brand = updatedShirt.Brand;
            shirt.Color = updatedShirt.Color;
            shirt.Gender = updatedShirt.Gender;
            shirt.Size = updatedShirt.Size;
            shirt.Price = updatedShirt.Price;
            return true;
        }

        public static bool DeleteShirt(int id)
        {
            var shirt = GetShirtById(id);
            if (shirt == null) return false;

            shirts.Remove(shirt);
            return true;
        }
    }
}
