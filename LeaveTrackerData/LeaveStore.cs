using System.Text.Json;

namespace LeaveTrackerData
{
    // Saves each account's leave requests in its own JSON file:
    //   %AppData%\EmployeeLeaveTracker\leaves\<username>.json
    public class LeaveStore
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

        public static string Folder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "EmployeeLeaveTracker", "leaves");

        // Lower-cased so "Dwayne" and "dwayne" always share one file.
        private static string GetPath(string username)
        {
            return Path.Combine(Folder, username.Trim().ToLowerInvariant() + ".json");
        }

        public List<LeaveRequest> Load(string username)
        {
            string path = GetPath(username);
            if (!File.Exists(path)) return new List<LeaveRequest>();

            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<LeaveRequest>>(json) ?? new List<LeaveRequest>();
            }
            catch (JsonException)
            {
                // Unreadable file: keep a copy instead of silently overwriting it.
                File.Move(path, path + ".corrupt", true);
                return new List<LeaveRequest>();
            }
        }

        public void Save(string username, List<LeaveRequest> requests)
        {
            string path = GetPath(username);
            Directory.CreateDirectory(Folder);

            // Write to a temp file first so a crash can't leave a half-written file.
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(requests, options));
            File.Move(temp, path, true);
        }

        public void Delete(string username)
        {
            string path = GetPath(username);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
