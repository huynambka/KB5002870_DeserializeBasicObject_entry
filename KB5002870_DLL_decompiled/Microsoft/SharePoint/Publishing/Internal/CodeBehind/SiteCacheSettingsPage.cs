using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SiteCacheSettingsPage : BasePublishingPage
{
	protected InputFormCheckBox enableCacheCheckBox;

	protected InputFormSection enableDebuggingOutputForm;

	protected InputFormCheckBox enableDebuggingOutputCheckBox;

	protected InputFormSection pageCachePolicyForm;

	protected InputFormCheckBox allowAreaPageOverridesCheckBox;

	protected InputFormCheckBox allowLayoutPageOverridesCheckBox;

	protected InputFormSection globalCacheSwitch;

	protected InputFormSection anonymousPageCacheProfileForm;

	protected DropDownList anonymousPageCacheProfileDropDown;

	protected Label anonymousPageCacheProfileDescriptionLabel;

	protected DropDownList authenticatedPageCacheProfileDropDown;

	protected Label authenticatedPageCacheProfileDescriptionLabel;

	private SiteCacheSettings siteCacheSettings;

	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Page)(object)this).MaintainScrollPositionOnPostBack = true;
		SPSite site = SPContext.GetContext(HttpContext.Current).Site;
		siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(site);
		if (CacheProfileFactory.UsingWebAppSettingOverrides)
		{
			globalCacheSwitch.Description = Resources.GetString("SitecachesettingsCacheOverrideDescription");
		}
		if (!((Page)(object)this).IsPostBack)
		{
			((CheckBox)(object)enableCacheCheckBox).Checked = siteCacheSettings.EnableCache;
			((CheckBox)(object)enableDebuggingOutputCheckBox).Checked = siteCacheSettings.EnableDebuggingOutput;
			((CheckBox)(object)allowAreaPageOverridesCheckBox).Checked = siteCacheSettings.AllowPublishingWebPageOverrides;
			((CheckBox)(object)allowLayoutPageOverridesCheckBox).Checked = siteCacheSettings.AllowLayoutPageOverrides;
		}
		((Control)(object)enableDebuggingOutputForm).Visible = true;
		((Control)(object)pageCachePolicyForm).Visible = true;
		((Control)(object)anonymousPageCacheProfileForm).Visible = true;
		InitializeCacheProfileUI(siteCacheSettings.GetAnonymousPageCacheProfileId(site), site, anonymousPageCacheProfileDropDown, anonymousPageCacheProfileDescriptionLabel, authenticated: false);
		InitializeCacheProfileUI(siteCacheSettings.GetAuthenticatedPageCacheProfileId(site), site, authenticatedPageCacheProfileDropDown, authenticatedPageCacheProfileDescriptionLabel, authenticated: true);
	}

	private void InitializeCacheProfileUI(int cacheProfileId, SPSite site, DropDownList profiles, Label desc, bool authenticated)
	{
		ICacheProfile cacheProfile = null;
		if (!((Page)(object)this).IsPostBack)
		{
			foreach (ICacheProfile cacheProfile2 in CacheProfileFactory.GetCacheProfiles(site))
			{
				if (!authenticated || cacheProfile2.SafeForAuthenticatedUse)
				{
					profiles.Items.Add(new ListItem(cacheProfile2.Title, cacheProfile2.ID.ToString(CultureInfo.InvariantCulture)));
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
		if (cacheProfile == null)
		{
			cacheProfile = CacheProfileFactory.GetCacheProfile(site, GetSelectedCacheProfileId(profiles));
		}
		if (cacheProfile != null)
		{
			desc.Text = SPEncode.HtmlEncode(cacheProfile.Description);
		}
	}

	private static int GetSelectedCacheProfileId(DropDownList profiles)
	{
		if (!int.TryParse(profiles.SelectedValue, out var result))
		{
			return -1;
		}
		return result;
	}

	protected void OKButton_Click(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		SPSite site = SPContext.GetContext(HttpContext.Current).Site;
		SiteCacheSettingsWriter siteCacheSettingsWriter = new SiteCacheSettingsWriter(site);
		siteCacheSettingsWriter.EnableCache = ((CheckBox)(object)enableCacheCheckBox).Checked;
		siteCacheSettingsWriter.EnableDebuggingOutput = ((CheckBox)(object)enableDebuggingOutputCheckBox).Checked;
		siteCacheSettingsWriter.AllowPublishingWebPageOverrides = ((CheckBox)(object)allowAreaPageOverridesCheckBox).Checked;
		siteCacheSettingsWriter.AllowLayoutPageOverrides = ((CheckBox)(object)allowLayoutPageOverridesCheckBox).Checked;
		siteCacheSettingsWriter.SetAnonymousPageCacheProfileId(site, GetSelectedCacheProfileId(anonymousPageCacheProfileDropDown));
		siteCacheSettingsWriter.SetAuthenticatedPageCacheProfileId(site, GetSelectedCacheProfileId(authenticatedPageCacheProfileDropDown));
		siteCacheSettingsWriter.SetFarmCacheFlushFlag();
		siteCacheSettingsWriter.Update();
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		RedirectToCancelUrl();
	}
}
