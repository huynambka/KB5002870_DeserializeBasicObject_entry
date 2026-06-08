using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002321 RID: 8993
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FormButton : SPLinkButton
	{
		// Token: 0x06016115 RID: 90389 RVA: 0x0086F5C0 File Offset: 0x0086D7C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!string.IsNullOrEmpty(this.RibbonCommand))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("if (typeof(_v_rg_spbutton) == 'undefined')\r\nvar _v_rg_spbutton = new Array(); \r\n_v_rg_spbutton['{0}'] = '{1}';", this.RibbonCommand, this.ClientID);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPRibbonButton), this.ClientID, stringBuilder.ToString());
			}
		}

		// Token: 0x17006943 RID: 26947
		// (get) Token: 0x06016116 RID: 90390 RVA: 0x0086F620 File Offset: 0x0086D820
		// (set) Token: 0x06016117 RID: 90391 RVA: 0x0086F628 File Offset: 0x0086D828
		public virtual string ButtonID
		{
			get
			{
				return this.m_buttonID;
			}
			set
			{
				this.m_buttonID = value;
			}
		}

		// Token: 0x17006944 RID: 26948
		// (get) Token: 0x06016118 RID: 90392 RVA: 0x0086F634 File Offset: 0x0086D834
		// (set) Token: 0x06016119 RID: 90393 RVA: 0x0086F661 File Offset: 0x0086D861
		public string Padding
		{
			get
			{
				string text = this.ViewState["Padding"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Padding"] = value;
			}
		}

		// Token: 0x17006945 RID: 26949
		// (get) Token: 0x0601611A RID: 90394 RVA: 0x0086F674 File Offset: 0x0086D874
		// (set) Token: 0x0601611B RID: 90395 RVA: 0x0086F6A1 File Offset: 0x0086D8A1
		public string RequiredQueryStringParametersToInclude
		{
			get
			{
				string text = (string)this.ViewState["RequiredQueryStringParametersToInclude"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["RequiredQueryStringParametersToInclude"] = value;
			}
		}

		// Token: 0x17006946 RID: 26950
		// (get) Token: 0x0601611C RID: 90396 RVA: 0x0086F6B4 File Offset: 0x0086D8B4
		// (set) Token: 0x0601611D RID: 90397 RVA: 0x0086F6E0 File Offset: 0x0086D8E0
		public bool ToggleOn
		{
			get
			{
				object obj = this.ViewState["ToggleOn"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ToggleOn"] = value;
			}
		}

		// Token: 0x0601611E RID: 90398 RVA: 0x0086F6F8 File Offset: 0x0086D8F8
		private void RenderLinkBegin(HtmlTextWriter output, string encodedUrl, string extraAttribute)
		{
			output.Write("<a href=\"");
			output.Write(SPHttpUtility.HtmlEncode(encodedUrl));
			output.Write("\"");
			if (!string.IsNullOrEmpty(base.OnClientClick))
			{
				output.Write(" onclick=\"");
				output.Write(SPHttpUtility.HtmlEncode(base.OnClientClick));
				output.Write("\"");
			}
			if (!string.IsNullOrEmpty(this.AccessKey))
			{
				output.Write(" accesskey=\"");
				output.Write(SPHttpUtility.HtmlEncode(this.AccessKey));
				output.Write("\"");
			}
			if (this.TabIndex != 0)
			{
				output.Write(" tabindex=\"");
				output.Write(Convert.ToString(this.TabIndex, CultureInfo.InvariantCulture));
				output.Write("\"");
			}
			if (!string.IsNullOrEmpty(extraAttribute))
			{
				output.Write(" ");
				output.Write(extraAttribute);
			}
			output.Write(" class='ms-toolbar'");
			output.Write(">");
		}

		// Token: 0x0601611F RID: 90399 RVA: 0x0086F7F3 File Offset: 0x0086D9F3
		private void RenderLinkEnd(HtmlTextWriter output)
		{
			output.Write("</a>");
		}

		// Token: 0x17006947 RID: 26951
		// (get) Token: 0x06016120 RID: 90400 RVA: 0x0086F800 File Offset: 0x0086DA00
		// (set) Token: 0x06016121 RID: 90401 RVA: 0x0086F81F File Offset: 0x0086DA1F
		public override SPContext RenderContext
		{
			get
			{
				SPContext renderContext = base.RenderContext;
				if (renderContext == null)
				{
					return this.ItemContext;
				}
				return renderContext;
			}
			set
			{
				base.RenderContext = value;
			}
		}

		// Token: 0x06016122 RID: 90402 RVA: 0x0086F828 File Offset: 0x0086DA28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ButtonID))
			{
				this.ID = this.ButtonID;
			}
			base.OnLoad(e);
		}

		// Token: 0x06016123 RID: 90403 RVA: 0x0086F84C File Offset: 0x0086DA4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (!base.ShouldRender)
			{
				return;
			}
			foreach (string text in this.RequiredQueryStringParametersToInclude.Split(new char[] { ';' }))
			{
				if (text.Length > 0 && !SPRequestParameterUtility.HasParameter(this.Context.Request, text))
				{
					return;
				}
			}
			string text2 = this.GetEncodedNavigateUrl();
			if (!this.Enabled)
			{
				text2 = "javascript:void(0)";
			}
			output.Write("<table cellpadding='1' cellspacing='0'");
			if (this.ToggleOn)
			{
				output.Write(" class='ms-toolbar-togglebutton-on'");
			}
			output.Write("><tr>");
			if (!string.IsNullOrEmpty(base.ImageUrl))
			{
				output.Write("<td class='ms-toolbar' nowrap='nowrap'");
				if (!string.IsNullOrEmpty(this.Padding))
				{
					output.Write(" style=\"padding: ");
					output.Write(SPHttpUtility.HtmlEncode(this.Padding));
					output.Write("\"");
				}
				output.Write(">");
				string text3;
				if (!string.IsNullOrEmpty(this.ToolTip))
				{
					text3 = this.ToolTip;
				}
				else
				{
					text3 = base.Text;
				}
				base.RenderImage(output, text3, "width='16' height='16'");
				output.Write("</td>");
			}
			output.Write("<td class='ms-toolbar' nowrap='nowrap'");
			if (!string.IsNullOrEmpty(this.Padding))
			{
				output.Write(" style=\"padding: ");
				output.Write(SPHttpUtility.HtmlEncode(this.Padding));
				output.Write("\"");
			}
			output.Write(">");
			output.Write("<a id=\"");
			output.Write(this.ClientID);
			output.Write("\" style=\"visibility:hidden;\" href=\"");
			output.Write(SPHttpUtility.HtmlEncode(text2));
			output.Write("\"");
			if (!string.IsNullOrEmpty(base.OnClientClick))
			{
				output.Write(" onclick=\"");
				output.Write(SPHttpUtility.HtmlEncode(base.OnClientClick));
				output.Write("\" ");
			}
			output.Write("></a>");
			string text4 = "id=\"" + this.ClientID + "_LinkText\"";
			if (!string.IsNullOrEmpty(this.ToolTip))
			{
				this.RenderLinkBegin(output, text2, text4 + " title=\"" + SPHttpUtility.HtmlEncode(this.ToolTip) + "\"");
			}
			else
			{
				this.RenderLinkBegin(output, text2, text4);
			}
			output.Write(SPHttpUtility.HtmlEncode(base.Text));
			this.RenderLinkEnd(output);
			output.Write("</td></tr></table>");
		}

		// Token: 0x06016124 RID: 90404 RVA: 0x0086FABC File Offset: 0x0086DCBC
		private string GetEncodedNavigateUrl()
		{
			EventHandler eventHandler = (EventHandler)base.Events[SPLinkButton.EventClick];
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				return "javascript:" + this.Page.ClientScript.GetPostBackEventReference(this, string.Empty);
			}
			string requiredQueryStringParametersToInclude = this.RequiredQueryStringParametersToInclude;
			string queryStringParametersToInclude = base.QueryStringParametersToInclude;
			if (requiredQueryStringParametersToInclude.Length > 0 || queryStringParametersToInclude.Length > 0)
			{
				List<string> list = new List<string>();
				foreach (string text in requiredQueryStringParametersToInclude.Split(new char[] { ';' }))
				{
					if (text.Length > 0 && !list.Contains(text))
					{
						list.Add(text);
					}
				}
				foreach (string text2 in queryStringParametersToInclude.Split(new char[] { ';' }))
				{
					if (text2.Length > 0 && !list.Contains(text2))
					{
						list.Add(text2);
					}
				}
				if (list.Count > 0)
				{
					return SPHttpUtility.HtmlEncode(SPUtilityInternal.AppendQueryParametersToUrl(base.NavigateUrl, list, this.Context.Request.QueryString));
				}
			}
			return base.NavigateUrl;
		}

		// Token: 0x17006948 RID: 26952
		// (get) Token: 0x06016125 RID: 90405 RVA: 0x0086FBFF File Offset: 0x0086DDFF
		public SPWeb Web
		{
			get
			{
				if (this.m_web == null)
				{
					this.m_web = SPControl.GetContextWeb(this.Context);
				}
				return this.m_web;
			}
		}

		// Token: 0x17006949 RID: 26953
		// (get) Token: 0x06016126 RID: 90406 RVA: 0x0086FC20 File Offset: 0x0086DE20
		// (set) Token: 0x06016127 RID: 90407 RVA: 0x0086FC2D File Offset: 0x0086DE2D
		public virtual SPControlMode ControlMode
		{
			get
			{
				return this.Helper.ControlMode;
			}
			set
			{
				this.Helper.ControlMode = value;
			}
		}

		// Token: 0x1700694A RID: 26954
		// (get) Token: 0x06016128 RID: 90408 RVA: 0x0086FC3B File Offset: 0x0086DE3B
		// (set) Token: 0x06016129 RID: 90409 RVA: 0x0086FC48 File Offset: 0x0086DE48
		public SPContext ItemContext
		{
			get
			{
				return this.Helper.ItemContext;
			}
			set
			{
				this.Helper.ItemContext = value;
			}
		}

		// Token: 0x1700694B RID: 26955
		// (get) Token: 0x0601612A RID: 90410 RVA: 0x0086FC56 File Offset: 0x0086DE56
		// (set) Token: 0x0601612B RID: 90411 RVA: 0x0086FC63 File Offset: 0x0086DE63
		public Guid ListId
		{
			get
			{
				return this.Helper.ListId;
			}
			set
			{
				this.Helper.ListId = value;
			}
		}

		// Token: 0x1700694C RID: 26956
		// (get) Token: 0x0601612C RID: 90412 RVA: 0x0086FC71 File Offset: 0x0086DE71
		// (set) Token: 0x0601612D RID: 90413 RVA: 0x0086FC7E File Offset: 0x0086DE7E
		public int ItemId
		{
			get
			{
				return this.Helper.ItemId;
			}
			set
			{
				this.Helper.ItemId = value;
			}
		}

		// Token: 0x1700694D RID: 26957
		// (get) Token: 0x0601612E RID: 90414 RVA: 0x0086FC8C File Offset: 0x0086DE8C
		// (set) Token: 0x0601612F RID: 90415 RVA: 0x0086FC99 File Offset: 0x0086DE99
		public string RecurrenceID
		{
			get
			{
				return this.Helper.RecurrenceID;
			}
			set
			{
				this.Helper.RecurrenceID = value;
			}
		}

		// Token: 0x1700694E RID: 26958
		// (get) Token: 0x06016130 RID: 90416 RVA: 0x0086FCA7 File Offset: 0x0086DEA7
		private FormControlHelper Helper
		{
			get
			{
				if (this.m_helper == null)
				{
					this.m_helper = new FormControlHelper(this, this.Context);
				}
				return this.m_helper;
			}
		}

		// Token: 0x1700694F RID: 26959
		// (get) Token: 0x06016131 RID: 90417 RVA: 0x0086FCC9 File Offset: 0x0086DEC9
		public SPList List
		{
			get
			{
				return this.ItemContext.List;
			}
		}

		// Token: 0x17006950 RID: 26960
		// (get) Token: 0x06016132 RID: 90418 RVA: 0x0086FCD6 File Offset: 0x0086DED6
		public SPItem Item
		{
			get
			{
				return this.ItemContext.Item;
			}
		}

		// Token: 0x17006951 RID: 26961
		// (get) Token: 0x06016133 RID: 90419 RVA: 0x0086FCE3 File Offset: 0x0086DEE3
		public SPListItem ListItem
		{
			get
			{
				return this.ItemContext.ListItem;
			}
		}

		// Token: 0x17006952 RID: 26962
		// (get) Token: 0x06016134 RID: 90420 RVA: 0x0086FCF0 File Offset: 0x0086DEF0
		internal string ListIdForUrlKeyValue
		{
			get
			{
				return this.ItemContext.ListIdForUrlKeyValue;
			}
		}

		// Token: 0x17006953 RID: 26963
		// (get) Token: 0x06016135 RID: 90421 RVA: 0x0086FCFD File Offset: 0x0086DEFD
		// (set) Token: 0x06016136 RID: 90422 RVA: 0x0086FD0F File Offset: 0x0086DF0F
		public virtual string RedirectUrl
		{
			get
			{
				return this.ItemContext.FormContext.RedirectUrl;
			}
			set
			{
				this.ItemContext.FormContext.RedirectUrl = value;
			}
		}

		// Token: 0x0400E238 RID: 57912
		private string m_buttonID;

		// Token: 0x0400E239 RID: 57913
		private FormControlHelper m_helper;

		// Token: 0x0400E23A RID: 57914
		private SPWeb m_web;
	}
}
