using System;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ManageUsersCallBack : PJManagePageCallBack
{
	protected override string GuidsToActOn => "idUsersToDeactivate";

	protected override void PerformPSIAction(Guid[] items)
	{
		if (items != null)
		{
			base.PjContext.PSI.ResourceWebService.DeactivateResources(items, validateOnly: false);
		}
	}
}
