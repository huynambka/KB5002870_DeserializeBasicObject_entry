using System;

namespace Microsoft.Office.Access.Services;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class NonLocalizedDescriptionAttribute : Attribute
{
	private string m_description;

	internal string Description => m_description;

	internal NonLocalizedDescriptionAttribute(string description)
	{
		m_description = description;
	}
}
