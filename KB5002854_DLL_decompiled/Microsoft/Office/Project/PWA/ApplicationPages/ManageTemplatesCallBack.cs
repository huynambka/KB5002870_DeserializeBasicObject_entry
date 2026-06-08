using System;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ManageTemplatesCallBack : PJManagePageCallBack
{
	protected override string GuidsToActOn => "idTemplatesToDelete";

	protected override void PerformPSIAction(Guid[] items)
	{
		if (items != null)
		{
			PJContext.Current.PSI.SecurityWebService.DeleteTemplates(items);
		}
	}
}
