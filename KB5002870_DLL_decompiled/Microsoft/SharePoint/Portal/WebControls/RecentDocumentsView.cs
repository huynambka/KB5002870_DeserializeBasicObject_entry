using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class RecentDocumentsView : WebControl
{
	public bool IsHomePage { get; set; }

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (IsHomePage)
		{
			bool flag = SPContext.Current != null && SPContext.Current.ViewContext != null && SPContext.Current.ViewContext.View != null && string.Equals(SPContext.Current.ViewContext.View.BaseViewID, "51", StringComparison.Ordinal);
			bool flag2 = Page is PersonalWebPartPage { Profile: not null } personalWebPartPage && personalWebPartPage.Profile.IsSelf;
			Visible = flag && flag2;
			return;
		}
		SPSite val = null;
		if (SPContext.Current != null)
		{
			val = SPContext.Current.Site;
		}
		if (!val.RootWeb.CurrentUser.IsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Visible)
		{
			string text = "ms-recentdocs-container";
			if (IsHomePage)
			{
				text += " ms-recentdocs-container-home";
			}
			CssClass = (string.IsNullOrEmpty(CssClass) ? text : (CssClass + " " + text));
			RegisterScripts();
			RegisterStylesheets();
		}
	}

	private void RegisterScripts()
	{
		ScriptLink.RegisterOnDemand((Control)this, Page, "sp.datetimeutil.js", false);
		ScriptLink.RegisterOnDemand((Control)this, Page, "sp.recentdocs.js", false);
		ScriptLink.RegisterOnDemand((Control)this, Page, "sp.search.js", false);
		ScriptLink.RegisterOnDemand((Control)this, Page, "sp.js", false);
		if (!IsHomePage)
		{
			ScriptLink.RegisterOnDemand((Control)this, Page, "renderer.js", false);
			ScriptLink.RegisterOnDemand((Control)this, Page, "contextmenu.js", false);
		}
		SPPageContentManager.RegisterStartupScript((Control)this, typeof(RecentDocumentsView), "RecentDocumentsView", string.Format(CultureInfo.InvariantCulture, "SP.SOD.executeFunc(\"sp.recentdocs.js\", \"SP.RecentDocumentsView\", function() {{\r\n                    var recentDocsView = new SP.RecentDocumentsView({0} /*isHomePage*/);\r\n                    recentDocsView.Render(document.getElementById('{1}'));\r\n                }});", new object[2]
		{
			IsHomePage ? "true" : "false",
			SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID)
		}));
	}

	private static void RegisterStylesheets()
	{
		CssRegistration.Register("recentdocs.css");
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		base.RenderContents(writer);
		if (IsHomePage)
		{
			RenderInitialPlaceholderBoxes(writer);
		}
	}

	private static void RenderInitialPlaceholderBoxes(HtmlTextWriter writer)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-commandLink ms-alignRight ms-recentdocs-moreButtonContainer");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write("&nbsp;");
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-recentdocs-root");
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		string text = "ms-recentdocs-placeholder ms-subtleEmphasis";
		writer.AddAttribute(HtmlTextWriterAttribute.Class, text);
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.Write(" ");
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Class, text + " ms-recentdocs-lighten");
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.Write(" ");
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Class, text + " ms-recentdocs-lightenMore");
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.Write(" ");
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}
}
