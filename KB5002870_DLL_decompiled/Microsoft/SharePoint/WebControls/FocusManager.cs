using System.ComponentModel;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[DefaultProperty("Text")]
[ToolboxData("<{0}:FocusManager runat=server></{0}:FocusManager>")]
public class FocusManager : Control
{
	private string mBoundControlID;

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	public string BoundControlID
	{
		get
		{
			return mBoundControlID;
		}
		set
		{
			mBoundControlID = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (mBoundControlID != null && Page.FindControl(mBoundControlID) != null)
		{
			string text = "document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(mBoundControlID) + "').focus();";
			SPPageContentManager.RegisterStartupScript(Page, typeof(FocusManager), "FocusManager", text);
		}
	}
}
