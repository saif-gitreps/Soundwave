namespace Application.Security
{
    public static class ApplicationRoles
    {
        public const string Developer = "Developer";   // cross-tenant, InstituteId will be null here
        public const string Admin = "Admin";
        public const string Accountant = "Accountant";
        public const string Teacher = "Teacher";
        public const string Staff = "Staff";
        public const string Parent = "Parent";
        public const string Student = "Student";
    }

}
