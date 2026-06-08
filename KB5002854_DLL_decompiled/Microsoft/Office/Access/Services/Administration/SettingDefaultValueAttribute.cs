using System;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class SettingDefaultValueAttribute : Attribute
{
	private string m_default;

	internal string Default => m_default;

	internal SettingDefaultValueAttribute()
		: this(string.Empty)
	{
	}

	internal SettingDefaultValueAttribute(object defaultValue)
	{
		m_default = defaultValue.ToString();
	}
}
