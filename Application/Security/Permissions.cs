using System.Reflection;

namespace Application.Security
{
    public static class Permissions
    {
        public static class Students
        {
            public const string View = "Students.View";
            public const string Create = "Students.Create";
            public const string Edit = "Students.Edit";
            public const string Delete = "Students.Delete";
        }

        public static class Employees
        {
            public const string View = "Employees.View";
            public const string Create = "Employees.Create";
            public const string Edit = "Employees.Edit";
            public const string Delete = "Employees.Delete";
        }

        public static class Guardians
        {
            public const string View = "Guardians.View";
            public const string Create = "Guardians.Create";
            public const string Edit = "Guardians.Edit";
            public const string Delete = "Guardians.Delete";
        }

        public static class Users
        {
            public const string View = "Users.View";
            public const string Create = "Users.Create";
            public const string Edit = "Users.Edit";
            public const string Delete = "Users.Delete";
        }

        public static class Roles
        {
            public const string View = "Roles.View";
            public const string Edit = "Roles.Edit";   // manage the permission matrix
        }

        public static class Settings
        {
            public const string View = "Settings.View";
            public const string Edit = "Settings.Edit";
        }

        /// <summary>Every permission string, e.g. for seeding the Admin role or building the matrix UI.</summary>
        public static IReadOnlyList<string> All() =>
            typeof(Permissions).GetNestedTypes()
                .SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static))
                .Where(f => f.IsLiteral && f.FieldType == typeof(string))
                .Select(f => (string)f.GetRawConstantValue()!)
                .ToList();
    }
}
