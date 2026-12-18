//Import required system libraries
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Main project namespace
namespace incidentTrackerProject
{
    //Data class to store all information for a single incident report
    class MyList
    {
        public int incidentId { get; set; }              // auto generated identification number for each incident 
        public string username { get; set; } = "";       // name of the user who is reporting the incident
        public string SourceIP { get; set; } = "";
        public string IncidentType { get; set; } = "";   //category of the security incident 
        public string Status { get; set; } = "";         // the progress of the report (Open/Investigating/Resolved)
        public string RiskLevel { get; set; } = "Medium";// severity rating : Medium or High

    }
    // Main program class containing all user interface and all functionality
    internal class Program
    {
        // global list to store all incident reports in memory
        static List<MyList> reports = new List<MyList>();

        //Auto counter of the incidents it assign the next available id to new incidents 
        static int nextIncidentId = 1;

        // The start of the program and the display of the main menu
        static void Main(string[] args)
        {


            // It loads saved data 
            LoadReports();

            // keeps running the system until the user selects the option 6 to exit
            while (true)
            {
                Console.WriteLine("=== CYBER INCIDENT REPORT TRACKER ===");
                Console.WriteLine("============ Main menu ============");
                Console.WriteLine("1. Create a new incident report");
                Console.WriteLine("2. Update Incident status");
                Console.WriteLine("3. View all reports");
                Console.WriteLine("4. Search report");
                Console.WriteLine("5. View all High-Risk reports");
                Console.WriteLine("6. Save and Exit");
                Console.WriteLine("====================================");

                //Get user's menu choice input 
                Console.Write("Enter your choice (1-6): ");
                string input = Console.ReadLine() ?? "";


                // Input validtion 
                if (!int.TryParse(input, out int choice) || choice < 1 || choice > 6)
                {
                    Console.WriteLine("Invalid input! Please enter a number between 1 and 6.");
                    continue;
                }

                // Save the data to the file and close the program 
                if (choice == 6)
                {

                    SaveAndExit();
                    break; // End program 
                }

                HandleChoice(choice); // pass the valid user's choice to the method 
            }
        }
        static bool IsValidIP(string ip)
        {
            //check if the input is not empty
            if (string.IsNullOrWhiteSpace(ip))
            {
                return false;
            }

            //Only digits and dots allowed no letters
            foreach (char c in ip)
            {
                if (!char.IsDigit(c) && c != '.')
                {
                    return false;
                }
            }

            //Format x.x.x.x  (exactly 3 dots, 4 parts)
            string[] parts = ip.Split('.');
            if (parts.Length != 4)
            {
                return false;
            }

            //Each part is a number between 0 and 255
            foreach (string part in parts)
            {
                if (!int.TryParse(part, out int num) || num < 0 || num > 255)
                {
                    return false;
                }
            }
            return true;
        }

        // routes the valid user's selected option to the correct function
        static void HandleChoice(int choice)
        {
            // excute the matching function with the user's selection 
            switch (choice)
            {
                case 1:
                    CreateNewIncidentReport();
                    break;
                case 2:
                    UpdateIncidentStatus();
                    break;
                case 3:
                    ViewAllReports();
                    break;
                case 4:
                    SearchReport();
                    break;
                case 5:
                    ViewHighRiskReports();
                    break;
                case 6:
                    SaveAndExit();
                    break;
            }
        }

        // collects the user's input, checks for blank inputs and sets automatically an ID number and the statue
        static void CreateNewIncidentReport()
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine() ?? string.Empty;
            //blank username check and keeps asking until a valid input entered 
            while (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Username cannot be empty. Please enter a valid username: ");
                username = Console.ReadLine() ?? "";
            }

            Console.Write("Enter source IP address: ");
            string sourceIP = Console.ReadLine() ?? "";

            while (!IsValidIP(sourceIP))
            {
                Console.WriteLine("Invalid IP! Use format: x.x.x.x (each part 0-255), no letters.");
                Console.Write("Enter source IP address: ");
                sourceIP = Console.ReadLine() ?? "";
            }



            // shows the incidents type or categories 
            Console.WriteLine("Select incident type: ");
            Console.WriteLine("1. Suspicious Login ");
            Console.WriteLine("2. Suspicious IP Address");
            Console.WriteLine("3. Malware Detection");

            //checks the user's input and keep asking if it's invalid
            int choice = 0;

            while (choice < 1 || choice > 3)
            {
                Console.Write("Enter choice (1-3): ");
                string typeInput = Console.ReadLine() ?? "";

                if (!int.TryParse(typeInput, out choice) || choice < 1 || choice > 3)
                {
                    Console.WriteLine("Invalid input! Please enter a number between 1 and 3.");
                    choice = 0;
                }
            }
            // incidents counter
            int incidentId = nextIncidentId;
            nextIncidentId++;
            // numeric selection of the incident type 
            string incidentType = "";
            switch (choice)
            {
                case 1:
                    incidentType = "Suspicious Login";
                    break;
                case 2:
                    incidentType = "Suspicious IP Address";
                    break;
                case 3:
                    incidentType = "Malware Detection";
                    break;

            }
            // Auto set risk level to malware if choice is malware the risk is high else the risk is medium
            string riskLevel;
            if (choice == 3)
            {
                riskLevel = "High";
            }
            else
            {
                riskLevel = "Medium";
            }

            // create the new report and add it to the main list
            reports.Add(new MyList
            {
                incidentId = incidentId,
                username = username,
                SourceIP = sourceIP,
                IncidentType = incidentType,
                Status = "Open",
                RiskLevel = riskLevel
            });

            // confirm success to the user
            Console.WriteLine("Report created! Incident ID: " + incidentId + ", Status: Open");
        }

        // allows the user to change the statue of an existing report
        static void UpdateIncidentStatus()
        {
            // ask which incident the user want to update and make sure that the user entered a valid input

            Console.Write("Enter incident ID to update: ");
            string idInput = Console.ReadLine() ?? string.Empty;
            // check if the input isn't blank and display an error message if it's blank 
            while (string.IsNullOrEmpty(idInput))
            {
                Console.WriteLine("Incident Id cannot be empty. Please enter a valid number !");
                idInput = Console.ReadLine() ?? "";

            }
            if (!int.TryParse(idInput, out int searchId))
            {
                Console.WriteLine("Invalid input! Please enter a valid number.");
                return;
            }

            // search the list to find a matching ID

            MyList foundReport = null;
            foreach (MyList report in reports)
            {
                if (report.incidentId == searchId)
                {
                    foundReport = report;
                    break;
                }
            }
            // exit if no matching found 

            if (foundReport == null)
            {
                Console.WriteLine("Report not found.");
                return;
            }

            // keep asking until the user enter a valid option
            string newStatus = "";

            while (newStatus != "Open" && newStatus != "Investigating" && newStatus != "Resolved")
            {
                Console.Write("Enter new status (Open /Investigating /Resolved): ");
                newStatus = Console.ReadLine() ?? "";
                if (newStatus != "Open" && newStatus != "Investigating" && newStatus != "Resolved")
                {
                    Console.WriteLine("Invalid choice! Please choose: Open / Investigating / Resolved");
                }
            }
            // update the status in the memory and confirm that to the user 

            foundReport.Status = newStatus;
            Console.WriteLine("Incident " + searchId + " updated to: " + foundReport.Status);
        }

        // Display all stored incidents and show all details of each one 
        static void ViewAllReports()
        {
            // check if the list is empty and notify the user if it's empty
            if (reports.Count == 0)
            {
                Console.WriteLine("No reports found.");
                return;
            }

            // for each incident print all its details 
            foreach (MyList report in reports)
            {
                // CHANGE 4: added Risk Level to display
                Console.WriteLine("ID: " + report.incidentId + ", User: " + report.username + ", Source IP: " + report.SourceIP + ", Type: " + report.IncidentType + ", Status: " + report.Status + ", Risk: " + report.RiskLevel);
            }
        }

        // Search and display all matching existing reports with the user's input
        // keep asking until a match found
        static void SearchReport()
        {
            Console.WriteLine("Search by:");
            Console.WriteLine("1. Username");
            Console.WriteLine("2. Source IP Address");
            int choice = 0;
            while (choice < 1 || choice > 2)
            {
                Console.Write("Enter your choice (1 or 2): ");
                string searchChoiceInput = Console.ReadLine() ?? "";
                if (!int.TryParse(searchChoiceInput, out choice) || choice < 1 || choice > 2)
                {
                    Console.WriteLine("Invalid input! Please enter 1 or 2.");
                }
            }

            bool foundAny = false;

            // repeat search until user finds a match
            while (!foundAny)
            {
                foundAny = false;

                if (choice == 1) // search by username
                {
                    Console.Write("Enter username to search: ");
                    string searchName = Console.ReadLine() ?? "";

                    foreach (MyList report in reports)
                    {
                        if (report.username == searchName)
                        {
                            Console.WriteLine("ID: " + report.incidentId);
                            Console.WriteLine("User: " + report.username);
                            Console.WriteLine("IP: " + report.SourceIP);
                            Console.WriteLine("Type: " + report.IncidentType);
                            Console.WriteLine("Status: " + report.Status);
                            Console.WriteLine("Risk: " + report.RiskLevel);
                            foundAny = true;
                        }
                    }
                }
                else // search by IP address
                {
                    Console.Write("Enter IP address to search: ");
                    string searchIP = Console.ReadLine() ?? "";

                    foreach (MyList report in reports)
                    {
                        if (report.SourceIP == searchIP)
                        {
                            Console.WriteLine("ID: " + report.incidentId);
                            Console.WriteLine("User: " + report.username);
                            Console.WriteLine("IP: " + report.SourceIP);
                            Console.WriteLine("Type: " + report.IncidentType);
                            Console.WriteLine("Status: " + report.Status);
                            Console.WriteLine("Risk: " + report.RiskLevel);
                            foundAny = true;
                        }
                    }
                }

                // when no match found let the user know and let them try again
                if (!foundAny)
                {
                    Console.WriteLine("Report not found. Try again.");
                }
            }
        }

        // Display only incidents where Risklevel is set to "high" and show all the ditails of each report
        static void ViewHighRiskReports()
        {
            Console.WriteLine("=== HIGH RISK REPORTS! ===");
            bool found = false;
            foreach (MyList report in reports)
            {
                if (report.RiskLevel == "High")
                {
                    Console.WriteLine("ID: " + report.incidentId +
                    "\n username: " + report.username +
                    "\n IP address: " + report.SourceIP +
                    "\n Incident Type: " + report.IncidentType +
                    "\n Report Status : " + report.Status +
                    "\n Risk Level : " + report.RiskLevel +
                    "\n ");

                    found = true;
                }
            }

            // when no high risk reports found let the user know and go back to the main menu 
            if (!found)
            {
                Console.WriteLine("No high risk reports found!");
            }
        }

        // When the program start read the saved files
        static void LoadReports()
        {
            try
            {
                // check if the file exists
                if (File.Exists("incidents.txt"))
                {
                    // Read every line from the file 
                    string[] lines = File.ReadAllLines("incidents.txt");
                    foreach (string line in lines)
                    {
                        //cute the line apart were you see the | symbol
                        string[] parts = line.Split('|');
                        //Only use the lines that have all the info we need
                        if (parts.Length >= 6)
                        {
                            //Turn that text back into a real report inside the program
                            reports.Add(new MyList
                            {
                                incidentId = Convert.ToInt32(parts[0]),
                                username = parts[1],
                                SourceIP = parts[2],
                                IncidentType = parts[3],
                                Status = parts[4],
                                RiskLevel = parts[5]
                            });
                            //Remember the last ID number so the next one is correct
                            int id = Convert.ToInt32(parts[0]);
                            if (id >= nextIncidentId)
                                nextIncidentId = id + 1;
                        }
                    }
                    // Let the user know how many reports were found when the program opened 
                    Console.WriteLine("Loaded " + reports.Count + " previous reports");
                }
            }
            // if something goes wrong tell the user and tell the program to not crash
            catch (Exception ex)
            {
                Console.WriteLine("Error reading file: " + ex.Message);
                Console.WriteLine("Starting with empty report list.");
            }
        }

        // when the user chooses option 6 save and exit
        static void SaveAndExit()
        {
            try // try to save 
            {
                // Write full list to file including the old reports and also the new ones so we no report will be lost
                using (StreamWriter writer = new StreamWriter("incidents.txt"))
                {
                    // Go through every report one by one 
                    foreach (MyList report in reports)
                    {
                        // Write each report as one line and separeat each piece with |
                        writer.WriteLine(report.incidentId + "|" + report.username + "|" + report.SourceIP + "|" + report.IncidentType + "|" + report.Status + "|" + report.RiskLevel);
                    }
                }
                // Let the user know that the saving is done 
                Console.WriteLine("Saved to incidents.txt. Exiting...");
            }
            // If saving fails let the user know 
            catch (Exception ex)
            {
                Console.WriteLine("Error saving file: " + ex.Message);
            }
        }

    }
}
