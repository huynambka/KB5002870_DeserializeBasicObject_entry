using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class StorefrontDialogBase : LayoutsPageBase
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		if ((SPRequestParameterUtility.TryGetValue<int?>(((Control)(object)this).Page.Request, "NotThemed") ?? 0) == 1)
		{
			((Page)(object)this).MasterPageFile = ((UnsecuredLayoutsPageBase)this).DetermineMasterPage(15);
			UnthemeCss(((Page)this).Master);
		}
	}

	protected static void UnthemeCss(Control baseControl)
	{
		foreach (Control control in baseControl.Controls)
		{
			CssRegistration val = (CssRegistration)(object)((control is CssRegistration) ? control : null);
			if (val == null)
			{
				UnthemeCss(control);
			}
			else
			{
				val.EnableCssTheming = false;
			}
		}
	}
}
