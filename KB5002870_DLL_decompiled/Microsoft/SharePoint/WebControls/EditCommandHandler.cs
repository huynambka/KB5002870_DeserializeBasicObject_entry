using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EditCommandHandler : SPRibbonCommandHandler, IPostBackEventHandler
{
	internal const string WssJavascriptSwitchToDesignModeTrue = "1";

	internal const string WssJavascriptSwitchToDesignModeFalse = "0";

	internal const string CmsJavascriptSwitchToFormEditModeTrue = "1";

	internal const string CmsJavascriptSwitchToFormEditModeFalse = "0";

	private const string PostBackArgument = "edit";

	public override string ClientSideCommandId => "PageStateGroupEdit";

	public override string HandlerCommand => WebPartOpenToolPaneJavascript(Page, 1, showWebPartDesignModeOnly: false) + Page.ClientScript.GetPostBackEventReference(this, "edit");

	public override string IsEnabledHandler => "SP.Ribbon.PageState.Handlers.isEditEnabled();";

	public EditCommandHandler(SPPageStateControl psc)
		: base(psc)
	{
	}

	private static string WebPartOpenToolPaneJavascript(Page currentPage, int toolPaneID, bool showWebPartDesignModeOnly)
	{
		HtmlForm htmlForm = null;
		if (currentPage != null)
		{
			htmlForm = currentPage.Form;
		}
		if (htmlForm == null)
		{
			return string.Empty;
		}
		string name = htmlForm.Name;
		bool flag = 0 != toolPaneID;
		string encodedJavascriptValue = (flag ? "1" : "0");
		string encodedJavascriptValue2 = (flag ? "1" : "0");
		string encodedJavascriptValue3 = toolPaneID.ToString(CultureInfo.InvariantCulture);
		string text = PageStateUtilities.SetFormFieldInJavascript(name, "MSOLayout_InDesignMode", encodedJavascriptValue);
		if (!showWebPartDesignModeOnly)
		{
			text += PageStateUtilities.SetFormFieldInJavascript(name, "MSOAuthoringConsole_FormContext", encodedJavascriptValue2);
		}
		string encodedJavascriptValue4 = ((!flag) ? ("'" + WebPartManager.BrowseDisplayMode.Name + "'") : ("'" + WebPartManager.DesignDisplayMode.Name + "'"));
		text += PageStateUtilities.SetFormFieldInJavascript(name, "MSOSPWebPartManager_DisplayModeName", encodedJavascriptValue4);
		if (1 != toolPaneID)
		{
			text += PageStateUtilities.SetFormFieldInJavascript(name, "MSOTlPn_View", encodedJavascriptValue3);
		}
		return text;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostBackEvent(string eventArgument)
	{
	}
}
