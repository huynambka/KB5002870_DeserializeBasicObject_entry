using System;
using System.ComponentModel;

namespace Microsoft.AnalysisServices;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class LocalizedDescriptionAttribute : DescriptionAttribute
{
	public override string Description => SR.Keys.GetString(base.Description);

	internal LocalizedDescriptionAttribute(string descriptionId)
		: base(descriptionId)
	{
	}
}
