using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.WorkflowActions;

[AttributeUsage(AttributeTargets.All)]
internal sealed class SRDescriptionAttribute : DescriptionAttribute
{
	public SRDescriptionAttribute(string description)
	{
		base.DescriptionValue = SR.GetString(description);
	}
}
