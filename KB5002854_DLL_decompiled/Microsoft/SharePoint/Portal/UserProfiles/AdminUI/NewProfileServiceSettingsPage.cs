using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class NewProfileServiceSettingsPage : Page
{
	private const string kNoHtmlFieldsGuid = "noguid";

	protected ContentDatabaseSection dbSection_Profile;

	protected ContentDatabaseSection dbSection_Synchronization;

	protected ContentDatabaseSection dbSection_SocialTagging;

	protected IisWebServiceApplicationPoolSection appPoolSection;

	protected InputFormTextBox txtBoxServiceName;

	protected InputFormTextBox txtBoxMySiteLocation;

	protected InputFormCustomValidator vdtPersonalSite;

	protected InputFormTextBox txtBoxMySiteManagedPath;

	protected InputFormRadioButton rbtn_UserName_NoResolve;

	protected InputFormRadioButton rbtn_UserName_Resolve;

	protected InputFormRadioButton rbtn_DomainAndUserName;

	protected InputFormSection mysiteLocationSection;

	protected InputFormSection mysiteManagedPathSection;

	protected InputFormSection mysiteNameFormatSection;

	protected InputFormSection proxyGroupSection;

	protected DropDownList defaultProxyGroupDropDown;

	private SPSite m_siteMySiteHost;

	private int m_nMySiteNameFormat;

	protected SPServiceInstanceDependencyCollection m_serviceInstanceCollection;

	private SPDatabaseParameters m_profileDatabaseParameters;

	private SPDatabaseParameters m_synchronizationDatabaseParameters;

	private SPDatabaseParameters m_socialDatabaseParameters;

	protected InputFormRadioButton rbtn_YammerSwitch_On;

	protected InputFormRadioButton rbtn_YammerSwitch_Off;

	private string serviceAppId;

	protected Label LabelErrorMessage;

	internal UserProfileApplication m_UserProfileApplication;

	protected StringValue PageTitle1;

	protected StringValue PageHeader1;

	private PageEditMode PageMode
	{
		get
		{
			if (string.IsNullOrEmpty(ServiceAppId))
			{
				return PageEditMode.Create;
			}
			return PageEditMode.Edit;
		}
	}

	protected string ServiceAppId
	{
		get
		{
			if (string.IsNullOrEmpty(serviceAppId))
			{
				serviceAppId = Page.Request["ApplicationID"];
				if (!string.IsNullOrEmpty(serviceAppId))
				{
					serviceAppId = serviceAppId.Trim();
				}
			}
			return serviceAppId;
		}
	}

	internal UserProfileApplication CurrentUserProfileServiceApplication
	{
		get
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_UserProfileApplication)
			{
				Microsoft.Office.Server.Administration.UserProfileService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
				Guid guid = new Guid(ServiceAppId);
				foreach (UserProfileApplication item in (SPPersistedObjectCollection<UserProfileApplication>)(object)value.Applications)
				{
					if (guid == ((SPPersistedObject)item).Id)
					{
						m_UserProfileApplication = item;
						break;
					}
				}
			}
			return m_UserProfileApplication;
		}
	}

	internal Guid CurrentUserProfileServiceApplicationPartitionId
	{
		get
		{
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(CurrentUserProfileServiceApplication);
			Guid subscriptionID = SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId);
			Guid rawPartitionID = proxy.GetRawPartitionID(subscriptionID);
			SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)CurrentUserProfileServiceApplication);
			if (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions && SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				return rawPartitionID;
			}
			return SPServiceApplicationUtilities.ResolvePartitionId((SPServiceApplication)(object)CurrentUserProfileServiceApplication, rawPartitionID);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		base.OnInit(e);
		rbtn_UserName_NoResolve.Checked = true;
		rbtn_YammerSwitch_Off.Checked = true;
		rbtn_YammerSwitch_On.Checked = false;
		if (PageMode == PageEditMode.Edit && (SPPersistedObject)(object)CurrentUserProfileServiceApplication != (SPPersistedObject)null && CurrentUserProfileServiceApplication.YammerEnabled)
		{
			rbtn_YammerSwitch_Off.Checked = false;
			rbtn_YammerSwitch_On.Checked = true;
		}
		((DialogMaster)Page.Master).OkButton.Click += OnOkButtonClick;
	}

	protected void OnOkButtonClick(object sender, EventArgs e)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		string text = txtBoxMySiteLocation.Text;
		if (!string.IsNullOrEmpty(text))
		{
			if (rbtn_UserName_NoResolve.Checked)
			{
				m_nMySiteNameFormat = 1;
			}
			else if (rbtn_UserName_Resolve.Checked)
			{
				m_nMySiteNameFormat = 2;
			}
			else
			{
				if (!rbtn_DomainAndUserName.Checked)
				{
					throw new Exception(StringResourceManager.GetString((LocStringId)7293));
				}
				m_nMySiteNameFormat = 3;
			}
			if (m_nMySiteNameFormat < 1 || m_nMySiteNameFormat > 3)
			{
				throw new Exception(StringResourceManager.GetString((LocStringId)7294));
			}
		}
		Validate();
		if (base.IsValid)
		{
			((DialogMaster)Page.Master).OkButton.Visible = false;
			if (PageMode == PageEditMode.Create)
			{
				DoCreateApplication();
			}
			else
			{
				UpdateApplication();
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (PageMode == PageEditMode.Edit)
		{
			PageTitle1.LocId = (LocStringId)1879;
			PageHeader1.LocId = (LocStringId)1880;
		}
		if (!Page.IsPostBack)
		{
			InitializeUIControls();
		}
	}

	private void InitializeUIControls()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ShowHideDefaultProxyGroupDropDown();
		if (PageMode == PageEditMode.Create)
		{
			((DialogMaster)Page.Master).OkButton.Text = StringResourceManager.GetString((LocStringId)1883);
			dbSection_Profile.DatabaseName = "Profile DB";
			dbSection_Profile.Description = StringResourceManager.GetString((LocStringId)1889);
			dbSection_Synchronization.DatabaseName = "Sync_" + Guid.NewGuid().ToString() + " DB";
			dbSection_Synchronization.Description = StringResourceManager.GetString((LocStringId)1890);
			dbSection_Synchronization.DisplayMode = (ContentDatabaseSectionMode)1;
			dbSection_SocialTagging.DatabaseName = "Social DB";
			dbSection_SocialTagging.Description = StringResourceManager.GetString((LocStringId)1891);
			txtBoxMySiteManagedPath.Text = StringResourceManager.GetString((LocStringId)1892);
			return;
		}
		UserProfileApplication currentUserProfileServiceApplication = CurrentUserProfileServiceApplication;
		txtBoxServiceName.Text = ((SPPersistedObject)currentUserProfileServiceApplication).Name;
		appPoolSection.SetSelectedApplicationPool(((SPIisWebServiceApplication)currentUserProfileServiceApplication).ApplicationPool);
		dbSection_Profile.ConnectionString = ((SPDatabase)currentUserProfileServiceApplication.ProfileDatabase).DatabaseConnectionString;
		dbSection_Profile.FailoverDatabaseServer = (((SPPersistedObject)(object)((SPDatabase)currentUserProfileServiceApplication.ProfileDatabase).FailoverServer != (SPPersistedObject)null) ? ((SPPersistedObject)((SPDatabase)currentUserProfileServiceApplication.ProfileDatabase).FailoverServer).Name : string.Empty);
		dbSection_Profile.DisplayMode = (ContentDatabaseSectionMode)2;
		dbSection_Synchronization.ConnectionString = ((SPDatabase)currentUserProfileServiceApplication.SynchronizationDatabase).DatabaseConnectionString;
		dbSection_Synchronization.FailoverDatabaseServer = (((SPPersistedObject)(object)((SPDatabase)currentUserProfileServiceApplication.SynchronizationDatabase).FailoverServer != (SPPersistedObject)null) ? ((SPPersistedObject)((SPDatabase)currentUserProfileServiceApplication.SynchronizationDatabase).FailoverServer).Name : string.Empty);
		dbSection_Synchronization.DisplayMode = (ContentDatabaseSectionMode)2;
		dbSection_SocialTagging.ConnectionString = ((SPDatabase)currentUserProfileServiceApplication.SocialDatabase).DatabaseConnectionString;
		dbSection_SocialTagging.FailoverDatabaseServer = (((SPPersistedObject)(object)((SPDatabase)currentUserProfileServiceApplication.SocialDatabase).FailoverServer != (SPPersistedObject)null) ? ((SPPersistedObject)((SPDatabase)currentUserProfileServiceApplication.SocialDatabase).FailoverServer).Name : string.Empty);
		dbSection_SocialTagging.DisplayMode = (ContentDatabaseSectionMode)2;
		((Control)(object)proxyGroupSection).Visible = false;
		SPPartitionOptions partitionOptions = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)CurrentUserProfileServiceApplication);
		if (partitionOptions == SPPartitionOptions.UniquePartitionPerSubscription)
		{
			((Control)(object)mysiteLocationSection).Visible = false;
			((Control)(object)mysiteManagedPathSection).Visible = false;
			((Control)(object)mysiteNameFormatSection).Visible = false;
			return;
		}
		try
		{
			txtBoxMySiteLocation.Text = currentUserProfileServiceApplication.GetMySitePortalUrl((SPUrlZone)0);
			txtBoxMySiteLocation.Enabled = false;
			PersonalSiteConfiguration personalSiteConfiguration = new PersonalSiteConfiguration(currentUserProfileServiceApplication, CurrentUserProfileServiceApplicationPartitionId);
			txtBoxMySiteManagedPath.Text = personalSiteConfiguration.PersonalSiteInclusion;
			txtBoxMySiteManagedPath.Enabled = false;
			rbtn_UserName_NoResolve.Checked = personalSiteConfiguration.PersonalSiteFormat == SiteNameFormat.Username_CollisionError;
			rbtn_DomainAndUserName.Enabled = false;
			rbtn_UserName_Resolve.Checked = personalSiteConfiguration.PersonalSiteFormat == SiteNameFormat.Username_CollisionDomain;
			rbtn_UserName_NoResolve.Enabled = false;
			rbtn_DomainAndUserName.Checked = personalSiteConfiguration.PersonalSiteFormat == SiteNameFormat.Domain_Username;
			rbtn_UserName_Resolve.Enabled = false;
		}
		catch (Exception)
		{
			((Control)(object)mysiteLocationSection).Visible = false;
			((Control)(object)mysiteManagedPathSection).Visible = false;
			((Control)(object)mysiteNameFormatSection).Visible = false;
		}
	}

	protected void ValidateProfileDatabase(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		m_profileDatabaseParameters = SPDatabaseParameters.CreateParameters(dbSection_Profile.DatabaseName, dbSection_Profile.DatabaseServer, dbSection_Profile.UseWindowsAuthentication ? null : dbSection_Profile.DatabaseUserName, dbSection_Profile.UseWindowsAuthentication ? null : dbSection_Profile.DatabasePassword, dbSection_Profile.FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		if (PageMode == PageEditMode.Create)
		{
			m_profileDatabaseParameters.Validate((SPDatabaseValidation)0);
		}
		else if (DatabaseCredentialsChanged(m_profileDatabaseParameters, (SPDatabase)(object)CurrentUserProfileServiceApplication.ProfileDatabase))
		{
			m_profileDatabaseParameters.Validate((SPDatabaseValidation)2);
		}
		else
		{
			m_profileDatabaseParameters = null;
		}
	}

	protected void ValidateSynchronizationDatabase(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		ContentDatabaseSection val = (ContentDatabaseSection)((sender is ContentDatabaseSection) ? sender : null);
		if (string.IsNullOrEmpty(dbSection_Synchronization.DatabaseName) || dbSection_Synchronization.DatabaseName.CompareTo(Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(dbSection_Synchronization.DatabaseName))) != 0)
		{
			e.IsValid = false;
			val.DatabaseErrorMessage = StringResourceManager.GetString((LocStringId)4651);
			return;
		}
		m_synchronizationDatabaseParameters = SPDatabaseParameters.CreateParameters(dbSection_Synchronization.DatabaseName, dbSection_Synchronization.DatabaseServer, dbSection_Synchronization.UseWindowsAuthentication ? null : dbSection_Synchronization.DatabaseUserName, dbSection_Synchronization.UseWindowsAuthentication ? null : dbSection_Synchronization.DatabasePassword, dbSection_Synchronization.FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		if (PageMode == PageEditMode.Create)
		{
			m_synchronizationDatabaseParameters.Validate((SPDatabaseValidation)0);
			string databaseName = dbSection_Profile.DatabaseName;
			string databaseName2 = dbSection_Synchronization.DatabaseName;
			if (databaseName.Equals(databaseName2, StringComparison.OrdinalIgnoreCase))
			{
				e.IsValid = false;
				val.DatabaseErrorMessage = StringResourceManager.GetString((LocStringId)1888);
			}
			else
			{
				e.IsValid = true;
			}
		}
		else if (DatabaseCredentialsChanged(m_synchronizationDatabaseParameters, (SPDatabase)(object)CurrentUserProfileServiceApplication.SynchronizationDatabase))
		{
			m_synchronizationDatabaseParameters.Validate((SPDatabaseValidation)2);
		}
		else
		{
			m_synchronizationDatabaseParameters = null;
		}
	}

	protected void ValidateSocialTaggingDatabase(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		m_socialDatabaseParameters = SPDatabaseParameters.CreateParameters(dbSection_SocialTagging.DatabaseName, dbSection_SocialTagging.DatabaseServer, dbSection_SocialTagging.UseWindowsAuthentication ? null : dbSection_SocialTagging.DatabaseUserName, dbSection_SocialTagging.UseWindowsAuthentication ? null : dbSection_SocialTagging.DatabasePassword, dbSection_SocialTagging.FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		if (PageMode == PageEditMode.Create)
		{
			m_socialDatabaseParameters.Validate((SPDatabaseValidation)0);
			string databaseName = dbSection_Profile.DatabaseName;
			string databaseName2 = dbSection_Synchronization.DatabaseName;
			string databaseName3 = dbSection_SocialTagging.DatabaseName;
			if (databaseName.Equals(databaseName3, StringComparison.OrdinalIgnoreCase) || databaseName2.Equals(databaseName3, StringComparison.OrdinalIgnoreCase))
			{
				e.IsValid = false;
				ContentDatabaseSection val = (ContentDatabaseSection)((sender is ContentDatabaseSection) ? sender : null);
				val.DatabaseErrorMessage = StringResourceManager.GetString((LocStringId)1888);
			}
			else
			{
				e.IsValid = true;
			}
		}
		else if (DatabaseCredentialsChanged(m_socialDatabaseParameters, (SPDatabase)(object)CurrentUserProfileServiceApplication.SocialDatabase))
		{
			m_socialDatabaseParameters.Validate((SPDatabaseValidation)2);
		}
		else
		{
			m_socialDatabaseParameters = null;
		}
	}

	private static bool DatabaseCredentialsChanged(SPDatabaseParameters parameters, SPDatabase database)
	{
		if (!(parameters.Username != database.Username))
		{
			if (parameters.Username != null && !string.IsNullOrEmpty(parameters.Password))
			{
				return parameters.Password != database.Password;
			}
			return false;
		}
		return true;
	}

	private void ShowHideDefaultProxyGroupDropDown()
	{
		defaultProxyGroupDropDown.Enabled = false;
		SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
		IEnumerator enumerator = val.Proxies.GetEnumerator();
		if (enumerator.Current == null)
		{
			defaultProxyGroupDropDown.Enabled = true;
			defaultProxyGroupDropDown.SelectedIndex = 0;
		}
	}

	protected void DoCreateApplication()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		Microsoft.Office.Server.Administration.UserProfileService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.LeadingHTML = StringResourceManager.GetString((LocStringId)1881);
			val.Begin();
			string text = txtBoxServiceName.Text;
			SPIisWebServiceApplicationPool orCreateApplicationPool = appPoolSection.GetOrCreateApplicationPool();
			UserProfileApplication userProfileApplication = UserProfileApplication.Create(text, value, orCreateApplicationPool, m_profileDatabaseParameters, m_synchronizationDatabaseParameters, m_socialDatabaseParameters, SPPartitionOptions.UnPartitioned, null);
			UpdateYammerSwitch(userProfileApplication);
			((SPPersistedObject)userProfileApplication).Update();
			((SPPersistedObject)userProfileApplication).Provision();
			SetupMySite(userProfileApplication);
			UserProfileApplicationProxy userProfileApplicationProxy = (UserProfileApplicationProxy)(object)value.CreateProxy(text, (SPServiceApplication)(object)userProfileApplication, null);
			((SPPersistedObject)userProfileApplicationProxy).Update();
			if (defaultProxyGroupDropDown.Enabled && defaultProxyGroupDropDown.SelectedIndex == 0)
			{
				SPServiceApplicationProxyGroup val2 = SPServiceApplicationProxyGroup.Default;
				val2.Add((SPServiceApplicationProxy)(object)userProfileApplicationProxy);
				((SPPersistedObject)val2).Update();
			}
			((SPPersistedObject)userProfileApplicationProxy).Provision();
			string text2 = context.TransitionToNextPage(false);
			val.End(text2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void UpdateApplication()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.LeadingHTML = StringResourceManager.GetString((LocStringId)1882);
			val.Begin();
			string text = txtBoxServiceName.Text;
			SPIisWebServiceApplicationPool orCreateApplicationPool = appPoolSection.GetOrCreateApplicationPool();
			UserProfileApplication currentUserProfileServiceApplication = CurrentUserProfileServiceApplication;
			currentUserProfileServiceApplication.Update(text, orCreateApplicationPool, string.Empty, m_profileDatabaseParameters, m_synchronizationDatabaseParameters, m_socialDatabaseParameters);
			if (UpdateYammerSwitch(CurrentUserProfileServiceApplication))
			{
				((SPPersistedObject)CurrentUserProfileServiceApplication).Update();
				if ((SPPersistedObject)(object)UserProfileServiceProxy.ServiceProxy != (SPPersistedObject)null)
				{
					foreach (UserProfileApplicationProxy item in (SPPersistedObjectCollection<UserProfileApplicationProxy>)(object)UserProfileServiceProxy.ServiceProxy.ApplicationProxies)
					{
						if ((SPPersistedObject)(object)item != (SPPersistedObject)null && ((SPPersistedObject)item).Id == ((SPPersistedObject)CurrentUserProfileServiceApplication).Id)
						{
							item.ClearCachedProfileProperties();
						}
					}
				}
			}
			string text2 = context.TransitionToNextPage(false) + "&EditPage=true";
			val.End(text2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool UpdateYammerSwitch(UserProfileApplication upa)
	{
		bool result = false;
		if ((SPPersistedObject)(object)upa != (SPPersistedObject)null)
		{
			if (rbtn_YammerSwitch_On.Checked && !upa.YammerEnabled)
			{
				upa.YammerEnabled = true;
				result = true;
			}
			else if (rbtn_YammerSwitch_Off.Checked && upa.YammerEnabled)
			{
				upa.YammerEnabled = false;
				result = true;
			}
		}
		return result;
	}

	private void SetupMySite(UserProfileApplication userProfileApplication)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (!((SPPersistedObject)null == (SPPersistedObject)(object)userProfileApplication) && !string.IsNullOrEmpty(txtBoxMySiteLocation.Text))
		{
			string text = txtBoxMySiteManagedPath.Text;
			m_siteMySiteHost = new SPSite(txtBoxMySiteLocation.Text);
			userProfileApplication.SetMySiteHost(m_siteMySiteHost, text, (SiteNameFormat)m_nMySiteNameFormat);
			((SPPersistedObject)userProfileApplication).Update();
		}
	}

	private void FillListOfAvailableMachineInstances()
	{
		Microsoft.Office.Server.Administration.UserProfileService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			m_serviceInstanceCollection = ((SPService)value).Instances;
		}
	}

	protected void ValidateMySiteHostURL(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (PageMode == PageEditMode.Create && !string.IsNullOrEmpty(txtBoxMySiteLocation.Text))
		{
			args.IsValid = SPSite.Exists(new Uri(txtBoxMySiteLocation.Text));
		}
	}
}
