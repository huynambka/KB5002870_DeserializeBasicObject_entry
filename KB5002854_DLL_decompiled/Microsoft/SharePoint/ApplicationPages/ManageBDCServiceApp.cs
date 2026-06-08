using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageBDCServiceApp : BDCBasePage
{
	protected TextBox TxtBDCServiceAppName;

	protected Label LabelErrorMessage;

	protected ContentDatabaseSection BDCServiceAppDBSection;

	protected IisWebServiceApplicationPoolSection ApplicationPoolSection;

	protected EncodedLiteral PageTitle;

	protected Button BtnOK;

	private string serviceAppId;

	public override string PageToRedirectOnCancel => null;

	protected BDCPageMode PageMode
	{
		get
		{
			if (string.IsNullOrEmpty(ServiceAppId))
			{
				return BDCPageMode.Create;
			}
			return BDCPageMode.Edit;
		}
	}

	protected string ServiceAppId
	{
		get
		{
			if (string.IsNullOrEmpty(serviceAppId))
			{
				serviceAppId = Page.Request["AppId"];
				if (!string.IsNullOrEmpty(serviceAppId))
				{
					serviceAppId = serviceAppId.Trim();
				}
			}
			return serviceAppId;
		}
	}

	private string EncodedServiceAppId => SPHttpUtility.HtmlEncode(ServiceAppId);

	protected override bool AccessibleByDelegatedAdminGroup => false;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void EnsureAdministrationMetadataCatalog()
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.DefaultControlName = BtnOK.UniqueID;
		base.OnLoad(e);
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentUICulture);
		if (context == null)
		{
			ULS.SendTraceTag(962998581u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Invalid scenarioid");
			throw new InvalidOperationException(SPResource.GetString("BDC_NoValidScenarioIdFound", new object[0]));
		}
		if (!Page.IsPostBack)
		{
			BdcService bdcService = GetBdcService();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)bdcService)
			{
				LabelErrorMessage.Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_ServiceNotInstalled", new object[0]));
			}
			else if (PageMode == BDCPageMode.Edit)
			{
				PreparePageForEditMode(context, bdcService);
			}
			else
			{
				BDCServiceAppDBSection.DatabaseName = "BDC_Service_DB_" + Guid.NewGuid().ToString();
			}
		}
	}

	private void PreparePageForEditMode(SPScenarioContext context, BdcService service)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)service)
		{
			throw new ArgumentNullException("service");
		}
		((Literal)(object)PageTitle).Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_EditServiceAppPageTitle", new object[0]));
		Guid guid;
		try
		{
			guid = new Guid(ServiceAppId);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1647522936u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "Bdc Service Application Id {0} is invalid.", new object[1] { ServiceAppId }));
			LabelErrorMessage.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { EncodedServiceAppId }));
			ConfigureAllControls(enabled: false);
			return;
		}
		BdcServiceApplication bdcServiceApplicationById = BDCBasePage.GetBdcServiceApplicationById(guid);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)bdcServiceApplicationById)
		{
			ULS.SendTraceTag(962998582u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "BdcServiceApplication {0} is not found.", new object[1] { ServiceAppId }));
			LabelErrorMessage.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { EncodedServiceAppId }));
			ConfigureAllControls(enabled: false);
			return;
		}
		TxtBDCServiceAppName.Text = ((SPPersistedObject)bdcServiceApplicationById).Name;
		TxtBDCServiceAppName.Enabled = false;
		BdcServiceDatabase database = bdcServiceApplicationById.Database;
		if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
		{
			BDCServiceAppDBSection.DatabaseServer = ((SPDatabase)database).NormalizedDataSource;
			BDCServiceAppDBSection.DatabaseName = ((SPPersistedObject)database).Name;
			if (((SPDatabase)database).Password == null)
			{
				BDCServiceAppDBSection.UseWindowsAuthentication = true;
			}
			else
			{
				BDCServiceAppDBSection.UseWindowsAuthentication = false;
				BDCServiceAppDBSection.DatabaseUserName = ((SPDatabase)database).Username;
			}
			if ((SPPersistedObject)(object)((SPDatabase)database).FailoverServiceInstance != (SPPersistedObject)null)
			{
				BDCServiceAppDBSection.FailoverDatabaseServer = ((SPDatabase)database).FailoverServiceInstance.NormalizedDataSource;
			}
		}
		ApplicationPoolSection.SetSelectedApplicationPool(((SPIisWebServiceApplication)bdcServiceApplicationById).ApplicationPool);
	}

	private void ConfigureAllControls(bool enabled)
	{
		TxtBDCServiceAppName.Enabled = enabled;
		BDCServiceAppDBSection.ReadOnly = !enabled;
		BtnOK.Enabled = enabled;
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		if (!BDCBasePage.ValidateFormDigest() || !Page.IsValid)
		{
			return;
		}
		SPScenarioContext context = SPScenarioContext.GetContext((Page)this, CultureInfo.CurrentUICulture);
		if (context == null)
		{
			ULS.SendTraceTag(962998583u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)20, "Invalid scenarioid");
			throw new InvalidOperationException(SPResource.GetString("BDC_NoValidScenarioIdFound", new object[0]));
		}
		string empty = string.Empty;
		SPLongOperation val = new SPLongOperation((Page)this);
		try
		{
			try
			{
				val.Begin();
				BdcService bdcService = GetBdcService();
				if ((SPPersistedObject)(object)bdcService == (SPPersistedObject)null)
				{
					empty = SPResource.GetString("BDC_ServiceNotInstalled", new object[0]);
				}
				else
				{
					BdcServiceApplication val2 = null;
					if (PageMode == BDCPageMode.Create)
					{
						SPDatabaseParameters val3 = SPDatabaseParameters.CreateParameters(BDCServiceAppDBSection.DatabaseName, BDCServiceAppDBSection.DatabaseServer, BDCServiceAppDBSection.UseWindowsAuthentication ? null : BDCServiceAppDBSection.DatabaseUserName, BDCServiceAppDBSection.UseWindowsAuthentication ? null : BDCServiceAppDBSection.DatabasePassword, BDCServiceAppDBSection.FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
						string text = TxtBDCServiceAppName.Text.Trim();
						val2 = BdcServiceApplication.Create(text, bdcService, val3, true, ApplicationPoolSection.GetOrCreateApplicationPool());
						if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
						{
							empty = SPResource.GetString("BDC_FailedToCreateServiceApplication", new object[0]);
						}
						else
						{
							IAsyncResult asyncResult = ((SPServiceApplication)val2).BeginProvision((AsyncCallback)null, (object)null);
							((SPServiceApplication)val2).EndProvision(asyncResult);
							empty = ProvisionProxyForApplication(text);
						}
					}
					else
					{
						Guid guid = new Guid(ServiceAppId);
						BdcServiceApplication bdcServiceApplicationById = BDCBasePage.GetBdcServiceApplicationById(guid);
						if ((SPPersistedObject)null == (SPPersistedObject)(object)bdcServiceApplicationById)
						{
							ULS.SendTraceTag(962998584u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "BdcServiceApplication {0} is not found.", new object[1] { ServiceAppId }));
							LabelErrorMessage.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppNotFound", new object[0]), new object[1] { EncodedServiceAppId }));
							ConfigureAllControls(enabled: false);
							return;
						}
						bdcServiceApplicationById.Update(BDCServiceAppDBSection.DatabaseServer, BDCServiceAppDBSection.DatabaseName, BDCServiceAppDBSection.UseWindowsAuthentication ? null : BDCServiceAppDBSection.DatabaseUserName, BDCServiceAppDBSection.UseWindowsAuthentication ? null : BDCServiceAppDBSection.DatabasePassword, BDCServiceAppDBSection.FailoverDatabaseServer, ApplicationPoolSection.GetOrCreateApplicationPool());
						IAsyncResult asyncResult2 = ((SPServiceApplication)bdcServiceApplicationById).BeginProvision((AsyncCallback)null, (object)null);
						((SPServiceApplication)bdcServiceApplicationById).EndProvision(asyncResult2);
						empty = ProvisionProxyForApplication(((SPPersistedObject)bdcServiceApplicationById).Name);
					}
				}
			}
			catch (Exception ex)
			{
				empty = ex.Message;
				BDCBasePage.LogException(ex, "ManageBDCServiceApp.OkButton_Click");
			}
			if (string.IsNullOrEmpty(empty))
			{
				empty = ((PageMode != BDCPageMode.Create) ? string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_SucceedToEditServiceApp", new object[0]), new object[1] { TxtBDCServiceAppName.Text.Trim() }) : string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_SucceedToCreateServiceApp", new object[0]), new object[1] { TxtBDCServiceAppName.Text.Trim() }));
			}
			context.PersistDataToSessionState("mode", (object)PageMode);
			context.PersistDataToSessionState("state", (object)empty);
			val.End(context.TransitionToNextPage(false));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string ProvisionProxyForApplication(string serviceApplicationName)
	{
		string result = string.Empty;
		BdcServiceApplicationProxy bdcServiceApplicationProxyByName = GetBdcServiceApplicationProxyByName(serviceApplicationName);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)bdcServiceApplicationProxyByName)
		{
			((SPPersistedObject)bdcServiceApplicationProxyByName).Provision();
		}
		else
		{
			result = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BDC_ServiceAppProxyNotFound", new object[0]), new object[1] { serviceApplicationName });
		}
		return result;
	}
}
