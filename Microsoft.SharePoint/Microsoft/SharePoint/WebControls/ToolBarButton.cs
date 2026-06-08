using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F74 RID: 3956
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class ToolBarButton : UserControl, IPostBackEventHandler
	{
		// Token: 0x17003124 RID: 12580
		// (get) Token: 0x0600A113 RID: 41235 RVA: 0x004159D0 File Offset: 0x00413BD0
		// (set) Token: 0x0600A114 RID: 41236 RVA: 0x004159FD File Offset: 0x00413BFD
		public string Text
		{
			get
			{
				string text = this.ViewState["Text"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x17003125 RID: 12581
		// (get) Token: 0x0600A115 RID: 41237 RVA: 0x00415A10 File Offset: 0x00413C10
		// (set) Token: 0x0600A116 RID: 41238 RVA: 0x00415A3D File Offset: 0x00413C3D
		public string ToolTip
		{
			get
			{
				string text = this.ViewState["ToolTip"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ToolTip"] = value;
			}
		}

		// Token: 0x17003126 RID: 12582
		// (get) Token: 0x0600A117 RID: 41239 RVA: 0x00415A50 File Offset: 0x00413C50
		// (set) Token: 0x0600A118 RID: 41240 RVA: 0x00415A7D File Offset: 0x00413C7D
		public string ImageUrl
		{
			get
			{
				string text = this.ViewState["ImageUrl"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (!SPUrlUtility.IsProtocolAllowed(value))
				{
					throw new ArgumentException();
				}
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x17003127 RID: 12583
		// (get) Token: 0x0600A119 RID: 41241 RVA: 0x00415AA0 File Offset: 0x00413CA0
		// (set) Token: 0x0600A11A RID: 41242 RVA: 0x00415ACD File Offset: 0x00413CCD
		public string NavigateUrl
		{
			get
			{
				string text = this.ViewState["NavigateUrl"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x17003128 RID: 12584
		// (get) Token: 0x0600A11B RID: 41243 RVA: 0x00415AE0 File Offset: 0x00413CE0
		// (set) Token: 0x0600A11C RID: 41244 RVA: 0x00415B0D File Offset: 0x00413D0D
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

		// Token: 0x17003129 RID: 12585
		// (get) Token: 0x0600A11D RID: 41245 RVA: 0x00415B20 File Offset: 0x00413D20
		// (set) Token: 0x0600A11E RID: 41246 RVA: 0x00415B4D File Offset: 0x00413D4D
		public string AccessKey
		{
			get
			{
				string text = this.ViewState["AccessKey"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AccessKey"] = value;
			}
		}

		// Token: 0x1700312A RID: 12586
		// (get) Token: 0x0600A11F RID: 41247 RVA: 0x00415B60 File Offset: 0x00413D60
		// (set) Token: 0x0600A120 RID: 41248 RVA: 0x00415B8D File Offset: 0x00413D8D
		public string OnClientClick
		{
			get
			{
				string text = this.ViewState["OnClientClick"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["OnClientClick"] = value;
			}
		}

		// Token: 0x1700312B RID: 12587
		// (get) Token: 0x0600A121 RID: 41249 RVA: 0x00415BA0 File Offset: 0x00413DA0
		// (set) Token: 0x0600A122 RID: 41250 RVA: 0x00415BCD File Offset: 0x00413DCD
		public string CommandName
		{
			get
			{
				string text = (string)this.ViewState["CommandName"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CommandName"] = value;
			}
		}

		// Token: 0x1700312C RID: 12588
		// (get) Token: 0x0600A123 RID: 41251 RVA: 0x00415BE0 File Offset: 0x00413DE0
		// (set) Token: 0x0600A124 RID: 41252 RVA: 0x00415C0D File Offset: 0x00413E0D
		public string CommandArgument
		{
			get
			{
				string text = (string)this.ViewState["CommandArgument"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["CommandArgument"] = value;
			}
		}

		// Token: 0x1700312D RID: 12589
		// (get) Token: 0x0600A125 RID: 41253 RVA: 0x00415C20 File Offset: 0x00413E20
		// (set) Token: 0x0600A126 RID: 41254 RVA: 0x00415C4D File Offset: 0x00413E4D
		public string QueryStringParametersToInclude
		{
			get
			{
				string text = (string)this.ViewState["QueryStringParametersToInclude"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["QueryStringParametersToInclude"] = value;
			}
		}

		// Token: 0x1700312E RID: 12590
		// (get) Token: 0x0600A127 RID: 41255 RVA: 0x00415C60 File Offset: 0x00413E60
		// (set) Token: 0x0600A128 RID: 41256 RVA: 0x00415C8D File Offset: 0x00413E8D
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

		// Token: 0x1700312F RID: 12591
		// (get) Token: 0x0600A129 RID: 41257 RVA: 0x00415CA0 File Offset: 0x00413EA0
		// (set) Token: 0x0600A12A RID: 41258 RVA: 0x00415CCC File Offset: 0x00413ECC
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

		// Token: 0x17003130 RID: 12592
		// (get) Token: 0x0600A12B RID: 41259 RVA: 0x00415CE4 File Offset: 0x00413EE4
		// (set) Token: 0x0600A12C RID: 41260 RVA: 0x00415D10 File Offset: 0x00413F10
		public short TabIndex
		{
			get
			{
				object obj = this.ViewState["TabIndex"];
				return (obj != null) ? ((short)obj) : 0;
			}
			set
			{
				this.ViewState["TabIndex"] = value;
			}
		}

		// Token: 0x17003131 RID: 12593
		// (get) Token: 0x0600A12D RID: 41261 RVA: 0x00415D28 File Offset: 0x00413F28
		// (set) Token: 0x0600A12E RID: 41262 RVA: 0x00415D30 File Offset: 0x00413F30
		[TemplateContainer(typeof(UserControl))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_Control
		{
			get
			{
				return this._Template_Control;
			}
			set
			{
				this._Template_Control = value;
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x0600A12F RID: 41263 RVA: 0x00415D39 File Offset: 0x00413F39
		// (remove) Token: 0x0600A130 RID: 41264 RVA: 0x00415D4C File Offset: 0x00413F4C
		public event EventHandler Click
		{
			add
			{
				base.Events.AddHandler(ToolBarButton.s_EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolBarButton.s_EventClick, value);
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x0600A131 RID: 41265 RVA: 0x00415D5F File Offset: 0x00413F5F
		// (remove) Token: 0x0600A132 RID: 41266 RVA: 0x00415D72 File Offset: 0x00413F72
		public event CommandEventHandler Command
		{
			add
			{
				base.Events.AddHandler(ToolBarButton.s_EventCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolBarButton.s_EventCommand, value);
			}
		}

		// Token: 0x0600A133 RID: 41267 RVA: 0x00415D85 File Offset: 0x00413F85
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Control != null)
			{
				this.PlaceHolderControl.Controls.Clear();
				this.Template_Control.InstantiateIn(this.PlaceHolderControl);
			}
		}

		// Token: 0x0600A134 RID: 41268 RVA: 0x00415DB8 File Offset: 0x00413FB8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (string.IsNullOrEmpty(this.ImageUrl))
			{
				this.PlaceHolderImage.Visible = false;
			}
			else
			{
				this.ImageOfButton.ImageUrl = SPHttpUtility.UrlPathEncode(this.ImageUrl, false);
			}
			this.LinkText.Attributes["rel"] = base.Attributes["rel"];
			this.LinkImage.Attributes["rel"] = base.Attributes["rel"];
			this.LinkText.InnerHtml = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.Text);
			if (!string.IsNullOrEmpty(this.ToolTip))
			{
				this.LinkText.Attributes["title"] = SPHttpUtility.NoEncode(this.ToolTip);
				this.LinkImage.Attributes["title"] = SPHttpUtility.NoEncode(this.ToolTip);
				this.ImageOfButton.AlternateText = SPHttpUtility.NoEncode(this.ToolTip);
			}
			else
			{
				this.LinkImage.Attributes["title"] = SPHttpUtility.NoEncode(this.Text);
				this.ImageOfButton.AlternateText = SPHttpUtility.NoEncode(this.Text);
			}
			foreach (string text in this.RequiredQueryStringParametersToInclude.Split(new char[] { ';' }))
			{
				if (text.Length > 0 && SPRequestParameterUtility.GetValue<string>(base.Request, text) == null)
				{
					this.Visible = false;
					break;
				}
			}
			this.SetNavigateUrlOnControls();
			if (!string.IsNullOrEmpty(this.OnClientClick))
			{
				this.LinkText.Attributes["onclick"] = SPHttpUtility.NoEncode(this.OnClientClick);
				this.LinkImage.Attributes["onclick"] = SPHttpUtility.NoEncode(this.OnClientClick);
			}
			if (!string.IsNullOrEmpty(this.AccessKey))
			{
				this.LinkText.Attributes["accesskey"] = SPHttpUtility.NoEncode(this.AccessKey);
			}
			if (this.ViewState["TabIndex"] != null)
			{
				this.LinkText.Attributes["tabindex"] = this.TabIndex.ToString(CultureInfo.InvariantCulture);
				this.LinkImage.Attributes["tabindex"] = this.TabIndex.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x0600A135 RID: 41269 RVA: 0x00416028 File Offset: 0x00414228
		private void SetNavigateUrlOnControls()
		{
			EventHandler eventHandler = (EventHandler)base.Events[ToolBarButton.s_EventClick];
			if (eventHandler != null)
			{
				this.LinkImage.HRef = "javascript:" + SPHttpUtility.NoEncode(this.Page.ClientScript.GetPostBackEventReference(this, string.Empty));
				this.LinkText.HRef = "javascript:" + SPHttpUtility.NoEncode(this.Page.ClientScript.GetPostBackEventReference(this, string.Empty));
				this.NavigateUrl = "javascript:" + SPHttpUtility.NoEncode(this.Page.ClientScript.GetPostBackEventReference(this, string.Empty));
				return;
			}
			List<string> list = new List<string>();
			foreach (string text in this.RequiredQueryStringParametersToInclude.Split(new char[] { ';' }))
			{
				if (text.Length > 0 && !list.Contains(text))
				{
					list.Add(text);
				}
			}
			foreach (string text2 in this.QueryStringParametersToInclude.Split(new char[] { ';' }))
			{
				if (text2.Length > 0 && !list.Contains(text2))
				{
					list.Add(text2);
				}
			}
			string text3 = this.NavigateUrl;
			if (!string.IsNullOrEmpty(text3) && !SPUtility.StsStartsWith(text3, "/") && text3.IndexOf(":") < 0 && !string.IsNullOrEmpty(SPUtility.OriginalServerRelativeRequestUrl))
			{
				string text4 = SPUtility.OriginalServerRelativeRequestUrl;
				int num = text4.IndexOf('?');
				if (num < 0)
				{
					num = text4.IndexOf('#');
				}
				if (num >= 0)
				{
					text4 = text4.Substring(0, num);
				}
				num = text4.LastIndexOf('/');
				if (num >= 0)
				{
					text4 = text4.Substring(0, num);
				}
				text4 = SPHttpUtility.UrlPathEncode(text4, false);
				text3 = text4 + "/" + text3;
			}
			text3 = SPUtilityInternal.AppendQueryParametersToUrl(text3, list, base.Request.QueryString);
			this.LinkText.HRef = SPHttpUtility.HtmlEncode(text3);
			this.LinkImage.HRef = SPHttpUtility.HtmlEncode(text3);
		}

		// Token: 0x0600A136 RID: 41270 RVA: 0x00416263 File Offset: 0x00414463
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.OnClick(new EventArgs());
			this.OnCommand(new CommandEventArgs(this.CommandName, this.CommandArgument));
		}

		// Token: 0x0600A137 RID: 41271 RVA: 0x00416288 File Offset: 0x00414488
		protected virtual void OnClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ToolBarButton.s_EventClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600A138 RID: 41272 RVA: 0x004162B8 File Offset: 0x004144B8
		protected virtual void OnCommand(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = (CommandEventHandler)base.Events[ToolBarButton.s_EventCommand];
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
			base.RaiseBubbleEvent(this, e);
		}

		// Token: 0x04005CBA RID: 23738
		private ITemplate _Template_Control;

		// Token: 0x04005CBB RID: 23739
		protected PlaceHolder PlaceHolderImage;

		// Token: 0x04005CBC RID: 23740
		protected HtmlAnchor LinkImage;

		// Token: 0x04005CBD RID: 23741
		protected Image ImageOfButton;

		// Token: 0x04005CBE RID: 23742
		protected PlaceHolder PlaceHolderControl;

		// Token: 0x04005CBF RID: 23743
		protected HtmlAnchor LinkText;

		// Token: 0x04005CC0 RID: 23744
		private static readonly object s_EventClick = new object();

		// Token: 0x04005CC1 RID: 23745
		private static readonly object s_EventCommand = new object();
	}
}
