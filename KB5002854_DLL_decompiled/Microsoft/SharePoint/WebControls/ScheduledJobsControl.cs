using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ScheduledJobsControl : TimerJobsControl
{
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			int num = 0;
			int? num2 = SPRequestParameterUtility.TryGetValue<int?>(base.Request, "ScheduledIndex");
			if (num2.HasValue)
			{
				num = num2.Value;
				((GridView)(object)GvItems).PageIndex = num / ((GridView)(object)GvItems).PageSize;
			}
		}
	}
}
