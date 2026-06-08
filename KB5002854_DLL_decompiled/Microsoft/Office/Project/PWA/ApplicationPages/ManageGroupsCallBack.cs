using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ManageGroupsCallBack : PJManagePageCallBack
{
	protected override string GuidsToActOn => "idGroupsToDelete";

	protected override void PerformPSIAction(Guid[] items)
	{
		if (items == null)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < items.Length; i++)
		{
			if (PSSecurityGroup.IsDefault(items[i]))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			PJContext.Current.PSI.SecurityWebService.DeleteGroups(items);
		}
		else
		{
			AppendErrorList("-2," + PJUtility.GetLocalizedString("ADMIN_MANAGEGROUPS_DEFAULT_DELETE_TXT"));
		}
	}
}
