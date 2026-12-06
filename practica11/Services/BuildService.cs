using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using practica11.Models;

namespace practica11.Services
{
    public static class BuildService
    {
        private static readonly List<basepart_> Items = new List<basepart_>();

        public static IReadOnlyList<basepart_> Current
        {
            get { return Items; }
        }

        public static decimal Total
        {
            get { return Items.Sum(p => p.price); }
        }

        public static int Count
        {
            get { return Items.Count; }
        }

        public static bool Add(basepart_ part, out string message)
        {
            if (part == null)
            {
                message = "Не выбрана деталь.";
                return false;
            }

            if (Items.Any(p => p.id == part.id))
            {
                message = "Эта деталь уже добавлена в сборку.";
                return false;
            }

            if (part.parttypeid != 8)
            {
                var existing = Items.FirstOrDefault(p => p.parttypeid == part.parttypeid);
                if (existing != null)
                {
                    Items.Remove(existing);
                    Items.Add(part);
                    message = string.Format("Заменено: «{0}» → «{1}».", existing.name, part.name);
                    return true;
                }
            }

            Items.Add(part);
            message = string.Format("Добавлено: «{0}».", part.name);
            return true;
        }

        public static void Remove(int partId)
        {
            var part = Items.FirstOrDefault(p => p.id == partId);
            if (part != null)
            {
                Items.Remove(part);
            }
        }

        public static void Clear()
        {
            Items.Clear();
        }

        public static int Save(string name, string author)
        {
            using (var db = new practica11Entities())
            {
                db.Configuration.LazyLoadingEnabled = false;

                using (var transaction = db.Database.BeginTransaction())
                {
                    var assembly = new assembly_
                    {
                        name = name,
                        author = author
                    };

                    db.assembly_.Add(assembly);
                    db.SaveChanges();

                    foreach (var part in Items)
                    {
                        db.partassembly_.Add(new partassembly_
                        {
                            assemblyid = assembly.id,
                            partid = part.id
                        });
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    Items.Clear();
                    return assembly.id;
                }
            }
        }

        public static List<SavedBuildItem> GetSavedBuilds()
        {
            using (var db = new practica11Entities())
            {
                db.Configuration.LazyLoadingEnabled = false;

                var assemblies = db.assembly_.OrderByDescending(a => a.id).ToList();
                var links = db.partassembly_.ToList();
                var partIds = links.Select(l => l.partid).Distinct().ToList();
                var parts = new ComponentService().GetPartsByIds(partIds);
                var partsById = parts.ToDictionary(p => p.id);

                var result = new List<SavedBuildItem>();

                foreach (var assembly in assemblies)
                {
                    var buildParts = new List<basepart_>();

                    foreach (var link in links.Where(l => l.assemblyid == assembly.id))
                    {
                        basepart_ part;
                        if (partsById.TryGetValue(link.partid, out part))
                        {
                            buildParts.Add(part);
                        }
                    }

                    result.Add(new SavedBuildItem
                    {
                        Assembly = assembly,
                        Parts = buildParts
                    });
                }

                return result;
            }
        }
    }
}
