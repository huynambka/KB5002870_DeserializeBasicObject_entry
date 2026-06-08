using System;
using System.Security;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SEOSettingsPage : BasePublishingPage
{
	private const string ReturnUrl = "settings.aspx";

	protected Label parentUrlLabel;

	protected RadioButton seoIncludeCustomMetaFalse;

	protected RadioButton seoIncludeCustomMetaTrue;

	protected TextBox seoCustomMetaTextArea;

	protected RadioButton seoCanonicalLinkFalse;

	protected RadioButton seoCanonicalLinkTrue;

	protected TextBox seoCanonicalLinkTextArea;

	private static Regex customMetaRegExp = new Regex("^(\\s*<meta((\\s+\\w+(\\s*=\\s*(\"(.|:|\\n)*?\"))?)+\\s*|\\s*)/>)*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	protected DelegateValidationControl seoCustomMetaValidator;

	protected override bool RequireSiteAdministrator => true;

	public static string CurrentWebContext => SPContext.GetContext(HttpContext.Current).Web.ServerRelativeUrl;

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(405856u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SEOSettings.OnLoad");
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			using SeoSettings seoSettings = SeoSettingsFactory.CreateSeoSettings(((UnsecuredLayoutsPageBase)this).Site);
			seoIncludeCustomMetaTrue.Checked = seoSettings.IncludeCustomMetaTag;
			seoIncludeCustomMetaFalse.Checked = !seoIncludeCustomMetaTrue.Checked;
			seoCustomMetaTextArea.Text = seoSettings.CustomMetaTag;
			seoCanonicalLinkTrue.Checked = seoSettings.CanonicalLinkParametersEnabled;
			seoCanonicalLinkFalse.Checked = !seoCanonicalLinkTrue.Checked;
			seoCanonicalLinkTextArea.Text = seoSettings.CanonicalLinkParameters;
		}
		seoCustomMetaValidator.ValidationCallback = CustomMetaValidationCallBack;
	}

	protected void CustomMetaValidationCallBack(DelegateValidationControl validationControl)
	{
		string text = seoCustomMetaTextArea.Text.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			Match match = customMetaRegExp.Match(text);
			if (!match.Success || match.Length != text.Length)
			{
				validationControl.IsValid = false;
				validationControl.ErrorMessage = Resources.GetFormattedString("SeoInvalidCustomMetaValue");
			}
		}
	}

	protected void HandleOkayButton(object sender, EventArgs e)
	{
		ULS.SendTraceTag(405857u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SEOSettings.HandleOkayButton");
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			ULS.SendTraceTag(405858u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SEOSettings.HandleOkayButton; Form validation failed : {0}", ((Control)(object)this).Page.IsPostBack.ToString());
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (!((Control)(object)this).Page.IsValid)
		{
			ULS.SendTraceTag(1876896u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SEOSettings.HandleOkayButton; Page validation failed.");
			return;
		}
		try
		{
			using (SeoSettings seoSettings = SeoSettingsFactory.CreateSeoSettings(((UnsecuredLayoutsPageBase)this).Site))
			{
				seoSettings.IncludeCustomMetaTag = seoIncludeCustomMetaTrue.Checked;
				seoSettings.CustomMetaTag = seoCustomMetaTextArea.Text;
				seoSettings.CanonicalLinkParametersEnabled = seoCanonicalLinkTrue.Checked;
				seoSettings.CanonicalLinkParameters = seoCanonicalLinkTextArea.Text;
				seoSettings.Update();
			}
			ULS.SendTraceTag(405859u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "SEOSettings.HandleOkayButton; Redirecting to page : {0}", "settings.aspx");
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(405888u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SEOSettings.HandleOkayButton; Exception: {0}.", ex.ToString());
			throw;
		}
	}
}
