using EpicWorld.Domain.Attributes;
using System.ComponentModel;
using System.Reflection;

namespace EpicWorld.Domain.Extensions
{
  public static class EnumExtensions
  {
    public static string GetEnumDescription(this Enum value)
    {
      FieldInfo fi = value.GetType().GetField(value.ToString());

      DescriptionAttribute[] attributes = fi.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

      return attributes != null && attributes.Length > 0 ? attributes.First().Description : value.ToString();
    }

    public static string GetStringValue(this Enum value)
    {
      var type = value.GetType();
      var fieldInfo = type.GetField(value.ToString());
      var stringValueAttribute = fieldInfo.GetCustomAttribute<StringValueAttribute>(false);
      return stringValueAttribute?.Value;
    }
  }
}
