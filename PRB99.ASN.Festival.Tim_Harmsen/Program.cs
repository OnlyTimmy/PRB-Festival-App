using System.Xml.Schema;
using System.Linq;

namespace PRB99.ASN.Festival.Tim_Harmsen;

    class Program
    {
        
        static void Main(string[] args)
        {
            // Tim Harmsen - 8 januari 2026
            // Beste wensen en maak er een goed jaar van!
            Console.Clear();
            ImportedVisitor();
            MainMenu();
        }
        static readonly Festival festival = new Festival("Debug & Dance", new DateTime(2026, 7, 5), new DateTime(2026, 7, 9));
        
        // MTR – Constant
        private const string PosFilePath = "/Users/tim/temp/pos.txt"; //Op windows:    c:\temp\pos.txt 
        private const string separator = "======================================";
        
        static string[] menuLabels = {  "10 - Overzicht infrastructuur",
            "11 - Nieuw podium",
            "12 - Nieuwe booth",
            "13 - Nieuwe camping",
            separator,
            "20 - Overzicht bezoekers",
            "21 - Nieuwe bezoeker",
            "22 - Scan ingang",
            "23 - Scan uitgang",
            separator,
            "80 - Samenvatting boekhouding",
            "81 - Kosten infrastructuur",
            "99 - Stop"};

        #region MenuHelpers
        static string[] GetMenuCodes(string[] options)
        {
            List<string> codes = new List<string>();
            foreach (string option in options)
            {
                if (option == separator) continue;
                string code = "";
                foreach (char c in option)
                {
                    if (char.IsDigit(c)) code += c;
                    else break;
                }

                if (code != "") codes.Add(code);
            }
            return codes.ToArray();
        }
        
        static void ShowMenuHeader(string menuCode)
        {
            Console.Clear();
            Console.WriteLine(separator);

            foreach (string label in menuLabels)
            {
                if (label.StartsWith(menuCode))
                {
                    Console.WriteLine($"{label}");
                    break;
                }
            }

            Console.WriteLine(separator);
        }

        #endregion



        #region MENU

        static string ShowMenu(string[] options, string separator, string menuName = "Menu")
        {
            
            if (menuName != "")
            {
                Console.WriteLine(menuName);
                Console.WriteLine(separator);
            }

            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine(options[i]);
            }
            Console.WriteLine(separator + "\n");
            string[] valid = GetMenuCodes(options);
            return GetValidInput("Maak een keuze: ", valid);
        }

        #endregion

        static void MainMenu()
        {
            bool loop = true;
            string choice = "";
            while (loop)
            {
                Console.Clear();
                Console.WriteLine(separator);
                choice = ShowMenu(menuLabels, separator, "Menu");

                // ...
                Console.Clear();
                switch (choice)
                {
                    case "10":
                        ShowMenuHeader(choice);
                        ShowInfrastructureOverview();
                        break;
                    case "11":
                        ShowMenuHeader(choice);
                        NewStage();
                        break;
                    case "12":
                        ShowMenuHeader(choice);
                        NewBooth();
                        break;
                    case "13":
                        ShowMenuHeader(choice);
                        NewCamping();
                        break;
                    case "20":
                        ShowMenuHeader(choice);
                        ShowVisitorOverview();
                        break;
                    case "21":
                        ShowMenuHeader(choice);
                        NewVisitor();
                        break;
                    case "22":
                        ShowMenuHeader(choice);
                        Scan(true);
                        break;
                    // Scan OUT
                    case "23":
                        ShowMenuHeader(choice);
                        Scan(false);
                        break;
                    case "80":
                        ShowMenuHeader(choice);
                        ShowAccountancy();
                        break;
                    case "81":
                        ShowMenuHeader(choice);
                        ShowInfrastructureCost();
                        break;
                    // Stop
                    case "99":
                        loop = false;
                        break;
                    default:
                        break;
                }
            }
        }

        #region GetInputs
        
        //MTR - Function overloading
        static string GetValidInput(string prompt, string[] validInputs) { //Met valid inputs
        string userInput;
        do 
        {
            Console.Write(prompt);
            userInput = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (validInputs.Contains(userInput)) break; 
            Console.WriteLine("Ongeldige invoer.");
        } while (true);

        return userInput;
    }
        
        static string GetValidInput(string prompt) {
            string userInput;
            do
            {
                Console.Write(prompt);
                userInput = (Console.ReadLine() ?? "").Trim();
                if (userInput != "") break;
                Console.WriteLine("Ongeldige invoer.");
            } while (true);
            return userInput;
        }

        static int GetValidInt(string prompt, int min, int max) { 
            string userInput;
            while (true) 
            { 
                Console.Write(prompt);
                userInput = (Console.ReadLine() ?? "").Trim();
                if (!int.TryParse(userInput, out int cap) || cap < min || cap > max)
                {
                    Console.WriteLine("Ongeldige invoer.");
                    continue;
                }
                return cap;
            } ;
        }
        
        static int GetValidInt(string prompt) { 
            string userInput;
            while (true) 
            { 
                Console.Write(prompt);
                userInput = (Console.ReadLine() ?? "").Trim();
                if (!int.TryParse(userInput, out int cap))
                {
                    Console.WriteLine("Ongeldige invoer.");
                    continue;
                }
                return cap;
            } ;
        }
        
        static string GetValidCode(string prompt) {
            string userInput;
            while (true)
            {
                Console.Write(prompt);
                userInput = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (userInput.Length == 2 && char.IsLetter(userInput[0]) && char.IsDigit(userInput[1])) 
                    return userInput;
                else
                {
                    Console.WriteLine("Ongeldige invoer.");
                }
            }
        }
        
        static string GetValidDigits(string prompt) {
            string userInput;
            while (true)
            {
                Console.Write(prompt);
                userInput = (Console.ReadLine() ?? "").Trim();
                if (userInput.Length != 4)
                {
                    Console.WriteLine("Ongeldige invoer.");
                    continue;
                }

                if (userInput.All(char.IsDigit))
                    return userInput;
                Console.WriteLine("Ongeldige invoer.");
            }
        }

        #endregion
        
        #region NewItems
        
        // MTR – Tuple or ref/out parameters
        static (string ID, string name, string location, int maxCapacity) NewInfrastructure()
        {
            string ID = GetValidCode("Code (Format: A1) : \t");
            if (festival.CodeExists(ID))
            {
                Console.WriteLine($"Code {ID} bestaat reeds.");
                PressEnter();
                return (null, null, null, 0);
            }
            string name = GetValidInput("Naam: \t");
            string location = GetValidInput("Locatie: \t");
            int maxCapacity = GetValidInt("Maximale capaciteit bezoekers (1-9999): \t");
            
            return (ID, name, location, maxCapacity);
        }
        
        static void NewStage()
        {
            string[] validBool = { "0", "1" };
            var infrastructure = NewInfrastructure();
            if (infrastructure.ID == null) return;
            bool firework = stringToBool(GetValidInput("Vuurwerk voorzien (ja=1 / nee=0) :\t", validBool));
            bool LED = stringToBool(GetValidInput("LED wall voorzien (ja=1 / nee=0) :\t", validBool));
            bool quiet = stringToBool(GetValidInput("Stil podium (ja=1 / nee=0) :\t\t", validBool));
            festival.RegisterFestivalEntity(new Stage(infrastructure.ID, infrastructure.name, infrastructure.location, infrastructure.maxCapacity,25000,0, firework, LED, quiet));
            Console.WriteLine("Podium toegevoegd.");
            PressEnter();
        }

        static void NewBooth()
        {
            var infrastructure = NewInfrastructure();
            if (infrastructure.ID == null) return;
            string themeInput = GetValidInput("Thema (V=VIP, T=Tech, G=Gaming, R=Relax, C=Catering):\t",
                ["V", "T", "G", "R", "C"]);
            EntertainmentTheme theme = ThemeFromInput(themeInput);
            string sponsor = GetValidInput("Sponsor:\t");
            festival.RegisterFestivalEntity(new Booth(infrastructure.ID, infrastructure.name, infrastructure.location, infrastructure.maxCapacity,5000, 20000, theme, sponsor));
            Console.WriteLine("Booth toegevoegd.");
            PressEnter();
        }
        static EntertainmentTheme ThemeFromInput(string input)
        {
            switch (input)
            {
                case "V": return EntertainmentTheme.VIProom;
                case "T": return EntertainmentTheme.Technology;
                case "G": return EntertainmentTheme.Gaming;
                case "R": return EntertainmentTheme.Relax;
                case "C": return EntertainmentTheme.Catering;
                default:  return EntertainmentTheme.Unknown;
            }
        }

        static void NewCamping()
        {
            var infrastructure = NewInfrastructure();
            if (infrastructure.ID == null) return;
            festival.RegisterFestivalEntity(new Camping(infrastructure.ID, infrastructure.name, infrastructure.location, infrastructure.maxCapacity, 2000, 0));
            Console.WriteLine("Camping toegevoegd.");
            PressEnter();
        }

        static void NewVisitor()
        {
            string ID = GetValidDigits("Code (Format: 0123) : \t");
            if (festival.CodeExists(ID))
            {
                Console.WriteLine($"Code {ID} bestaat reeds.");
                PressEnter();
                return;
            }
            string name = GetValidInput("Naam: \t");
            int age = GetValidInt("Leeftijd (0-99):", 0, 99);
            festival.RegisterFestivalEntity(new Visitor(ID, name, age,10,120));
            Console.WriteLine("Bezoeker toegevoegd.");
            PressEnter();
        }

        static void ImportedVisitor()
        {

            try
            {            
                PointOfSales pos = new PointOfSales(PosFilePath);
                List<Visitor> importedVisitors = pos.Import();
                
                foreach (var visitor in importedVisitors)
                {
                    festival.RegisterFestivalEntity(visitor);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(separator);
                Console.WriteLine(ex.Message);
                Console.WriteLine(separator);
                PressEnter();
            }
        }

        #endregion
        
        #region ShowItems

        static void ShowInfrastructureOverview()
        {
            if (festival.FestivalEntities.OfType<Infrastructure>().Count() == 0)
            {
                Console.WriteLine("Geen infrastructuur aanwezig.");
                PressEnter();
                return;
            }

            foreach (var infrastructure in festival.FestivalEntities.OfType<Infrastructure>())
            {
                Console.WriteLine(infrastructure);
            }
            PressEnter();
        }
        
        static void ShowVisitorOverview()
        {
            if (festival.FestivalEntities.OfType<Visitor>().Count() == 0)
            {
                Console.WriteLine("Geen bezoekers aanwezig.");
                PressEnter();
                return;
            }
            foreach (var visitor in festival.FestivalEntities.OfType<Visitor>())
            {

                Console.WriteLine($"{visitor}");
            }
            PressEnter();
        }

        
        static void Scan(bool entry)
        {
            string currentVisitor = GetValidDigits("Code bezoeker: \t");
            string currentInfrastructure = GetValidCode("Code infrastructuur: \t");
            
            Console.WriteLine(festival.Scan(currentInfrastructure, currentVisitor, entry));

            PressEnter();
        }
        
        #endregion
        
        #region Finances

        static void ShowAccountancy()
        {
            int totalIncome = festival.GetIncome(festival);
            int totalCost = festival.GetCost(festival);

            int totalProfit = totalIncome - totalCost;
            
            string winLoss = (totalProfit < 0) ? "verlies" :  "winst";

            
            Console.WriteLine($"Totale Opbrengsten\t:\t {totalIncome} euro");
            Console.WriteLine($"Totale Kosten\t\t:\t {totalCost} euro");
            Console.WriteLine($"Resultaat \t\t:\t {totalProfit} euro {winLoss}");
            
            PressEnter();
        }
        
        static void ShowInfrastructureCost()
        {
            if (festival.FestivalEntities.OfType<Infrastructure>().Count() == 0)
            {
                Console.WriteLine("Geen infrastructuur aanwezig.");
                PressEnter();
                return;
            }
            foreach (var infrastructure in festival.FestivalEntities.OfType<Infrastructure>())
            {

                Console.WriteLine($"{infrastructure.ID} | {infrastructure.Name} | Kosten = {infrastructure.Cost} euro");
            }
            PressEnter();
        }
        
        #endregion
        
        #region Helpers
        static bool stringToBool(string input)
        {
            if (input == "0")
                return false;
            return true;
        }

        static void PressEnter()
        {
            Console.WriteLine("\nDruk op ENTER om verder te gaan.");
            Console.ReadLine();
        }
        
        #endregion 
        
    }