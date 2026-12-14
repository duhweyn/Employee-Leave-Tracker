using System.Text.Json;

namespace LeaveTrackerData
{
    // The "database": reads and writes the list of accounts as a JSON file.
    public class AccountStore
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
        private readonly string filePath;

        // Default location: %AppData%\EmployeeLeaveTracker\accounts.json
        // (shared by the console app and the Windows Forms app)
        public static string DefaultPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EmployeeLeaveTracker", "accounts.json");

        public AccountStore() : this(DefaultPath) { }

        public AccountStore(string filePath)
        {
            this.filePath = filePath;
        }

        public string FilePath => filePath;

        // True once accounts.json has been created (even if it holds no accounts).
        public bool Exists => File.Exists(filePath);

        public List<Account> Load()
        {
            if (!File.Exists(filePath)) return new List<Account>();

            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<Account>>(json) ?? new List<Account>();
            }
            catch (JsonException)
            {
                // Unreadable file: keep a copy instead of silently overwriting it.
                File.Move(filePath, filePath + ".corrupt", true);
                return new List<Account>();
            }
        }

        public void Save(List<Account> accounts)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            // Write to a temp file first so a crash can't leave a half-written accounts.json.
            string temp = filePath + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(accounts, options));
            File.Move(temp, filePath, true);
        }
    }
}
