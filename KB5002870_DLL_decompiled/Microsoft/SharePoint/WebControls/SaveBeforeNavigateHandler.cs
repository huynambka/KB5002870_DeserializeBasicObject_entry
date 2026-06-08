using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SaveBeforeNavigateHandler : SPRibbonCommandHandler, ICallbackEventHandler
{
	public override string ClientSideCommandId => "PageStateSaveBeforeNavigate";

	public override string HandlerCommand
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();");
			stringBuilder.Append("WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();");
			stringBuilder.Append(Page.ClientScript.GetCallbackEventReference(this, "'" + ClientSideCommandId + "'", "SP.Ribbon.PageState.PageStateHandler.SaveBeforeNavigateCallback", "SP.Ribbon.PageState.SaveBeforeNavigateCallback", useAsync: true));
			return stringBuilder.ToString();
		}
	}

	public SaveBeforeNavigateHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ICallbackEventHandler.RaiseCallbackEvent(string inputEventArgument)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string ICallbackEventHandler.GetCallbackResult()
	{
		if (Page is WikiEditPage)
		{
			try
			{
				((WikiEditPage)Page).SaveBeforeNavigate();
			}
			catch (Exception genericErrorMessage)
			{
				SetGenericErrorMessage(genericErrorMessage);
			}
		}
		else
		{
			parentStateControl.EnsureItemSavedIfEditMode(forceSave: false);
		}
		parentStateControl.PopulateStates();
		return BuildReturnValue(SPResource.GetString("PageStateNotificationSave"));
	}
}
