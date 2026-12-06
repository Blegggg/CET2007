using System.Text.Json;
using LoginSecurityMonitor.Models;
using LoginSecurityMonitor.Interfaces;
using LoginSecurityMonitor.Policies;
using LoginSecurityMonitor.Repositories;
using LoginSecurityMonitor.Auditing;

namespace LoginSecurityMonitor.Services
{
    public class ConsoleMenu
    {
        private List<LoginRecord> records = new();
        private List<SecurityFlag> flags = new();

        private bool dataLoaded = false;
        private bool analysisCompleted = false;

        private readonly string dataPath = Path.Combine(
            AppContext.BaseDirectory, "Data", "LoginRecords.json");

        private readonly string logPath = Path.Combine(
            AppContext.BaseDirectory, "Data", "AuditLog.txt");

        private readonly LoginAnalyser analyzer = new(
            new ISecurityPolicy[]
            {
                new FailedLoginPolicy(),
                new SuccessAfterFailuresPolicy(),
                new SuspiciousIpPolicy()
            });

        private readonly SearchService searchService = new();
        private readonly SortService sortService = new();
        private readonly ReportService reportService = new();

        public void Run()
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("Select an option: ");
                string? choice = Console.ReadLine();

                if (choice == null)
                {
                    return;
                }

                try
                {
                    switch (choice.Trim())
                    {
                        case "1":
                            LoadData();
                            break;

                        case "2":
                            AnalyseData();
                            break;

                        case "3":
                            SearchData();
                            break;

                        case "4":
                            SortData();
                            break;

                        case "5":
                            ViewReport();
                            break;

                        case "6":
                            if (CheckDataLoaded())
                            {
                                reportService.DisplayRecords(records);
                            }
                            break;

                        case "7":
                            SaveData();
                            break;

                        case "8":
                            Console.WriteLine("Exiting security monitor.");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please select 1-8.");
                            break;
                    }
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("The requested file was not found.");
                }
                catch (DirectoryNotFoundException)
                {
                    Console.WriteLine("The directory was not found.");
                }
                catch (JsonException)
                {
                    Console.WriteLine("The JSON file is malformed or incomplete.");
                }
                catch (InvalidDataException ex)
                {
                    Console.WriteLine($"Invalid data: {ex.Message}");
                }
                catch (UnauthorizedAccessException)
                {
                    Console.WriteLine("Permission to access the file was denied.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"File error: {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Invalid argument: {ex.Message}");
                }

                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }

        private void DisplayMenu()
        {
            Console.WriteLine();

            Console.WriteLine("       LOGIN SECURITY MONITOR");
            Console.WriteLine("");
            Console.WriteLine($"Records loaded: {records.Count}");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("1. Load login data");
            Console.WriteLine("2. Analyse login activity");
            Console.WriteLine("3. Search login records");
            Console.WriteLine("4. Sort login records");
            Console.WriteLine("5. View security report");
            Console.WriteLine("6. View all login records");
            Console.WriteLine("7. Save login data");
            Console.WriteLine("8. Exit");
            Console.WriteLine("--------------------------------------");
        }

        private bool CheckDataLoaded()
        {
            if (!dataLoaded)
            {
                Console.WriteLine("Please load login data first.");
                return false;
            }

            return true;
        }

        private void LoadData()
        {
            Console.WriteLine($"Default data file: {dataPath}");
            Console.Write("Enter file path or press Enter for default: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                return;
            }

            string selectedPath = string.IsNullOrWhiteSpace(input)
                ? dataPath
                : input.Trim();

            IRepository<LoginRecord> repository =
                new LoginRepository(selectedPath);

            records = repository.Load();

            flags.Clear();
            analysisCompleted = false;
            dataLoaded = true;

            Console.WriteLine($"Successfully loaded {records.Count} login records.");
        }

        private void AnalyseData()
        {
            if (!CheckDataLoaded())
            {
                return;
            }

            flags = analyzer.Analyse(records);
            analysisCompleted = true;

            Console.WriteLine("Security analysis completed.");
            Console.WriteLine($"Records analysed: {records.Count}");
            Console.WriteLine($"Security flags detected: {flags.Count}");

            AuditLogger logger = new(logPath);
            logger.LogAnalysis(records.Count, flags);

            Console.WriteLine($"Audit log saved to: {logPath}");
        }

        private void SearchData()
        {
            if (!CheckDataLoaded())
            {
                return;
            }

            Console.WriteLine("1. Search by username");
            Console.WriteLine("2. Search by IP address");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine()?.Trim();

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Invalid search option.");
                return;
            }

            Console.Write("Enter search value: ");
            string? value = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Search value cannot be empty.");
                return;
            }

            List<LoginRecord> results;

            if (choice == "1")
            {
                results = searchService.SearchByUsername(records, value.Trim());
            }
            else
            {
                results = searchService.SearchByIp(records, value.Trim());
            }

            reportService.DisplayRecords(results);
        }

        private void SortData()
        {
            if (!CheckDataLoaded())
            {
                return;
            }

            Console.WriteLine("1. Sort by username");
            Console.WriteLine("2. Sort by date and time");
            Console.WriteLine("3. Sort by failed attempts");
            Console.Write("Select an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    records = sortService.SortByUsername(records);
                    break;

                case "2":
                    records = sortService.SortByDate(records);
                    break;

                case "3":
                    records = sortService.SortByFailedAttempts(records);
                    break;

                default:
                    Console.WriteLine("Invalid sorting option.");
                    return;
            }

            Console.WriteLine("Records sorted successfully.");

            reportService.DisplayRecords(records);
        }

        private void ViewReport()
        {
            if (!analysisCompleted)
            {
                Console.WriteLine("Please analyse the login data first.");
                return;
            }

            reportService.DisplayReport(flags);
        }

        private void SaveData()
        {
            if (!CheckDataLoaded())
            {
                return;
            }

            string savePath = Path.Combine(
                AppContext.BaseDirectory, "Data", "SavedLoginRecords.json");

            Directory.CreateDirectory(
                Path.GetDirectoryName(savePath)!);

            IRepository<LoginRecord> repository =
                new LoginRepository(savePath);

            repository.Save(records);

            Console.WriteLine($"Login data saved to: {savePath}");
        }
    }
}