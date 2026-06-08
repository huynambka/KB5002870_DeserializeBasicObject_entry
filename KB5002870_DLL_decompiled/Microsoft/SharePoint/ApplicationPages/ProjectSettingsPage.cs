using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ProjectSettingsPage : WebAdminPageBase
{
	private enum Section
	{
		Title,
		Logo
	}

	private static readonly Guid KillSwitchChangeWebUpdateOrder = new Guid("5B8AD7ED-6DBE-40DD-9690-01E012BA0DC9");

	protected Literal title;

	protected TextBox TxtWebTitle;

	protected TextBox TxtWebDescription;

	protected TextBox TxtSiteLogoUrl;

	protected TextBox TxtLogoUrlDescription;

	protected TextBox TxtCreateSubwebName;

	protected CheckBox ChkWebConfidentialInfo;

	protected HyperLink LnkConfidentialInfoLearnMore;

	protected InputFormSection idUrlSection;

	protected InputFormSection idMasterSection;

	protected InputFormSection titleSection;

	protected InputFormSection logoSection;

	protected Label lblMasterDesc;

	protected RadioButton rdoMasterOldUI;

	protected RadioButton rdoMasterPreviewNewUI;

	protected RadioButton rdoMasterLockNewUI;

	protected Label lblMasterDetails;

	protected Label lblMasterWarning_UISwitchBackWarning;

	protected Label lblMasterWarning_NewUIPreviewWarning;

	protected Label lblMasterWarning_UIVersionLockWarning;

	protected Button BtnCreate;

	protected Literal logoListID;

	protected Literal defaultLogo;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	private string GetString(string name)
	{
		return ((TemplateControl)(object)this).GetGlobalResourceObject("wss", name) as string;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			BtnCreate.Enabled = !base.IsReadOnly;
			TxtWebTitle.Text = ((UnsecuredLayoutsPageBase)this).Web.Title;
			TxtWebDescription.Text = ((UnsecuredLayoutsPageBase)this).Web.Description;
			TxtSiteLogoUrl.Text = ((UnsecuredLayoutsPageBase)this).Web.SiteLogoUrl;
			TxtLogoUrlDescription.Text = ((UnsecuredLayoutsPageBase)this).Web.SiteLogoDescription;
			TxtCreateSubwebName.Text = ((UnsecuredLayoutsPageBase)this).Web.Name;
			int num = ((UnsecuredLayoutsPageBase)this).Web.Name.IndexOf('/');
			if (num != -1)
			{
				TxtCreateSubwebName.Text = ((UnsecuredLayoutsPageBase)this).Web.Name.Substring(num + 1);
			}
			((Control)(object)idUrlSection).Visible = !((UnsecuredLayoutsPageBase)this).Web.IsRootWeb;
			((Control)(object)idMasterSection).Visible = false;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (Enum.TryParse<Section>(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "section"), ignoreCase: true, out var result))
				{
					((Control)(object)idUrlSection).Visible = false;
					switch (result)
					{
					case Section.Title:
						((Control)(object)logoSection).Visible = false;
						title.Text = GetString("prjsetng_title_title");
						break;
					case Section.Logo:
						((Control)(object)titleSection).Visible = false;
						title.Text = GetString("prjsetng_icon_title");
						break;
					}
				}
				else
				{
					title.Text = ((UnsecuredLayoutsPageBase)this).GetVersionedResourceString15("prjsetng_pagetitle", new object[0]);
				}
				if (((UnsecuredLayoutsPageBase)this).Web.ContainsConfidentialInfo)
				{
					ChkWebConfidentialInfo.Checked = true;
				}
				else if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, ((UnsecuredLayoutsPageBase)this).Web) || !SPSelfServiceCreateHelper.AllowSiteConfidentiality)
				{
					ChkWebConfidentialInfo.Visible = false;
				}
				SPSelfServiceCreateHelper.InitializeSiteClassificationLearnMoreLink(LnkConfidentialInfoLearnMore, ChkWebConfidentialInfo.Visible);
			}
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates = true;
			logoListID.Text = ((UnsecuredLayoutsPageBase)this).Web.Lists.EnsureSiteAssetsLibrary().InternalName;
			((UnsecuredLayoutsPageBase)this).Web.AllowUnsafeUpdates = false;
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			SiteLogoImage firstInstanceOnPage = SiteLogoImage.GetFirstInstanceOnPage(((Control)(object)this).Page);
			if (firstInstanceOnPage != null && !string.IsNullOrEmpty(firstInstanceOnPage.DefaultLogoImageUrl))
			{
				defaultLogo.Text = firstInstanceOnPage.DefaultLogoImageUrl;
			}
			else
			{
				defaultLogo.Text = SPUtility.GetImagesRoot(((UnsecuredLayoutsPageBase)this).Site) + "siteicon.png";
			}
		}
	}

	protected void BtnUpdateWeb_Click(object sender, EventArgs e)
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		ULS.SendTraceTag(3549267u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "ProjectSettingsPage.BtnUpdateWeb_Click: start");
		string text = ((UnsecuredLayoutsPageBase)this).Web.Title;
		((UnsecuredLayoutsPageBase)this).Web.Title = TxtWebTitle.Text;
		((UnsecuredLayoutsPageBase)this).Web.Description = TxtWebDescription.Text;
		((UnsecuredLayoutsPageBase)this).Web.SiteLogoUrl = TxtSiteLogoUrl.Text;
		((UnsecuredLayoutsPageBase)this).Web.SiteLogoDescription = TxtLogoUrlDescription.Text;
		bool flag = false;
		string text2 = ((UnsecuredLayoutsPageBase)this).Web.Name;
		int num = ((UnsecuredLayoutsPageBase)this).Web.Name.IndexOf('/');
		if (num != -1)
		{
			text2 = ((UnsecuredLayoutsPageBase)this).Web.Name.Substring(num + 1);
		}
		string text3 = TxtCreateSubwebName.Text.Trim();
		CompareInfo compareInfo = CultureInfo.CurrentCulture.CompareInfo;
		if (compareInfo.Compare(text2, text3, CompareOptions.IgnoreCase) != 0)
		{
			flag = true;
			num = ((UnsecuredLayoutsPageBase)this).Web.Name.IndexOf('/');
			if (num != -1)
			{
				((UnsecuredLayoutsPageBase)this).Web.Name = ((UnsecuredLayoutsPageBase)this).Web.Name.Substring(0, num) + "/" + text3;
			}
			else
			{
				((UnsecuredLayoutsPageBase)this).Web.Name = text3;
			}
		}
		UpdateWebConfidentialInfo();
		if (SPKillSwitch.IsActivated(KillSwitchChangeWebUpdateOrder, "04/11/2017", "ChangeWebUpdateOrder"))
		{
			UpdateWeb();
		}
		if (compareInfo.Compare(text, TxtWebTitle.Text, CompareOptions.None) != 0 && ((UnsecuredLayoutsPageBase)this).Web.UIVersion > 14)
		{
			SPNavigationNodeCollection topNavigationBar = ((UnsecuredLayoutsPageBase)this).Web.Navigation.TopNavigationBar;
			string welcomePage = ((UnsecuredLayoutsPageBase)this).Web.RootFolder.WelcomePage;
			if (topNavigationBar != null && ((SPBaseCollection)topNavigationBar).Count > 0)
			{
				foreach (SPNavigationNode item in (SPBaseCollection)topNavigationBar)
				{
					SPNavigationNode val = item;
					if (!SPUtility.IsAbsoluteUrl(val.Url) || val.Url.StartsWith(((UnsecuredLayoutsPageBase)this).Web.Site.Url, StringComparison.OrdinalIgnoreCase))
					{
						string empty = string.Empty;
						try
						{
							empty = ((UnsecuredLayoutsPageBase)this).Web.GetWebRelativeUrlFromUrl(val.Url);
						}
						catch (Exception)
						{
							empty = "*";
						}
						if ((compareInfo.Compare(val.Title, text, CompareOptions.IgnoreCase) == 0 || compareInfo.Compare(val.TitleResource.ResxResourceId, "$Resources:core,nav_Home;", CompareOptions.OrdinalIgnoreCase) == 0) && (string.IsNullOrEmpty(empty) || compareInfo.Compare(empty, welcomePage, CompareOptions.OrdinalIgnoreCase) == 0))
						{
							val.Title = TxtWebTitle.Text;
							val.Update();
						}
					}
				}
			}
		}
		if (!SPKillSwitch.IsActivated(KillSwitchChangeWebUpdateOrder, "04/11/2017", "ChangeWebUpdateOrder"))
		{
			UpdateWeb();
		}
		if (!(((UnsecuredLayoutsPageBase)this).Web.Title == TxtWebTitle.Text) || !(((UnsecuredLayoutsPageBase)this).Web.Description == TxtWebDescription.Text))
		{
			return;
		}
		SPRedirectFlags val2 = (SPRedirectFlags)1;
		string text4 = "";
		if (flag)
		{
			string text5 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Source") ?? string.Empty;
			if (!string.IsNullOrEmpty(text5))
			{
				text5 = SPHttpUtility.UrlPathDecode(text5, true);
				text4 = text5.Replace(text2, text3);
			}
			else
			{
				SPWeb val3 = ((UnsecuredLayoutsPageBase)this).Site.OpenWeb(((UnsecuredLayoutsPageBase)this).Web.ID);
				try
				{
					SPUtility.DetermineRedirectUrl("settings.aspx", (SPRedirectFlags)85, ((Control)(object)this).Context, val3, (string)null, ref text4);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
				val2 = (SPRedirectFlags)(val2 | 0x40);
			}
		}
		else
		{
			text4 = "settings.aspx";
			val2 = (SPRedirectFlags)(val2 | 0x15);
		}
		ULS.SendTraceTag(3549268u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "ProjectSettingsPage.BtnUpdateWeb_Click: success");
		if (SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "IsDlg", "1", StringComparison.Ordinal))
		{
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write("<script type=\"text/javascript\">frameElement.commonModalDialogClose(true,null);</script>");
			((Page)(object)this).Response.End();
		}
		else
		{
			SPUtility.Redirect(text4, val2, ((Control)(object)this).Context);
		}
	}

	protected void CustomValidatorSiteLogoPath_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (!string.IsNullOrEmpty(TxtSiteLogoUrl.Text))
		{
			e.IsValid = SPUrlUtility.IsProtocolAllowed(TxtSiteLogoUrl.Text);
		}
		else
		{
			e.IsValid = false;
		}
	}

	private void UpdateWebConfidentialInfo()
	{
		if (SPUtility.IsCompatibilityLevel15Up && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, ((UnsecuredLayoutsPageBase)this).Web) && ChkWebConfidentialInfo.Visible)
		{
			((UnsecuredLayoutsPageBase)this).Web.ContainsConfidentialInfo = ChkWebConfidentialInfo.Checked;
		}
	}

	private void UpdateWeb()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPBasePermissions val = (SPBasePermissions)(((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824) ? 262144 : 0);
		GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope(val);
		try
		{
			((UnsecuredLayoutsPageBase)this).Web.Update();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
