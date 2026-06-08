using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal class ProjectInstance
{
	private ProjectInstanceData _instanceData;

	private IDisposable _context;

	private bool _instanceDataInitialized;

	private Guid _siteId = Guid.Empty;

	private Guid _webAppId = Guid.Empty;

	private string _url = string.Empty;

	private IProjectDataStorage _storage;

	private bool _propertiesFromSPSiteInitialized;

	public Guid SiteId => _siteId;

	public IProjectDataStorage ProjectServiceDatabase
	{
		get
		{
			LoadPropertiesFromSPSite();
			return _storage;
		}
	}

	public string Url
	{
		get
		{
			LoadPropertiesFromSPSite();
			return _url;
		}
	}

	public Guid WebAppId
	{
		get
		{
			LoadPropertiesFromSPSite();
			return _webAppId;
		}
	}

	public bool IsUpdating
	{
		get
		{
			LoadPropertiesFromDatabase();
			return _instanceData.IsUpdating;
		}
		set
		{
			LoadPropertiesFromDatabase();
			_instanceData.IsUpdating = value;
		}
	}

	internal bool IsServiceDatabasePaused
	{
		get
		{
			LoadPropertiesFromDatabase();
			return _instanceData.IsReadOnlyMode;
		}
		set
		{
			LoadPropertiesFromDatabase();
			_instanceData.IsReadOnlyMode = value;
		}
	}

	internal bool IsServiceDatabaseOverQuota
	{
		get
		{
			LoadPropertiesFromDatabase();
			return _instanceData.IsOverQuota;
		}
		set
		{
			LoadPropertiesFromDatabase();
			_instanceData.IsOverQuota = value;
		}
	}

	internal bool IsDeleted
	{
		get
		{
			LoadPropertiesFromDatabase();
			return _instanceData.IsDeleted;
		}
		set
		{
			LoadPropertiesFromDatabase();
			_instanceData.IsDeleted = value;
		}
	}

	internal bool IsPWAReadOnlyDueToSuspendedLicense
	{
		get
		{
			LoadPropertiesFromDatabase();
			return _instanceData.IsSuspendedLicense;
		}
		set
		{
			LoadPropertiesFromDatabase();
			_instanceData.IsSuspendedLicense = value;
		}
	}

	public int Lcid
	{
		get
		{
			LoadPropertiesFromDatabase();
			return _instanceData.Lcid;
		}
		set
		{
			LoadPropertiesFromDatabase();
			_instanceData.Lcid = value;
		}
	}

	public ProjectProvisionResultsType ProvisioningResult
	{
		get
		{
			LoadPropertiesFromDatabase();
			return _instanceData.ProvisioningResult;
		}
		set
		{
			LoadPropertiesFromDatabase();
			_instanceData.ProvisioningResult = value;
		}
	}

	public bool IsOnline
	{
		get
		{
			LoadPropertiesFromDatabase();
			if (!IsUpdating && ProvisioningResult.IsSuccess() && SiteId != Guid.Empty)
			{
				return !IsDeleted;
			}
			return false;
		}
	}

	public bool IsServiceDatabaseInReadOnlyMode
	{
		get
		{
			LoadPropertiesFromDatabase();
			if (ProjectInstanceData.ShouldUseSuspendedLicenseFeature())
			{
				if (!IsServiceDatabasePaused && !IsServiceDatabaseOverQuota)
				{
					return IsPWAReadOnlyDueToSuspendedLicense;
				}
				return true;
			}
			if (!IsServiceDatabasePaused)
			{
				return IsServiceDatabaseOverQuota;
			}
			return true;
		}
	}

	private ProjectInstance()
	{
	}

	public ProjectInstance(Guid siteId)
	{
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException("siteId should be provided.", "siteId");
		}
		_siteId = siteId;
	}

	public ProjectInstance(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site", "site should not be null.");
		}
		_siteId = site.ID;
		LoadPropertiesFromSPSite(site);
	}

	public ProjectInstance(SPSite site, IDisposable context)
		: this(site)
	{
		_context = context;
	}

	private void LoadPropertiesFromSPSite()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (_propertiesFromSPSiteInitialized)
		{
			return;
		}
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("ProjectInstance:LoadPropertiesFromSPSIte_Guid");
			try
			{
				SPSite val2 = new SPSite(_siteId);
				try
				{
					LoadPropertiesFromSPSite(val2);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FileNotFoundException ex)
		{
			string text = string.Format("SPSite not found with ID={1}, exception={1}", _siteId, ex.ToString());
			ULS.SendTraceTag(6381700u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, text);
			throw new ProjectInstanceNotFoundException(text);
		}
	}

	private void LoadPropertiesFromSPSite(SPSite site)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProjectInstance:LoadPropertiesFromSPSIte_SPSite");
		try
		{
			if ((SPPersistedObject)(object)site.ContentDatabase != (SPPersistedObject)null)
			{
				_storage = ProjectContentDatabase.GetInstance(site.ContentDatabase);
			}
			else
			{
				ULS.SendTraceTag(6381701u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "ContentDatabase is null for the site with SiteId={0}.", _siteId);
			}
			if ((SPPersistedObject)(object)site.WebApplication != (SPPersistedObject)null)
			{
				_webAppId = ((SPPersistedObject)site.WebApplication).Id;
			}
			else
			{
				ULS.SendTraceTag(6381702u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, "WebApplication is null for the site with SiteId={0}.", _siteId);
			}
			_url = site.Url;
			_propertiesFromSPSiteInitialized = true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void LoadPropertiesFromDatabase()
	{
		if (!_instanceDataInitialized)
		{
			if (_context != null)
			{
				_instanceData = ProjectInstanceData.GetFromContentDatabase(_context, _siteId);
			}
			else
			{
				_instanceData = ProjectInstanceData.GetFromContentDatabase(_siteId);
			}
			if (_instanceData == null)
			{
				string text = $"Failed to get ProjectInstanceData from database for SiteId:{_siteId}";
				ULS.SendTraceTag(6381703u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Monitorable, text);
				throw new InvalidOperationException(text);
			}
			_instanceDataInitialized = true;
		}
	}

	internal List<int> GetInstalledLanguages()
	{
		IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(ProjectServiceDatabase, DatabaseAccessLevel.ReadWrite);
		using SqlCommand sqlCommand = new SqlCommand(DataStoreEnum.PublishedStore.GetSchemaName(sessionWithoutSiteAffinity) + ".MSP_ReadInstalledLanguages");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		List<int> list = new List<int>();
		using (IProjectServerDataReader projectServerDataReader = sessionWithoutSiteAffinity.ExecuteCommandDataReader(sqlCommand))
		{
			while (projectServerDataReader.Read())
			{
				list.Add(projectServerDataReader.GetInt32(0));
			}
		}
		return list;
	}

	internal DateTime GetCreateDate()
	{
		try
		{
			LoadPropertiesFromSPSite();
			IProjectServerSqlSession session = SqlSessionManager.GetSession(ProjectServiceDatabase, SiteId, DatabaseAccessLevel.ReadWrite);
			using SqlCommand sqlCommand = new SqlCommand("SELECT CREATED_DATE FROM pjpub.MSP_TVF_WEB_ADMIN(@siteId)");
			sqlCommand.CommandType = CommandType.Text;
			return (DateTime)session.ExecuteCommandScalar(sqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36549533u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Exception while reading CreatedDate : {0}", ex);
			throw;
		}
	}

	internal bool HasData()
	{
		try
		{
			List<Guid> list = new List<Guid>();
			list.Add(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID);
			list.Add(CustomField.PROJECT_IMPACT_MD_PROP_UID);
			list.Add(CustomField.COST_TYPE_MD_PROP_UID);
			list.Add(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID);
			list.Add(CustomField.TASK_HEALTH_MD_PROP_UID);
			list.Add(CustomField.TASK_FLAG_STATUS_MD_PROP_UID);
			list.Add(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID);
			list.Add(CustomField.TEAM_MD_PROP_UID);
			list.Add(CustomField.RBS_MD_PROP_UID);
			List<Guid> values = list;
			IProjectServerSqlSession session = SqlSessionManager.GetSession(ProjectServiceDatabase, SiteId, DatabaseAccessLevel.ReadWrite);
			using SqlCommand sqlCommand = new SqlCommand("IF EXISTS(SELECT TOP 1 * FROM pjdraft.MSP_TVF_PROJECTS(@siteId) WHERE PROJ_TYPE <> 2) OR -- non eglobal\r\n   EXISTS(SELECT TOP 1 * FROM pjpub.MSP_TVF_PROJECTS(@siteId) WHERE PROJ_TYPE <> 2) OR   -- non eglobal\r\n   EXISTS(SELECT TOP 1 * FROM pjpub.MSP_TVF_RESOURCES(@siteId) WHERE RES_TYPE <> 1) OR   -- non pure user\r\n   EXISTS(SELECT TOP 1 * FROM pjpub.MSP_TVF_CUSTOM_FIELDS(@siteId) WHERE MD_PROP_UID NOT IN ('" + string.Join("','", values) + "')) -- customfields\r\nBEGIN\r\n    SELECT 1\r\nEND\r\nELSE\r\nBEGIN\r\n    SELECT 0\r\nEND");
			sqlCommand.CommandType = CommandType.Text;
			int num = (int)session.ExecuteCommandScalar(sqlCommand);
			return num == 1;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36549534u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Exception while checking if the instance have data : {0}", ex);
			throw;
		}
	}

	public void Update()
	{
		if (_context != null)
		{
			_instanceData.ApplyChangesToContentDatabase(_context);
		}
		else
		{
			_instanceData.ApplyChangesToContentDatabase(_siteId);
		}
	}

	internal static bool UpdateProjectInstanceDeletedState(Guid spSiteId, Guid databaseId, bool isDeleted)
	{
		bool flag = false;
		SPPersistedObject obj = SPFarm.Local.GetObject(databaseId);
		SPContentDatabase val = (SPContentDatabase)(object)((obj is SPContentDatabase) ? obj : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(6381704u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Cannot update project instance's IsDeleted to {0}, because could not get the SPContentDatabase object from the databaseId:{1}", isDeleted, databaseId);
			return false;
		}
		ULS.SendTraceTag(6381705u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Trying to update project instance's IsDeleted to {0}, siteId:{1}, databaseId:{2}.", isDeleted, spSiteId, databaseId);
		try
		{
			IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(((SPDatabase)val).DatabaseConnectionString);
			ULS.SendTraceTag(6381706u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Updating project instance's IsDeleted to {0}, siteId:{1}, databaseId:{2}.", isDeleted, spSiteId, databaseId);
			string cmdText = $"UPDATE [{DataStoreEnum.PublishedStore.GetSchemaName(DatabaseType.Content)}].MSP_TVF_WEB_ADMIN(@siteId) SET WADMIN_IS_DELETED = @isDeleted, WADMIN_SETTINGS_VERSION = NEWID() WHERE SiteId = @siteId;SELECT @@ROWCOUNT";
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.Parameters.AddWithValue("@isDeleted", isDeleted);
			sqlCommand.Parameters.AddWithValue("@siteId", spSiteId);
			return (int)sessionWithoutSiteAffinity.ExecuteCommandScalar(sqlCommand) > 0;
		}
		catch (Exception ex)
		{
			GeneralExceptionHandler.SendTraceTag(6381708u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, ex, "Failed to update project instance's IsDeleted to {0}, siteId:{1}, databaseId:{2}, because of exception:{3}", isDeleted, spSiteId, databaseId, ex.ToString());
			throw;
		}
	}

	internal static void DeleteRDBViews(Guid spSiteId, Guid databaseId)
	{
		SPPersistedObject obj = SPFarm.Local.GetObject(databaseId);
		SPContentDatabase val = (SPContentDatabase)(object)((obj is SPContentDatabase) ? obj : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(8945807u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Cannot delete project instance's RDB views because could not get the SPContentDatabase object from the databaseId:{0}", databaseId);
			return;
		}
		try
		{
			IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(((SPDatabase)val).DatabaseConnectionString);
			ULS.SendTraceTag(8945808u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Trying to delete project instance's RDB Views databaseId:{0}.", databaseId);
			string cmdText = $"EXEC [{DataStoreEnum.ReportingStore.GetSchemaName(DatabaseType.Content)}].[MSP_Epm_DeleteEpmDynamicSingleTenantViews]";
			using SqlCommand command = new SqlCommand(cmdText);
			sessionWithoutSiteAffinity.ExecuteCommandScalar(command);
		}
		catch (Exception ex)
		{
			GeneralExceptionHandler.SendTraceTag(8945809u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, ex, "Failed to delete project instance's RDB views siteId:{0}, databaseId:{1}, because of exception:{2}", spSiteId, databaseId, ex);
			throw;
		}
	}

	internal static void CreateRDBViews(Guid spSiteId, Guid databaseId)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		SPPersistedObject obj = SPFarm.Local.GetObject(databaseId);
		SPContentDatabase val = (SPContentDatabase)(object)((obj is SPContentDatabase) ? obj : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(16840652u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Cannot create project instance's RDB views because could not get the SPContentDatabase object from the databaseId:{0}", databaseId);
			return;
		}
		try
		{
			ULS.SendTraceTag(16840653u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Trying to create project instance's RDB Views databaseId:{0}.", databaseId);
			IProjectDataStorage instance = ProjectContentDatabase.GetInstance(spSiteId);
			IProjectServerSqlSession session = SqlSessionManager.GetSession(instance, spSiteId, DatabaseAccessLevel.ReadWrite);
			SPMonitoredScope val2 = new SPMonitoredScope("CreateRDBViews");
			try
			{
				using IProjectServerTransactionedSqlSession projectServerTransactionedSqlSession = session.GetTransactionedSqlSession("Generating Reporting Views");
				using SqlCommand sqlCommand = new SqlCommand();
				string text = "MSP_Epm_RepairReportingViews";
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = 1800;
				sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
				{
					DataStoreEnum.ReportingStore.GetSchemaName(projectServerTransactionedSqlSession),
					text
				});
				sqlCommand.Parameters.Add(new SqlParameter("@siteId", SqlDbType.UniqueIdentifier)
				{
					Value = spSiteId
				});
				SqlParameter sqlParameter = new SqlParameter("@Resultvalue", SqlDbType.Int);
				sqlParameter.Value = spSiteId;
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add(sqlParameter);
				projectServerTransactionedSqlSession.ExecuteCommandNonQuery(sqlCommand);
				projectServerTransactionedSqlSession.CommitTransaction();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			GeneralExceptionHandler.SendTraceTag(16840654u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, ex, "Failed to create project instance's RDB views siteId:{0}, databaseId:{1}, because of exception:{2}", spSiteId, databaseId, ex);
		}
	}

	internal void OnPostSiteMove()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (SiteId == Guid.Empty)
		{
			throw new InvalidDataException("The project instance doesn't have a valid site ID");
		}
		if (ProjectServiceDatabase == null)
		{
			throw new InvalidDataException("The project instance doesn't have a valid database connection.");
		}
		int pwaWebLanguage = 0;
		SPSite val = new SPSite(SiteId, SPUserToken.SystemAccount);
		try
		{
			pwaWebLanguage = (int)val.RootWeb.Language;
			SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaweb)
			{
				pwaWebLanguage = (int)pwaweb.Language;
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ProjectDatabaseConfiguration.ProvisionDatabasesMUI(ProjectServiceDatabase, pwaWebLanguage);
		if (RDBUtils.IsRDBUserViewsEnabled())
		{
			DeleteRDBViews(SiteId, ((SPPersistedObject)ProjectServiceDatabase.SPDatabase).Id);
		}
		NotifySiteMove();
	}

	internal void OnPostSiteProvision()
	{
		if (RDBUtils.IsRDBUserViewsEnabled())
		{
			CreateRDBViews(SiteId, ((SPPersistedObject)ProjectServiceDatabase.SPDatabase).Id);
		}
		NotifyJobsAvailableToQueueService();
	}

	internal void OnPostSiteRestore()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (!UpdateProjectInstanceDeletedState(SiteId, ((SPPersistedObject)ProjectServiceDatabase.SPDatabase).Id, isDeleted: false))
		{
			return;
		}
		int pwaWebLanguage = 0;
		SPSite val = new SPSite(SiteId, SPUserToken.SystemAccount);
		try
		{
			pwaWebLanguage = (int)val.RootWeb.Language;
			SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaweb)
			{
				pwaWebLanguage = (int)pwaweb.Language;
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ProjectDatabaseConfiguration.ProvisionDatabasesMUI(ProjectServiceDatabase, pwaWebLanguage);
		if (RDBUtils.IsRDBUserViewsEnabled())
		{
			DeleteRDBViews(SiteId, ((SPPersistedObject)ProjectServiceDatabase.SPDatabase).Id);
		}
		NotifyJobsAvailableToQueueService();
	}

	internal void NotifyJobsAvailableToQueueService()
	{
		if (SiteId == Guid.Empty)
		{
			throw new InvalidDataException("The project instance doesn't have a valid site ID");
		}
		try
		{
			using IDisposable disposable = PsiServiceApplication.GetPlatformContext(SiteId);
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.QueueSystem");
			dynamic val = Activator.CreateInstance(typeViaReflection, disposable);
			int num = (int)val.GetWaitingCorrelationCount();
			if (num > 0)
			{
				Type typeViaReflection2 = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.Queue.QueueUtils");
				typeViaReflection2.InvokeMember("NotifyJobsAvailableToQueueService", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[2] { disposable, num }, CultureInfo.InvariantCulture);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6874146u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, string.Format(CultureInfo.InvariantCulture, "Failed to notify queue about jobs for SiteId='{0}'", new object[1] { SiteId }));
		}
	}

	internal void NotifySiteMove()
	{
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			Type typeViaReflection = Utils.GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.BusinessLayer.Queue.QueueUtils");
			typeViaReflection.InvokeMember("NotifySiteMoveToQueueService", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[1] { SiteId }, CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(6640988u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex, string.Format(CultureInfo.InvariantCulture, "Failed to notify queue about site move for SiteId='{0}'", new object[1] { SiteId }));
		}
	}
}
