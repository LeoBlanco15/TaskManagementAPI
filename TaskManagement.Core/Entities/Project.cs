using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Core.Entities
{
    public class Project : BaseEntity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public int OwnerId { get; private set; }
        public DateTime? StartDate { get; private set; }
        public DateTime? EndDate { get; private set; }
        public bool IsArchived { get; private set; }

        // Navigation properties
        public User Owner { get; private set; }
        public ICollection<ProjectTask> Tasks { get; private set; }

        // Private constructor for EF Core
        private Project()
        {
            Name = string.Empty;
            Description = string.Empty;
            Owner = null!;
            Tasks = new List<ProjectTask>();
        }

        // Factory method
        public static Project Create(string name, string description, int ownerId, DateTime? startDate = null, DateTime? endDate = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Project name cannot be empty", nameof(name));

            if (endDate.HasValue && startDate.HasValue && endDate.Value < startDate.Value)
                throw new ArgumentException("End date cannot be before start date");

            return new Project
            {
                Name = name,
                Description = description ?? string.Empty,
                OwnerId = ownerId,
                StartDate = startDate,
                EndDate = endDate,
                IsArchived = false
            };
        }

        // Behavior methods
        public void UpdateDetails(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Project name cannot be empty", nameof(name));

            Name = name;
            Description = description ?? string.Empty;
            MarkAsUpdated();
        }

        public void UpdateDates(DateTime? startDate, DateTime? endDate)
        {
            if (endDate.HasValue && startDate.HasValue && endDate.Value < startDate.Value)
                throw new ArgumentException("End date cannot be before start date");

            StartDate = startDate;
            EndDate = endDate;
            MarkAsUpdated();
        }

        public void Archive()
        {
            IsArchived = true;
            MarkAsUpdated();
        }

        public void Unarchive()
        {
            IsArchived = false;
            MarkAsUpdated();
        }

        public void TransferOwnership(int newOwnerId)
        {
            OwnerId = newOwnerId;
            MarkAsUpdated();
        }

        public bool IsOverdue() => EndDate.HasValue && EndDate.Value < DateTime.UtcNow && !IsArchived;
    }
}
