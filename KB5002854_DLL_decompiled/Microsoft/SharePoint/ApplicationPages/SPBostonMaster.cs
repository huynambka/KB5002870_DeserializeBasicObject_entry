using System;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages;

public class SPBostonMaster : SPMasterBase
{
	protected override void OnPreRender(EventArgs e)
	{
		if (SPContext.Current != null && SPContext.Current.IsWebWelcomePage)
		{
			HideControl("PageTitleInTitleArea");
		}
		base.OnPreRender(e);
	}

	private void HideControl(string id)
	{
		Control control = FindControl(id);
		if (control != null)
		{
			control.Visible = false;
		}
	}
}
