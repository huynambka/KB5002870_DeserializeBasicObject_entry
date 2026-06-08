using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class CreateSSSApplication : GlobalAdminPageBase
{
	protected TextBox TextBoxSSSAppName;

	protected TextBox TextBoxAuditLogDays;

	protected CheckBox CheckBoxEnableAudit;

	protected PageLevelError pageLevelError;

	protected ContentDatabaseSection SSSvcDBSection;

	protected EncodedLiteral pageTitle;

	protected IisWebServiceApplicationPoolSection ApplicationPoolSection;

	protected InputFormRequiredFieldValidator ReqValAuditLogDays;

	protected Button OkButton;

	private string serviceAppId;

	public override string PageToRedirectOnCancel => "/Applications.aspx";

	protected AdminMode PageMode
	{
		get
		{
			if (string.IsNullOrEmpty(ServiceAppId))
			{
				return AdminMode.Create;
			}
			return AdminMode.Edit;
		}
	}

	protected string ServiceAppId
	{
		get
		{
			if (string.IsNullOrEmpty(serviceAppId))
			{
				serviceAppId = ((Control)(object)this).Page.Request["AppId"];
				if (!string.IsNullOrEmpty(serviceAppId))
				{
					serviceAppId = serviceAppId.Trim();
				}
			}
			return serviceAppId;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context == null)
		{
			SSSAdminHelper.ScenarioIdErrorHandler(this, "OnLoad");
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string errorMessage = string.Empty;
			SecureStoreService val = SSSAdminHelper.CheckSecureStoreServiceContext(out errorMessage);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
			{
				pageLevelError.ErrorText = errorMessage;
				OkButton.Enabled = false;
				return;
			}
			context.PersistDataToSessionState("Mode", (object)PageMode);
			if (PageMode == AdminMode.Edit)
			{
				PreparePageForEditMode(context, val);
			}
			else
			{
				PreparePageForCreateMode();
			}
		}
		else if (!CheckBoxEnableAudit.Checked)
		{
			((WebControl)(object)ReqValAuditLogDays).Enabled = false;
		}
	}

	private void PreparePageForCreateMode()
	{
		SSSvcDBSection.DatabaseName = "Secure_Store_Service_DB_" + Guid.NewGuid().ToString();
		CheckBoxEnableAudit.Checked = true;
		TextBoxAuditLogDays.Text = 30.ToString(CultureInfo.InvariantCulture);
	}

	private void PreparePageForEditMode(SPScenarioContext context, SecureStoreService service)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)service)
		{
			throw new ArgumentNullException("service");
		}
		((Literal)(object)pageTitle).Text = SPHttpUtility.HtmlEncode(Resources.ResourceManager.GetString("SSSAdmin_EditSSSvcAppPageTitle", CultureInfo.CurrentUICulture));
		Guid appId;
		try
		{
			appId = new Guid(ServiceAppId);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SecureStoreServiceApplication {0} is invalid.", new object[1] { ServiceAppId }));
			pageLevelError.ErrorText = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_ServiceAppNotFound", CultureInfo.CurrentUICulture), new object[1] { ServiceAppId }));
			ConfigureAllControls(enabled: false);
			return;
		}
		SecureStoreServiceApplication applicationById = SSSAdminHelper.GetApplicationById(appId);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationById)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SecureStoreServiceApplication {0} is not found.", new object[1] { ServiceAppId }));
			pageLevelError.ErrorText = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_ServiceAppNotFound", CultureInfo.CurrentUICulture), new object[1] { ServiceAppId });
			ConfigureAllControls(enabled: false);
			return;
		}
		TextBoxSSSAppName.Text = ((SPPersistedObject)applicationById).Name;
		TextBoxSSSAppName.Enabled = false;
		SecureStoreServiceDatabase database = applicationById.Database;
		if ((SPPersistedObject)(object)database != (SPPersistedObject)null)
		{
			SSSvcDBSection.DatabaseServer = ((SPDatabase)database).NormalizedDataSource;
			SSSvcDBSection.DatabaseName = ((SPPersistedObject)database).Name;
			if (((SPDatabase)database).Password == null)
			{
				SSSvcDBSection.UseWindowsAuthentication = true;
			}
			else
			{
				SSSvcDBSection.DatabaseUserName = ((SPDatabase)database).Username;
				SSSvcDBSection.UseWindowsAuthentication = false;
			}
			if ((SPPersistedObject)(object)((SPDatabase)database).FailoverServiceInstance != (SPPersistedObject)null)
			{
				SSSvcDBSection.FailoverDatabaseServer = ((SPDatabase)database).FailoverServiceInstance.NormalizedDataSource;
			}
			if (SecureStoreServiceApplication.IsMinDBEnabledForSecureStore)
			{
				SSSvcDBSection.IncludeContentDatabase = false;
				SSSvcDBSection.IncludeFailoverDatabaseServer = false;
			}
		}
		if (applicationById.AuditEnabled)
		{
			CheckBoxEnableAudit.Checked = true;
			TextBoxAuditLogDays.Text = applicationById.AuditPurgeDays.ToString(CultureInfo.CurrentUICulture);
			((WebControl)(object)ReqValAuditLogDays).Enabled = true;
		}
		else
		{
			TextBoxAuditLogDays.Enabled = false;
			TextBoxAuditLogDays.Text = 30.ToString(CultureInfo.InvariantCulture);
			((WebControl)(object)ReqValAuditLogDays).Enabled = false;
		}
		ApplicationPoolSection.SetSelectedApplicationPool(((SPIisWebServiceApplication)applicationById).ApplicationPool);
	}

	private void ConfigureAllControls(bool enabled)
	{
		TextBoxSSSAppName.Enabled = enabled;
		SSSvcDBSection.ReadOnly = !enabled;
		TextBoxAuditLogDays.Enabled = enabled;
		CheckBoxEnableAudit.Enabled = enabled;
		OkButton.Enabled = false;
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_021d: Expected O, but got Unknown
		//IL_0241: Expected O, but got Unknown
		//IL_0277: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsValid || !SPUtility.ValidateFormDigest())
		{
			return;
		}
		SPScenarioContext context = SPScenarioContext.GetContext((Page)(object)this, CultureInfo.CurrentUICulture);
		if (context == null)
		{
			SSSAdminHelper.ScenarioIdErrorHandler(this, "BtnOK_Click");
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			string text = string.Empty;
			try
			{
				int? num = null;
				if (CheckBoxEnableAudit.Checked)
				{
					num = int.Parse(TextBoxAuditLogDays.Text.Trim(), CultureInfo.InvariantCulture);
				}
				if (PageMode == AdminMode.Create)
				{
					SecureStoreServiceApplication val2 = null;
					val2 = SecureStoreServiceApplication.Create(TextBoxSSSAppName.Text.Trim(), SSSAdminHelper.GetService(), SSSvcDBSection.DatabaseServer.Trim(), SSSvcDBSection.DatabaseName.Trim(), SSSvcDBSection.UseWindowsAuthentication ? null : SSSvcDBSection.DatabaseUserName, SSSvcDBSection.UseWindowsAuthentication ? null : SSSvcDBSection.DatabasePassword, SSSvcDBSection.FailoverDatabaseServer.Trim(), ApplicationPoolSection.GetOrCreateApplicationPool(), CheckBoxEnableAudit.Checked, num);
					if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
					{
						IAsyncResult asyncResult = ((SPServiceApplication)val2).BeginProvision((AsyncCallback)null, (object)null);
						((SPServiceApplication)val2).EndProvision(asyncResult);
						ProvisionProxyForApplication(((SPPersistedObject)val2).Name);
					}
				}
				else
				{
					SecureStoreServiceApplication applicationById = SSSAdminHelper.GetApplicationById(new Guid(ServiceAppId));
					if ((SPPersistedObject)null != (SPPersistedObject)(object)applicationById)
					{
						applicationById.Update(SSSvcDBSection.DatabaseServer.Trim(), SSSvcDBSection.DatabaseName.Trim(), SSSvcDBSection.UseWindowsAuthentication ? null : SSSvcDBSection.DatabaseUserName, SSSvcDBSection.UseWindowsAuthentication ? null : SSSvcDBSection.DatabasePassword, SSSvcDBSection.FailoverDatabaseServer.Trim(), ApplicationPoolSection.GetOrCreateApplicationPool(), CheckBoxEnableAudit.Checked, num);
						IAsyncResult asyncResult2 = ((SPServiceApplication)applicationById).BeginProvision((AsyncCallback)null, (object)null);
						((SPServiceApplication)applicationById).EndProvision(asyncResult2);
						ProvisionProxyForApplication(((SPPersistedObject)applicationById).Name);
					}
				}
			}
			catch (SecureStoreServiceException ex)
			{
				SecureStoreServiceException ex2 = ex;
				text = LogException(((Exception)(object)ex2).Message);
			}
			catch (SqlException ex3)
			{
				text = LogException(ex3.Message);
			}
			catch (SPDuplicateObjectException ex4)
			{
				SPDuplicateObjectException ex5 = ex4;
				text = LogException(((Exception)(object)ex5).Message);
			}
			catch (InvalidOperationException ex6)
			{
				text = LogException(ex6.Message);
			}
			catch (KeyNotFoundException ex7)
			{
				text = LogException(ex7.Message);
			}
			catch (SPException ex8)
			{
				SPException ex9 = ex8;
				text = LogException(((Exception)(object)ex9).Message);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = ((PageMode != AdminMode.Create) ? string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_SuccessfulToUpdate", CultureInfo.CurrentUICulture), new object[1] { TextBoxSSSAppName.Text.Trim() }) : string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_SuccessfulToCreate", CultureInfo.CurrentUICulture), new object[1] { TextBoxSSSAppName.Text.Trim() }));
			}
			context.PersistDataToSessionState("StateInfo", (object)text);
			string text2 = context.TransitionToNextPage(false);
			val.End(text2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void CusValAuditLogDays_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (!CheckBoxEnableAudit.Checked)
		{
			e.IsValid = true;
			return;
		}
		string text = TextBoxAuditLogDays.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			e.IsValid = false;
			return;
		}
		try
		{
			int num = int.Parse(text, CultureInfo.InvariantCulture);
			if (num < 1 || num > 365)
			{
				e.IsValid = false;
			}
			else
			{
				e.IsValid = true;
			}
		}
		catch (FormatException)
		{
			e.IsValid = false;
		}
		catch (OverflowException)
		{
			e.IsValid = false;
		}
	}

	private static void ProvisionProxyForApplication(string serviceApplicationName)
	{
		string errorMessage = string.Empty;
		SecureStoreServiceApplicationProxy applicationProxyByName = SSSAdminHelper.GetApplicationProxyByName(serviceApplicationName, out errorMessage);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)applicationProxyByName)
		{
			((SPPersistedObject)applicationProxyByName).Provision();
			return;
		}
		throw new InvalidOperationException(errorMessage);
	}

	private string LogException(string message)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Creation of Secure Store Service Application {0} failed due to the following errors: {1}.", new object[2]
		{
			TextBoxSSSAppName.Text.Trim(),
			message
		}));
		return string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_FailToCreate", CultureInfo.CurrentUICulture), new object[2] { TextBoxSSSAppName.Text, message });
	}
}
