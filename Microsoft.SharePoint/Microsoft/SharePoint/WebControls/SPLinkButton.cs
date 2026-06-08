using System;
using System.ComponentModel;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200227D RID: 8829
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPLinkButton : SPSecurityTrimmedControl, IPostBackEventHandler
	{
		// Token: 0x06015ACA RID: 88778 RVA: 0x0084F2E4 File Offset: 0x0084D4E4
		public SPLinkButton()
			: base(HtmlTextWriterTag.A)
		{
		}

		// Token: 0x17006707 RID: 26375
		// (get) Token: 0x06015ACB RID: 88779 RVA: 0x0084F2ED File Offset: 0x0084D4ED
		// (set) Token: 0x06015ACC RID: 88780 RVA: 0x0084F2F5 File Offset: 0x0084D4F5
		[Category("Behavior")]
		[DefaultValue("")]
		public string RibbonContextualGroupCommand
		{
			get
			{
				return this.m_contextualGroupCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_contextualGroupCommand = value;
				this.ViewState["RibbonContextualGroupCommand"] = value;
			}
		}

		// Token: 0x17006708 RID: 26376
		// (get) Token: 0x06015ACD RID: 88781 RVA: 0x0084F319 File Offset: 0x0084D519
		// (set) Token: 0x06015ACE RID: 88782 RVA: 0x0084F321 File Offset: 0x0084D521
		[DefaultValue("")]
		[Category("Behavior")]
		public string RibbonTabCommand
		{
			get
			{
				return this.m_tabCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_tabCommand = value;
				this.ViewState["RibbonTabCommand"] = value;
			}
		}

		// Token: 0x17006709 RID: 26377
		// (get) Token: 0x06015ACF RID: 88783 RVA: 0x0084F345 File Offset: 0x0084D545
		// (set) Token: 0x06015AD0 RID: 88784 RVA: 0x0084F34D File Offset: 0x0084D54D
		[Category("Behavior")]
		[DefaultValue("")]
		public string RibbonGroupCommand
		{
			get
			{
				return this.m_groupCommand;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_groupCommand = value;
				this.ViewState["RibbonGroupCommand"] = value;
			}
		}

		// Token: 0x1700670A RID: 26378
		// (get) Token: 0x06015AD1 RID: 88785 RVA: 0x0084F371 File Offset: 0x0084D571
		// (set) Token: 0x06015AD2 RID: 88786 RVA: 0x0084F379 File Offset: 0x0084D579
		[Category("Behavior")]
		[DefaultValue("")]
		public virtual string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_command = value;
				this.ViewState["RibbonCommand"] = value;
			}
		}

		// Token: 0x1700670B RID: 26379
		// (get) Token: 0x06015AD3 RID: 88787 RVA: 0x0084F39D File Offset: 0x0084D59D
		// (set) Token: 0x06015AD4 RID: 88788 RVA: 0x0084F3A5 File Offset: 0x0084D5A5
		[Category("Behavior")]
		public new SPBasePermissions Permissions
		{
			get
			{
				return base.Permissions;
			}
			set
			{
				base.Permissions = value;
			}
		}

		// Token: 0x1700670C RID: 26380
		// (get) Token: 0x06015AD5 RID: 88789 RVA: 0x0084F3AE File Offset: 0x0084D5AE
		// (set) Token: 0x06015AD6 RID: 88790 RVA: 0x0084F3B6 File Offset: 0x0084D5B6
		[Category("Behavior")]
		public new AuthenticationRestrictions AuthenticationRestrictions
		{
			get
			{
				return base.AuthenticationRestrictions;
			}
			set
			{
				base.AuthenticationRestrictions = value;
			}
		}

		// Token: 0x1700670D RID: 26381
		// (get) Token: 0x06015AD7 RID: 88791 RVA: 0x0084F3BF File Offset: 0x0084D5BF
		// (set) Token: 0x06015AD8 RID: 88792 RVA: 0x0084F3D6 File Offset: 0x0084D5D6
		public virtual string RibbonImage16by16
		{
			get
			{
				return this.ViewState["RibbonImage16by16"] as string;
			}
			set
			{
				this.ViewState["RibbonImage16by16"] = value;
			}
		}

		// Token: 0x1700670E RID: 26382
		// (get) Token: 0x06015AD9 RID: 88793 RVA: 0x0084F3E9 File Offset: 0x0084D5E9
		// (set) Token: 0x06015ADA RID: 88794 RVA: 0x0084F400 File Offset: 0x0084D600
		public virtual string RibbonImage32by32
		{
			get
			{
				return this.ViewState["RibbonImage32by32"] as string;
			}
			set
			{
				this.ViewState["RibbonImage32by32"] = value;
			}
		}

		// Token: 0x1700670F RID: 26383
		// (get) Token: 0x06015ADB RID: 88795 RVA: 0x0084F413 File Offset: 0x0084D613
		// (set) Token: 0x06015ADC RID: 88796 RVA: 0x0084F42A File Offset: 0x0084D62A
		public string Text
		{
			get
			{
				return this.ViewState["Text"] as string;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x17006710 RID: 26384
		// (get) Token: 0x06015ADD RID: 88797 RVA: 0x0084F43D File Offset: 0x0084D63D
		// (set) Token: 0x06015ADE RID: 88798 RVA: 0x0084F454 File Offset: 0x0084D654
		public string ImageUrl
		{
			get
			{
				return this.ViewState["ImageUrl"] as string;
			}
			set
			{
				this.ViewState["ImageUrl"] = value;
			}
		}

		// Token: 0x17006711 RID: 26385
		// (get) Token: 0x06015ADF RID: 88799 RVA: 0x0084F468 File Offset: 0x0084D668
		// (set) Token: 0x06015AE0 RID: 88800 RVA: 0x0084F4BA File Offset: 0x0084D6BA
		public bool InDesign
		{
			get
			{
				if (this.m_InDesignIsSet)
				{
					return this.m_InDesign;
				}
				if (base.DesignMode || (SPContext.Current != null && SPContext.Current.IsDesignTime))
				{
					this.m_InDesign = true;
					this.m_InDesignIsSet = true;
					return this.m_InDesign;
				}
				return this.m_InDesign;
			}
			set
			{
				this.m_InDesign = value;
				this.m_InDesignIsSet = true;
			}
		}

		// Token: 0x17006712 RID: 26386
		// (get) Token: 0x06015AE1 RID: 88801 RVA: 0x0084F4CA File Offset: 0x0084D6CA
		// (set) Token: 0x06015AE2 RID: 88802 RVA: 0x0084F4E1 File Offset: 0x0084D6E1
		public string NavigateUrl
		{
			get
			{
				return this.ViewState["NavigateUrl"] as string;
			}
			set
			{
				this.ViewState["NavigateUrl"] = value;
			}
		}

		// Token: 0x17006713 RID: 26387
		// (get) Token: 0x06015AE3 RID: 88803 RVA: 0x0084F4F4 File Offset: 0x0084D6F4
		// (set) Token: 0x06015AE4 RID: 88804 RVA: 0x0084F50B File Offset: 0x0084D70B
		[DefaultValue(null)]
		[Category("Behavior")]
		public string HoverCellActiveCssClass
		{
			get
			{
				return this.ViewState["HoverCellActiveCssClass"] as string;
			}
			set
			{
				this.ViewState["HoverCellActiveCssClass"] = value;
			}
		}

		// Token: 0x17006714 RID: 26388
		// (get) Token: 0x06015AE5 RID: 88805 RVA: 0x0084F51E File Offset: 0x0084D71E
		// (set) Token: 0x06015AE6 RID: 88806 RVA: 0x0084F535 File Offset: 0x0084D735
		[DefaultValue(null)]
		[Category("Behavior")]
		public string HoverCellInActiveCssClass
		{
			get
			{
				return this.ViewState["HoverCellInActiveCssClass"] as string;
			}
			set
			{
				this.ViewState["HoverCellInActiveCssClass"] = value;
			}
		}

		// Token: 0x17006715 RID: 26389
		// (get) Token: 0x06015AE7 RID: 88807 RVA: 0x0084F548 File Offset: 0x0084D748
		// (set) Token: 0x06015AE8 RID: 88808 RVA: 0x0084F575 File Offset: 0x0084D775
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
				this.ViewState["ClientOnClickScriptContainingPrefixedUrl"] = null;
			}
		}

		// Token: 0x17006716 RID: 26390
		// (get) Token: 0x06015AE9 RID: 88809 RVA: 0x0084F59C File Offset: 0x0084D79C
		// (set) Token: 0x06015AEA RID: 88810 RVA: 0x0084F5C9 File Offset: 0x0084D7C9
		[Category("Behavior")]
		[DefaultValue("")]
		public string ClientOnClickScriptContainingPrefixedUrl
		{
			get
			{
				string text = this.ViewState["ClientOnClickScriptContainingPrefixedUrl"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				value = SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(value, true);
				this.OnClientClick = value;
				this.ViewState["ClientOnClickScriptContainingPrefixedUrl"] = value;
			}
		}

		// Token: 0x17006717 RID: 26391
		// (get) Token: 0x06015AEB RID: 88811 RVA: 0x0084F5F6 File Offset: 0x0084D7F6
		// (set) Token: 0x06015AEC RID: 88812 RVA: 0x0084F60D File Offset: 0x0084D80D
		public string Target
		{
			get
			{
				return this.ViewState["Target"] as string;
			}
			set
			{
				this.ViewState["Target"] = value;
			}
		}

		// Token: 0x17006718 RID: 26392
		// (get) Token: 0x06015AED RID: 88813 RVA: 0x0084F620 File Offset: 0x0084D820
		// (set) Token: 0x06015AEE RID: 88814 RVA: 0x0084F64D File Offset: 0x0084D84D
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

		// Token: 0x17006719 RID: 26393
		// (get) Token: 0x06015AEF RID: 88815 RVA: 0x0084F660 File Offset: 0x0084D860
		// (set) Token: 0x06015AF0 RID: 88816 RVA: 0x0084F68D File Offset: 0x0084D88D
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

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06015AF1 RID: 88817 RVA: 0x0084F6A0 File Offset: 0x0084D8A0
		// (remove) Token: 0x06015AF2 RID: 88818 RVA: 0x0084F6B3 File Offset: 0x0084D8B3
		public event EventHandler Click
		{
			add
			{
				base.Events.AddHandler(SPLinkButton.EventClick, value);
			}
			remove
			{
				base.Events.RemoveHandler(SPLinkButton.EventClick, value);
			}
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06015AF3 RID: 88819 RVA: 0x0084F6C6 File Offset: 0x0084D8C6
		// (remove) Token: 0x06015AF4 RID: 88820 RVA: 0x0084F6D9 File Offset: 0x0084D8D9
		public event CommandEventHandler Command
		{
			add
			{
				base.Events.AddHandler(SPLinkButton.EventCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(SPLinkButton.EventCommand, value);
			}
		}

		// Token: 0x06015AF5 RID: 88821 RVA: 0x0084F6EC File Offset: 0x0084D8EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.Enabled && !base.IsEnabled)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			base.AddAttributesToRender(writer);
			if (base.IsEnabled)
			{
				string onClientClick = this.OnClientClick;
				string navigateUrl = this.NavigateUrl;
				if (string.IsNullOrEmpty(navigateUrl))
				{
					if (string.IsNullOrEmpty(onClientClick))
					{
						string postBackEventReference = this.Page.ClientScript.GetPostBackEventReference(this, "");
						writer.AddAttribute(HtmlTextWriterAttribute.Onclick, postBackEventReference, false);
						writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
					}
					else
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClientClick, false);
						string text = "javascript:" + this.Page.ClientScript.GetPostBackEventReference(this, "") + ";";
						writer.AddAttribute(HtmlTextWriterAttribute.Href, text, false);
					}
				}
				else
				{
					string text2 = SPUtility.GetServerRelativeUrlFromPrefixedUrl(navigateUrl);
					if (!string.IsNullOrEmpty(base.QueryStringParametersToInclude))
					{
						text2 = RightsSensitiveVisibilityHelper.AppendQueryStringParametersToInclude(text2, this.Page.Request.QueryString, base.QueryStringParametersToInclude);
					}
					if (!string.IsNullOrEmpty(onClientClick))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClientClick, false);
					}
					else if (DeltaPage.IsRenderingDelta(this.Page) || (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload))
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlUrlAttributeEncode("return STSNavigate(this.href);"), false);
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(text2), false);
				}
				if (this.Target != null)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Target, SPHttpUtility.HtmlEncode(this.Target), false);
				}
			}
		}

		// Token: 0x06015AF6 RID: 88822 RVA: 0x0084F874 File Offset: 0x0084DA74
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs args)
		{
			base.OnPreRender(args);
			if (this.Visible && !string.IsNullOrEmpty(this.RibbonCommand))
			{
				SPContext spcontext = this.RenderContext;
				if (spcontext == null)
				{
					Control control = this.Parent;
					while (control != null && !(control is HtmlForm))
					{
						ViewToolBar viewToolBar = control as ViewToolBar;
						if (viewToolBar != null)
						{
							spcontext = viewToolBar.RenderContext;
							break;
						}
						FormToolBar formToolBar = control as FormToolBar;
						if (formToolBar != null)
						{
							spcontext = formToolBar.RenderContext;
							break;
						}
						control = control.Parent;
					}
				}
				if (spcontext != null && spcontext.CurrentPageComponent != null && spcontext.CurrentPageComponent is SPToolbarRibbonAdapter)
				{
					((SPToolbarRibbonAdapter)spcontext.CurrentPageComponent).AddFormButton(this);
				}
			}
		}

		// Token: 0x06015AF7 RID: 88823 RVA: 0x0084F914 File Offset: 0x0084DB14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (!base.ShouldRender)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.HoverCellActiveCssClass))
			{
				output.Write("<div class=\"");
				output.Write(SPEncode.HtmlEncode(this.HoverCellInActiveCssClass));
				output.Write("\" onmouseover=\"this.className='");
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(this.HoverCellActiveCssClass));
				output.Write("'\" onmouseout=\"this.className='");
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(this.HoverCellInActiveCssClass));
				output.Write("'\">");
			}
			base.Render(output);
			if (!string.IsNullOrEmpty(this.HoverCellActiveCssClass))
			{
				output.Write("</div>");
			}
		}

		// Token: 0x06015AF8 RID: 88824 RVA: 0x0084F9B5 File Offset: 0x0084DBB5
		protected void RenderImage(TextWriter output, string altText, string extraAttribute)
		{
			this.RenderImageInternal(output, altText, extraAttribute);
		}

		// Token: 0x06015AF9 RID: 88825 RVA: 0x0084F9C0 File Offset: 0x0084DBC0
		internal virtual void RenderImageInternal(TextWriter output, string altText, string extraAttribute)
		{
			string text = this.ImageUrl;
			if (!string.IsNullOrEmpty(text))
			{
				output.Write("<img align='absmiddle' alt=\"");
				if (!string.IsNullOrEmpty(altText))
				{
					output.Write(SPHttpUtility.HtmlEncode(altText));
				}
				output.Write("\" src=\"");
				text = base.ResolveClientUrl(SPUtility.GetServerRelativeUrlFromPrefixedUrl(text));
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text)));
				output.Write("\" style='border-width:0px;'");
				if (!string.IsNullOrEmpty(extraAttribute))
				{
					output.Write(" ");
					output.Write(extraAttribute);
				}
				output.Write(" />");
			}
		}

		// Token: 0x06015AFA RID: 88826 RVA: 0x0084FA54 File Offset: 0x0084DC54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderContents(HtmlTextWriter output)
		{
			if (this.HasControls())
			{
				base.RenderContents(output);
				return;
			}
			if (!string.IsNullOrEmpty(this.ToolTip))
			{
				this.RenderImage(output, this.ToolTip, null);
			}
			else
			{
				this.RenderImage(output, null, null);
			}
			if (!string.IsNullOrEmpty(this.ImageUrl) && !string.IsNullOrEmpty(this.Text))
			{
				output.Write("&#160;");
			}
			output.WriteBeginTag("span");
			output.WriteAttribute("class", "ms-splinkbutton-text");
			output.Write(">");
			output.Write(SPHttpUtility.HtmlEncode(this.Text));
			output.WriteEndTag("span");
		}

		// Token: 0x06015AFB RID: 88827 RVA: 0x0084FAFE File Offset: 0x0084DCFE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.OnClick(EventArgs.Empty);
			if (!string.IsNullOrEmpty(this.CommandName))
			{
				this.OnCommand(new CommandEventArgs(this.CommandName, this.CommandArgument));
			}
		}

		// Token: 0x06015AFC RID: 88828 RVA: 0x0084FB30 File Offset: 0x0084DD30
		protected virtual void OnClick(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[SPLinkButton.EventClick];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06015AFD RID: 88829 RVA: 0x0084FB60 File Offset: 0x0084DD60
		protected virtual void OnCommand(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = (CommandEventHandler)base.Events[SPLinkButton.EventCommand];
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
			base.RaiseBubbleEvent(this, e);
		}

		// Token: 0x0400DFAD RID: 57261
		protected static readonly object EventClick = new object();

		// Token: 0x0400DFAE RID: 57262
		protected static readonly object EventCommand = new object();

		// Token: 0x0400DFAF RID: 57263
		private string m_contextualGroupCommand;

		// Token: 0x0400DFB0 RID: 57264
		private string m_tabCommand;

		// Token: 0x0400DFB1 RID: 57265
		private string m_groupCommand;

		// Token: 0x0400DFB2 RID: 57266
		private string m_command;

		// Token: 0x0400DFB3 RID: 57267
		private bool m_InDesign;

		// Token: 0x0400DFB4 RID: 57268
		private bool m_InDesignIsSet;
	}
}
