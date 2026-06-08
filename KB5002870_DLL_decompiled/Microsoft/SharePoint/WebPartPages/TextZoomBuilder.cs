using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("Please use ZoomBuilder.aspx to view a text input dialog")]
public class TextZoomBuilder : Control
{
	private const string BuilderCloseFunctionName = "OnBuilderClose";

	private const string BuilderLoadFunctionName = "OnBuilderLoad";

	private const string OkButtonEventHandler = "OnOkClick";

	private const string CancelButtonEventHandler = "OnCancelClick";

	private const string TextBoxID = "PropertyEditor";

	private const int TextBoxWidth = 100;

	private const int TextBoxHeight = 100;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		RenderChildren(output);
	}

	protected override void CreateChildControls()
	{
		TextBox textBox = new TextBox();
		textBox.TextMode = TextBoxMode.MultiLine;
		textBox.Width = Unit.Percentage(100.0);
		textBox.Wrap = true;
		textBox.ID = "PropertyEditor";
		textBox.Height = Unit.Percentage(100.0);
		textBox.Rows = 30;
		textBox.EnableViewState = false;
		string text = WebPartPageResource.GetString("OK");
		string text2 = WebPartPageResource.GetString("Cancel");
		string text3 = ((text.Length > text2.Length) ? text.Length : text2.Length).ToString(CultureInfo.InvariantCulture) + "em";
		Controls.Add(new LiteralControl("<table class='ms-BuilderBackground' style='width=100%;height:95%;'  cellspacing='4px' cellpadding='4px' align='justify'>"));
		Controls.Add(new LiteralControl("<tr  style='width:100%;height:100%;' align='justify'>"));
		Controls.Add(new LiteralControl("<td colspan='2'>"));
		Controls.Add(textBox);
		Controls.Add(new LiteralControl("</td>"));
		Controls.Add(new LiteralControl("</tr>"));
		Controls.Add(new LiteralControl("<tr style='width:100%;height:100%; align='justify'>'"));
		Controls.Add(new LiteralControl("<td width='100%'>&#160;</td>"));
		Controls.Add(new LiteralControl("<td nowrap='nowrap'>"));
		Controls.Add(new LiteralControl("<input id='OkButton' type=\"button\" style='width:" + text3 + ";height:28px;' accesskey = '" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ZoomBldr_AccessKeyOK")) + "' value='" + SPHttpUtility.HtmlEncode(text) + "' onclick='javascript:OnOkClick();'/>"));
		Controls.Add(new LiteralControl("<img src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")) + "\" width=\"8px\" height=\"1\"/>"));
		Controls.Add(new LiteralControl("<input type=\"button\" style='width:" + text3 + ";height:28px;' accesskey = '" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ZoomBldr_AccessKeyCancel")) + "' value='" + SPHttpUtility.HtmlEncode(text2) + "'  onclick='javascript:OnCancelClick();'/>"));
		Controls.Add(new LiteralControl("</td>"));
		Controls.Add(new LiteralControl("</tr>"));
		Controls.Add(new LiteralControl("</table>"));
	}
}
