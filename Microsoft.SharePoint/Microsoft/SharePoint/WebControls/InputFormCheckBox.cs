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
	// Token: 0x02000D50 RID: 3408
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class InputFormCheckBox : CheckBox
	{
		// Token: 0x17002BE2 RID: 11234
		// (get) Token: 0x0600925E RID: 37470 RVA: 0x003F0004 File Offset: 0x003EE204
		// (set) Token: 0x0600925F RID: 37471 RVA: 0x003F0031 File Offset: 0x003EE231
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

		// Token: 0x17002BE3 RID: 11235
		// (get) Token: 0x06009260 RID: 37472 RVA: 0x003F0044 File Offset: 0x003EE244
		// (set) Token: 0x06009261 RID: 37473 RVA: 0x003F006D File Offset: 0x003EE26D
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

		// Token: 0x17002BE4 RID: 11236
		// (get) Token: 0x06009262 RID: 37474 RVA: 0x003F0088 File Offset: 0x003EE288
		// (set) Token: 0x06009263 RID: 37475 RVA: 0x003F00B1 File Offset: 0x003EE2B1
		public bool ToggleChildren
		{
			get
			{
				object obj = this.ViewState["ToggleChildren"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ToggleChildren"] = value;
			}
		}

		// Token: 0x17002BE5 RID: 11237
		// (get) Token: 0x06009264 RID: 37476 RVA: 0x003F00CC File Offset: 0x003EE2CC
		private string SetChildStateScript
		{
			get
			{
				return string.Concat(new string[]
				{
					"SetChildControlsDisabledStatus(document.getElementById('",
					SPHttpUtility.NoEncode(this.ClientID),
					"_child'), !document.getElementById('",
					SPHttpUtility.NoEncode(this.ClientID),
					"').checked);"
				});
			}
		}

		// Token: 0x06009265 RID: 37477 RVA: 0x003F011C File Offset: 0x003EE31C
		private void SetChildStateOnClientSide(HtmlTextWriter writer)
		{
			if (this.ToggleChildren && this.HasControls() && !this.AutoPostBack)
			{
				if (writer == null)
				{
					base.Attributes.Add("onclick", "javascript:" + this.SetChildStateScript);
					return;
				}
				writer.Write("<script type=\"text/javascript\">" + this.SetChildStateScript + "</script>");
			}
		}

		// Token: 0x06009266 RID: 37478 RVA: 0x003F0180 File Offset: 0x003EE380
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.SetChildStateOnClientSide(null);
			base.OnPreRender(e);
		}

		// Token: 0x06009267 RID: 37479 RVA: 0x003F0190 File Offset: 0x003EE390
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("<tr><td width='{0}' valign='top'>", SPHttpUtility.NoEncode(11.ToString(NumberFormatInfo.InvariantInfo)));
			base.Render(writer);
			writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
			if (!string.IsNullOrEmpty(this.LabelText))
			{
				if (!this.Enabled)
				{
					writer.Write("<span disabled='true'>");
				}
				writer.Write("<label for=\"" + SPHttpUtility.NoEncode(this.ClientID) + "\">");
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
				writer.Write("<tr id='");
				writer.Write(SPHttpUtility.NoEncode(this.ClientID) + "_child");
				writer.Write("'><td>");
				WebControlUtility.RenderBlankImage(writer, 11, 1);
				writer.Write("</td><td class='{0}'>", SPHttpUtility.HtmlEncode("ms-authoringcontrols"));
				this.RenderChildren(writer);
				writer.Write("</td></tr>");
			}
			writer.Write("<tr><td colspan='2' height='");
			writer.Write(this.ButtonSpacing);
			writer.Write("'>");
			WebControlUtility.RenderBlankImage(writer, 1, this.ButtonSpacing);
			writer.Write("</td></tr>");
			this.SetChildStateOnClientSide(writer);
		}
	}
}
