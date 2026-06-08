using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AdminConfigServices : GlobalAdminPageBase
{
	protected ContentPlaceHolder PlaceHolderPageTitleInTitleArea;

	protected Button BtnOkTop;

	protected Button BtnOkBottom;

	protected Button BtnCancelBottom;

	protected InputFormSection idTitleDescSection;

	protected InputFormSection idServiceSelectionSection;

	protected ManagedAccountPicker mapAccountPicker;

	protected TextBox txtUserName;

	protected InputFormRequiredFieldValidator ReqValTxtUsername;

	protected PasswordTextBox txtPassword;

	protected InputFormRequiredFieldValidator ReqValPassword;

	protected CustomValidator ValUserLogon;

	protected CheckBoxList cblServiceApplications;

	protected CheckBoxList cblServices;

	protected RadioButton RadUseExistingManagedAccount;

	protected RadioButton RadCreateNewManagedAccount;

	private SPManagedAccount ServiceAccount;

	public override string PageToRedirectOnCancel => string.Empty;

	protected override bool AccessibleBySharePointAdminGroup => false;

	protected override void OnLoad(EventArgs e)
	{
		SPIisWebServiceApplicationPool defaultIisWebServiceApplicationPool = SPServiceProvisioningContext.DefaultIisWebServiceApplicationPool;
		if ((SPPersistedObject)(object)defaultIisWebServiceApplicationPool != (SPPersistedObject)null)
		{
			SPManagedAccount managedAccount = defaultIisWebServiceApplicationPool.ProcessAccount.ManagedAccount;
			if ((SPPersistedObject)(object)managedAccount != (SPPersistedObject)null)
			{
				RadUseExistingManagedAccount.Enabled = false;
				RadCreateNewManagedAccount.Enabled = false;
				RadCreateNewManagedAccount.Checked = false;
				RadUseExistingManagedAccount.Checked = true;
				txtUserName.Enabled = false;
				((WebControl)(object)txtPassword).Enabled = false;
				((WebControl)(object)ReqValTxtUsername).Enabled = false;
				((WebControl)(object)ReqValPassword).Enabled = false;
				((ListControl)(object)mapAccountPicker).SelectedValue = managedAccount.Username;
				if (idTitleDescSection != null)
				{
					idTitleDescSection.Description = AdminUtil.GetResource("farmconfigurationwizard_services_accountdescription") + "<br /><br />" + AdminUtil.GetResource("farmconfigurationwizard_services_accountdescriptionapppoolexists");
				}
			}
		}
		base.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		base.OnLoad(e);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		AdminConfigIntro.ensureNoExistingTimerJob(AdminUtil.GetResource("farmconfigurationwizard_timerjobexists"));
		InitializeServiceApplicationsList();
		InitializeServicesList();
		if (Page.IsPostBack)
		{
			return;
		}
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		if (context != null)
		{
			Control master = Page.Master;
			Control control = master.FindControl("PlaceHolderPageTitleInTitleArea");
			if (control.Controls.Count > 1 && control.Controls[1] is Literal)
			{
				Literal literal = control.Controls[1] as Literal;
				literal.Text = context.ScenarioTitle;
			}
		}
		BtnOkTop.Text = SPResource.GetString("ButtonTextScenarioNext", new object[0]);
		BtnOkBottom.Text = SPResource.GetString("ButtonTextScenarioNext", new object[0]);
	}

	protected void BtnOk_Click(object sender, EventArgs args)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		if (!base.IsValid)
		{
			return;
		}
		bool flag = false;
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		if (RadUseExistingManagedAccount.Checked)
		{
			ServiceAccount = mapAccountPicker.ManagedAccount;
		}
		if ((SPPersistedObject)(object)ServiceAccount == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ServiceAccount");
		}
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			val.Begin();
			bool flag2 = EnsureDefaultPort80WebApplication(ServiceAccount);
			ApplyServiceApplicationsListSelection(arrayList, arrayList2);
			ApplyServicesListSelection(arrayList2);
			SPAdminConfigData configData = SPAdminConfigUtil.GetConfigData((Page)this);
			foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances)
			{
				SPServer server = item.Server;
				SPTimerService timerService = SPFarm.Local.TimerService;
				SPAdminConfigServicesJob val2 = new SPAdminConfigServicesJob("Farm Configuration Wizard", (SPService)(object)timerService, server, (SPJobLockType)0);
				SPOneTimeSchedule schedule = new SPOneTimeSchedule(DateTime.Now);
				((SPJobDefinition)val2).Schedule = (SPSchedule)(object)schedule;
				string name = "Farm Configuration Wizard (" + ((SPPersistedObject)server).Name + ")";
				((SPPersistedObject)val2).Name = name;
				val2.ServiceApplications = arrayList;
				val2.ServiceInstances = arrayList2;
				val2.ServiceAccount = ServiceAccount;
				val2.ResultObectId = ((SPPersistedObject)configData).Id;
				if (((SPPersistedObject)SPServer.Local).Id == ((SPPersistedObject)server).Id && !flag)
				{
					val2.bProvisionServiceApplications = true;
					flag = true;
					configData.JobId = ((SPPersistedObject)val2).Id;
					((SPPersistedObject)configData).Update();
				}
				((SPPersistedObject)val2).Update();
			}
			TransitionToNextPage(val, flag2 ? 10000 : 0);
			val.Dispose();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs args)
	{
		SPScenarioContext val = null;
		try
		{
			val = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentCulture);
		}
		catch (SPException)
		{
		}
		if (val != null)
		{
			val.TransitionToCancelPage(true);
		}
		else
		{
			SPUtility.Redirect("/configurationwizards.aspx", (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private bool EnsureDefaultPort80WebApplication(SPManagedAccount serviceAccount)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		SPWebApplication val = null;
		SPWebService contentService = SPWebService.ContentService;
		if ((SPPersistedObject)(object)contentService != (SPPersistedObject)null)
		{
			foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
			{
				Uri responseUri = item.GetResponseUri((SPUrlZone)0);
				if (responseUri != null && responseUri.Port == 80)
				{
					val = item;
					return false;
				}
			}
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			SPWebApplicationBuilder val2 = new SPWebApplicationBuilder(SPFarm.Local);
			val2.Port = 80;
			val2.DatabaseName = base.DefaultContentDatabaseName;
			val2.ManagedAccount = serviceAccount;
			val2.UseNTLMExclusively = true;
			val2.RootDirectory = new DirectoryInfo(SPAdministrationServiceUtilities.VdirPath + val2.HostHeader + val2.Port);
			string serverComment = (val2.ApplicationPoolId = string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[2] { val2.HostHeader, val2.Port }));
			val2.ServerComment = serverComment;
			val = val2.Create();
			val.UseClaimsAuthentication = true;
			((SPPersistedObject)val).Update();
			val.ProvisionGlobally();
		}
		SPFarmConfigurationWizardSettings.Local.DefaultWebApplication = val;
		return true;
	}

	private void TransitionToNextPage(SPLongOperation longOperation, int delay)
	{
		string text = SPAdminConfigUtil.TransitionToNextPage((Page)this, false);
		if (delay > 0)
		{
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
			string text3 = string.Format(CultureInfo.InvariantCulture, "setTimeout('window.location.replace(\"{0}\")', {1});", new object[2] { text2, delay });
			longOperation.EndScript(text3);
		}
		else
		{
			longOperation.End(text);
		}
	}

	protected void ValidateUserLogon(object sender, ServerValidateEventArgs e)
	{
		if (!RadCreateNewManagedAccount.Checked)
		{
			((WebControl)(object)ReqValTxtUsername).Enabled = false;
			((WebControl)(object)ReqValPassword).Enabled = false;
			return;
		}
		((WebControl)(object)ReqValTxtUsername).Enabled = true;
		((WebControl)(object)ReqValPassword).Enabled = true;
		bool isValid = true;
		string text = txtUserName.Text.Trim();
		int userAccountControl;
		try
		{
			SecurityContext val = SecurityContext.RevertToSelf();
			try
			{
				userAccountControl = SPManagedAccount.GetUserAccountControl(text);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (IdentityNotMappedException)
		{
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountNotFound", new object[1] { text }));
			e.IsValid = false;
			return;
		}
		if ((2uL & (ulong)userAccountControl) != 0)
		{
			isValid = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountDisabled", new object[1] { text }));
		}
		else if ((0x800000uL & (ulong)userAccountControl) != 0)
		{
			isValid = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountPasswordExpired", new object[1] { text }));
		}
		else if (!AdminUtil.IsValidUserLogon(text, txtPassword.SecurePassword))
		{
			isValid = false;
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("PasswordIncorrect", new object[1] { text }));
		}
		else if (RadCreateNewManagedAccount.Checked)
		{
			ServiceAccount = CreateManagedAccount(out var alreadyExists);
			if (alreadyExists)
			{
				isValid = false;
				ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountAlreadyRegistered", new object[1] { ServiceAccount.Username }));
			}
		}
		e.IsValid = isValid;
	}

	private SPManagedAccount CreateManagedAccount(out bool alreadyExists)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		string text = txtUserName.Text.Trim();
		SPManagedAccount val = null;
		SPFarm local = SPFarm.Local;
		SPFarmManagedAccountCollection val2 = new SPFarmManagedAccountCollection(local);
		val = val2.FindOrCreateAccount(text, ref alreadyExists);
		if (alreadyExists)
		{
			ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode("AccountAlreadyRegistered");
		}
		else
		{
			val.SetPassword(txtPassword.SecurePassword);
			((SPPersistedObject)val).Update();
		}
		return val;
	}

	private void InitializeServiceApplicationsList()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		List<ListItem> list = new List<ListItem>();
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			try
			{
				if (!(item is IServiceAdministration))
				{
					continue;
				}
				IServiceAdministration val = (IServiceAdministration)item;
				Type[] applicationTypes = val.GetApplicationTypes();
				Type[] array = applicationTypes;
				foreach (Type type in array)
				{
					if (!(type != null))
					{
						continue;
					}
					try
					{
						SPCreateApplicationOptions createApplicationOptions = val.GetCreateApplicationOptions(type);
						if ((int)createApplicationOptions == 0)
						{
							continue;
						}
						SPPersistedTypeDescription applicationTypeDescription = val.GetApplicationTypeDescription(type);
						ListItem listItem = new ListItem();
						listItem.Text = "<span style=\"display: inline-block; width: 315px; vertical-align: top; margin:0.5Ex; \"><strong>" + applicationTypeDescription.Name + "</strong><br />" + applicationTypeDescription.Description + "</span>";
						listItem.Value = applicationTypeDescription.Name;
						listItem.Selected = (int)createApplicationOptions == 1;
						foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)item.Applications)
						{
							if (((object)item2).GetType() == type)
							{
								listItem.Selected = true;
								listItem.Enabled = false;
								break;
							}
						}
						list.Add(listItem);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(1630888826u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Farm Configuration Wizard: Failure occurred while preparing to provision service application: {0}", new object[1] { type.ToString() });
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(1630889008u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex2, "Farm Configuration Wizard: Failure occurred while preparing to provision service application: {0}", new object[1] { ((object)item).ToString() });
			}
		}
		list.Sort(new ListItemComparer());
		foreach (ListItem item3 in list)
		{
			cblServiceApplications.Items.Add(item3);
		}
	}

	private void ApplyServiceApplicationsListSelection(ArrayList serviceAppsToEnable, ArrayList serviceInstancesToEnable)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			try
			{
				if (!(item is IServiceAdministration))
				{
					continue;
				}
				IServiceAdministration val = (IServiceAdministration)item;
				Type[] applicationTypes = val.GetApplicationTypes();
				Type[] array = applicationTypes;
				foreach (Type type in array)
				{
					if (!(type != null))
					{
						continue;
					}
					try
					{
						SPPersistedTypeDescription applicationTypeDescription = val.GetApplicationTypeDescription(type);
						ListItem listItem = cblServiceApplications.Items.FindByValue(applicationTypeDescription.Name);
						if (listItem == null || !listItem.Enabled || !listItem.Selected)
						{
							continue;
						}
						serviceAppsToEnable.Add(type);
						if (SPServerRoleManager.IsMinRoleFeatureEnabled())
						{
							continue;
						}
						foreach (SPServiceInstance item2 in (SPPersistedObjectCollection<SPServiceInstance>)(object)item.Instances)
						{
							Type type2 = ((object)item2).GetType();
							if (!serviceInstancesToEnable.Contains(type2))
							{
								serviceInstancesToEnable.Add(type2);
							}
						}
					}
					catch
					{
						throw;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(8185558u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Farm Configuration Wizard: error occurred while getting user selected service applications", new object[0]);
			}
		}
	}

	private void InitializeServicesList()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			((Control)(object)idServiceSelectionSection).Visible = false;
			return;
		}
		List<ListItem> list = new List<ListItem>();
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			try
			{
				if (!SPServerRoleManager.DoesServiceSupportServiceApplications(item) && (int)((SPPersistedObject)item).Status == 0 && !item.Required && !item.Hidden && !item.SystemService)
				{
					ListItem listItem = new ListItem();
					string text = (string.IsNullOrEmpty(item.Description) ? string.Empty : ("<br />" + item.Description));
					listItem.Text = "<span style=\"display: inline-block; width: 315px; vertical-align: top; margin:0.5Ex; \"><strong>" + ((SPPersistedObject)item).TypeName + "</strong>" + text + "</span>";
					listItem.Value = ((SPPersistedObject)item).TypeName;
					listItem.Selected = item.AutoProvision;
					listItem.Enabled = !item.AutoProvision;
					list.Add(listItem);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(8185559u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, ex, "Farm Configuration Wizard: Failure occurred while preparing to provision service: {0}", new object[1] { ((object)item).ToString() });
			}
		}
		list.Sort(new ListItemComparer());
		foreach (ListItem item2 in list)
		{
			cblServices.Items.Add(item2);
		}
	}

	private void ApplyServicesListSelection(ArrayList servicesInstancesToHandle)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			return;
		}
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			if (SPServerRoleManager.DoesServiceSupportServiceApplications(item) || (int)((SPPersistedObject)item).Status != 0)
			{
				continue;
			}
			ListItem listItem = cblServices.Items.FindByValue(((SPPersistedObject)item).TypeName);
			if (listItem == null || !listItem.Enabled)
			{
				continue;
			}
			item.AutoProvision = listItem.Selected;
			((SPPersistedObject)item).Update();
			foreach (SPServiceInstance item2 in (SPPersistedObjectCollection<SPServiceInstance>)(object)item.Instances)
			{
				Type type = ((object)item2).GetType();
				if (!servicesInstancesToHandle.Contains(type))
				{
					servicesInstancesToHandle.Add(type);
				}
			}
		}
	}

	public static string TimerJobExists(string id)
	{
		Guid guid = new Guid(id);
		SPSite site = SPContext.Current.Site;
		try
		{
			SPAdminConfigServicesJob value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)site.WebApplication.JobDefinitions).GetValue<SPAdminConfigServicesJob>(guid);
			return id + ": " + ((SPPersistedObject)(object)value != (SPPersistedObject)null);
		}
		finally
		{
			((IDisposable)site)?.Dispose();
		}
	}
}
