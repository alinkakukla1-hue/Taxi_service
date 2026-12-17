using System;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Text;

namespace Taxi_service
{
    internal class Program
    {
        const int Capacity = 100;
        const int MaxId = 1000000;
        const decimal StandardRate = 18m;
        const int MaxTableRows = 100;
        const int DirCapacity = 20;
        const int UserCapacity = 50;
        const string RoleAdmin = "адміністратор";
        const string RoleUser = "користувач";
        const string Separator = ";";
        static bool hasUnsavedChanges = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.Unicode;

            int[] ids = new int[Capacity];
            int[] drivers = new int[Capacity];
            DateTime[] tripDates = new DateTime[Capacity];
            string[] pickupAddresses = new string[Capacity];
            string[] destinations = new string[Capacity];
            double[] distances = new double[Capacity];
            decimal[] ratesPerKm = new decimal[Capacity];
            bool[] isCash = new bool[Capacity];
            int count = 0;
            int nextId = 1;
            int[] dirCodes = new int[DirCapacity];
            string[] dirNames = new string[DirCapacity];
            bool[] dirActive = new bool[DirCapacity];
            int dirCount = 0;
            int dirNextCode = 1;
            int[] userIds = new int[UserCapacity];
            string[] userLogins = new string[UserCapacity];
            int[] userHashes = new int[UserCapacity];
            string[] userNames = new string[UserCapacity];
            string[] userRoles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int userNextId = 1;
            double newValue = 0;
            double[] statDistances = new double[Capacity];
            int statCount = 0;
            int removeNumber = 0;

            Console.WriteLine($"Файл записів: {PathTo("records.txt")}");
            Console.WriteLine($"Файл довідника: {PathTo("categories.txt")}");
            Console.WriteLine($"Файл користувачів: {PathTo("users.txt")}");
            LoadAll(ids, drivers, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId);

            CreateFirstAdmin(userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId);
            int current = Authorize(userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId);
            if (AskSave()) SaveAll(ids, drivers, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count, dirCodes, dirNames, dirActive, dirCount, userIds, userLogins, userHashes, userNames, userRoles, userActive, userCount);
            if (current == -1)
            {
                Goodbye();
                return;
            }

            string role = userRoles[current];
            while (true)
            {
                ShowMenu(count, role);
                int choice = ReadInt("Оберіть пункт меню: ", 0, 21);

                if (choice == 0)
                {
                    if (AskSave()) SaveAll(ids, drivers, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count, dirCodes, dirNames, dirActive, dirCount, userIds, userLogins, userHashes, userNames, userRoles, userActive, userCount);
                    Goodbye();
                    break;
                }

                switch (choice)
                {
                    case 1:
                        AddTrip(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId, role);
                        break;
                    case 2:
                        PrintAll(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count);
                        break;
                    case 3:
                        FindMenu(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count);
                        break;
                    case 4:
                        EditById(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count, role);
                        break;
                    case 5:
                        DeleteById(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, role);
                        break;
                    case 6:
                        ShowPivot(drivers, dirCodes, dirNames, dirCount, tripDates, distances, count);
                        break;
                    case 7:
                        SaveAll(ids, drivers, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count, dirCodes, dirNames, dirActive, dirCount, userIds, userLogins, userHashes, userNames, userRoles, userActive, userCount);
                        break;
                    case 8:
                        LoadAll(ids, drivers, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId);
                        break;
                    case 9:
                        CsvMenu(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId, role);
                        break;
                    case 10:
                        removeNumber = ReadInt("Введіть номер елемента для видалення: ", 1, Capacity);
                        RemoveAt(statDistances, ref statCount, removeNumber - 1, role);
                        break;
                    case 11:
                        ShowStatistics(statDistances, statCount);
                        break;
                    case 12:
                        ShowValueVsReference();
                        break;
                    case 13:
                        Seed(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId, role);
                        break;
                    case 14:
                        ShowSummary(ids, drivers, dirCodes, dirNames, dirCount, distances, ratesPerKm, count);
                        break;
                    case 15:
                        DirectoryMenu(dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, role);
                        break;
                    case 16:
                        CostCalculator();
                        break;
                    case 17:
                        ShowCodes();
                        break;
                    case 18:
                        ChangePassword(userHashes, current);
                        break;
                    case 19:
                        RunTabulation();
                        break;
                    case 20:
                        ShowAbout();
                        break;
                    case 21:
                        newValue = ReadDouble("Введіть відстань, км: ", 0.1, 1000);
                        AddValue(statDistances, ref statCount, newValue, Capacity, role);
                        break;
                }
            }


            Pause();
        }


        static void Seed(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, ref int nextId, string role)
        {
            if (!RequireAdmin(role)) return;
            Store(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId,
                "Кополовець М", new DateTime(2026, 11, 12, 14, 30, 0), "вул. Українська 19", "Вокзал", 8.5, StandardRate, false);
            Store(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId,
                "Салига В", new DateTime(2026, 11, 12, 15, 10, 0), "пр. Перемоги, 25", "ТРЦ Токіо", 15.0, StandardRate, true);
            Store(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId,
                "Малюк Н", new DateTime(2026, 11, 12, 16, 05, 0), "вул. Корятовича 82", "Площа Шандора Петефі", 5.2, StandardRate, false);
            Store(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId,
                "Огар С", new DateTime(2026, 11, 12, 17, 20, 0), "вул. Лісова, 18", "Автостанція", 11.4, StandardRate, true);
            Store(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId,
                "Нестеренко Й", new DateTime(2026, 11, 12, 18, 45, 0), "Незалежна 13", "Суд", 6.8, StandardRate, false);
            Store(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId,
                "Пазяк В", new DateTime(2026, 11, 12, 19, 15, 0), "вул. Університетська 10", "Лікарня", 9.0, StandardRate, true);
            Console.WriteLine("Сховище заповнено тестовими записами.");
        }

        static void ShowMenu(int count, string role)
        {
            bool admin = role == RoleAdmin;
            Console.WriteLine("=== Служба таксі ===");
            if (admin) Console.WriteLine("1: додати поїздку");
            Console.WriteLine("2: показати всі поїздки");
            Console.WriteLine("3: знайти поїздки за умовою");
            if (admin) Console.WriteLine("4: змінити поїздку за номером");
            if (admin) Console.WriteLine("5: видалити поїздку за номером");
            Console.WriteLine("6: зведена таблиця");
            Console.WriteLine("7: зберегти у файл");
            Console.WriteLine("8: завантажити з файлу");
            Console.WriteLine("9: експорт та імпорт CSV");
            if (admin) Console.WriteLine("10: видалити відстань за номером");
            Console.WriteLine("11: показати статистику відстаней");
            Console.WriteLine("12: значимий і посилальний тип");
            if (admin) Console.WriteLine("13: заповнити тестовими поїздками");
            Console.WriteLine("14: підсумки по поїздках");
            if (admin) Console.WriteLine("15: довідник водіїв");
            Console.WriteLine("16: порахувати вартість поїздки");
            Console.WriteLine("17: коди символів і байти UTF-8");
            Console.WriteLine("18: змінити пароль");
            Console.WriteLine("19: таблиця вартості за відстанню");
            Console.WriteLine("20: про програму");
            if (admin) Console.WriteLine("21: додати відстань до списку");
        }

        static void ImportCsv(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, ref int nextId, string role)
        {
            if (!RequireAdmin(role)) return;

            string name = ReadTextOrKeep("Файл [trips.csv]: ", "trips.csv");
            bool replace = ReadInt("1 — додати до наявних записів, 2 — замінити всі: ", 1, 2) == 2;
            string[] lines;
            try
            {
                lines = File.ReadAllLines(PathTo(name), Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Такої папки немає. Перевірте шлях.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на доступ до файлу.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Файл відкритий іншою програмою або недоступний: {e.Message}");
                return;
            }

            string[] errors = new string[lines.Length];
            int total = 0;
            int accepted = 0;
            int rejected = 0;
            int overflow = 0;
            if (replace)
            {
                count = 0;
                nextId = 1;
                hasUnsavedChanges = true;
            }
            string[] parts = new string[8];

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                int fieldCount = SplitCsv(lines[i], parts);
                if (i == 0 && !int.TryParse(parts[0], out _)) continue;
                total++;
                if (count >= Capacity)
                {
                    overflow++;
                    continue;
                }

                string error = CheckRow(parts, fieldCount, out int id, out DateTime date, out double distance, out decimal rate);
                int code = -1;
                if (error == "")
                {
                    code = GetOrAddDriver(dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, Normalize(parts[1]));
                    if (code == -1) error = "довідник водіїв заповнений";
                }

                if (error != "")
                {
                    errors[rejected] = $"рядок {i + 1}: {error}";
                    rejected++;
                    continue;
                }

                if (IndexOfId(ids, count, id) != -1) id = nextId;
                ids[count] = id;
                drivers[count] = code;
                tripDates[count] = date;
                pickupAddresses[count] = Normalize(parts[3]);
                destinations[count] = Normalize(parts[4]);
                distances[count] = distance;
                ratesPerKm[count] = rate;
                isCash[count] = parts[7] == "готівка";
                count++;
                accepted++;
                hasUnsavedChanges = true;
                if (id >= nextId) nextId = id + 1;
            }

            Console.WriteLine($"Прочитано рядків: {total}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто: {rejected}");
            for (int i = 0; i < rejected; i++) Console.WriteLine($"  {errors[i]}");
            if (overflow > 0) Console.WriteLine($"Не вмістилося у сховище рядків: {overflow}");
        }

        static string CheckRow(string[] parts, int fieldCount, out int id, out DateTime date, out double distance, out decimal rate)
        {
            id = 0;
            date = default;
            distance = 0;
            rate = 0;
            if (fieldCount == -1) return "не закриті лапки";
            if (fieldCount != 8) return $"полів {fieldCount} замість 8";
            if (!int.TryParse(parts[0], out id) || id < 1 || id > MaxId) return $"«{parts[0]}» не є коректним номером";
            if (!IsValidName(Normalize(parts[1]))) return $"«{parts[1]}» не є іменем водія";
            if (!DateTime.TryParseExact(parts[2], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)) return $"дата «{parts[2]}» не існує або має неправильний формат";
            if (Normalize(parts[3]) == "" || Normalize(parts[4]) == "") return "порожня адреса";
            if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out distance) || !(distance >= 0.1 && distance <= 1000)) return $"відстань «{parts[5]}» неправильна";
            if (!decimal.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out rate) || rate < 0.1m || rate > 1000) return $"тариф «{parts[6]}» неправильний";
            if (parts[7] != "готівка" && parts[7] != "картка") return $"невідома оплата «{parts[7]}»";
            return "";
        }

        static int SplitCsv(string line, string[] fields)
        {
            int n = 0;
            string current = "";
            bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char symbol = line[i];
                if (quoted)
                {
                    if (symbol != '"') current += symbol;
                    else if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current += '"';
                        i++;
                    }
                    else quoted = false;
                }
                else if (symbol == '"' && current.Length == 0) quoted = true;
                else if (symbol == Separator[0])
                {
                    if (n < fields.Length) fields[n] = current;
                    n++;
                    current = "";
                }
                else current += symbol;
            }
            if (n < fields.Length) fields[n] = current;
            return quoted ? -1 : n + 1;
        }


        static void CsvMenu(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, ref int nextId, string role)
        {
            int mode = ReadInt("1 — експорт у CSV, 2 — імпорт із CSV, 0 — назад: ", 0, 2);
            if (mode == 1) ExportCsv(ids, drivers, dirCodes, dirNames, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count);
            if (mode == 2) ImportCsv(ids, drivers, dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId, role);
        }

        static string Escape(string value)
        {
            if (value == null) return "";
            bool needQuotes = value.Contains(Separator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");
            if (!needQuotes) return value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static void ExportCsv(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            string name = ReadTextOrKeep("Файл [trips.csv]: ", "trips.csv");
            string path = PathTo(name);
            string[] lines = new string[count + 1];
            lines[0] = string.Join(Separator, "Номер", "Водій", "Дата й час", "Звідки", "Куди", "Відстань, км", "Тариф", "Оплата");

            for (int i = 0; i < count; i++)
            {
                lines[i + 1] = string.Join(Separator,
                    ids[i].ToString(),
                    Escape(DriverName(dirCodes, dirNames, dirCount, drivers[i])),
                    tripDates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                    Escape(pickupAddresses[i]),
                    Escape(destinations[i]),
                    distances[i].ToString(CultureInfo.InvariantCulture),
                    ratesPerKm[i].ToString("F2", CultureInfo.InvariantCulture),
                    isCash[i] ? "готівка" : "картка");
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Такої папки немає. Перевірте шлях.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Немає прав на запис у цей файл або папку.");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel.");
            }
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Натисніть Enter для того щоб продовжити");
            Console.ReadLine();
        }

        static void Goodbye()
        {
            Console.WriteLine("Роботу завершено.");
        }

        static void PrintCounter(int count)
        {
            Console.WriteLine($"Зайнято комірок: {count} зі {Capacity}.");
        }

        static string Fit(string text, int width)
        {
            if (text.Length > width)
            {
                return text.Substring(0, width - 3) + "...";
            }
            return text.PadRight(width);
        }
        static int IndexOfDirName(string[] dirNames, int dirCount, string name)
        {
            for (int i = 0; i < dirCount; i++)
            {
                if (dirNames[i].ToLower() == name.ToLower()) return i;
            }
            return -1;
        }

        static bool IsValidName(string name)
        {
            int letters = 0;
            foreach (char symbol in name)
            {
                if (char.IsLetter(symbol) && symbol != 'ʼ')
                {
                    letters++;
                }
                else if (symbol != ' ' && symbol != '-' && symbol != '\'' && symbol != '’' && symbol != 'ʼ')
                {
                    return false;
                }
            }
            return letters >= 2;
        }

        static string ReadName(string prompt)
        {
            while (true)
            {
                string name = ReadText(prompt);
                if (IsValidName(name))
                {
                    return name;
                }
                Console.WriteLine("Лише літери, пробіли, дефіси й апострофи, щонайменше дві літери.");
            }
        }

        static void AddDirectoryItem(int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode)
        {
            if (dirCount >= DirCapacity)
            {
                Console.WriteLine("Довідник заповнений. Додати водія неможливо.");
                return;
            }

            string name = ReadName("Прізвище та ініціали водія (без крапок): ");

            if (IndexOfDirName(dirNames, dirCount, name) != -1)
            {
                Console.WriteLine($"Водій \"{name}\" уже є в довіднику.");
                return;
            }

            dirCodes[dirCount] = dirNextCode;
            dirNames[dirCount] = name;
            dirActive[dirCount] = true;

            Console.WriteLine($"Водія додано. Код {dirNextCode}.");

            dirCount++;
            dirNextCode++;
            hasUnsavedChanges = true;
        }

        static void PrintDirectory(int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount)
        {
            if (dirCount == 0)
            {
                Console.WriteLine("Довідник водіїв порожній.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"Код",4} | {"Водій",-20} | {"Стан",-9}");
            Console.WriteLine(new string('-', 40));

            for (int i = 0; i < dirCount; i++)
            {
                string state = dirActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{dirCodes[i],4} | {dirNames[i],-20} | {state,-9}");
            }

            Console.WriteLine($"Позицій у довіднику: {dirCount} зі {DirCapacity}.");
        }
        static int IndexOfDirCode(int[] dirCodes, int dirCount, int code)
        {
            for (int i = 0; i < dirCount; i++)
                if (dirCodes[i] == code) return i;
            return -1;
        }

        static void DisableDirectoryItem(int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, int dirNextCode)
        {
            PrintDirectory(dirCodes, dirNames, dirActive, dirCount);
            if (dirCount == 0) return;

            int code = ReadInt("Код водія, якого вимкнути: ", 1, dirNextCode - 1);
            int index = IndexOfDirCode(dirCodes, dirCount, code);
            if (index == -1) { Console.WriteLine("Такого коду немає."); return; }

            dirActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Водія {dirNames[index]} вимкнено.");
        }

        static void DirectoryMenu(int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, string role)
        {
            int mode = ReadInt("1 — додати, 2 — переглянути, 3 — вимкнути: ", 1, 3);

            if (mode == 1) AddDirectoryItem(dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode);
            else if (mode == 2) PrintDirectory(dirCodes, dirNames, dirActive, dirCount);
            else DisableDirectoryItem(dirCodes, dirNames, dirActive, dirCount, dirNextCode);
        }
        static string DriverName(int[] dirCodes, string[] dirNames, int dirCount, int code)
        {
            int index = IndexOfDirCode(dirCodes, dirCount, code);
            return index == -1 ? "невідомо" : dirNames[index];
        }

        static int ChooseDriver(int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, bool allowKeep)
        {
            int[] shown = new int[dirCount];
            int n = 0;

            for (int i = 0; i < dirCount; i++)
            {
                if (!dirActive[i]) continue;
                shown[n] = dirCodes[i];
                n++;
                Console.WriteLine($"  {n}. {dirNames[i]}");
            }

            if (n == 0) return -1;

            int number = ReadInt(allowKeep ? "Номер водія (0 — не міняти): " : "Номер водія: ", allowKeep ? 0 : 1, n);
            return number == 0 ? -1 : shown[number - 1];
        }

        static int GetOrAddDriver(int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, string name)
        {
            int index = IndexOfDirName(dirNames, dirCount, name);
            if (index != -1) return dirCodes[index];
            if (dirCount >= DirCapacity) return -1;

            dirCodes[dirCount] = dirNextCode;
            dirNames[dirCount] = name;
            dirActive[dirCount] = true;
            dirCount++;
            dirNextCode++;
            hasUnsavedChanges = true;
            return dirCodes[dirCount - 1];
        }
        static double[,] BuildGrid(int[] drivers, int[] dirCodes, int dirCount, DateTime[] tripDates, double[] distances, int count, bool sumMode)
        {
            double[,] grid = new double[dirCount + 1, 13];

            for (int i = 0; i < count; i++)
            {
                int row = IndexOfDirCode(dirCodes, dirCount, drivers[i]);
                if (row == -1) continue;

                int col = tripDates[i].Month - 1;
                grid[row, col] += sumMode ? distances[i] : 1;
            }

            AddTotals(grid);
            return grid;
        }

        static void AddTotals(double[,] grid)
        {
            int lastRow = grid.GetLength(0) - 1;
            int lastCol = grid.GetLength(1) - 1;

            for (int r = 0; r < lastRow; r++)
            {
                double rowSum = 0;
                for (int c = 0; c < lastCol; c++)
                {
                    rowSum += grid[r, c];
                    grid[lastRow, c] += grid[r, c];
                }
                grid[r, lastCol] = rowSum;
            }

            double sumRows = 0, sumCols = 0;
            for (int r = 0; r < lastRow; r++) sumRows += grid[r, lastCol];
            for (int c = 0; c < lastCol; c++) sumCols += grid[lastRow, c];

            grid[lastRow, lastCol] = sumRows;
            Console.WriteLine($"Сума підсумків рядків: {sumRows:0.#}, стовпців: {sumCols:0.#}");
            Console.WriteLine(Math.Abs(sumRows - sumCols) < 0.001 ? "Підсумки збігаються." : "Підсумки НЕ збігаються!");
        }
        static void PrintGrid(string[] dirNames, int dirCount, double[,] grid)
        {
            Console.Write($"{"Водій",-20}");
            for (int c = 0; c < grid.GetLength(1); c++)
                Console.Write($"|{(c < 12 ? (c + 1).ToString() : "Разом"),7}");
            Console.WriteLine();

            for (int r = 0; r < grid.GetLength(0); r++)
            {
                Console.Write($"{Fit(r < dirCount ? dirNames[r] : "Разом", 20)}");
                for (int c = 0; c < grid.GetLength(1); c++)
                    Console.Write($"|{grid[r, c].ToString("0.#"),7}");
                Console.WriteLine();
            }
        }

        static void ShowPivot(int[] drivers, int[] dirCodes, string[] dirNames, int dirCount, DateTime[] tripDates, double[] distances, int count)
        {
            if (dirCount == 0) { Console.WriteLine("Довідник водіїв порожній."); return; }
            if (count == 0) { Console.WriteLine("Поїздок поки немає."); return; }

            bool sumMode = ReadInt("1 — кількість поїздок, 2 — сума кілометрів: ", 1, 2) == 2;
            double[,] grid = BuildGrid(drivers, dirCodes, dirCount, tripDates, distances, count, sumMode);
            PrintGrid(dirNames, dirCount, grid);
        }
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                {
                    Console.WriteLine("Потрібно ввести ціле число. Спробуйте ще раз");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Число має бути від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Потрібно ввести число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Число має бути від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        static string Normalize(string text)
        {
            string result = text.Replace('\t', ' ').Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine() ?? "");

                if (text.Length > 0)
                {
                    return text;
                }

                Console.WriteLine("Значення не може бути порожнім. Спробуйте ще раз.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                if (DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Дату не розпізнано. Потрібен формат 12.11.2026 14:30. Повторіть знову ");
            }
        }

        static string ReadTextOrKeep(string prompt, string current)
        {
            Console.Write(prompt);
            string text = Normalize(Console.ReadLine() ?? "");

            return text.Length == 0 ? current : text;
        }

        static double ReadDoubleOrKeep(string prompt, double min, double max, double current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                if (text.Length == 0)
                {
                    return current;
                }

                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    || double.IsNaN(value) || double.IsInfinity(value))
                {
                    Console.WriteLine("Потрібно ввести число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Число має бути від {min} до {max}. Спробуйте ще раз.");
                    continue;
                }

                return value;
            }
        }

        static DateTime ReadDateOrKeep(string prompt, DateTime current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0)
                {
                    return current;
                }

                if (DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Дату не розпізнано. Потрібен формат 12.11.2026 14:30. Повторіть знову.");
            }
        }

        static bool ReadCashOrKeep(string prompt, bool current)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = (Console.ReadLine() ?? "").Trim();

                if (text.Length == 0)
                {
                    return current;
                }

                if (text == "1")
                {
                    return true;
                }

                if (text == "2")
                {
                    return false;
                }

                Console.WriteLine("Введіть 1 (готівка), 2 (картка) або натисніть Enter.");
            }
        }

        static decimal CalcCost(double distanceKm, decimal ratePerKm)
        {
            return Math.Round((decimal)distanceKm * ratePerKm, 2);
        }

        static int IndexOfId(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id) return i;
            }
            return -1;
        }

        static bool Store(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, ref int nextId, string driver, DateTime date, string pickup, string destination, double distance, decimal rate, bool cash)
        {
            if (count >= Capacity) return false;

            int driverCode = GetOrAddDriver(
                dirCodes, dirNames, dirActive,
                ref dirCount, ref dirNextCode, driver);

            if (driverCode == -1) return false;

            ids[count] = nextId;
            drivers[count] = driverCode;
            tripDates[count] = date;
            pickupAddresses[count] = pickup;
            destinations[count] = destination;
            distances[count] = distance;
            ratesPerKm[count] = rate;
            isCash[count] = cash;

            count++;
            nextId++;
            hasUnsavedChanges = true;

            return true;
        }

        static void AddTrip(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, ref int nextId, string role)
        {
            if (count >= Capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати нову поїздку неможливо.");
                return;
            }

            int driverCode = ChooseDriver(dirCodes, dirNames, dirActive, dirCount, false);
            if (driverCode == -1)
            {
                Console.WriteLine("Немає активних водіїв. Додайте водія.");
                return;
            }
            DateTime date = ReadDate("Дата й час (дд.мм.рррр гг:хх): ");
            string pickup = ReadText("Адреса подачі: ");
            string destination = ReadText("Адреса призначення: ");
            double distance = ReadDouble("Відстань, км: ", 0.1, 1000);
            decimal rate = (decimal)ReadDouble("Тариф за 1 км, грн: ", 0.1, 1000);
            int payChoice = ReadInt("Оплата (1 — готівка, 2 — картка): ", 1, 2);
            bool cash = payChoice == 1;

            int assignedId = nextId;

            if (Store(ids, drivers, dirCodes, dirNames, dirActive,
                ref dirCount, ref dirNextCode, tripDates, pickupAddresses,
                destinations, distances, ratesPerKm, isCash,
                ref count, ref nextId,
                DriverName(dirCodes, dirNames, dirCount, driverCode),
                date, pickup, destination, distance, rate, cash))
            {
                Console.WriteLine($"Поїздку додано. Присвоєно номер №{assignedId}.");
            }
            else
            {
                Console.WriteLine("Не вдалося зберегти поїздку.");

            }
        }

        static void PrintAll(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Поїздок поки немає.");
                return;
            }

            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                PrintRow(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, i);
            }

            Console.WriteLine(new string('-', 126));
            decimal total = TotalRevenue(distances, ratesPerKm, count);
            Console.WriteLine($"Усього поїздок: {count}, загальний виторг: {total:F2} грн.");
            PrintCounter(count);

            PrintDriverRevenue(drivers, dirCodes, dirNames, dirCount, distances, ratesPerKm, count);
        }
        static void PrintTableHeader()
        {
            Console.WriteLine();
            Console.WriteLine($"{"№",3} | {"Водій",-12} | {"Дата й час",-16} | {"Звідки",-20} | " +
                        $"{"Куди",-20} | {"Км",7} | {"Тариф",7} | {"Оплата",-7} | {"Вартість",10}");
            Console.WriteLine(new string('-', 126));
        }

        static void PrintRow(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int index)
        {
            string pay = isCash[index] ? "готівка" : "картка";
            decimal cost = CalcCost(distances[index], ratesPerKm[index]);

            Console.WriteLine($"{ids[index],3} | {Fit(DriverName(dirCodes, dirNames, dirCount, drivers[index]), 12)} | {tripDates[index]:dd.MM.yyyy HH:mm} | " +
              $"{Fit(pickupAddresses[index], 20)} | {Fit(destinations[index], 20)} | " +
              $"{distances[index],7:F1} | {ratesPerKm[index],7:F2} | {pay,-7} | {cost,10:F2}");
        }

        static decimal TotalRevenue(double[] distances, decimal[] ratesPerKm, int count)
        {
            decimal total = 0;
            for (int i = 0; i < count; i++)
            {
                total += CalcCost(distances[i], ratesPerKm[i]);
            }
            return total;
        }

        static int CollectDriverRevenue(int[] drivers, int[] dirCodes, string[] dirNames, int dirCount, double[] distances, decimal[] ratesPerKm, int count,
                                        string[] driverNames, decimal[] driverSums)
        {
            int n = 0;

            for (int i = 0; i < count; i++)
            {
                int k = -1;
                string name = DriverName(dirCodes, dirNames, dirCount, drivers[i]);
                for (int j = 0; j < n; j++)
                {
                    if (driverNames[j] == name) { k = j; break; }
                }
                if (k == -1)
                {
                    k = n;
                    driverNames[n] = name;
                    n++;
                }
                driverSums[k] += CalcCost(distances[i], ratesPerKm[i]);
            }

            return n;
        }

        static void PrintDriverRevenue(int[] drivers, int[] dirCodes, string[] dirNames, int dirCount, double[] distances, decimal[] ratesPerKm, int count)
        {
            string[] names = new string[count];
            decimal[] sums = new decimal[count];
            int n = CollectDriverRevenue(drivers, dirCodes, dirNames, dirCount, distances, ratesPerKm, count, names, sums);

            Console.WriteLine("Виторг по водіях:");
            for (int j = 0; j < n; j++)
            {
                Console.WriteLine($"  {Fit(names[j], 12)} {sums[j],10:F2} грн");
            }
        }

        static bool CalcSummary(int[] drivers, int[] dirCodes, string[] dirNames, int dirCount, double[] distances, decimal[] ratesPerKm, int count,
                        string[] driverNames, decimal[] driverSums,
                        out int tripCount, out int driverCount,
                        out double maxDistance, out int maxIndex,
                        out double minDistance, out int minIndex,
                        out double averageDistance)
        {
            driverCount = 0;

            if (count == 0)
            {
                tripCount = 0;
                maxDistance = 0;
                maxIndex = -1;
                minDistance = 0;
                minIndex = -1;
                averageDistance = 0;
                return false;
            }

            tripCount = count;
            maxDistance = distances[0];
            maxIndex = 0;
            minDistance = distances[0];
            minIndex = 0;
            double distanceSum = 0;

            for (int i = 0; i < count; i++)
            {
                distanceSum += distances[i];

                if (distances[i] > maxDistance)
                {
                    maxDistance = distances[i];
                    maxIndex = i;
                }

                if (distances[i] < minDistance)
                {
                    minDistance = distances[i];
                    minIndex = i;
                }

                int k = -1;

                for (int j = 0; j < driverCount; j++)
                {
                    if (driverNames[j] == DriverName(dirCodes, dirNames, dirCount, drivers[i]))
                    {
                        k = j;
                        break;
                    }
                }

                if (k == -1)
                {
                    k = driverCount;
                    driverNames[k] = DriverName(dirCodes, dirNames, dirCount, drivers[i]);
                    driverCount++;
                }

                driverSums[k] += CalcCost(distances[i], ratesPerKm[i]);
            }

            averageDistance = distanceSum / count;
            return true;
        }

        static void ShowSummary(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, int dirCount, double[] distances, decimal[] ratesPerKm, int count)
        {
            string[] driverNames = new string[count];
            decimal[] driverSums = new decimal[count];

            if (!CalcSummary(drivers, dirCodes, dirNames, dirCount, distances, ratesPerKm, count, driverNames, driverSums,
                             out int tripCount, out int driverCount,
                             out double maxDistance, out int maxIndex,
                             out double minDistance, out int minIndex,
                             out double averageDistance))
            {
                Console.WriteLine("Підсумки неможливі: сховище порожнє.");
                return;
            }

            Console.WriteLine($"Кількість поїздок: {tripCount}");
            Console.WriteLine($"Найбільша відстань: {maxDistance:F1} км (поїздка №{ids[maxIndex]})");
            Console.WriteLine($"Найменша відстань: {minDistance:F1} км (поїздка №{ids[minIndex]})");
            Console.WriteLine($"Середня відстань: {averageDistance:F2} км");

            Console.WriteLine("Виторг по водіях:");
            for (int j = 0; j < driverCount; j++)
            {
                Console.WriteLine($"  {Fit(driverNames[j], 12)} {driverSums[j],10:F2} грн");
            }
        }

        static void FindById(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            int id = ReadInt("Номер поїздки для пошуку: ", 1, MaxId);

            int index = IndexOfId(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Поїздки №{id} у списку немає.");
                return;
            }

            Console.WriteLine($"Знайдено в позиції {index}:");
            PrintTrip(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, index);
        }

        static void PrintTrip(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int index)
        {
            decimal cost = CalcCost(distances[index], ratesPerKm[index]);

            Console.WriteLine($"  номер:      {ids[index]}");
            Console.WriteLine($"  водій:      {DriverName(dirCodes, dirNames, dirCount, drivers[index])}");
            Console.WriteLine($"  дата й час: {tripDates[index]:dd.MM.yyyy HH:mm}");
            Console.WriteLine($"  звідки:     {pickupAddresses[index]}");
            Console.WriteLine($"  куди:       {destinations[index]}");
            Console.WriteLine($"  відстань:   {distances[index]:F1} км");
            Console.WriteLine($"  тариф:      {ratesPerKm[index]:F2} грн/км");
            Console.WriteLine($"  оплата:     {(isCash[index] ? "готівка" : "картка")}");
            Console.WriteLine($"  вартість:   {cost:F2} грн");
        }

        static bool Matches(string value, string query, bool fromStart)
        {
            string text = Normalize(value).ToLower();
            return fromStart ? text.StartsWith(query) : text.Contains(query);
        }

        static string MatchedFields(string driver, string pickup, string destination, string query, bool fromStart)
        {
            string fields = "";
            if (Matches(driver, query, fromStart)) fields += "водій, ";
            if (Matches(pickup, query, fromStart)) fields += "звідки, ";
            if (Matches(destination, query, fromStart)) fields += "куди, ";
            return fields.TrimEnd(',', ' ');
        }

        static void FindByText(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Поїздок поки немає.");
                return;
            }

            string query = ReadText("Текст для пошуку: ").ToLower();
            bool fromStart = ReadInt("Режим (1 — будь-де, 2 — з початку значення): ", 1, 2) == 2;
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                string driver = DriverName(dirCodes, dirNames, dirCount, drivers[i]);
                string fields = MatchedFields(driver, pickupAddresses[i], destinations[i], query, fromStart);

                if (fields.Length == 0) continue;
                if (found == 0) PrintTableHeader();

                PrintRow(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, i);
                Console.WriteLine($"    Збіг у полі: {fields}");
                found++;
            }

            if (found == 0)
            {
                Console.WriteLine($"Нічого не знайдено за запитом \"{query}\".");
            }
            else
            {
                Console.WriteLine(new string('-', 126));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }
        static void FindByDriver(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Поїздок поки немає.");
                return;
            }

            string query = ReadText("Частина імені водія: ").ToLower();
            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (DriverName(dirCodes, dirNames, dirCount, drivers[i]).ToLower().Contains(query))
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }

                    PrintRow(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"Нічого не знайдено за запитом \"{query}\".");
            }
            else
            {
                Console.WriteLine(new string('-', 126));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void FindByDistanceRange(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Поїздок поки немає.");
                return;
            }

            double fromKm = ReadDouble("Відстань від, км: ", 0.1, 1000);
            double toKm = ReadDouble("Відстань до, км: ", 0.1, 1000);

            if (fromKm > toKm)
            {
                Console.WriteLine("Нижня межа не може бути більшою за верхню.");
                return;
            }

            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (distances[i] >= fromKm && distances[i] <= toKm)
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }

                    PrintRow(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"У діапазоні від {fromKm:F1} до {toKm:F1} км поїздок немає.");
            }
            else
            {
                Console.WriteLine(new string('-', 126));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void FindMenu(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            Console.WriteLine("Пошук поїздок:");
            Console.WriteLine("  1 — за номером");
            Console.WriteLine("  2 — за текстом (водій, адреси)");
            Console.WriteLine("  3 — за діапазоном відстані");
            int mode = ReadInt("Оберіть вид пошуку: ", 1, 3);

            switch (mode)
            {
                case 1:
                    FindById(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count);
                    break;
                case 2:
                    FindByText(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count);
                    break;
                case 3:
                    FindByDistanceRange(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count);
                    break;
            }
        }

        static void EditById(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count, string role)
        {
            int id = ReadInt("Номер поїздки для зміни: ", 1, MaxId);

            int index = IndexOfId(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Поїздки №{id} у списку немає.");
                return;
            }

            Console.WriteLine("Поточний запис:");
            PrintTrip(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, index);
            Console.WriteLine("Порожній Enter залишає значення без змін. Номер не змінюється.");

            int newCode = ChooseDriver(dirCodes, dirNames, dirActive, dirCount, true);
            if (newCode != -1) drivers[index] = newCode;
            tripDates[index] = ReadDateOrKeep($"Дата й час [{tripDates[index]:dd.MM.yyyy HH:mm}]: ", tripDates[index]);
            pickupAddresses[index] = ReadTextOrKeep($"Адреса подачі [{pickupAddresses[index]}]: ", pickupAddresses[index]);
            destinations[index] = ReadTextOrKeep($"Адреса призначення [{destinations[index]}]: ", destinations[index]);
            distances[index] = ReadDoubleOrKeep($"Відстань, км [{distances[index]:F1}]: ", 0.1, 1000, distances[index]);
            ratesPerKm[index] = (decimal)ReadDoubleOrKeep($"Тариф за 1 км, грн [{ratesPerKm[index]:F2}]: ", 0.1, 1000, (double)ratesPerKm[index]);
            hasUnsavedChanges = true;
            isCash[index] = ReadCashOrKeep($"Оплата [{(isCash[index] ? "готівка" : "картка")}] (1 — готівка, 2 — картка): ", isCash[index]);

            Console.WriteLine($"Запис №{ids[index]} змінено:");
            PrintTrip(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, index);
        }

        static void DeleteById(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, string role)
        {
            int id = ReadInt("Номер поїздки для видалення: ", 1, MaxId);

            int index = IndexOfId(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Поїздки №{id} у списку немає.");
                return;
            }

            Console.WriteLine($"Видалено поїздку №{ids[index]} ({DriverName(dirCodes, dirNames, dirCount, drivers[index])}, " +
                              $"{pickupAddresses[index]} — {destinations[index]}).");
            Console.WriteLine("Поїздка, яку буде видалено:");
            PrintTrip(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, index);

            string answer = ReadText("Видалити цю поїздку? (т/н): ").ToLower();

            if (answer != "т" && answer != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            RemoveTripAt(ids, drivers, dirCodes, dirNames, dirActive, dirCount, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, index);
            PrintCounter(count);
        }

        static void RemoveTripAt(int[] ids, int[] drivers, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, int index)
        {
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                drivers[i] = drivers[i + 1];
                tripDates[i] = tripDates[i + 1];
                pickupAddresses[i] = pickupAddresses[i + 1];
                destinations[i] = destinations[i + 1];
                distances[i] = distances[i + 1];
                ratesPerKm[i] = ratesPerKm[i + 1];
                isCash[i] = isCash[i + 1];
            }

            count--;
            hasUnsavedChanges = true;

            ids[count] = 0;
            drivers[count] = 0;
            tripDates[count] = default;
            pickupAddresses[count] = "";
            destinations[count] = "";
            distances[count] = 0;
            ratesPerKm[count] = 0m;
            isCash[count] = false;
        }

        static void CostCalculator()
        {
            double distance = ReadDouble("Відстань, км: ", 0.1, 1000);
            decimal rate = (decimal)ReadDouble("Тариф за 1 км, грн: ", 0.1, 1000);

            decimal cost = CalcCost(distance, rate);
            Console.WriteLine($"Вартість поїздки: {cost:F2} грн.");
        }

        static int CountRows(double start, double end, double step)
        {
            return (int)Math.Floor((end - start) / step + 1e-9) + 1;
        }

        static void Tabulate(double start, double end, double step)
        {
            int rows = CountRows(start, end, step);

            Console.WriteLine();
            Console.WriteLine($"Вартість поїздки за тарифом {StandardRate:F2} грн/км");
            Console.WriteLine($"{"Відстань, км",14} | {"Вартість, грн",14}");
            Console.WriteLine(new string('-', 31));

            for (int i = 0; i < rows; i++)
            {
                double distance = start + i * step;
                decimal cost = CalcCost(distance, StandardRate);
                Console.WriteLine($"{distance,14:F2} | {cost,14:F2}");
            }
        }

        static void RunTabulation()
        {
            double startKm = ReadDouble("Початкова відстань, км: ", 0.1, 1000);
            double endKm = ReadDouble("Кінцева відстань, км: ", startKm, 1000);
            double stepKm = ReadDouble("Крок, км: ", 0.1, 1000);

            int rows = CountRows(startKm, endKm, stepKm);
            if (rows > MaxTableRows)
            {
                Console.WriteLine($"Таблиця матиме {rows} рядків, а дозволено не більше {MaxTableRows}. Збільшіть крок.");
                return;
            }

            Tabulate(startKm, endKm, stepKm);
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема: служба таксі — облік поїздок.");
            Console.WriteLine("Сутність: поїздка (один запис у сховищі, не більше 100 записів).");
            Console.WriteLine("Дані зберігаються в паралельних масивах (один індекс — одна поїздка); вони оголошені в Main і передаються в методи параметрами.");
            Console.WriteLine("Окремий масив double — відстані для статистики: він оголошений у Main і передається в методи параметрами.");
            Console.WriteLine("Поля поїздки:");
            Console.WriteLine("  номер поїздки       — int");
            Console.WriteLine("  водій               — int");
            Console.WriteLine("  дата й час          — DateTime");
            Console.WriteLine("  адреса подачі       — string");
            Console.WriteLine("  адреса призначення  — string");
            Console.WriteLine("  відстань, км        — double");
            Console.WriteLine("  тариф за 1 км, грн  — decimal");
            Console.WriteLine("  спосіб оплати       — bool (true — готівка, false — картка)");
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity, string role)
        {
            if (count == capacity)
            {
                Console.WriteLine("Місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void PrintValues(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список відстаней поки порожній.");
                return;
            }

            Console.WriteLine($"{"№",3} | {"Відстань, км",12}");
            Console.WriteLine(new string('-', 18));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,3} | {values[i],12:F2}");
            }
        }

        static void PrintValuesCounter(int count, int capacity)
        {
            Console.WriteLine($"Відстаней у списку: {count} зі {capacity}.");
        }

        static void Statistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;

            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }

            average = count > 0 ? sum / count : 0;
        }

        static bool FindMax(double[] values, int count, out double max, out int maxIndex)
        {
            if (count == 0)
            {
                max = 0;
                maxIndex = -1;
                return false;
            }

            max = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                    maxIndex = i;
                }
            }

            return true;
        }

        static void ShowStatistics(double[] values, int count)
        {
            PrintValues(values, count);

            Statistics(values, count, out double sum, out double average);
            Console.WriteLine($"Сума відстаней: {sum:F2} км, середня: {average:F2} км.");

            if (FindMax(values, count, out double max, out int maxIndex))
            {
                Console.WriteLine($"Найбільша відстань: {max:F2} км (номер {maxIndex + 1}).");
            }
            else
            {
                Console.WriteLine("Найбільшої відстані немає: список порожній.");
            }
        }

        static void RemoveAt(double[] values, ref int count, int index, string role)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine($"Неправильний номер: {index + 1}. Нічого не змінено.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0;
        }

        static void TryChangeInt(int number)
        {
            number += 100;
            Console.WriteLine($"  у методі TryChangeInt: {number}");
        }

        static void ChangeElement(double[] array)
        {
            array[0] += 100;
            Console.WriteLine($"  у методі ChangeElement:{array[0]}");
        }

        static void ShowValueVsReference()
        {
            int number = 5;
            double[] array = { 5, 6, 7 };

            Console.WriteLine("Значимий тип:");
            Console.WriteLine($"  до виклику: {number}");
            TryChangeInt(number);
            Console.WriteLine($"  після виклику:{number}");

            Console.WriteLine();
            Console.WriteLine("Посилальний тип:");
            Console.WriteLine($"  до виклику: {array[0]}");
            ChangeElement(array);
            Console.WriteLine($"  після виклику: {array[0]}");

        }
        static void ShowCodes()
        {
            string text = ReadText("Введіть рядок: ");
            Console.WriteLine($"{"Символ",-6} | {"Код",7} | {"Байтів",6}");
            Console.WriteLine(new string('-', 25));

            for (int i = 0; i < text.Length; i++)
            {
                int length = char.IsSurrogatePair(text, i) ? 2 : 1;
                string symbol = text.Substring(i, length);
                int code = length == 2 ? char.ConvertToUtf32(text, i) : text[i];
                Console.WriteLine($"{symbol,-6} | {code,7} | {System.Text.Encoding.UTF8.GetByteCount(symbol),6}");
                i += length - 1;
            }

            Console.WriteLine($"Довжина (Length): {text.Length}, байтів у UTF-8: {System.Text.Encoding.UTF8.GetByteCount(text)}");
        }
        static int PasswordHash(string password)
        {
            int hash = 17;
            foreach (char symbol in password)
            {
                hash = unchecked(hash * 31 + symbol);
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter) break;

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0) password = password.Substring(0, password.Length - 1);
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                }
            }

            Console.WriteLine();
            return password;
        }

        static int IndexOfLogin(string[] userLogins, int userCount, string login)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (userLogins[i].ToLower() == login.ToLower()) return i;
            }
            return -1;
        }

        static void AddUser(int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId, string login, string password, string name, string role)
        {
            userIds[userCount] = userNextId;
            userLogins[userCount] = login;
            userHashes[userCount] = PasswordHash(password);
            userNames[userCount] = name;
            userRoles[userCount] = role;
            userActive[userCount] = true;
            userCount++;
            hasUnsavedChanges = true;
            userNextId++;
        }

        static void CreateFirstAdmin(int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId)
        {
            if (userCount > 0) return;

            AddUser(userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId,
                "admin", "admin123", "Адміністратор", RoleAdmin);
            Console.WriteLine("Створено першого адміністратора: логін admin, пароль admin123.");
        }

        static void Register(int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId)
        {
            if (userCount >= UserCapacity)
            {
                Console.WriteLine("Сховище користувачів заповнене.");
                return;
            }

            string login = ReadText("Логін: ");
            if (IndexOfLogin(userLogins, userCount, login) != -1)
            {
                Console.WriteLine("Такий логін уже зайнятий.");
                return;
            }

            string password = ReadPassword("Пароль: ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль має містити щонайменше 4 символи.");
                return;
            }

            string name = ReadName("Прізвище та ім'я: ");
            AddUser(userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId,
                login, password, name, RoleUser);
            Console.WriteLine("Реєстрацію завершено.");
        }

        static int Login(string[] userLogins, int[] userHashes, bool[] userActive, int userCount)
        {
            string login = ReadText("Логін: ");
            string password = ReadPassword("Пароль: ");
            int index = IndexOfLogin(userLogins, userCount, login);

            if (index == -1 || !userActive[index] || userHashes[index] != PasswordHash(password))
            {
                Console.WriteLine("Неправильний логін або пароль.");
                return -1;
            }

            return index;
        }

        static int Authorize(int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId)
        {
            while (true)
            {
                int choice = ReadInt("1 — увійти, 2 — зареєструватися, 0 — вихід: ", 0, 2);

                if (choice == 0) return -1;

                if (choice == 2)
                {
                    Register(userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId);
                    continue;
                }

                int index = Login(userLogins, userHashes, userActive, userCount);
                if (index != -1)
                {
                    Console.WriteLine($"Вітаємо, {userNames[index]} ({userRoles[index]}).");
                    return index;
                }
            }
        }
        static bool RequireAdmin(string role)
        {
            if (role == RoleAdmin) return true;

            Console.WriteLine("Ця дія доступна лише адміністратору.");
            return false;
        }

        static void ChangePassword(int[] userHashes, int current)
        {
            if (PasswordHash(ReadPassword("Поточний пароль: ")) != userHashes[current])
            {
                Console.WriteLine("Неправильний пароль.");
                return;
            }

            string first = ReadPassword("Новий пароль: ");
            if (first.Length < 4)
            {
                Console.WriteLine("Пароль має містити щонайменше 4 символи.");
                return;
            }

            if (first != ReadPassword("Повторіть новий пароль: "))
            {
                Console.WriteLine("Паролі не збігаються.");
                return;
            }

            userHashes[current] = PasswordHash(first);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль змінено.");
        }
        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string Clean(string text)
        {
            return text.Replace(';', ',');
        }

        static bool WriteFile(string name, string[] lines)
        {
            try
            {
                File.WriteAllLines(PathTo(name), lines, Encoding.UTF8);
                Console.WriteLine($"Збережено у {name}: {lines.Length}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти {name}: {e.Message}");
                return false;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Немає доступу до {name}: {e.Message}");
                return false;
            }
        }

        static bool SaveRecords(int[] ids, int[] drivers, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                    + drivers[i] + ";"
                    + tripDates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ";"
                    + Clean(pickupAddresses[i]) + ";"
                    + Clean(destinations[i]) + ";"
                    + distances[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + ratesPerKm[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + isCash[i];
            }
            return WriteFile("records.txt", lines);
        }

        static void SaveAll(int[] ids, int[] drivers, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, int count, int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount, int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, int userCount)
        {
            bool directorySaved = SaveDirectory(dirCodes, dirNames, dirActive, dirCount);
            bool recordsSaved = SaveRecords(ids, drivers, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, count);
            bool usersSaved = SaveUsers(userIds, userLogins, userHashes, userNames, userRoles, userActive, userCount);
            if (directorySaved && recordsSaved && usersSaved) hasUnsavedChanges = false;
        }
        static string[] ReadFile(string name)
        {
            if (!File.Exists(PathTo(name)))
            {
                Console.WriteLine($"Файл {name} ще не створено.");
                return null!;
            }

            try
            {
                return File.ReadAllLines(PathTo(name), Encoding.UTF8);
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати {name}: {e.Message}");
                return null!;
            }
            catch (UnauthorizedAccessException e)
            {
                Console.WriteLine($"Немає доступу до {name}: {e.Message}");
                return null!;
            }
        }

        static void LoadRecords(int[] ids, int[] drivers, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, ref int nextId, int[] dirCodes, int dirCount)
        {
            string[] lines = ReadFile("records.txt");
            if (lines == null) return;

            count = 0;
            nextId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (count == Capacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[1], out int driver)) continue;
                if (IndexOfDirCode(dirCodes, dirCount, driver) == -1) continue;
                if (!DateTime.TryParseExact(parts[2], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)) continue;
                if (!double.TryParse(parts[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double distance)) continue;
                if (!decimal.TryParse(parts[6], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal rate)) continue;
                if (!bool.TryParse(parts[7], out bool cash)) continue;

                ids[count] = id;
                drivers[count] = driver;
                tripDates[count] = date;
                pickupAddresses[count] = parts[3];
                destinations[count] = parts[4];
                distances[count] = distance;
                ratesPerKm[count] = rate;
                isCash[count] = cash;
                count++;

                if (id >= nextId) nextId = id + 1;
            }
            Console.WriteLine($"Завантажено записів: {count}.");
        }

        static void LoadAll(int[] ids, int[] drivers, DateTime[] tripDates, string[] pickupAddresses, string[] destinations, double[] distances, decimal[] ratesPerKm, bool[] isCash, ref int count, ref int nextId, int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode, int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId)
        {
            LoadDirectory(dirCodes, dirNames, dirActive, ref dirCount, ref dirNextCode);
            LoadRecords(ids, drivers, tripDates, pickupAddresses, destinations, distances, ratesPerKm, isCash, ref count, ref nextId, dirCodes, dirCount);
            LoadUsers(userIds, userLogins, userHashes, userNames, userRoles, userActive, ref userCount, ref userNextId);
            if (File.Exists(PathTo("categories.txt")) && File.Exists(PathTo("records.txt")) && File.Exists(PathTo("users.txt")))
                hasUnsavedChanges = false;
        }
        static bool SaveDirectory(int[] dirCodes, string[] dirNames, bool[] dirActive, int dirCount)
        {
            string[] lines = new string[dirCount];
            for (int i = 0; i < dirCount; i++)
            {
                lines[i] = dirCodes[i] + ";" + Clean(dirNames[i]) + ";" + dirActive[i];
            }
            return WriteFile("categories.txt", lines);
        }

        static void LoadDirectory(int[] dirCodes, string[] dirNames, bool[] dirActive, ref int dirCount, ref int dirNextCode)
        {
            string[] lines = ReadFile("categories.txt");
            if (lines == null) return;

            dirCount = 0;
            dirNextCode = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (dirCount == DirCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3) continue;
                if (!int.TryParse(parts[0], out int code)) continue;
                if (!bool.TryParse(parts[2], out bool active)) continue;

                dirCodes[dirCount] = code;
                dirNames[dirCount] = parts[1];
                dirActive[dirCount] = active;
                dirCount++;

                if (code >= dirNextCode) dirNextCode = code + 1;
            }
            Console.WriteLine($"Завантажено водіїв: {dirCount}.");
        }

        static bool SaveUsers(int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, int userCount)
        {
            string[] lines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";" + Clean(userLogins[i]) + ";" + userHashes[i] + ";"
                    + Clean(userNames[i]) + ";" + userRoles[i] + ";" + userActive[i];
            }
            return WriteFile("users.txt", lines);
        }

        static void LoadUsers(int[] userIds, string[] userLogins, int[] userHashes, string[] userNames, string[] userRoles, bool[] userActive, ref int userCount, ref int userNextId)
        {
            string[] lines = ReadFile("users.txt");
            if (lines == null) return;

            userCount = 0;
            userNextId = 1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == UserCapacity) break;

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[2], out int hash)) continue;
                if (!bool.TryParse(parts[5], out bool active)) continue;

                userIds[userCount] = id;
                userLogins[userCount] = parts[1];
                userHashes[userCount] = hash;
                userNames[userCount] = parts[3];
                userRoles[userCount] = parts[4];
                userActive[userCount] = active;
                userCount++;

                if (id >= userNextId) userNextId = id + 1;
            }
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }
        static bool AskSave()
        {
            return hasUnsavedChanges && ReadInt("Є незбережені зміни. Зберегти? (1 — так, 2 — ні): ", 1, 2) == 1;
        }
    }
}


