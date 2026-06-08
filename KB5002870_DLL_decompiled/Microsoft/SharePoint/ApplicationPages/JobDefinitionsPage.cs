using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class JobDefinitionsPage : TimerJobsPage
{
	protected SPGridView GvItems;

	private static TimerJobSelectionMode[] s_supportedModes = (TimerJobSelectionMode[])(object)new TimerJobSelectionMode[3]
	{
		default(TimerJobSelectionMode),
		(TimerJobSelectionMode)1,
		(TimerJobSelectionMode)2
	};

	protected override TimerJobSelectionMode[] SupportedSelectionModes => s_supportedModes;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			int? num = SPRequestParameterUtility.TryGetValue<int?>(base.Request, "PageIndex");
			if (num.HasValue)
			{
				((GridView)(object)GvItems).PageIndex = num.Value;
			}
		}
	}
}
