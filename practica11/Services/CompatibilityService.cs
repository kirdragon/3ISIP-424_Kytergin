using System.Collections.Generic;
using System.Linq;

namespace practica11.Services
{
    public static class CompatibilityService
    {
        public static List<string> Check(IEnumerable<basepart_> parts)
        {
            var errors = new List<string>();
            if (parts == null) return errors;

            var list = parts.ToList();

            var cpuPart = list.FirstOrDefault(p => p.parttypeid == 1);
            var gpuPart = list.FirstOrDefault(p => p.parttypeid == 2);
            var ramPart = list.FirstOrDefault(p => p.parttypeid == 3);
            var boardPart = list.FirstOrDefault(p => p.parttypeid == 4);
            var casePart = list.FirstOrDefault(p => p.parttypeid == 5);
            var psuPart = list.FirstOrDefault(p => p.parttypeid == 6);
            var coolerPart = list.FirstOrDefault(p => p.parttypeid == 7);

            var cpu = cpuPart == null ? null : cpuPart.cpu_;
            var gpu = gpuPart == null ? null : gpuPart.gpu_;
            var ram = ramPart == null ? null : ramPart.ram_;
            var board = boardPart == null ? null : boardPart.motherboard_;
            var pcCase = casePart == null ? null : casePart.case_;
            var psu = psuPart == null ? null : psuPart.powersupply_;
            var cooler = coolerPart == null ? null : coolerPart.processorcooler_;

            // 1. Сокет процессора и материнской платы
            if (cpu != null && board != null && cpu.socketid != board.socketid)
            {
                errors.Add(string.Format(
                    "Сокет процессора «{0}» ({1}) не совпадает с сокетом материнской платы «{2}» ({3}).",
                    cpuPart.name,
                    cpu.socket_ == null ? "?" : cpu.socket_.name,
                    boardPart.name,
                    board.socket_ == null ? "?" : board.socket_.name));
            }

            // 2. Поддержка сокета процессора кулером
            if (cpu != null && cooler != null)
            {
                bool supported = cooler.socketprocessorcooler_ != null &&
                                 cooler.socketprocessorcooler_.Any(s => s.socketid == cpu.socketid);

                if (!supported)
                {
                    errors.Add(string.Format(
                        "Кулер «{0}» не поддерживает сокет процессора «{1}» ({2}).",
                        coolerPart.name,
                        cpuPart.name,
                        cpu.socket_ == null ? "?" : cpu.socket_.name));
                }
            }

            // 3. Форм-фактор материнской платы и корпуса
            if (board != null && pcCase != null)
            {
                bool supported = pcCase.boardformfactorcase_ != null &&
                                 pcCase.boardformfactorcase_.Any(b => b.formfactorid == board.formfactorid);

                if (!supported)
                {
                    errors.Add(string.Format(
                        "Корпус «{0}» не поддерживает форм-фактор материнской платы «{1}» ({2}).",
                        casePart.name,
                        boardPart.name,
                        board.formfactor_ == null ? "?" : board.formfactor_.name));
                }
            }

            // 4. Тип памяти материнской платы и оперативной памяти
            if (board != null && ram != null && board.memorytypeid != ram.memorytypeid)
            {
                errors.Add(string.Format(
                    "Тип памяти материнской платы ({0}) не совпадает с типом памяти модулей RAM ({1}).",
                    board.memorytype_ == null ? "?" : board.memorytype_.name,
                    ram.memorytype_ == null ? "?" : ram.memorytype_.name));
            }

            // 5. Количество модулей памяти и слотов на плате
            if (board != null && ram != null && ram.count > board.memoryslots)
            {
                errors.Add(string.Format(
                    "Модулей RAM ({0}) больше, чем слотов на материнской плате ({1}).",
                    ram.count,
                    board.memoryslots));
            }

            // 6. Мощность блока питания и рекомендации видеокарты
            if (psu != null && gpu != null && gpu.recommendpower.HasValue)
            {
                if (psu.power < gpu.recommendpower.Value)
                {
                    errors.Add(string.Format(
                        "Блок питания «{0}» ({1} Вт) слабее рекомендуемых {2} Вт для видеокарты «{3}».",
                        psuPart.name,
                        psu.power,
                        gpu.recommendpower.Value,
                        gpuPart.name));
                }
            }

            return errors;
        }
    }
}
