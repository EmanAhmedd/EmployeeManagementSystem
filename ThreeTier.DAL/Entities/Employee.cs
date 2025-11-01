namespace ThreeTier.DAL.Entities
{
    public class Employee
    {
        public Employee() { }
        public Employee(string name, decimal salary, string Creator)
        {
            Name = name;
            Salary = salary;
            CreatedBy = Creator;
            CreatedOn = DateTime.Now;
        }
        public int Id { get; private set; }
        public string Name { get;  set; }
        public decimal Salary { get;  set; }
        public DateTime CreatedOn { get; private set; } = DateTime.Now;
        public DateTime? UpdatedOn { get; private set; }
        public DateTime? DeletedOn { get; private set; }
        public string? CreatedBy { get; private set; }
        public string? UpdatedBy { get; private set; }
        public string? DeletedBy { get; private set; }
        public bool IsDeleted { get; private set; } = false; 
        public int Age { get; set; }
        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }
        public bool Update(string name, decimal salary, string modifier)
        {
            if (!string.IsNullOrEmpty(modifier) )
            {
                Name = name;
                Salary = salary;
                UpdatedOn = DateTime.Now;
                UpdatedBy = modifier;
                return true;
            }
            return false;
        }
        public bool ToggleStatus(string DeletedUser)
        {
            if (!DeletedUser.IsNullOrEmpty())
            {
                IsDeleted = !IsDeleted;
                DeletedBy = DeletedUser;
                DeletedOn=DateTime.Now;
                
                
                return true;
            }
            return false;
        }
    }
}
 