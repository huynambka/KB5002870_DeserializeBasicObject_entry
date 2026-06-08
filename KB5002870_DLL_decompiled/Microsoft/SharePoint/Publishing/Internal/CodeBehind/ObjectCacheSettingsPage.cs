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
public class ObjectCacheSettingsPage : BasePublishingPage
{
	protected TextBox numObjectsTextBox;

	protected CheckBox forceCacheFlushCheckBox;

	protected CheckBox forceFarmCacheFlushCheckBox;

	protected RadioButton contentQueryCacheChangeServer;

	protected RadioButton contentQueryCacheChangeTime;

	protected TextBox numSecondsToCacheTextBox;

	protected TextBox cacheMultiplierTextBox;

	private SiteCacheSettings siteCacheSettings;

	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(SPControl.GetContextSite(HttpContext.Current));
			numObjectsTextBox.Text = siteCacheSettings.ObjectCacheSize.ToString(CultureInfo.InvariantCulture);
			forceCacheFlushCheckBox.Checked = false;
			forceFarmCacheFlushCheckBox.Checked = false;
			cacheMultiplierTextBox.Text = siteCacheSettings.CbqMultiplier.ToString(CultureInfo.InvariantCulture);
			numSecondsToCacheTextBox.Text = siteCacheSettings.CbqTimeToLive.ToString(CultureInfo.InvariantCulture);
			contentQueryCacheChangeServer.Checked = siteCacheSettings.CbqFlushOnSiteChange;
			contentQueryCacheChangeTime.Checked = siteCacheSettings.CbqFlushOnTimeChange;
		}
	}

	private int GetObjectCacheSize()
	{
		if (!int.TryParse(numObjectsTextBox.Text, out var result))
		{
			return -1;
		}
		return result;
	}

	private int GetCBQTimeToLive()
	{
		if (!int.TryParse(numSecondsToCacheTextBox.Text, out var result))
		{
			return 60;
		}
		return result;
	}

	private int GetCBQMultiplier()
	{
		if (!int.TryParse(cacheMultiplierTextBox.Text, out var result))
		{
			return 4;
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
		int objectCacheSize = GetObjectCacheSize();
		if (objectCacheSize > -1)
		{
			siteCacheSettingsWriter.ObjectCacheSize = objectCacheSize;
		}
		if (forceCacheFlushCheckBox.Checked)
		{
			CacheManagerFactory.GetManagerForContextSite().FlushCache(logFlush: true);
		}
		if (forceFarmCacheFlushCheckBox.Checked)
		{
			siteCacheSettingsWriter.SetFarmCacheFlushFlag();
		}
		if (contentQueryCacheChangeServer.Checked)
		{
			siteCacheSettingsWriter.CbqFlushOnSiteChange = true;
			siteCacheSettingsWriter.CbqFlushOnTimeChange = false;
		}
		else
		{
			siteCacheSettingsWriter.CbqFlushOnSiteChange = false;
			siteCacheSettingsWriter.CbqFlushOnTimeChange = true;
			siteCacheSettingsWriter.CbqTimeToLive = GetCBQTimeToLive();
		}
		siteCacheSettingsWriter.CbqMultiplier = GetCBQMultiplier();
		siteCacheSettingsWriter.Update();
		forceCacheFlushCheckBox.Checked = false;
		forceFarmCacheFlushCheckBox.Checked = false;
		RedirectToFinishUrl((SPRedirectFlags)0);
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		RedirectToCancelUrl();
	}
}
