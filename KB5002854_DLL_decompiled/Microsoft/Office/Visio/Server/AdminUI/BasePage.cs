using System;
using System.Web.UI;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Visio.Server.Administration;

namespace Microsoft.Office.Visio.Server.AdminUI;

public class BasePage : GlobalAdminPageBase
{
	protected override bool AccessibleByDelegatedAdminGroup => true;

	public BasePage()
	{
		ConfigurationManagerContainer.Instance.ReInitialize();
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)this).OnInit(e);
		((Page)this).ViewStateUserKey = ((Page)(object)this).Session.SessionID;
	}
}
