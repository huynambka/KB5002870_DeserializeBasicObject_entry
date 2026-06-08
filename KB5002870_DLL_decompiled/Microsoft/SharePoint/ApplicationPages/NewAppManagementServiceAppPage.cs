using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewAppManagementServiceAppPage : GlobalAdminPageBase
{
	private const string DatabaseDefaultNamePrefix = "App_Management_";

	private Guid? serviceApplicationId;

	protected EncodedLiteral PageTitle;

	protected TextBox TxtServiceAppName;

	protected IisWebServiceApplicationPoolSection AppPoolSection;

	protected CheckBox ChkAddToDefaultGroup;

	protected PlaceHolder DatabasesManagementArea;

	protected InputFormSection ProxySection;

	protected Button OkButton;

	private Guid? ServiceApplicationId
	{
		get
		{
			if (!serviceApplicationId.HasValue)
			{
				string text = Page.Request["id"];
				if (!string.IsNullOrEmpty(text))
				{
					serviceApplicationId = new Guid(text.Trim());
				}
			}
			return serviceApplicationId;
		}
	}

	private ContentDatabaseSection DatabaseSection
	{
		get
		{
			ContentDatabaseSection result = null;
			if (DatabasesManagementArea.Controls.Count > 0)
			{
				Control control = DatabasesManagementArea.Controls[0];
				result = (ContentDatabaseSection)(object)((control is ContentDatabaseSection) ? control : null);
			}
			return result;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void CreateChildControls()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		base.CreateChildControls();
		if (!ServiceApplicationId.HasValue)
		{
			AddDatabaseSection();
			return;
		}
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPPersistedObject obj = localOrThrow.GetObject(ServiceApplicationId.Value);
		AppManagementServiceApplication val = (AppManagementServiceApplication)(object)((obj is AppManagementServiceApplication) ? obj : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationCannotBeFound", new object[0]));
		}
		bool flag = false;
		foreach (AppManagementServiceDatabase database in val.Databases)
		{
			AddDatabaseSection(((SPPersistedObject)database).Name, ((SPDatabase)database).NormalizedDataSource, ((SPDatabase)database).Username, ((SPDatabase)database).Password, ((SPPersistedObject)(object)((SPDatabase)database).FailoverServiceInstance == (SPPersistedObject)null) ? null : ((SPDatabase)database).FailoverServiceInstance.NormalizedDataSource);
			flag = true;
		}
		if (!flag)
		{
			AddDatabaseSection();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		OkButton.Enabled = true;
		base.OnLoad(e);
		if (ServiceApplicationId.HasValue)
		{
			((Control)(object)ProxySection).Visible = false;
			((Literal)(object)PageTitle).Text = SPHttpUtility.NoEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementEditServiceAppPageTitle", new object[0]));
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPPersistedObject obj = localOrThrow.GetObject(ServiceApplicationId.Value);
			AppManagementServiceApplication val = (AppManagementServiceApplication)(object)((obj is AppManagementServiceApplication) ? obj : null);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationCannotBeFound", new object[0]));
			}
			TxtServiceAppName.Text = ((SPPersistedObject)val).Name;
			TxtServiceAppName.Enabled = false;
			AppPoolSection.SetSelectedApplicationPool(((SPIisWebServiceApplication)val).ApplicationPool);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!base.IsPostBack && !ServiceApplicationId.HasValue)
		{
			DatabaseSection.DatabaseName = "App_Management_" + Guid.NewGuid().ToString();
		}
		base.OnPreRender(e);
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		if (!base.IsValid)
		{
			return;
		}
		AppManagementService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<AppManagementService>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			SPLongOperation val = new SPLongOperation((Page)this);
			try
			{
				val.Begin();
				AppManagementServiceApplication val2 = null;
				string text = TxtServiceAppName.Text.Trim();
				if (!ServiceApplicationId.HasValue)
				{
					SPDatabaseParameters val3 = SPDatabaseParameters.CreateParameters(DatabaseSection.DatabaseName, DatabaseSection.DatabaseServer, DatabaseSection.UseWindowsAuthentication ? null : DatabaseSection.DatabaseUserName, DatabaseSection.UseWindowsAuthentication ? null : DatabaseSection.DatabasePassword, DatabaseSection.FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
					val2 = AppManagementServiceApplication.Create(text, value, AppPoolSection.GetOrCreateApplicationPool(), val3, ChkAddToDefaultGroup.Checked, ChkAddToDefaultGroup.Checked, (SPPartitionOptions)1);
				}
				else
				{
					SPFarm localOrThrow = SPFarm.LocalOrThrow;
					SPPersistedObject obj = localOrThrow.GetObject(ServiceApplicationId.Value);
					val2 = (AppManagementServiceApplication)(object)((obj is AppManagementServiceApplication) ? obj : null);
					if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceApplicationCannotBeFound", new object[0]));
					}
					List<SPDatabaseParameters> list = new List<SPDatabaseParameters>();
					foreach (Control control in DatabasesManagementArea.Controls)
					{
						ContentDatabaseSection val4 = (ContentDatabaseSection)(object)((control is ContentDatabaseSection) ? control : null);
						SPDatabaseParameters item = SPDatabaseParameters.CreateParameters(val4.DatabaseName, val4.DatabaseServer, val4.UseWindowsAuthentication ? null : val4.DatabaseUserName, val4.UseWindowsAuthentication ? null : val4.DatabasePassword, val4.FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
						list.Add(item);
					}
					val2.Update(list, AppPoolSection.GetOrCreateApplicationPool());
				}
				IAsyncResult asyncResult = ((SPServiceApplication)val2).BeginProvision((AsyncCallback)null, (object)null);
				((SPServiceApplication)val2).EndProvision(asyncResult);
				AppManagementServiceProxy value2 = ((SPPersistedObjectCollection<SPServiceProxy>)(object)((SPPersistedObject)val2).Farm.ServiceProxies).GetValue<AppManagementServiceProxy>();
				if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
				}
				AppManagementServiceApplicationProxy value3 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value2).ApplicationProxies).GetValue<AppManagementServiceApplicationProxy>(text);
				if ((SPPersistedObject)(object)value3 != (SPPersistedObject)null)
				{
					((SPPersistedObject)value3).Provision();
				}
				val.EndScript("window.frameElement.commitPopup();");
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceNotAvailable", new object[0]));
	}

	private void AddDatabaseSection()
	{
		AddDatabaseSection(null, null, null, null, null);
	}

	private void AddDatabaseSection(string databaseName, string databaseServer, string userName, string password, string failoverDatabaseServer)
	{
		Control control = Page.LoadControl("ContentDatabaseSection.ascx");
		ContentDatabaseSection val = (ContentDatabaseSection)(object)((control is ContentDatabaseSection) ? control : null);
		if (val == null)
		{
			ULS.SendTraceTag(1329173u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)20, "A database section cannot be added loaded into the new app management service application page.");
		}
		DatabasesManagementArea.Controls.Add((Control)(object)val);
		val.IncludeSearchServer = false;
		val.IncludeFailoverDatabaseServer = true;
		val.Title = SPResource.GetString(CultureInfo.CurrentUICulture, "AppMngServiceAppDatabaseSectionTitle", new object[0]);
		if (!string.IsNullOrEmpty(databaseName))
		{
			val.DatabaseName = databaseName;
		}
		if (!string.IsNullOrEmpty(databaseServer))
		{
			val.DatabaseServer = databaseServer;
		}
		if (!string.IsNullOrEmpty(failoverDatabaseServer))
		{
			val.FailoverDatabaseServer = failoverDatabaseServer;
		}
		if (string.IsNullOrEmpty(password))
		{
			val.UseWindowsAuthentication = true;
			return;
		}
		val.UseWindowsAuthentication = false;
		if (!string.IsNullOrEmpty(userName))
		{
			val.DatabaseUserName = userName;
		}
	}
}
