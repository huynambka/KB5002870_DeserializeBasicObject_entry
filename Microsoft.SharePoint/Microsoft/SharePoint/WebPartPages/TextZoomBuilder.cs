using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F56 RID: 12118
	[Obsolete("Please use ZoomBuilder.aspx to view a text input dialog")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TextZoomBuilder : Control
	{
		// Token: 0x0601D62E RID: 120366 RVA: 0x00A1B9C3 File Offset: 0x00A19BC3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.RenderChildren(output);
		}

		// Token: 0x0601D62F RID: 120367 RVA: 0x00A1B9CC File Offset: 0x00A19BCC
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
			string @string = WebPartPageResource.GetString("OK");
			string string2 = WebPartPageResource.GetString("Cancel");
			string text = ((@string.Length > string2.Length) ? @string.Length : string2.Length).ToString(CultureInfo.InvariantCulture) + "em";
			this.Controls.Add(new LiteralControl("<table class='ms-BuilderBackground' style='width=100%;height:95%;'  cellspacing='4px' cellpadding='4px' align='justify'>"));
			this.Controls.Add(new LiteralControl("<tr  style='width:100%;height:100%;' align='justify'>"));
			this.Controls.Add(new LiteralControl("<td colspan='2'>"));
			this.Controls.Add(textBox);
			this.Controls.Add(new LiteralControl("</td>"));
			this.Controls.Add(new LiteralControl("</tr>"));
			this.Controls.Add(new LiteralControl("<tr style='width:100%;height:100%; align='justify'>'"));
			this.Controls.Add(new LiteralControl("<td width='100%'>&#160;</td>"));
			this.Controls.Add(new LiteralControl("<td nowrap='nowrap'>"));
			this.Controls.Add(new LiteralControl(string.Concat(new string[]
			{
				"<input id='OkButton' type=\"button\" style='width:",
				text,
				";height:28px;' accesskey = '",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ZoomBldr_AccessKeyOK")),
				"' value='",
				SPHttpUtility.HtmlEncode(@string),
				"' onclick='javascript:OnOkClick();'/>"
			})));
			this.Controls.Add(new LiteralControl("<img src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/blank.gif")) + "\" width=\"8px\" height=\"1\"/>"));
			this.Controls.Add(new LiteralControl(string.Concat(new string[]
			{
				"<input type=\"button\" style='width:",
				text,
				";height:28px;' accesskey = '",
				SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ZoomBldr_AccessKeyCancel")),
				"' value='",
				SPHttpUtility.HtmlEncode(string2),
				"'  onclick='javascript:OnCancelClick();'/>"
			})));
			this.Controls.Add(new LiteralControl("</td>"));
			this.Controls.Add(new LiteralControl("</tr>"));
			this.Controls.Add(new LiteralControl("</table>"));
		}

		// Token: 0x04018A06 RID: 100870
		private const string BuilderCloseFunctionName = "OnBuilderClose";

		// Token: 0x04018A07 RID: 100871
		private const string BuilderLoadFunctionName = "OnBuilderLoad";

		// Token: 0x04018A08 RID: 100872
		private const string OkButtonEventHandler = "OnOkClick";

		// Token: 0x04018A09 RID: 100873
		private const string CancelButtonEventHandler = "OnCancelClick";

		// Token: 0x04018A0A RID: 100874
		private const string TextBoxID = "PropertyEditor";

		// Token: 0x04018A0B RID: 100875
		private const int TextBoxWidth = 100;

		// Token: 0x04018A0C RID: 100876
		private const int TextBoxHeight = 100;
	}
}
