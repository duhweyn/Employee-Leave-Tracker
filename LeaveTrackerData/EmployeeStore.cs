using System.Text.Json;

namespace LeaveTrackerData
{
    // Saves each HR account's employees in its own JSON file:
    //   %AppData%\EmployeeLeaveTracker\employees\<username>.json
    public class EmployeeStore
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

        private static string Folder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EmployeeLeaveTracker", "employees");

        private static string GetPath(string username) =>
            Path.Combine(Folder, username.Trim().ToLowerInvariant() + ".json");

        public List<Employee> Load(string username)
        {
            string path = GetPath(username);
            if (!File.Exists(path)) return new List<Employee>();

            try
            {
                return JsonSerializer.Deserialize<List<Employee>>(File.ReadAllText(path)) ?? new List<Employee>();
            }
            catch (JsonException)
            {
                File.Move(path, path + ".corrupt", true);
                return new List<Employee>();
            }
        }

        public void Save(string username, List<Employee> employees)
        {
            Directory.CreateDirectory(Folder);
            string path = GetPath(username);
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(employees, options));
            File.Move(path + ".tmp", path, true);
        }

        public void Delete(string username)
        {
            string path = GetPath(username);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
