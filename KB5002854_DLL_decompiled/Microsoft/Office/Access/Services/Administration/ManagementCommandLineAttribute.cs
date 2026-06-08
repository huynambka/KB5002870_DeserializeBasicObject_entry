using System;
using System.Reflection;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class ManagementCommandLineAttribute : Attribute
{
	private static bool s_commandLineMode;

	private string m_value;

	public string Value => m_value;

	internal static bool CommandLineMode
	{
		get
		{
			return s_commandLineMode;
		}
		set
		{
			s_commandLineMode = value;
		}
	}

	internal ManagementCommandLineAttribute(string value)
	{
		m_value = value;
	}

	internal static string EnumToString(Enum enumValue)
	{
		ManagementCommandLineAttribute managementCommandLineAttribute = TryGetAttribute(enumValue);
		if (managementCommandLineAttribute != null)
		{
			return managementCommandLineAttribute.Value;
		}
		return enumValue.ToString();
	}

	internal static object StringToEnum(Type enumType, string enumString)
	{
		if (CommandLineMode)
		{
			bool flag = false;
			foreach (Enum value in Enum.GetValues(enumType))
			{
				ManagementCommandLineAttribute managementCommandLineAttribute = TryGetAttribute(value);
				if (managementCommandLineAttribute != null)
				{
					flag = true;
					if (string.Equals(enumString, managementCommandLineAttribute.Value, StringComparison.OrdinalIgnoreCase))
					{
						return value;
					}
				}
			}
			if (flag)
			{
				throw new ArgumentException("Invalid value");
			}
		}
		return Enum.Parse(enumType, enumString, ignoreCase: true);
	}

	private static ManagementCommandLineAttribute TryGetAttribute(Enum enumValue)
	{
		ManagementCommandLineAttribute result = null;
		MemberInfo[] member = enumValue.GetType().GetMember(enumValue.ToString());
		if (member != null && member.Length == 1)
		{
			object[] customAttributes = member[0].GetCustomAttributes(typeof(ManagementCommandLineAttribute), inherit: true);
			if (customAttributes != null && customAttributes.Length == 1)
			{
				result = customAttributes[0] as ManagementCommandLineAttribute;
			}
		}
		return result;
	}
}
