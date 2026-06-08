using System;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class SettingIntValidationAttribute : Attribute
{
	private int m_min;

	private int m_max;

	private int m_irregular;

	internal int Irregular => m_irregular;

	internal int Min => m_min;

	internal int Max => m_max;

	internal SettingIntValidationAttribute(int minValue, int maxValue)
		: this(minValue, maxValue, minValue)
	{
	}

	internal SettingIntValidationAttribute(int minValue, int maxValue, int irregularValue)
	{
		m_min = minValue;
		m_max = maxValue;
		m_irregular = irregularValue;
	}
}
