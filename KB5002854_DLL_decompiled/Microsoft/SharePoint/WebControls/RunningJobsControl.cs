using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class RunningJobsControl : TimerJobsControl
{
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			int? num = SPRequestParameterUtility.TryGetValue<int?>(base.Request, "RunningIndex");
			if (num.HasValue)
			{
				((GridView)(object)GvItems).PageIndex = num.Value;
			}
		}
	}
}
