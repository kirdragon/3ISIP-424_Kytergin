using System;
using System.Collections.Generic;
using System.Linq;

namespace practica11.Models
{
    public class ComponentItem
    {
        public basepart_ Part { get; set; }

        public string Name
        {
            get { return Part == null ? string.Empty : Part.name; }
        }

        public string Manufacturer
        {
            get
            {
                if (Part == null || Part.manufacturer_ == null) return string.Empty;
                return Part.manufacturer_.name;
            }
        }

        public string TypeName
        {
            get { return PartDisplay.GetTypeName(Part == null ? 0 : Part.parttypeid); }
        }

        public string Specs
        {
            get { return PartDisplay.GetSpecs(Part); }
        }

        public decimal Price
        {
            get { return Part == null ? 0m : Part.price; }
        }
    }

    public class BuildLine
    {
        public BuildLine(basepart_ part)
        {
            Part = part;
        }

        public basepart_ Part { get; private set; }

        public string Name
        {
            get { return Part == null ? string.Empty : Part.name; }
        }

        public string TypeName
        {
            get { return PartDisplay.GetTypeName(Part == null ? 0 : Part.parttypeid); }
        }

        public string Manufacturer
        {
            get
            {
                if (Part == null || Part.manufacturer_ == null) return string.Empty;
                return Part.manufacturer_.name;
            }
        }

        public string Specs
        {
            get { return PartDisplay.GetSpecs(Part); }
        }

        public decimal Price
        {
            get { return Part == null ? 0m : Part.price; }
        }
    }

    public class SavedBuildItem
    {
        public assembly_ Assembly { get; set; }
        public List<basepart_> Parts { get; set; }

        public string Name
        {
            get { return Assembly == null ? string.Empty : Assembly.name; }
        }

        public string Author
        {
            get { return Assembly == null ? string.Empty : Assembly.author; }
        }

        public decimal Total
        {
            get { return Parts == null ? 0m : Parts.Sum(p => p.price); }
        }

        public string Summary
        {
            get
            {
                int count = Parts == null ? 0 : Parts.Count;
                return string.Format("{0} деталей · {1:N0} ₽", count, Total);
            }
        }
    }

    public static class PartDisplay
    {
        public static string GetTypeName(int partTypeId)
        {
            switch (partTypeId)
            {
                case 1: return "Процессор";
                case 2: return "Видеокарта";
                case 3: return "Оперативная память";
                case 4: return "Материнская плата";
                case 5: return "Корпус";
                case 6: return "Блок питания";
                case 7: return "Кулер";
                case 8: return "Накопитель";
                default: return "Комплектующее";
            }
        }

        public static string GetSpecs(basepart_ part)
        {
            if (part == null) return string.Empty;

            try
            {
                switch (part.parttypeid)
                {
                    case 1:
                        if (part.cpu_ == null) break;
                        return string.Format("{0} ядер · {1:0.0}–{2:0.0} ГГц · {3} МБ L3 · {4} · {5} Вт",
                            part.cpu_.numberofcores,
                            part.cpu_.basecorefrequency,
                            part.cpu_.maxcorefrequency,
                            part.cpu_.cachel3,
                            part.cpu_.socket_ == null ? "сокет не указан" : part.cpu_.socket_.name,
                            part.cpu_.thermalpower);

                    case 2:
                        if (part.gpu_ == null) break;
                        return string.Format("{0} ГБ · {1} бит · {2} · реком. БП {3} Вт",
                            part.gpu_.videomemory,
                            part.gpu_.memorybus,
                            part.gpu_.gpuinterface_ == null ? "интерфейс не указан" : part.gpu_.gpuinterface_.name,
                            part.gpu_.recommendpower.HasValue ? part.gpu_.recommendpower.Value.ToString() : "—");

                    case 3:
                        if (part.ram_ == null) break;
                        return string.Format("{0} ГБ ({1}×) · {2} · {3} МГц · {4}",
                            part.ram_.capacity,
                            part.ram_.count,
                            part.ram_.memorytype_ == null ? "тип не указан" : part.ram_.memorytype_.name,
                            part.ram_.ghz,
                            part.ram_.timings);

                    case 4:
                        if (part.motherboard_ == null) break;
                        return string.Format("{0} · {1} · {2} · {3} слота",
                            part.motherboard_.socket_ == null ? "сокет не указан" : part.motherboard_.socket_.name,
                            part.motherboard_.formfactor_ == null ? "форм-фактор не указан" : part.motherboard_.formfactor_.name,
                            part.motherboard_.memorytype_ == null ? "память не указана" : part.motherboard_.memorytype_.name,
                            part.motherboard_.memoryslots);

                    case 5:
                        if (part.case_ == null) break;
                        return string.Format("{0} · {1} слотов расширения · {2} вентилятора",
                            part.case_.casesize_ == null ? "размер не указан" : part.case_.casesize_.name,
                            part.case_.expansionslots,
                            part.case_.fans);

                    case 6:
                        if (part.powersupply_ == null) break;
                        return string.Format("{0} Вт · {1} · {2}",
                            part.powersupply_.power,
                            part.powersupply_.certificate_ == null ? "сертификат не указан" : part.powersupply_.certificate_.name,
                            part.powersupply_.fandimension_ == null ? "вентилятор не указан" : part.powersupply_.fandimension_.name);

                    case 7:
                        if (part.processorcooler_ == null) break;
                        return string.Format("{0} тепловых трубок · {1}–{2} об/мин · {3:0.0} дБ",
                            part.processorcooler_.heatpipes,
                            part.processorcooler_.minspeed,
                            part.processorcooler_.maxspeed,
                            part.processorcooler_.noiselevel);

                    case 8:
                        if (part.storagedevice_ == null) break;
                        return string.Format("{0} ГБ · {1} · {2}",
                            part.storagedevice_.capacity,
                            part.storagedevice_.storagedevicetype_ == null ? "тип не указан" : part.storagedevice_.storagedevicetype_.name,
                            part.storagedevice_.storagedeviceinterface_ == null ? "интерфейс не указан" : part.storagedevice_.storagedeviceinterface_.name);
                }
            }
            catch
            {
                return "Характеристики недоступны";
            }

            return "Характеристики не указаны";
        }
    }
}
