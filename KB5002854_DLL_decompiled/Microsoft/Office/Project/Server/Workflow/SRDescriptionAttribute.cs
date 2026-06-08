using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Workflow;

[AttributeUsage(AttributeTargets.All)]
internal sealed class SRDescriptionAttribute : DescriptionAttribute
{
	public SRDescriptionAttribute(string description)
	{
		base.DescriptionValue = WorkflowHelper.GetString(CultureInfo.CurrentUICulture, description);
	}
}
