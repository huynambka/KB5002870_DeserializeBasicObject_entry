using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DeleteCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
{
	public override string ClientSideCommandId => "DeletePage";

	public override string HandlerCommand
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if (confirm('");
			if (SPContext.Current.Site.WebApplication.RecycleBinEnabled)
			{
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("PageStateRecycleConfirmation")));
			}
			else
			{
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("PageStateDeleteConfirmation")));
			}
			stringBuilder.Append("')) {");
			stringBuilder.Append(base.DefaultPostbackHandlerCommand);
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isDeleteEnabled();";

	public DeleteCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
		SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
		if (contextualListItem == null)
		{
			return;
		}
		try
		{
			if (SPContext.Current.Site.WebApplication.RecycleBinEnabled)
			{
				contextualListItem.Recycle();
				ULS.SendTraceTag(1664120165u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Item {0} is sent to Recycle bin.", parentStateControl.ContextUri);
			}
			else
			{
				ULS.SendTraceTag(1664120166u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Item {0} is deleted.", parentStateControl.ContextUri);
				contextualListItem.Delete();
			}
			SPWeb contextualWeb = SPPageStateContext.ContextualWeb;
			string url = contextualWeb.Url;
			string text = null;
			text = ((SPPageStateContext.ContextualList.BaseTemplate != SPListTemplateType.WebPageLibrary) ? url : SPUtility.ConcatUrls(url, SPUtility.ContextLayoutsFolder + "/listform.aspx"));
			PageStateUtilities.CleanRedirect(text, encodeUrl: true, endResponse: true);
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(1664120167u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failed to delete/recycle item ({0}) : {1}", parentStateControl.ContextUri, ex.Message);
			SetGenericErrorMessage(ex);
		}
	}
}
