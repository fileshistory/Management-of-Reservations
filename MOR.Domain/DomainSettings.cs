using System.Reflection;

namespace MOR.Domain;

public abstract class DomainSettings
{
    public abstract class Roles
    {
        public const string User = "User";
        public const string Admin = "Admin";

        public static IReadOnlyCollection<string> ToList()
        {
            return typeof(Roles)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                .Select(f => (string)f.GetRawConstantValue()!)
                .ToArray();
        }
    }
}