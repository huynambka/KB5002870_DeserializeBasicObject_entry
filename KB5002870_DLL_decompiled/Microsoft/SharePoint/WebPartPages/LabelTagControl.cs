using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class LabelTagControl : Control
{
	private Control forControl;

	public string Title = "";

	public string Text = "";

	public bool Display = true;

	public bool RenderFor = true;

	internal bool RenderEncoded = true;

	public LabelTagControl(Control forCtl, string labelText)
	{
		forControl = forCtl;
		RenderFor = !(forCtl is DropDownList);
		Text = labelText;
	}

	private void RenderHelper(HtmlTextWriter output)
	{
		string text = "for=\"" + forControl.ClientID + "\"";
		if (!RenderFor)
		{
			text = "";
		}
		string text2 = "";
		string valueToEncode = "";
		if (Title != null && Title.Length > 0)
		{
			text2 = ((!RenderEncoded) ? Title : SPHttpUtility.HtmlEncode(Title));
			valueToEncode = " title=\"" + text2 + "\"";
		}
		output.Write("<label " + text);
		output.Write(SPHttpUtility.NoEncode(valueToEncode));
		if (!Display)
		{
			output.Write(" style='display:none;'");
		}
		output.Write(">");
		if (RenderEncoded)
		{
			output.Write(SPHttpUtility.HtmlEncode(Text));
		}
		else
		{
			output.Write(Text);
		}
		RenderChildren(output);
		output.Write("</label>");
	}

	protected override void Render(HtmlTextWriter output)
	{
		RenderHelper(output);
		if (forControl is DropDownList && Utility.BrowserIsIE(Context.Request.Browser))
		{
			LabelTagControl labelTagControl = new LabelTagControl(forControl, Text);
			labelTagControl.Display = false;
			labelTagControl.RenderFor = true;
			labelTagControl.RenderHelper(output);
		}
	}
}
