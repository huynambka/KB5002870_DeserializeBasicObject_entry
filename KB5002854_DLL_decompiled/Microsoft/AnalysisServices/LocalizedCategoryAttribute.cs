using System;
using System.ComponentModel;

namespace Microsoft.AnalysisServices;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class LocalizedCategoryAttribute : CategoryAttribute
{
	internal LocalizedCategoryAttribute(string categoryId)
		: base(categoryId)
	{
	}

	protected override string GetLocalizedString(string value)
	{
		return SR.Keys.GetString(value);
	}
}
