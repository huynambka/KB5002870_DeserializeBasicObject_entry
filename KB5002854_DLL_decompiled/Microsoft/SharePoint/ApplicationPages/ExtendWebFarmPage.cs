using System;
using System.Collections.ObjectModel;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ExtendWebFarmPage : DialogAdminPageBase
{
	protected Button BtnCreateSite;

	protected WebApplicationSelector Selector;

	protected IisWebSiteSection IisWebSiteSection;

	protected DropDownList DdlZone;

	protected FormattedString WebServiceNotRunningWarning;

	protected override bool AccessibleBySharePointAdminGroup => false;

	public override string PageToRedirectOnCancel => "/applications.aspx";

	protected void OnContextChange(object sender, EventArgs e)
	{
		BtnCreateSite.Enabled = (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;
		TrimZoneOptions();
		IisWebSiteSection iisWebSiteSection = IisWebSiteSection;
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		iisWebSiteSection.ShowAnonymousAccessOption = (SPPersistedObject)null == (SPPersistedObject)(object)((currentItem is SPAdministrationWebApplication) ? currentItem : null);
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		base.OnLoadComplete(e);
		if (!base.IsPostBack)
		{
			TrimZoneOptions();
			((Control)(object)WebServiceNotRunningWarning).Visible = !SPWebService.IsContentWebServiceRunning;
		}
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null)
		{
			IisWebSiteSection.IsClaimMode = currentItem.UseClaimsAuthentication;
		}
	}

	private void TrimZoneOptions()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if (!((SPPersistedObject)(object)currentItem != (SPPersistedObject)null))
		{
			return;
		}
		Collection<SPUrlZone> collection = new Collection<SPUrlZone>();
		foreach (SPUrlZone key in currentItem.IisSettings.Keys)
		{
			collection.Add(key);
		}
		IisWebSiteSection.PopulateZoneDropDownList(collection);
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		if (base.IsValid)
		{
			SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
			SPIisSettings val = currentItem.CreateIisSettingsObject(IisWebSiteSection.IisWebSiteDescription, IisWebSiteSection.IisWebSiteSecureSocketsLayer, IisWebSiteSection.IisWebSiteHostHeader, IisWebSiteSection.IisWebSitePort, IisWebSiteSection.IisWebSiteAllowAnonymous, IisWebSiteSection.IisWebSiteDisableKerberos, IisWebSiteSection.IisWebSitePath, ((SPPersistedObject)currentItem).Farm);
			currentItem.IisSettings.Add(IisWebSiteSection.Zone, val);
			currentItem.AlternateUrls.SetResponseUrl(new SPAlternateUrl(IisWebSiteSection.Uri, IisWebSiteSection.Zone));
			((SPPersistedObject)currentItem.AlternateUrls).Update();
			if (currentItem.UseClaimsAuthentication)
			{
				IisWebSiteSection.ApplyIdentityProviderSettings(val);
			}
			((SPPersistedObject)currentItem).Update();
			((SPPersistedObject)currentItem).Provision();
			if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count > 1)
			{
				SPWebApplicationProvisioningJobDefinition val2 = new SPWebApplicationProvisioningJobDefinition(currentItem);
				((SPJobDefinition)val2).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
				((SPPersistedObject)val2).Update();
			}
			EndOperation();
		}
	}
}
