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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002384 RID: 9092
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SuiteNavControl : Control
	{
		// Token: 0x17006A39 RID: 27193
		// (get) Token: 0x060163F4 RID: 91124 RVA: 0x00885E4C File Offset: 0x0088404C
		// (set) Token: 0x060163F5 RID: 91125 RVA: 0x00885E54 File Offset: 0x00884054
		public string SuiteNavRestMethod
		{
			get
			{
				return this.m_SuiteNavRestMethod;
			}
			set
			{
				this.m_SuiteNavRestMethod = value;
			}
		}

		// Token: 0x17006A3A RID: 27194
		// (get) Token: 0x060163F6 RID: 91126 RVA: 0x00885E5D File Offset: 0x0088405D
		// (set) Token: 0x060163F7 RID: 91127 RVA: 0x00885E65 File Offset: 0x00884065
		public string TargetDiv
		{
			get
			{
				return this.m_TargetDiv;
			}
			set
			{
				this.m_TargetDiv = value;
			}
		}

		// Token: 0x060163F8 RID: 91128 RVA: 0x00885E70 File Offset: 0x00884070
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			if (!HttpContext.Current.User.Identity.IsAuthenticated)
			{
				ULS.SendTraceTag(16836225U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SuiteNavControl will not generate user name text for an unauthenticated user.");
				return;
			}
			this.m_UserNameText = new PostCacheSubstitutionText();
			this.m_UserNameText.TextType = PostCacheSubstitutionTextType.UserName;
			this.m_UserNameText.MaximumLength = 40;
			this.Controls.Add(this.m_UserNameText);
		}

		// Token: 0x060163F9 RID: 91129 RVA: 0x00885EE8 File Offset: 0x008840E8
		protected override void OnPreRender(EventArgs e)
		{
			CssRegistration.Register(this, "SuiteNav.css", false, null);
			ScriptLink.RegisterScriptAfterUI(this.Page, "SuiteNav.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "suitelinks.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "theming.js", false);
			string text = ((SPContext.Current == null || SPContext.Current.Web == null || this.Page == null) ? string.Empty : (SPUtility.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "Authenticate.aspx")) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(DeltaPage.RemoveDeltaQueryParameters(this.Page.Request.RawUrl))));
			SPWebApplication context = SPWebApplication.Context;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			if (context != null)
			{
				text2 = SuiteNavControl.ConvertNullToEmptyString(context.SuiteNavBrandingLogoUrl);
				text4 = SuiteNavControl.ConvertNullToEmptyString(context.SuiteNavBrandingLogoNavigationUrl);
				text3 = SuiteNavControl.ConvertNullToEmptyString(context.SuiteNavBrandingLogoTitle);
				text5 = SuiteNavControl.ConvertNullToEmptyString(context.SuiteNavBrandingText);
			}
			string text6 = string.Format(CultureInfo.InvariantCulture, "SuiteNavRendering.RenderSuiteNav({{top:'{0}', version:{1}, dataEndpoint:'{2}', culture:'{3}', signInLink:'{4}', brandingText:'{5}', brandingLogo:'{6}', brandingLogoLink:'{7}', brandingLogoTitle:'{8}'}});\n", new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.TargetDiv),
				2,
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.SuiteNavRestMethod),
				SPHttpUtility.EcmaScriptStringLiteralEncode(Thread.CurrentThread.CurrentUICulture.Name),
				SPHttpUtility.EcmaScriptStringLiteralEncode(text),
				SPHttpUtility.EcmaScriptStringLiteralEncode(text5),
				SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
				SPHttpUtility.EcmaScriptStringLiteralEncode(text4),
				SPHttpUtility.EcmaScriptStringLiteralEncode(text3)
			});
			SPPageContentManager.RegisterStartupScript(this, base.GetType(), "RenderSuiteNavControl", text6);
		}

		// Token: 0x060163FA RID: 91130 RVA: 0x0088609D File Offset: 0x0088429D
		private static string ConvertNullToEmptyString(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value;
			}
			return string.Empty;
		}

		// Token: 0x060163FB RID: 91131 RVA: 0x008860B0 File Offset: 0x008842B0
		protected override void Render(HtmlTextWriter writer)
		{
			if (writer == null)
			{
				ULS.SendTraceTag(16836226U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "SuiteNavControl skipping Render since provided HtmlTextWriter is null.");
				return;
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.TargetDiv, true);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-fullWidth ms-TopBarBackground-bgColor");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "height:50px; position:relative;");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
			if (this.m_UserNameText != null)
			{
				writer.Write("<div id=\"SuiteNavUserName\" style=\"display:none\">");
				this.m_UserNameText.RenderControl(writer);
				writer.Write("</div>");
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "wf-family-o365 o365wf");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "display:none");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
		}

		// Token: 0x0400E3B7 RID: 58295
		private string m_SuiteNavRestMethod = string.Empty;

		// Token: 0x0400E3B8 RID: 58296
		private string m_TargetDiv = "suiteBarTop";

		// Token: 0x0400E3B9 RID: 58297
		private PostCacheSubstitutionText m_UserNameText;
	}
}
