using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PF_LAB3_BSIT31A2_BIANCA_DOLLENTE.Extensions
{
    /// <summary>
    /// Extension methods for working with enums
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// Gets the Display Name attribute value for an enum value, or the enum name if no attribute exists
        /// </summary>
        /// <param name="enumValue">The enum value</param>
        /// <returns>Display name string</returns>
        public static string GetDisplayName(this Enum enumValue)
        {
            var type = enumValue.GetType();
            var memberInfo = type.GetMember(enumValue.ToString());
            
            if (memberInfo.Length > 0)
            {
                var displayAttribute = memberInfo[0].GetCustomAttribute<DisplayAttribute>();
                if (displayAttribute != null && !string.IsNullOrEmpty(displayAttribute.Name))
                {
                    return displayAttribute.Name;
                }
            }
            
            return enumValue.ToString();
        }

        /// <summary>
        /// Gets the Display Name attribute value for a nullable enum value, or a default string if null
        /// </summary>
        /// <param name="enumValue">The nullable enum value</param>
        /// <param name="defaultValue">The default value to return if enum is null</param>
        /// <returns>Display name string or default value</returns>
        public static string GetDisplayName(this Enum? enumValue, string defaultValue = "Not specified")
        {
            return enumValue?.GetDisplayName() ?? defaultValue;
        }
    }
}
