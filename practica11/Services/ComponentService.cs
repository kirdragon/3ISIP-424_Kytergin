using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace practica11.Services
{
    public class ComponentService
    {
        private static IQueryable<basepart_> WithDetails(practica11Entities db)
        {
            db.Configuration.LazyLoadingEnabled = false;

            return db.basepart_
                .Include(b => b.manufacturer_)
                .Include(b => b.parttype_)
                .Include(b => b.cpu_.socket_)
                .Include(b => b.gpu_.gpuinterface_)
                .Include(b => b.ram_.memorytype_)
                .Include(b => b.motherboard_.socket_)
                .Include(b => b.motherboard_.formfactor_)
                .Include(b => b.motherboard_.memorytype_)
                .Include(b => b.case_.casesize_)
                .Include(b => b.case_.boardformfactorcase_)
                .Include(b => b.powersupply_.certificate_)
                .Include(b => b.powersupply_.fandimension_)
                .Include(b => b.processorcooler_.fandimension_)
                .Include(b => b.processorcooler_.socketprocessorcooler_)
                .Include(b => b.storagedevice_.storagedevicetype_)
                .Include(b => b.storagedevice_.storagedeviceinterface_)
                .Include(b => b.storagedevice_.hdd_)
                .Include(b => b.storagedevice_.ssd_);
        }

        public List<basepart_> GetComponents(string searchText, int manufacturerId, int partTypeId)
        {
            using (var db = new practica11Entities())
            {
                var query = WithDetails(db);

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    string search = searchText.Trim();
                    query = query.Where(c => c.name.Contains(search));
                }

                if (manufacturerId > 0)
                {
                    query = query.Where(c => c.manufacturerid == manufacturerId);
                }

                if (partTypeId > 0)
                {
                    query = query.Where(c => c.parttypeid == partTypeId);
                }

                return query.OrderBy(c => c.name).ToList();
            }
        }

        public List<basepart_> GetPartsByIds(IEnumerable<int> ids)
        {
            var idList = ids == null ? new List<int>() : ids.Distinct().ToList();
            if (idList.Count == 0)
            {
                return new List<basepart_>();
            }

            using (var db = new practica11Entities())
            {
                return WithDetails(db)
                    .Where(c => idList.Contains(c.id))
                    .ToList();
            }
        }

        public List<manufacturer_> GetManufacturers()
        {
            using (var db = new practica11Entities())
            {
                return db.manufacturer_.OrderBy(m => m.name).ToList();
            }
        }

        public List<parttype_> GetPartTypes()
        {
            using (var db = new practica11Entities())
            {
                return db.parttype_.OrderBy(t => t.id).ToList();
            }
        }
    }
}
