using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class AreaCacheSettingsPage : BasePublishingPage
{
	protected RadioButton enableCacheRadioButton;

	protected RadioButton disableCacheRadioButton;

	protected RadioButton inheritAnonymousPageCacheProfileRadioButton;

	protected RadioButton selectAnonymousPageCacheProfileRadioButton;

	protected DropDownList anonymousPageCacheProfileDropDown;

	protected Label anonymousPageCacheProfileDescriptionLabel;

	protected RadioButton inheritAuthenticatedPageCacheProfileRadioButton;

	protected RadioButton selectAuthenticatedPageCacheProfileRadioButton;

	protected DropDownList authenticatedPageCacheProfileDropDown;

	protected Label authenticatedPageCacheProfileDescriptionLabel;

	protected Label areaCacheSettingsOutputCacheDisabled;

	protected Label manageSiteCacheSettings;

	protected Image outputCacheDisabledWarningImage;

	protected Panel outputCacheDisabledPanel;

	protected Label overrideAnonymousDisabledLabel;

	protected InputFormCheckBox forceChildrenToInheritCheckBox;

	public static readonly SPBasePermissions RequiredRightsMask = (SPBasePermissions)1073741824;

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Page)(object)this).MaintainScrollPositionOnPostBack = true;
		InitializeCacheProfileUI(base.CurrentPublishingWeb.AnonymousPageCacheProfileId, inheritAnonymousPageCacheProfileRadioButton, selectAnonymousPageCacheProfileRadioButton, anonymousPageCacheProfileDropDown, anonymousPageCacheProfileDescriptionLabel, authenticated: false);
		InitializeCacheProfileUI(base.CurrentPublishingWeb.AuthenticatedPageCacheProfileId, inheritAuthenticatedPageCacheProfileRadioButton, selectAuthenticatedPageCacheProfileRadioButton, authenticatedPageCacheProfileDropDown, authenticatedPageCacheProfileDescriptionLabel, authenticated: true);
		SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(SPContext.GetContext(HttpContext.Current).Site);
		if (!siteCacheSettings.EnableCache)
		{
			outputCacheDisabledWarningImage.Visible = true;
			outputCacheDisabledPanel.Visible = true;
			areaCacheSettingsOutputCacheDisabled.Visible = true;
			if (SPContext.Current.Web.UserIsSiteAdmin)
			{
				manageSiteCacheSettings.Text = SPHttpUtility.NoEncode(Resources.GetFormattedString("AreaCacheSettingsManageCacheSettings", SPContext.Current.Site.Url + "/" + SPUtility.GetLayoutsFolder(SPContext.Current.Site) + "/sitecachesettings.aspx"));
				manageSiteCacheSettings.Visible = true;
			}
		}
		else
		{
			outputCacheDisabledWarningImage.Visible = false;
			outputCacheDisabledPanel.Visible = false;
			areaCacheSettingsOutputCacheDisabled.Visible = false;
		}
		if (!siteCacheSettings.AllowPublishingWebPageOverrides)
		{
			overrideAnonymousDisabledLabel.Visible = true;
		}
	}

	private void InitializeCacheProfileUI(int cacheProfileId, RadioButton inherit, RadioButton select, DropDownList profiles, Label desc, bool authenticated)
	{
		SPSite site = ((UnsecuredLayoutsPageBase)this).Web.Site;
		ICacheProfile cacheProfile = null;
		if (!((Page)(object)this).IsPostBack)
		{
			inherit.Checked = cacheProfileId == -1;
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(((UnsecuredLayoutsPageBase)this).Web);
			ICacheProfile cacheProfile2 = null;
			if (inherit == inheritAuthenticatedPageCacheProfileRadioButton)
			{
				cacheProfile2 = CacheProfileFactory.GetCacheProfile(site, publishingWeb.GetEffectiveAuthenticatedPageCacheProfileId());
			}
			if (inherit == inheritAnonymousPageCacheProfileRadioButton)
			{
				cacheProfile2 = CacheProfileFactory.GetCacheProfile(site, publishingWeb.GetEffectiveAnonymousPageCacheProfileId());
			}
			if (cacheProfile2 != null && cacheProfile2.Title != null)
			{
				RadioButtonWithChild radioButtonWithChild = inherit as RadioButtonWithChild;
				string formattedString = Resources.GetFormattedString("AreaCacheSettingsInherit", SPEncode.HtmlEncode(cacheProfile2.Title));
				radioButtonWithChild.Text = formattedString;
			}
			select.Checked = !inherit.Checked;
			foreach (ICacheProfile cacheProfile3 in CacheProfileFactory.GetCacheProfiles(site))
			{
				if (!authenticated || cacheProfile3.SafeForAuthenticatedUse)
				{
					profiles.Items.Add(new ListItem(SPEncode.HtmlEncode(cacheProfile3.Title), cacheProfile3.ID.ToString(CultureInfo.InvariantCulture)));
				}
			}
			if (cacheProfileId != -1)
			{
				cacheProfile = CacheProfileFactory.GetCacheProfile(site, cacheProfileId);
				if (cacheProfile != null)
				{
					try
					{
						profiles.SelectedValue = cacheProfile.ID.ToString(CultureInfo.InvariantCulture);
					}
					catch (ArgumentOutOfRangeException)
					{
					}
				}
			}
		}
		profiles.Visible = true;
		desc.Visible = true;
		if (cacheProfile == null)
		{
			cacheProfile = CacheProfileFactory.GetCacheProfile(site, GetSelectedCacheProfileId(profiles));
		}
		if (cacheProfile != null)
		{
			desc.Text = SPEncode.HtmlEncode(cacheProfile.Description);
		}
	}

	private int GetSelectedCacheProfileId(DropDownList profiles)
	{
		if (!int.TryParse(profiles.SelectedValue, out var result))
		{
			return -1;
		}
		return result;
	}

	protected void OKButton_Click(object sender, EventArgs e)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (inheritAnonymousPageCacheProfileRadioButton.Checked)
		{
			base.CurrentPublishingWeb.AnonymousPageCacheProfileId = -1;
		}
		else
		{
			base.CurrentPublishingWeb.AnonymousPageCacheProfileId = GetSelectedCacheProfileId(anonymousPageCacheProfileDropDown);
		}
		if (inheritAuthenticatedPageCacheProfileRadioButton.Checked)
		{
			base.CurrentPublishingWeb.AuthenticatedPageCacheProfileId = -1;
		}
		else
		{
			base.CurrentPublishingWeb.AuthenticatedPageCacheProfileId = GetSelectedCacheProfileId(authenticatedPageCacheProfileDropDown);
		}
		base.CurrentPublishingWeb.Update();
		if (((CheckBox)(object)forceChildrenToInheritCheckBox).Checked)
		{
			LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(base.CurrentPublishingWeb, CacheProfileInheritingReset, MakeInheritanceResetChange, ResetInheritFinished);
			lroWssAreaPropertyPushdown.NavigateWhenDoneUrl = FinishUrl;
			lroWssAreaPropertyPushdown.RetryNavigateUrl = ((Page)(object)this).Request.Path;
			lroWssAreaPropertyPushdown.RedirectWhenFinished = true;
			lroWssAreaPropertyPushdown.Title = Resources.GetString("LroAreaCachePropertyPushdown");
			lroWssAreaPropertyPushdown.ShouldElevate = false;
			FinishUrl = lroWssAreaPropertyPushdown.Start(base.CurrentPublishingWeb.Web);
		}
		using (SPSecurity.CreateAppPrincipalSuppressionScope())
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					//IL_001b: Expected O, but got Unknown
					SPSite val2 = new SPSite(base.CurrentPublishingWeb.Web.Site.Url);
					try
					{
						SPWeb rootWeb = val2.RootWeb;
						rootWeb.AllowUnsafeUpdates = true;
						SiteCacheSettingsWriter siteCacheSettingsWriter = new SiteCacheSettingsWriter(val2);
						siteCacheSettingsWriter.SetFarmCacheFlushFlag();
						siteCacheSettingsWriter.Update();
						rootWeb.AllowUnsafeUpdates = false;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	internal static bool CacheProfileInheritingReset(LroWssAreaPropertyPushdown lro, SPWeb web)
	{
		return true;
	}

	internal static void MakeInheritanceResetChange(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		string formattedString = Resources.GetFormattedString("ResettingArea", webToChange.Title);
		lro.StatusDescription = formattedString;
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(webToChange);
		bool allowUnsafeUpdates = webToChange.AllowUnsafeUpdates;
		try
		{
			webToChange.AllowUnsafeUpdates = true;
			if (publishingWeb.AnonymousPageCacheProfileId != -1 || publishingWeb.AuthenticatedPageCacheProfileId != -1)
			{
				try
				{
					publishingWeb.AnonymousPageCacheProfileId = -1;
					publishingWeb.AuthenticatedPageCacheProfileId = -1;
					publishingWeb.Update();
					return;
				}
				catch (Exception ex)
				{
					lro.SetError(ex, string.Concat("<type>Web <guid>", webToChange.ID, "</guid><url>", webToChange.ServerRelativeUrl, "</url><title>", SPEncode.HtmlEncode(webToChange.Title), "</title></type>"));
					lro.RetryInformation = lro.RetryInformation + ";" + webToChange.ID;
					lro.OperationSuccessful = false;
					return;
				}
			}
		}
		finally
		{
			webToChange.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	internal static void ResetInheritFinished(LroWssAreaPropertyPushdown job)
	{
		if (!job.OperationSuccessful)
		{
			job.WaitMessage = Resources.GetString("ResettingAreaWaitError");
			string text = Resources.GetString("ResettingAreaStatusErrorMessage");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(job.ErrorString)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//type");
			foreach (XmlNode item in xmlNodeList)
			{
				XmlNode nextSibling = item.FirstChild.NextSibling.NextSibling;
				XmlNode nextSibling2 = nextSibling.NextSibling;
				string text2 = text;
				text = text2 + "<a href = \"" + nextSibling.InnerText + "\">" + nextSibling2.InnerText + "</a><br>";
			}
			job.StatusDescription = text;
		}
		else
		{
			job.RedirectWhenFinished = true;
			job.RetryNavigateUrl = "";
		}
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		RedirectToCancelUrl();
	}
}
