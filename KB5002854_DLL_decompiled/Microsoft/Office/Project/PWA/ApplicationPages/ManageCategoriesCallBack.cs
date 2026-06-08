using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ManageCategoriesCallBack : PJManagePageCallBack
{
	protected override string GuidsToActOn => "idCategoriesToDelete";

	protected override void PerformPSIAction(Guid[] items)
	{
		if (items == null)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < items.Length; i++)
		{
			if (PSSecurityCategory.IsDefault(items[i]))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			PJContext.Current.PSI.SecurityWebService.DeleteCategories(items);
		}
		else
		{
			AppendErrorList("-2," + PJUtility.GetLocalizedString("ADMIN_MANAGECATEGORIES_DEFAULT_DELETE_TXT"));
		}
	}
}
