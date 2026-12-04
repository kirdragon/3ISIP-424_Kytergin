using System.Collections.Generic;
using System.Linq;

namespace practica11
{
    public class ComponentService
    {
        public List<basepart_> GetAllComponents()
        {
            using (var db = new practica11Entities())
            {
                return db.basepart_.ToList();
            }
        }

        public List<basepart_> SearchComponents(string searchText)
        {
            using (var db = new practica11Entities())
            {
                var components = db.basepart_.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    components = components.Where(c => c.name.Contains(searchText));
                }

                return components.ToList();
            }
        }

        public List<basepart_> GetComponentsByManufacturer(int manufacturerId)
        {
            using (var db = new practica11Entities())
            {
                return db.basepart_
                    .Where(c => c.manufacturerid == manufacturerId)
                    .ToList();
            }
        }

        public List<manufacturer_> GetManufacturers()
        {
            using (var db = new practica11Entities())
            {
                return db.manufacturer_.ToList();
            }
        }
    }
}