using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Internal.UI.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditSchedule : SearchApplicationAdminPageBase
{
	protected EditScheduleControl editScheduleControl;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		editScheduleControl.SearchApp = base.CurrentSearchApplication;
	}
}
