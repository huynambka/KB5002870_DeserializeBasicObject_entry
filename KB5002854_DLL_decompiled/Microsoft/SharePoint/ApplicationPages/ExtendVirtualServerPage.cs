using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ExtendVirtualServerPage : DialogAdminPageBase
{
	protected Label LabelMessage;

	protected ApplicationPoolSection ApplicationPoolSection;

	protected IisWebSiteSection IisWebSiteSection;

	protected ContentDatabaseSection ContentDatabaseSection;

	protected FormattedString WebServiceNotRunningWarning;

	protected ProxySelectionSection ProxySelectionSection;

	protected BrowserCeipSection BrowserCeipSection;

	protected bool IsClaimMode => true;

	protected override bool AccessibleBySharePointAdminGroup => false;

	public override string PageToRedirectOnCancel => "/applications.aspx";

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!base.IsPostBack)
		{
			ApplicationPoolSection.InitializeApplicationPoolName(IisWebSiteSection.IisWebSiteDescription);
			ProxySelectionSection.CurrentApplicationId = Guid.NewGuid();
			ProxySelectionSection.BuildControls(useProxy: false);
			BrowserCeipSection.InitFromNewWebApplication();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		IisWebSiteSection.ZoneDdlEnabled(enabled: false);
		if (!base.IsPostBack)
		{
			ContentDatabaseSection.DatabaseName = base.DefaultContentDatabaseName;
			((Control)(object)WebServiceNotRunningWarning).Visible = !SPWebService.IsContentWebServiceRunning;
		}
		IisWebSiteSection.IsClaimMode = IsClaimMode;
	}

	protected void UseExistingSiteChanged(object sender, EventArgs e)
	{
		if (((CheckBox)(object)IisWebSiteSection.RadCreateNewIisWebSite).Checked)
		{
			SetCreateNewValues();
		}
		else
		{
			SetUseExistingValues();
		}
	}

	protected void SetUseExistingValues()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		((CheckBox)(object)ApplicationPoolSection.RadUseExistingAppPool).Checked = true;
		ApplicationPoolSection.SetValidatorsState();
		ApplicationPoolSection.SetControlsState();
		int num = default(int);
		if (!SPIisWebSite.LookupByServerComment(IisWebSiteSection.IisWebSiteDescription, ref num))
		{
			return;
		}
		SPIisWebSite val = new SPIisWebSite(num);
		try
		{
			SPIisVirtualDirectory rootVirtualDirectory = val.RootVirtualDirectory;
			if (rootVirtualDirectory != null)
			{
				SPIisVirtualDirectory val2 = rootVirtualDirectory;
				try
				{
					ApplicationPoolSection.PopulateApplicationPoolDropDownList(new SPGlobalAdmin(), rootVirtualDirectory.ApplicationPoolId, ApplicationPoolSection.DdlAppPoolIds);
					return;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void SetCreateNewValues()
	{
		((CheckBox)(object)ApplicationPoolSection.RadUseExistingAppPool).Checked = false;
		ApplicationPoolSection.SetControlsState();
		ApplicationPoolSection.SetValidatorsState();
	}

	protected void ConfigureAuthenticationSettings(object sender, EventArgs e)
	{
		IisWebSiteSection.IsClaimMode = true;
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		if (!base.IsValid)
		{
			return;
		}
		string strProposedRedirect = "/_admin/applicationcreated.aspx";
		string text = null;
		SPLongOperation val = new SPLongOperation((Page)this);
		val.Begin();
		SPWebApplication val2 = null;
		val2 = SPWebApplication.CreateDefaultInstance(SPWebService.ContentService, ProxySelectionSection.CurrentApplicationId, ApplicationPoolSection.Name, ApplicationPoolSection.ProcessAccount, IisWebSiteSection.IisWebSiteDescription, IisWebSiteSection.IisWebSiteSecureSocketsLayer, IisWebSiteSection.IisWebSiteHostHeader, IisWebSiteSection.IisWebSitePort, IisWebSiteSection.IisWebSiteAllowAnonymous, IisWebSiteSection.IisWebSitePath, IisWebSiteSection.Uri, IisWebSiteSection.IisWebSiteDisableKerberos, true, ContentDatabaseSection.DatabaseServer, ContentDatabaseSection.DatabaseName, ContentDatabaseSection.DatabaseUserName, ContentDatabaseSection.DatabasePassword, ContentDatabaseSection.SearchServiceInstance, true);
		if (!string.IsNullOrEmpty(ContentDatabaseSection.FailoverDatabaseServer))
		{
			foreach (SPContentDatabase contentDatabase in val2.ContentDatabases)
			{
				if (((SPPersistedObject)contentDatabase).Name == ContentDatabaseSection.DatabaseName)
				{
					((SPDatabase)contentDatabase).AddFailoverServiceInstance(ContentDatabaseSection.FailoverDatabaseServer);
					((SPPersistedObject)contentDatabase).Update();
					break;
				}
			}
		}
		SPServiceApplicationProxyGroupAssociationElement element = new SPServiceApplicationProxyGroupAssociationElement(val2);
		ProxySelectionSection.ApplySelection(element);
		val2.BrowserCEIPEnabled = BrowserCeipSection.Enabled;
		if (IsClaimMode)
		{
			val2.UseClaimsAuthentication = true;
			IisWebSiteSection.ApplyIdentityProviderSettings(val2.IisSettings[IisWebSiteSection.Zone]);
		}
		((SPPersistedObject)val2).Update();
		((SPPersistedObject)val2).Provision();
		if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count > 1)
		{
			SPWebApplicationProvisioningJobDefinition val3 = new SPWebApplicationProvisioningJobDefinition(val2);
			((SPJobDefinition)val3).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
			((SPPersistedObject)val3).Update();
		}
		text = SPHttpUtility.UrlKeyValueEncode("WebApplicationId", ((SPPersistedObject)val2).Id.ToString());
		EndOperation(val, strProposedRedirect, (SPRedirectFlags)17, Context, text);
	}
}
