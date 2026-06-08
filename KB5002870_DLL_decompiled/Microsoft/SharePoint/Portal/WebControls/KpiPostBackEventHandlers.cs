using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class KpiPostBackEventHandlers : Control, IPostBackEventHandler, INamingContainer
{
	private KPIListWebPart attachedWebPart;

	public KpiPostBackEventHandlers()
	{
	}

	public KpiPostBackEventHandlers(KPIListWebPart kpiListWebPart)
	{
		attachedWebPart = kpiListWebPart;
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument.IndexOf("UpdateId=") >= 0)
		{
			attachedWebPart.UpdateItem(Convert.ToInt32(eventArgument.Substring("UpdateId=".Length), CultureInfo.InvariantCulture));
		}
		else if (eventArgument.IndexOf("DeleteId=") >= 0)
		{
			attachedWebPart.DeleteItem(Convert.ToInt32(eventArgument.Substring("DeleteId=".Length), CultureInfo.InvariantCulture));
		}
		else if (eventArgument.IndexOf("MoveUp=") >= 0)
		{
			attachedWebPart.MoveUpItem(Convert.ToInt32(eventArgument.Substring("MoveUp=".Length), CultureInfo.InvariantCulture));
		}
		else if (eventArgument.IndexOf("MoveDown=") >= 0)
		{
			attachedWebPart.MoveDownItem(Convert.ToInt32(eventArgument.Substring("MoveDown=".Length), CultureInfo.InvariantCulture));
		}
		else if (eventArgument.IndexOf("ResetOrder") >= 0)
		{
			attachedWebPart.ResetOrder();
		}
		else if (eventArgument.IndexOf("ShowOnlyProblems=") >= 0)
		{
			string text = eventArgument.Substring("ShowOnlyProblems=".Length);
			if (text == "Yes")
			{
				attachedWebPart.OverrideShowOnlyProblems = true;
			}
			else
			{
				attachedWebPart.OverrideShowOnlyProblems = false;
			}
		}
		else if (eventArgument.IndexOf("UpdateAll") >= 0)
		{
			attachedWebPart.UpdateAll();
		}
		else if (eventArgument.IndexOf("Icon=") >= 0)
		{
			attachedWebPart.ChangeIconSet(eventArgument.Substring("Icon=".Length));
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptManager.GetCurrent(Page).RegisterAsyncPostBackControl(this);
		base.OnPreRender(e);
	}
}
