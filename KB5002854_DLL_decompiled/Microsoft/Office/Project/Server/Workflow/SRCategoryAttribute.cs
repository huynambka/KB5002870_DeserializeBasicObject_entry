using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Workflow;

[AttributeUsage(AttributeTargets.All)]
internal sealed class SRCategoryAttribute : CategoryAttribute
{
	public SRCategoryAttribute(string category)
		: base(category)
	{
	}

	protected override string GetLocalizedString(string value)
	{
		return WorkflowHelper.GetString(CultureInfo.CurrentUICulture, value);
	}
}
