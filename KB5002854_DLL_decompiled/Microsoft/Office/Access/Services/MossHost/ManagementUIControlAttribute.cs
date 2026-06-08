using System;
using System.Reflection;

namespace Microsoft.Office.Access.Services.MossHost;

internal sealed class ManagementUIControlAttribute : Attribute
{
	private StringManager.StringId m_controlText;

	private StringManager.StringId m_toolTip;

	internal string ControlText
	{
		get
		{
			string result = string.Empty;
			if (m_controlText != StringManager.StringId.Unknown)
			{
				result = StringManager.GetString(m_controlText);
			}
			return result;
		}
	}

	internal string ToolTip
	{
		get
		{
			string result = string.Empty;
			if (m_toolTip != StringManager.StringId.Unknown)
			{
				result = StringManager.GetString(m_toolTip);
			}
			return result;
		}
	}

	internal ManagementUIControlAttribute(StringManager.StringId controlText)
		: this(controlText, StringManager.StringId.Unknown)
	{
	}

	internal ManagementUIControlAttribute(StringManager.StringId controlText, StringManager.StringId toolTip)
	{
		m_controlText = controlText;
		m_toolTip = toolTip;
	}

	internal static ManagementUIControlAttribute GetAttribute(Enum enumValue)
	{
		MemberInfo[] member = enumValue.GetType().GetMember(enumValue.ToString());
		object[] customAttributes = member[0].GetCustomAttributes(typeof(ManagementUIControlAttribute), inherit: true);
		return customAttributes[0] as ManagementUIControlAttribute;
	}
}
