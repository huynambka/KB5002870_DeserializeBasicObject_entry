using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SuiteNavControl : Control
{
	private string m_SuiteNavRestMethod = string.Empty;

	private string m_TargetDiv = "suiteBarTop";

	private PostCacheSubstitutionText m_UserNameText;

	public string SuiteNavRestMethod
	{
		get
		{
			return m_SuiteNavRestMethod;
		}
		set
		{
			m_SuiteNavRestMethod = value;
		}
	}

	public string TargetDiv
	{
		get
		{
			return m_TargetDiv;
		}
		set
		{
			m_TargetDiv = value;
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (!HttpContext.Current.User.Identity.IsAuthenticated)
		{
			ULS.SendTraceTag(16836225u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SuiteNavControl will not generate user name text for an unauthenticated user.");
			return;
		}
		m_UserNameText = new PostCacheSubstitutionText();
		m_UserNameText.TextType = PostCacheSubstitutionTextType.UserName;
		m_UserNameText.MaximumLength = 40;
		Controls.Add(m_UserNameText);
	}

	protected override void OnPreRender(EventArgs e)
	{
		CssRegistration.Register(this, "SuiteNav.css", enableTheming: false, null);
		ScriptLink.RegisterScriptAfterUI(Page, "SuiteNav.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "suitelinks.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "theming.js", localizable: false);
		string scriptLiteralToEncode = ((SPContext.Current == null || SPContext.Current.Web == null || Page == null) ? string.Empty : (SPUtility.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "Authenticate.aspx")) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(DeltaPage.RemoveDeltaQueryParameters(Page.Request.RawUrl))));
		SPWebApplication context = SPWebApplication.Context;
		string scriptLiteralToEncode2 = string.Empty;
		string scriptLiteralToEncode3 = string.Empty;
		string scriptLiteralToEncode4 = string.Empty;
		string scriptLiteralToEncode5 = string.Empty;
		if (context != null)
		{
			scriptLiteralToEncode2 = ConvertNullToEmptyString(context.SuiteNavBrandingLogoUrl);
			scriptLiteralToEncode4 = ConvertNullToEmptyString(context.SuiteNavBrandingLogoNavigationUrl);
			scriptLiteralToEncode3 = ConvertNullToEmptyString(context.SuiteNavBrandingLogoTitle);
			scriptLiteralToEncode5 = ConvertNullToEmptyString(context.SuiteNavBrandingText);
		}
		string script = string.Format(CultureInfo.InvariantCulture, "SuiteNavRendering.RenderSuiteNav({{top:'{0}', version:{1}, dataEndpoint:'{2}', culture:'{3}', signInLink:'{4}', brandingText:'{5}', brandingLogo:'{6}', brandingLogoLink:'{7}', brandingLogoTitle:'{8}'}});\n", SPHttpUtility.EcmaScriptStringLiteralEncode(TargetDiv), 2, SPHttpUtility.EcmaScriptStringLiteralEncode(SuiteNavRestMethod), SPHttpUtility.EcmaScriptStringLiteralEncode(Thread.CurrentThread.CurrentUICulture.Name), SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode5), SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2), SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode4), SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode3));
		SPPageContentManager.RegisterStartupScript(this, GetType(), "RenderSuiteNavControl", script);
	}

	private static string ConvertNullToEmptyString(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			return value;
		}
		return string.Empty;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			ULS.SendTraceTag(16836226u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SuiteNavControl skipping Render since provided HtmlTextWriter is null.");
			return;
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Id, TargetDiv, fEncode: true);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fullWidth ms-TopBarBackground-bgColor");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "height:50px; position:relative;");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
		if (m_UserNameText != null)
		{
			writer.Write("<div id=\"SuiteNavUserName\" style=\"display:none\">");
			m_UserNameText.RenderControl(writer);
			writer.Write("</div>");
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "wf-family-o365 o365wf");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "display:none");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
	}
}
