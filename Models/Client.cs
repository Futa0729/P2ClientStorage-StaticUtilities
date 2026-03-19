namespace CompanyManagement.Models
{
    public class Client
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedOn { get; set; }
        private bool IsActive;

        public bool ActiveOrNot
        {
            get { return IsActive; }
        }

        // Constructor A
        public Client (string name, string email)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            CreatedOn = DateTime.Now;
            IsActive = true;
        }
        // Constructor B
        public Client (Guid id, string name, string email, DateTime createdOn, bool isActive)
        {
            Id = id;
            Name = name;
            Email = email;
            CreatedOn = createdOn;
            IsActive = isActive;
        }
        public string GetSummary() // Displays all info
        {
            string status = IsActive ? "Active" : "Not active";

            string result = $"Client: {Name}\nEmail: {Email}\nStatus: {status}\nCreated: {CreatedOn}";
            return result;
        }

        public void Deactivate() // Sets isActive to false
        {
            IsActive = false;
        }

    }
}