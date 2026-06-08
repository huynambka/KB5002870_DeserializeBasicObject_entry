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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPLinkButton : SPSecurityTrimmedControl, IPostBackEventHandler
{
	protected static readonly object EventClick = new object();

	protected static readonly object EventCommand = new object();

	private string m_contextualGroupCommand;

	private string m_tabCommand;

	private string m_groupCommand;

	private string m_command;

	private bool m_InDesign;

	private bool m_InDesignIsSet;

	[Category("Behavior")]
	[DefaultValue("")]
	public string RibbonContextualGroupCommand
	{
		get
		{
			return m_contextualGroupCommand;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_contextualGroupCommand = value;
			ViewState["RibbonContextualGroupCommand"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public string RibbonTabCommand
	{
		get
		{
			return m_tabCommand;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_tabCommand = value;
			ViewState["RibbonTabCommand"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public string RibbonGroupCommand
	{
		get
		{
			return m_groupCommand;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_groupCommand = value;
			ViewState["RibbonGroupCommand"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public virtual string RibbonCommand
	{
		get
		{
			return m_command;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_command = value;
			ViewState["RibbonCommand"] = value;
		}
	}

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

	public virtual string RibbonImage16by16
	{
		get
		{
			return ViewState["RibbonImage16by16"] as string;
		}
		set
		{
			ViewState["RibbonImage16by16"] = value;
		}
	}

	public virtual string RibbonImage32by32
	{
		get
		{
			return ViewState["RibbonImage32by32"] as string;
		}
		set
		{
			ViewState["RibbonImage32by32"] = value;
		}
	}

	public string Text
	{
		get
		{
			return ViewState["Text"] as string;
		}
		set
		{
			ViewState["Text"] = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return ViewState["ImageUrl"] as string;
		}
		set
		{
			ViewState["ImageUrl"] = value;
		}
	}

	public bool InDesign
	{
		get
		{
			if (m_InDesignIsSet)
			{
				return m_InDesign;
			}
			if (base.DesignMode || (SPContext.Current != null && SPContext.Current.IsDesignTime))
			{
				m_InDesign = true;
				m_InDesignIsSet = true;
				return m_InDesign;
			}
			return m_InDesign;
		}
		set
		{
			m_InDesign = value;
			m_InDesignIsSet = true;
		}
	}

	public string NavigateUrl
	{
		get
		{
			return ViewState["NavigateUrl"] as string;
		}
		set
		{
			ViewState["NavigateUrl"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue(null)]
	public string HoverCellActiveCssClass
	{
		get
		{
			return ViewState["HoverCellActiveCssClass"] as string;
		}
		set
		{
			ViewState["HoverCellActiveCssClass"] = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue(null)]
	public string HoverCellInActiveCssClass
	{
		get
		{
			return ViewState["HoverCellInActiveCssClass"] as string;
		}
		set
		{
			ViewState["HoverCellInActiveCssClass"] = value;
		}
	}

	public string OnClientClick
	{
		get
		{
			if (ViewState["OnClientClick"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["OnClientClick"] = value;
			ViewState["ClientOnClickScriptContainingPrefixedUrl"] = null;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public string ClientOnClickScriptContainingPrefixedUrl
	{
		get
		{
			if (ViewState["ClientOnClickScriptContainingPrefixedUrl"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			value = SPUtility.ReplaceEmbeddedPrefixedUrlsWithServerRelativeUrls(value, ecmaScriptStringLiteralEncode: true);
			OnClientClick = value;
			ViewState["ClientOnClickScriptContainingPrefixedUrl"] = value;
		}
	}

	public string Target
	{
		get
		{
			return ViewState["Target"] as string;
		}
		set
		{
			ViewState["Target"] = value;
		}
	}

	public string CommandName
	{
		get
		{
			string text = (string)ViewState["CommandName"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["CommandName"] = value;
		}
	}

	public string CommandArgument
	{
		get
		{
			string text = (string)ViewState["CommandArgument"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["CommandArgument"] = value;
		}
	}

	public event EventHandler Click
	{
		add
		{
			base.Events.AddHandler(EventClick, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventClick, value);
		}
	}

	public event CommandEventHandler Command
	{
		add
		{
			base.Events.AddHandler(EventCommand, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventCommand, value);
		}
	}

	public SPLinkButton()
		: base(HtmlTextWriterTag.A)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (Enabled && !base.IsEnabled)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
		}
		base.AddAttributesToRender(writer);
		if (!base.IsEnabled)
		{
			return;
		}
		string onClientClick = OnClientClick;
		string navigateUrl = NavigateUrl;
		if (string.IsNullOrEmpty(navigateUrl))
		{
			if (string.IsNullOrEmpty(onClientClick))
			{
				string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "");
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, postBackEventReference, fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClientClick, fEncode: false);
				string value = "javascript:" + Page.ClientScript.GetPostBackEventReference(this, "") + ";";
				writer.AddAttribute(HtmlTextWriterAttribute.Href, value, fEncode: false);
			}
		}
		else
		{
			string text = SPUtility.GetServerRelativeUrlFromPrefixedUrl(navigateUrl);
			if (!string.IsNullOrEmpty(base.QueryStringParametersToInclude))
			{
				text = RightsSensitiveVisibilityHelper.AppendQueryStringParametersToInclude(text, Page.Request.QueryString, base.QueryStringParametersToInclude);
			}
			if (!string.IsNullOrEmpty(onClientClick))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClientClick, fEncode: false);
			}
			else if (DeltaPage.IsRenderingDelta(Page) || (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlUrlAttributeEncode("return STSNavigate(this.href);"), fEncode: false);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(text), fEncode: false);
		}
		if (Target != null)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Target, SPHttpUtility.HtmlEncode(Target), fEncode: false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs args)
	{
		base.OnPreRender(args);
		if (!Visible || string.IsNullOrEmpty(RibbonCommand))
		{
			return;
		}
		SPContext renderContext = RenderContext;
		if (renderContext == null)
		{
			Control parent = Parent;
			while (parent != null && !(parent is HtmlForm))
			{
				if (parent is ViewToolBar viewToolBar)
				{
					renderContext = viewToolBar.RenderContext;
					break;
				}
				if (parent is FormToolBar formToolBar)
				{
					renderContext = formToolBar.RenderContext;
					break;
				}
				parent = parent.Parent;
			}
		}
		if (renderContext != null && renderContext.CurrentPageComponent != null && renderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
		{
			((SPToolbarRibbonAdapter)renderContext.CurrentPageComponent).AddFormButton(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (base.ShouldRender)
		{
			if (!string.IsNullOrEmpty(HoverCellActiveCssClass))
			{
				output.Write("<div class=\"");
				output.Write(SPEncode.HtmlEncode(HoverCellInActiveCssClass));
				output.Write("\" onmouseover=\"this.className='");
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(HoverCellActiveCssClass));
				output.Write("'\" onmouseout=\"this.className='");
				output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(HoverCellInActiveCssClass));
				output.Write("'\">");
			}
			base.Render(output);
			if (!string.IsNullOrEmpty(HoverCellActiveCssClass))
			{
				output.Write("</div>");
			}
		}
	}

	protected void RenderImage(TextWriter output, string altText, string extraAttribute)
	{
		RenderImageInternal(output, altText, extraAttribute);
	}

	internal virtual void RenderImageInternal(TextWriter output, string altText, string extraAttribute)
	{
		string imageUrl = ImageUrl;
		if (!string.IsNullOrEmpty(imageUrl))
		{
			output.Write("<img align='absmiddle' alt=\"");
			if (!string.IsNullOrEmpty(altText))
			{
				output.Write(SPHttpUtility.HtmlEncode(altText));
			}
			output.Write("\" src=\"");
			imageUrl = ResolveClientUrl(SPUtility.GetServerRelativeUrlFromPrefixedUrl(imageUrl));
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(imageUrl)));
			output.Write("\" style='border-width:0px;'");
			if (!string.IsNullOrEmpty(extraAttribute))
			{
				output.Write(" ");
				output.Write(extraAttribute);
			}
			output.Write(" />");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter output)
	{
		if (HasControls())
		{
			base.RenderContents(output);
			return;
		}
		if (!string.IsNullOrEmpty(ToolTip))
		{
			RenderImage(output, ToolTip, null);
		}
		else
		{
			RenderImage(output, null, null);
		}
		if (!string.IsNullOrEmpty(ImageUrl) && !string.IsNullOrEmpty(Text))
		{
			output.Write("&#160;");
		}
		output.WriteBeginTag("span");
		output.WriteAttribute("class", "ms-splinkbutton-text");
		output.Write(">");
		output.Write(SPHttpUtility.HtmlEncode(Text));
		output.WriteEndTag("span");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		OnClick(EventArgs.Empty);
		if (!string.IsNullOrEmpty(CommandName))
		{
			OnCommand(new CommandEventArgs(CommandName, CommandArgument));
		}
	}

	protected virtual void OnClick(EventArgs e)
	{
		((EventHandler)base.Events[EventClick])?.Invoke(this, e);
	}

	protected virtual void OnCommand(CommandEventArgs e)
	{
		((CommandEventHandler)base.Events[EventCommand])?.Invoke(this, e);
		RaiseBubbleEvent(this, e);
	}
}
