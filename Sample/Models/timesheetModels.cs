namespace Sample.Models
{
    public class timesheetModels
    {
        public class User
        {
            public int UserId { get; set; }       // PK
            public string Name { get; set; }
            public string Email { get; set; }
            public DateTime CreatedAt { get; set; }
            public string Role { get; set; }      // Admin, Manager, Employee
        }
        public class Project
        {
            public int ProjectId { get; set; }    // PK
            public string Name { get; set; }
            public string Description { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }
        public class TaskItem
        {
            public int TaskId { get; set; }       // PK
            public int ProjectId { get; set; }    // FK → Project
            public string Name { get; set; }
            public string Description { get; set; }
        }

        public class Timesheet
        {
            public int TimesheetId { get; set; }      // PK
            public int UserId { get; set; }           // FK → User
            public DateTime WeekStartDate { get; set; }
            public DateTime WeekEndDate { get; set; }
            public string Status { get; set; }        // Draft, Submitted, Approved, Rejected
        }

        public class TimesheetEntry
        {
            public int EntryId { get; set; }          // PK
            public int TimesheetId { get; set; }      // FK → Timesheet
            public int TaskId { get; set; }           // FK → TaskItem
            public DateTime Date { get; set; }
            public decimal HoursWorked { get; set; }
            public string Notes { get; set; }
        }

        public class Approval
        {
            public int ApprovalId { get; set; }       // PK
            public int TimesheetId { get; set; }      // FK → Timesheet
            public int ApprovedBy { get; set; }       // FK → User (Manager/Admin)
            public DateTime ApprovedOn { get; set; }
            public string Status { get; set; }        // Approved, Rejected
        }
    }
}
