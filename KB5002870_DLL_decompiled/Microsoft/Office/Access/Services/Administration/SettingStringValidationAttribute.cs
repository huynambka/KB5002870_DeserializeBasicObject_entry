using System;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class SettingStringValidationAttribute : Attribute
{
	private int m_minLength;

	private int m_maxLength;

	internal int MinLength => m_minLength;

	internal int MaxLength => m_maxLength;

	internal SettingStringValidationAttribute()
		: this(0, 4096)
	{
	}

	internal SettingStringValidationAttribute(int minLength, int maxLength)
	{
		m_minLength = minLength;
		m_maxLength = maxLength;
	}
}
