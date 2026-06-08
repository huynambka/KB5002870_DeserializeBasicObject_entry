using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D4F RID: 3407
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class InputFormRadioButton : RadioButton
	{
		// Token: 0x17002BE0 RID: 11232
		// (get) Token: 0x06009258 RID: 37464 RVA: 0x003EFDB0 File Offset: 0x003EDFB0
		// (set) Token: 0x06009259 RID: 37465 RVA: 0x003EFDDD File Offset: 0x003EDFDD
		public string LabelText
		{
			get
			{
				object obj = this.ViewState["LabelText"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["LabelText"] = value;
			}
		}

		// Token: 0x17002BE1 RID: 11233
		// (get) Token: 0x0600925A RID: 37466 RVA: 0x003EFDF0 File Offset: 0x003EDFF0
		// (set) Token: 0x0600925B RID: 37467 RVA: 0x003EFE19 File Offset: 0x003EE019
		public int ButtonSpacing
		{
			get
			{
				object obj = this.ViewState["ButtonSpacing"];
				if (obj == null)
				{
					return 2;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["ButtonSpacing"] = value;
			}
		}

		// Token: 0x0600925C RID: 37468 RVA: 0x003EFE34 File Offset: 0x003EE034
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("<tr><td width='{0}'>", SPHttpUtility.NoEncode(11.ToString(NumberFormatInfo.InvariantInfo)));
			base.Render(writer);
			WebControlUtility.RenderBlankImageBlock(writer, 1, 1);
			writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
			bool flag = !string.IsNullOrEmpty(this.ToolTip);
			if (!string.IsNullOrEmpty(this.LabelText))
			{
				if (!this.Enabled)
				{
					writer.Write("<span disabled='true'>");
				}
				writer.Write("<label for=\"" + SPHttpUtility.NoEncode(this.ClientID) + "\"");
				if (flag)
				{
					writer.Write(" title='{0}'", SPHttpUtility.HtmlEncode(this.ToolTip));
				}
				writer.Write(">");
				SPHttpUtility.HtmlEncode(this.LabelText, writer);
				writer.Write("</label>");
				if (!this.Enabled)
				{
					writer.Write("</span>");
				}
			}
			writer.Write("</td></tr>");
			if (this.HasControls())
			{
				if (flag)
				{
					writer.Write("<span title='{0}'>", SPHttpUtility.HtmlEncode(this.ToolTip));
				}
				writer.Write("<tr id='");
				writer.Write(SPHttpUtility.NoEncode(this.ClientID) + "_child");
				writer.Write("'><td>");
				WebControlUtility.RenderBlankImageBlock(writer, 11, 1);
				writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
				this.RenderChildren(writer);
				writer.Write("</td></tr>");
				if (flag)
				{
					writer.Write("</span>");
				}
			}
			writer.Write("<tr><td colspan='2' height='");
			writer.Write(this.ButtonSpacing);
			writer.Write("'>");
			WebControlUtility.RenderBlankImageBlock(writer, 1, this.ButtonSpacing);
			writer.Write("</td></tr>");
		}
	}
}
