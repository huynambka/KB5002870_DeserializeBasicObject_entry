using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Web;
using BihConsumerInterop;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.Office.Server.Search.Administration;

internal class SearchConfigWizard : AbstractSearchConfigWizard
{
	internal delegate void SearchConfigWizardUpdateDelegate();

	private class SearchConfigWizardException : Exception
	{
		internal SearchConfigWizardException()
		{
		}

		internal SearchConfigWizardException(string message)
			: base(message)
		{
		}

		internal SearchConfigWizardException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}

	private const string DashboardPageLinksForYouListKey = "S2_DashboardPageLinksForYouListKey";

	internal const string DatabaseCollation = "Latin1_General_CI_AS_KS_WS";

	private Guid searchAppGuid;

	private SearchConfigWizardContext scwContext;

	private SearchServiceApplication searchApplication;

	private static BihConsumerInterop.BihConsumerRetail bihConsumer = new BihConsumerInterop.BihConsumerRetail("", "SearchConfigWizard");

	internal Guid NewCreatedSearchAppGuid
	{
		get
		{
			return SCWContext.NewCreatedSearchAppGuid;
		}
		set
		{
			SCWContext.NewCreatedSearchAppGuid = value;
		}
	}

	internal SearchConfigurationTimerJobStatus TimerJobExitStatus
	{
		get
		{
			return SCWContext.TimerJobExitStatus;
		}
		set
		{
			SCWContext.TimerJobExitStatus = value;
		}
	}

	internal string TimerJobFailureMessage
	{
		get
		{
			return SCWContext.TimerJobFailureMessage;
		}
		set
		{
			SCWContext.TimerJobFailureMessage = value;
		}
	}

	internal SearchConfigWizardActionType ActionType
	{
		get
		{
			return SCWContext.ActionType;
		}
		set
		{
			SCWContext.ActionType = value;
		}
	}

	internal SPIisWebServiceApplicationPool SearchAdminWebServiceApplicationPool
	{
		get
		{
			return SCWContext.SearchAdminWebServiceApplicationPool;
		}
		set
		{
			SCWContext.SearchAdminWebServiceApplicationPool = value;
		}
	}

	internal SPIisWebServiceApplicationPool SearchManagerWebServiceApplicationPool
	{
		get
		{
			return SCWContext.SearchManagerWebServiceApplicationPool;
		}
		set
		{
			SCWContext.SearchManagerWebServiceApplicationPool = value;
		}
	}

	internal TopologyScaleSize TopologyScale
	{
		get
		{
			return SCWContext.TopologyScale;
		}
		set
		{
			SCWContext.TopologyScale = value;
		}
	}

	internal string NewSSAName
	{
		get
		{
			return SCWContext.NewSSAName;
		}
		set
		{
			SCWContext.NewSSAName = value;
		}
	}

	internal bool NewSSACloudIndex
	{
		get
		{
			return SCWContext.NewSSACloudIndex;
		}
		set
		{
			SCWContext.NewSSACloudIndex = value;
		}
	}

	internal SearchConfigWizardSSAType SSAType
	{
		get
		{
			return SCWContext.SSAType;
		}
		set
		{
			scwContext.SSAType = value;
		}
	}

	internal string CollectionName
	{
		get
		{
			return SCWContext.CollectionName;
		}
		set
		{
			SCWContext.CollectionName = value;
		}
	}

	internal string SearchQueryServiceLocations
	{
		get
		{
			return SCWContext.SearchQueryServiceLocations;
		}
		set
		{
			SCWContext.SearchQueryServiceLocations = value;
		}
	}

	internal string SearchAdminServiceLocation
	{
		get
		{
			return SCWContext.SearchAdminServiceLocation;
		}
		set
		{
			SCWContext.SearchAdminServiceLocation = value;
		}
	}

	internal string SearchResourceStoreLocation
	{
		get
		{
			return SCWContext.SearchResourceStoreLocation;
		}
		set
		{
			SCWContext.SearchResourceStoreLocation = value;
		}
	}

	internal string SearchAdminServiceAuthentication
	{
		get
		{
			return SCWContext.SearchAdminServiceAuthentication;
		}
		set
		{
			SCWContext.SearchAdminServiceAuthentication = value;
		}
	}

	internal SearchPerformanceLevel PerformanceLevel
	{
		get
		{
			return SCWContext.PerformanceLevel;
		}
		set
		{
			SCWContext.PerformanceLevel = value;
		}
	}

	internal override Guid SearchAppGuid => searchAppGuid;

	internal override string SearchAppName
	{
		get
		{
			if (searchAppGuid == Guid.Empty)
			{
				return FarmSearchConfigWizard.NewSSAName;
			}
			return ((SPPersistedObject)SearchApplication).Name;
		}
	}

	internal override SearchServiceApplication SearchApplication
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				if (SearchAppGuid == Guid.Empty)
				{
					return null;
				}
				Interlocked.CompareExchange(ref searchApplication, ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(SearchAppGuid), null);
			}
			return searchApplication;
		}
		set
		{
			searchApplication = value;
			SCWContext.SearchApplication = value;
		}
	}

	internal int ProvisionerPort
	{
		get
		{
			return SCWContext.ProvisionerPort;
		}
		set
		{
			SCWContext.ProvisionerPort = value;
		}
	}

	internal string SearchContactEmail
	{
		get
		{
			string searchContactEmail = SCWContext.SearchContactEmail;
			if (SearchAdminUtils.IsNullOrEmptyString(searchContactEmail) && (SPPersistedObject)(object)SearchService.Service != (SPPersistedObject)null)
			{
				return SearchService.Service.ContactEmail;
			}
			return searchContactEmail;
		}
		set
		{
			SCWContext.SearchContactEmail = value;
		}
	}

	internal bool IsOSearchAccountSet => !SearchAdminUtils.IsNullOrEmptyString(SCWContext.OSearchAccountUsername);

	internal string OSearchAccountUsername
	{
		get
		{
			string text = SCWContext.OSearchAccountUsername;
			if (SearchAdminUtils.IsNullOrEmptyString(text) && (SPPersistedObject)(object)SearchService.Service != (SPPersistedObject)null)
			{
				SPProcessIdentity processIdentity = ((SPWindowsService)SearchService.Service).ProcessIdentity;
				if ((SPPersistedObject)(object)processIdentity != (SPPersistedObject)null)
				{
					text = processIdentity.Username;
				}
			}
			return text;
		}
		set
		{
			if (SearchAdminUtils.IsNullOrEmptyString(value))
			{
				ULS.SendTraceTag(1684698678u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.OSearchAccountUsername.Set cannot take null value.");
				throw new ArgumentNullException("value");
			}
			if (!(value == OSearchAccountUsername))
			{
				SCWContext.OSearchAccountUsername = value;
			}
		}
	}

	internal static string CurrentSearchAccountUsername
	{
		get
		{
			if ((SPPersistedObject)(object)SearchService.Service != (SPPersistedObject)null)
			{
				SPProcessIdentity processIdentity = ((SPWindowsService)SearchService.Service).ProcessIdentity;
				if ((SPPersistedObject)(object)processIdentity != (SPPersistedObject)null)
				{
					return processIdentity.Username;
				}
			}
			return null;
		}
	}

	internal string ApplicationAccountUsername
	{
		get
		{
			return SCWContext.ApplicationAccountUsername;
		}
		set
		{
			SCWContext.ApplicationAccountUsername = value;
		}
	}

	internal bool UpdatedServiceAccounts
	{
		get
		{
			return SCWContext.UpdatedServiceAccounts;
		}
		set
		{
			SCWContext.UpdatedServiceAccounts = value;
		}
	}

	private SearchConfigWizardContext SCWContext
	{
		get
		{
			if ((SPPersistedObject)(object)scwContext == (SPPersistedObject)null)
			{
				Interlocked.CompareExchange(ref scwContext, SearchConfigWizardContext.GetInstance(SearchAppGuid), null);
			}
			if ((SPPersistedObject)(object)scwContext == (SPPersistedObject)null)
			{
				CreateSearchConfigWizardContext();
				Interlocked.CompareExchange(ref scwContext, SearchConfigWizardContext.GetInstance(SearchAppGuid), null);
			}
			return scwContext;
		}
	}

	internal string ProvisioningSSAFailureMessage
	{
		get
		{
			return SCWContext.ProvisioningSSAFailureMessage;
		}
		set
		{
			SCWContext.ProvisioningSSAFailureMessage = value;
		}
	}

	internal static SearchConfigWizard FarmSearchConfigWizard => new SearchConfigWizard(Guid.Empty);

	internal bool HasSearchConfigurationTimerJob => (SPPersistedObject)(object)GetSearchConfigurationTimerJob() != (SPPersistedObject)null;

	internal string SPSearchServiceUsername => OSearchAccountUsername;

	internal SearchConfigWizard(Guid searchAppGuid)
	{
		this.searchAppGuid = searchAppGuid;
	}

	internal void CreateSearchConfigWizardContext()
	{
		SearchConfigWizardContext instance = SearchConfigWizardContext.GetInstance(SearchAppGuid);
		if (!((SPPersistedObject)(object)instance != (SPPersistedObject)null))
		{
			SearchConfigWizardContext.Create(SearchAppGuid);
		}
	}

	internal void DeleteSearchConfigWizardContext()
	{
		((SPPersistedObject)SCWContext).Delete();
	}

	internal void UpdateContext()
	{
		((SPPersistedObject)SCWContext).Update();
	}

	internal void CommitUpdatingServiceAccount()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		bool flag = false;
		SearchService service = SearchService.Service;
		SPProcessIdentity processIdentity = ((SPWindowsService)service).ProcessIdentity;
		string oSearchAccountUsername = OSearchAccountUsername;
		IdentityType identityType = SearchAdminUtils.GetIdentityType(OSearchAccountUsername);
		if ((int)SPServer.LocalServerRole != 3 && (int)identityType != 3)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.SPSearchServiceInstance_NonBuiltinAccount));
		}
		if (processIdentity.CurrentIdentityType != identityType || !SearchAdminUtils.AreEquivalent(processIdentity.Username, oSearchAccountUsername, StringComparison.OrdinalIgnoreCase))
		{
			flag = true;
		}
		if (flag)
		{
			processIdentity.CurrentIdentityType = (IdentityType)3;
			processIdentity.Username = oSearchAccountUsername;
			((SPPersistedObject)processIdentity).Update();
			((SPPersistedObject)service).Update();
		}
	}

	internal void CommitUpdatingContactEmail()
	{
		SearchService service = SearchService.Service;
		string searchContactEmail = SCWContext.SearchContactEmail;
		if (!SearchAdminUtils.AreEquivalent(service.ContactEmail, searchContactEmail, StringComparison.OrdinalIgnoreCase))
		{
			service.ContactEmail = searchContactEmail;
			((SPPersistedObject)service).Update();
		}
	}

	internal static string ValidateCredentials(string oldUsername, string account, string password)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		account = ((account == null) ? string.Empty : account.Trim());
		password = ((password == null) ? string.Empty : password.Trim());
		if (SearchAdminUtils.IsNullOrEmptyString(account))
		{
			return null;
		}
		if ((int)SPServer.LocalServerRole != 3 && (int)SearchAdminUtils.GetIdentityType(account) != 3)
		{
			return StringResourceManager.GetString(LocStringId.SearchServiceInstance_NonBuiltinAccount);
		}
		string result = (string)HttpContext.GetGlobalResourceObject("spadmin", "multipages_apppool_valid_user", CultureInfo.CurrentUICulture);
		if (SearchAdminUtils.IsNullOrEmptyString(password))
		{
			if (string.Equals(oldUsername, account, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return result;
		}
		if (WindowsSecurity.ValidateCredentials(account, password, throwIfInvalid: false))
		{
			return null;
		}
		return result;
	}

	internal override void SetProvisionTime(SearchConfigWizardFinishStageId stageId, TimeSpan provisionTime)
	{
		ULS.SendTraceTag(1684699186u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.SetProvisionTime stage:{0}; TimeSpan:{1}.", stageId.ToString(), provisionTime.ToString());
		UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.SetProvisionTime ", delegate
		{
			SCWContext.SetProvisionTime(stageId, provisionTime);
		});
	}

	internal TimeSpan GetProvisionTime(SearchConfigWizardFinishStageId stageId)
	{
		return SCWContext.GetProvisionTime(stageId);
	}

	internal bool ContainsProvisionTime(SearchConfigWizardFinishStageId stageId)
	{
		return SCWContext.ContainsProvisionTime(stageId);
	}

	internal override void SetProvisionStartingTime(SearchConfigWizardFinishStageId stageId, DateTime provisionStartingTime)
	{
		ULS.SendTraceTag(1684699188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.SetProvisionStartingTime stage:{0}; DateTime:{1}.", stageId.ToString(), provisionStartingTime);
		UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.SetProvisionStartingTime ", delegate
		{
			SCWContext.SetProvisionStartingTime(stageId, provisionStartingTime);
		});
	}

	internal override DateTime GetProvisionStartingTime(SearchConfigWizardFinishStageId stageId)
	{
		return SCWContext.GetProvisionStartingTime(stageId);
	}

	internal bool ContainsProvisionStartingTime(SearchConfigWizardFinishStageId stageId)
	{
		return SCWContext.ContainsProvisionStartingTime(stageId);
	}

	internal static int GetSuggestedLinksDBCount(TopologyScaleSize scale)
	{
		return 1;
	}

	internal static int GetSuggestedIndexerServerCount(TopologyScaleSize scale)
	{
		return 1;
	}

	internal static int GetSuggestedDatabaseServerCount(TopologyScaleSize scale)
	{
		return 1;
	}

	internal static int GetSuggestedQueryServerCount(TopologyScaleSize scale)
	{
		CheckTopologyScaleSize(scale);
		return (int)scale;
	}

	internal static int GetSuggestedAnalyticsReportingDBCount(TopologyScaleSize scale)
	{
		return 1;
	}

	internal TopologySettings GetTopologySettings()
	{
		return SCWContext.TopologySettings;
	}

	internal void ClearTopologySettings()
	{
		UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.ClearTopologySettings ", delegate
		{
			SCWContext.ClearTopologySettings();
		});
	}

	internal void AcceptTopologySuggetion()
	{
		SCWContext.TopologySettings = SuggestTopologySettings(SCWContext.TopologySettings, SCWContext.TopologyScale);
	}

	internal static string GetNewDatabaseServerName()
	{
		return SearchAdminUtils.GetDefaultDBServer();
	}

	internal static string EnsureDatabaseIsClean(string connectionString)
	{
		string text = SspUtility.ValidateNewDatabase(connectionString);
		if (text != null)
		{
			ULS.SendTraceTag(1684699190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.EnsureDatabaseIsClean {0}", text);
			return text;
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		string dataSource = sqlConnectionStringBuilder.DataSource;
		string initialCatalog = sqlConnectionStringBuilder.InitialCatalog;
		string text2 = "Latin1_General_CI_AS_KS_WS";
		ULS.SendTraceTag(1684699191u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizard.EnsureDatabaseIsClean");
		SqlSession sqlSession = null;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("SELECT count(*) from sysobjects where type='P' and category = 0; " + "SELECT count(*) from sysobjects WHERE type = 'U'; " + "SELECT DATABASEPROPERTYEX( @database, 'Collation' ) AS Database_Default_Collation");
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@database", SqlDbType.NVarChar, 123);
			sqlParameter.Direction = ParameterDirection.Input;
			sqlParameter.Value = initialCatalog;
			sqlSession = SqlSession.GetSession(connectionString);
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			if (!sqlDataReader.Read())
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_EnsureCleanDatabase_FailToReadStoredProcedureRecord), new object[1] { initialCatalog });
				ULS.SendTraceTag(1684699192u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
				return text;
			}
			int @int = sqlDataReader.GetInt32(0);
			if (@int != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_EnsureCleanDatabase_HasUserDefinedStoredProcedure), new object[3] { initialCatalog, dataSource, @int });
				ULS.SendTraceTag(1684699193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
				return text;
			}
			ULS.SendTraceTag(1684699440u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No user-defined stored procedures for database {0} at server {1}", initialCatalog, dataSource);
			if (!sqlDataReader.NextResult() || !sqlDataReader.Read())
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_EnsureCleanDatabase_FailToReadUserTableRecord), new object[1] { initialCatalog });
				ULS.SendTraceTag(1684699441u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
				return text;
			}
			int int2 = sqlDataReader.GetInt32(0);
			if (int2 != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_EnsureCleanDatabase_HasUserDefinedTable), new object[3] { initialCatalog, dataSource, int2 });
				ULS.SendTraceTag(1684699442u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
				return text;
			}
			ULS.SendTraceTag(1684699443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "No user-defined tables for database {0} at server {1}", initialCatalog, dataSource);
			if (!sqlDataReader.NextResult() || !sqlDataReader.Read())
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_EnsureCleanDatabase_FailToReadCollation), new object[1] { initialCatalog });
				ULS.SendTraceTag(1684699444u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
				return text;
			}
			string text3 = sqlDataReader.GetString(0);
			if (string.Compare(text3, text2, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_EnsureCleanDatabase_HasWrongCollation), initialCatalog, dataSource, text2, text3);
				ULS.SendTraceTag(1684699445u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
				return text;
			}
			ULS.SendTraceTag(1684699446u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "This database {0} at server {1} is existing, is clean, and is collation type {2}", initialCatalog, dataSource, text2);
			return null;
		}
		catch (SqlException ex)
		{
			ULS.SendExceptionTag(1684699447u, ULSCat.msoulscat_SEARCH_Admin, ex, "SearchConfigWizard.EnsureCleanDatabase");
			return null;
		}
		finally
		{
			sqlSession?.ClearPool();
			ULS.SendTraceTag(1684699448u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizard.EnsureCleanDatabase leave.");
		}
	}

	internal static bool IsValidAdminTopologySettings(AdminTopologySettings adminTopologySettings)
	{
		if (adminTopologySettings == null)
		{
			return false;
		}
		if (!IsValidServerName(adminTopologySettings.AdminComponentServer))
		{
			return false;
		}
		if (!IsValidDatabaseSettings(adminTopologySettings.AdminDatabase, SharedDatabaseType.SearchAdminDatabase))
		{
			return false;
		}
		return true;
	}

	internal static bool IsValidDatabaseSettings(DatabaseSettings databaseSettings, SharedDatabaseType sharedDBType)
	{
		if (databaseSettings == null)
		{
			return false;
		}
		if (!IsValidDatabaseServer(databaseSettings.Server))
		{
			return false;
		}
		if (!IsValidDatabaseLogin(databaseSettings, sharedDBType))
		{
			return false;
		}
		if (!IsValidDatabaseFailover(databaseSettings))
		{
			return false;
		}
		return true;
	}

	internal static bool IsValidDatabaseFailover(DatabaseSettings databaseSettings)
	{
		if (databaseSettings == null)
		{
			return false;
		}
		return true;
	}

	internal static bool IsValidDatabaseLogin(DatabaseSettings databaseSettings, SharedDatabaseType sharedDBType)
	{
		string connectionString = MakeConnectionString(databaseSettings.Server, databaseSettings.Name, databaseSettings.Username, databaseSettings.Password);
		string text = SspUtility.ValidateNewOrExistingDatabase(connectionString, sharedDBType);
		if (text == null)
		{
			return true;
		}
		return false;
	}

	internal static string MakeConnectionString(string server, string database, string username, string password)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.DataSource = server;
		sqlConnectionStringBuilder.InitialCatalog = database;
		if (SearchAdminUtils.IsNullOrEmptyString(username))
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			sqlConnectionStringBuilder.IntegratedSecurity = false;
			sqlConnectionStringBuilder.UserID = username;
			sqlConnectionStringBuilder.Password = (SearchAdminUtils.IsNullOrEmptyString(password) ? string.Empty : password);
		}
		return sqlConnectionStringBuilder.ConnectionString;
	}

	internal static bool IsValidDatabaseServer(string dbServer)
	{
		return !SearchAdminUtils.IsNullOrEmptyString(dbServer);
	}

	internal static bool IsValidServerName(string serverName)
	{
		if (SearchAdminUtils.IsNullOrEmptyString(serverName))
		{
			return false;
		}
		return (SPPersistedObject)null != (SPPersistedObject)(object)((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(serverName);
	}

	internal static bool IsValidLinksStoreSettings(LinksStoreSettings linksStoreSettings)
	{
		if (linksStoreSettings == null)
		{
			return false;
		}
		return IsValidDatabaseSettings(linksStoreSettings.Database, SharedDatabaseType.SearchLinksDatabase);
	}

	internal static bool IsValidCrawlComponentSettings(CrawlComponentSettings crawlComponentSettings)
	{
		if (crawlComponentSettings == null)
		{
			return false;
		}
		if (!IsValidServerName(crawlComponentSettings.ServerName))
		{
			return false;
		}
		string failureMessage = string.Empty;
		if (!IsValidServerLocalShare(crawlComponentSettings.ServerName, crawlComponentSettings.IndexLocation, ref failureMessage))
		{
			return false;
		}
		return true;
	}

	internal static bool IsValidAnalyticsReportingStoreSettings(AnalyticsReportingStoreSettings analyticsReportingStoreSettings)
	{
		if (analyticsReportingStoreSettings == null)
		{
			return false;
		}
		return IsValidDatabaseSettings(analyticsReportingStoreSettings.Database, SharedDatabaseType.SearchAnalyticsReportingDatabase);
	}

	internal static bool IsValidServerLocalShare(string server, string localdir, ref string failureMessage)
	{
		string text = StringResourceManager.GetString(LocStringId.SearchConfigWizard_InvalidLocalDir);
		failureMessage = string.Empty;
		if (SearchAdminUtils.IsNullOrEmptyString(server) || SearchAdminUtils.IsNullOrEmptyString(localdir))
		{
			failureMessage = text;
			return false;
		}
		SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers).GetValue<SPServer>(server);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			failureMessage = text;
			return false;
		}
		try
		{
			SearchApiFactory.CreateSearchApi(value).ValidateApplicationPath(localdir, int.Parse("60000000", CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684699449u, ULSCat.msoulscat_SEARCH_Admin, ex, "Error occured when executing IsValidServerLocalShare():");
			failureMessage = ex.Message;
			return false;
		}
		return true;
	}

	internal static TopologySettings SuggestTopologySettings(TopologySettings current, TopologyScaleSize scale)
	{
		CheckTopologyScaleSize(scale);
		TopologySettings topologySettings = ((current != null) ? new TopologySettings(current.ToXml(TopologySettingsXmlOptions.WriteForTopolgyUI)) : new TopologySettings());
		SuggestAdminComponent(topologySettings);
		SuggestSearchSettingsDatabase(topologySettings);
		int num = GetSuggestedIndexerServerCount(scale) - topologySettings.CrawlTopology.CrawlComponents.Count;
		int num2 = GetSuggestedAnalyticsReportingDBCount(scale) - topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores.Count;
		int num3 = GetSuggestedLinksDBCount(scale) - topologySettings.CrawlTopology.LinksStores.Count;
		for (int i = 0; i < num; i++)
		{
			AddNewIndexComponent(topologySettings);
		}
		for (int j = 0; j < num2; j++)
		{
			AddNewAnalyticsReportingDB(topologySettings);
		}
		for (int k = 0; k < num3; k++)
		{
			AddNewLinksDB(topologySettings);
		}
		return topologySettings;
	}

	internal static string GetNewIndexDatabaseName(TopologySettings topologySettings)
	{
		if (topologySettings == null)
		{
			throw new ArgumentNullException("topologySettings");
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (CrawlStoreSettings crawlStore in topologySettings.CrawlTopology.CrawlStores)
		{
			hashSet.Add(crawlStore.Database.Name.ToUpperInvariant());
		}
		return SearchAdminUtils.GetUniqueName("SearchCrawlDB", hashSet);
	}

	internal static string GetNewLinksDatabaseName(TopologySettings topologySettings)
	{
		if (topologySettings == null)
		{
			throw new ArgumentNullException("topologySettings");
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (LinksStoreSettings linksStore in topologySettings.CrawlTopology.LinksStores)
		{
			hashSet.Add(linksStore.Database.Name.ToUpperInvariant());
		}
		return SearchAdminUtils.GetUniqueName("SearchLinksDB", hashSet);
	}

	internal static string GetNewAnalyticsReportingDatabaseName(TopologySettings topologySettings)
	{
		if (topologySettings == null)
		{
			throw new ArgumentNullException("topologySettings");
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (AnalyticsReportingStoreSettings analyticsReportingStore in topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores)
		{
			hashSet.Add(analyticsReportingStore.Database.Name.ToUpperInvariant());
		}
		return SearchAdminUtils.GetUniqueName("SearchAnalyticsReportingDB", hashSet);
	}

	internal void RefreshContext()
	{
		if ((SPPersistedObject)(object)SCWContext == (SPPersistedObject)null)
		{
			ArgumentNullException ex = new ArgumentNullException("SCWContext");
			ULS.SendExceptionTag(1684746290u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw ex;
		}
		scwContext = (SearchConfigWizardContext)((SPPersistedObject)SCWContext).Clone();
	}

	internal void UpdateIgnoreSPUpdatedConcurrencyException(string description, SearchConfigWizardUpdateDelegate updateDelegate)
	{
		UpdateIgnoreSPUpdatedConcurrencyException(description, updateDelegate, this);
	}

	internal void RunIgnoreSPUpdatedConcurrencyException(string description, SearchConfigWizardUpdateDelegate updateDelegate)
	{
		UpdateIgnoreSPUpdatedConcurrencyException(description, updateDelegate, null);
	}

	private void UpdateIgnoreSPUpdatedConcurrencyException(string description, SearchConfigWizardUpdateDelegate updateDelegate, SearchConfigWizard searchConfigWizardToUpdate)
	{
		//IL_005f: Expected O, but got Unknown
		if (SearchAdminUtils.IsNullOrEmptyString(description))
		{
			ArgumentNullException ex = new ArgumentNullException("description");
			ULS.SendExceptionTag(1684746291u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw ex;
		}
		if (updateDelegate == null)
		{
			ArgumentNullException ex2 = new ArgumentNullException("updateDelegate");
			ULS.SendExceptionTag(1684746292u, ULSCat.msoulscat_SEARCH_Admin, ex2);
			throw ex2;
		}
		int num = 3;
		while (num > 0)
		{
			num--;
			try
			{
				updateDelegate();
				searchConfigWizardToUpdate?.Update();
				break;
			}
			catch (SPUpdatedConcurrencyException ex3)
			{
				SPUpdatedConcurrencyException ex4 = ex3;
				if (num == 0)
				{
					ULS.SendExceptionTag(1684746293u, ULSCat.msoulscat_SEARCH_Admin, (Exception)(object)ex4, description + ": failed to update after retried. Throw Exception.");
					throw;
				}
				ULS.SendTraceTag(1684746294u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, description + ": Ignore SPUpdatedConcurrencyException and will try again.");
				if (searchConfigWizardToUpdate != null)
				{
					ULS.SendTraceTag(1684746295u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, description + ": calls SearchConfigWizard.RefreshContext");
					searchConfigWizardToUpdate.RefreshContext();
				}
			}
		}
	}

	private static void AddNewIndexComponent(TopologySettings topologySettings)
	{
		AddNewIndexDB(topologySettings);
		AddNewIndexComponentNewServer(topologySettings);
	}

	private static void AddNewIndexComponentNewServer(TopologySettings topologySettings)
	{
		CrawlComponentSettings crawlComponentSettings = new CrawlComponentSettings();
		crawlComponentSettings.ServerName = GetNewIndexServerName();
		crawlComponentSettings.IndexLocation = GetNewLocalIndexDir(crawlComponentSettings.ServerName);
		topologySettings.CrawlTopology.CrawlComponents.Add(crawlComponentSettings);
	}

	internal static string GetNewLocalIndexDir(string server)
	{
		string text = GetDefaultIndexLocation(server);
		if (SearchAdminUtils.IsNullOrEmptyString(text))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}:\\index", new object[1] { GetSystemDrive(server) });
		}
		return text;
	}

	internal static string GetNewLocalQueryDir(string server)
	{
		string text = GetDefaultIndexLocation(server);
		if (SearchAdminUtils.IsNullOrEmptyString(text))
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}:\\query", new object[1] { GetSystemDrive(server) });
		}
		return text;
	}

	private static string GetDefaultIndexLocation(string server)
	{
		if (SearchAdminUtils.IsNullOrEmptyString(server))
		{
			ArgumentNullException ex = new ArgumentNullException("server");
			ULS.SendExceptionTag(1684746351u, ULSCat.msoulscat_SEARCH_Admin, ex, "GetDefaultIndexLocation failed due to null server parameter.");
			throw ex;
		}
		SPServer val = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[server];
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ArgumentNullException ex2 = new ArgumentNullException("spServer");
			ULS.SendExceptionTag(1684746352u, ULSCat.msoulscat_SEARCH_Admin, ex2, "GetDefaultIndexLocation failed due to null spServer.");
			throw ex2;
		}
		SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)val.ServiceInstances).GetValue<SearchServiceInstance>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ArgumentNullException ex3 = new ArgumentNullException("searchServiceInstance");
			ULS.SendExceptionTag(1684746353u, ULSCat.msoulscat_SEARCH_Admin, ex3, "GetDefaultIndexLocation failed due to null searchServiceInstance.");
			throw ex3;
		}
		return value.DefaultIndexLocation;
	}

	private static string GetSystemDrive(string server)
	{
		if (SearchAdminUtils.IsNullOrEmptyString(server))
		{
			ArgumentNullException ex = new ArgumentNullException("server");
			ULS.SendExceptionTag(1684746354u, ULSCat.msoulscat_SEARCH_Admin, ex, "GetSystemDrive failed due to null server parameter.");
			throw ex;
		}
		SPServer server2 = ((SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)[server];
		SearchApi searchApi = SearchApiFactory.CreateSearchApi(server2);
		if (searchApi == null)
		{
			ArgumentNullException ex2 = new ArgumentNullException("searchApi");
			ULS.SendExceptionTag(1684746355u, ULSCat.msoulscat_SEARCH_Admin, ex2, "GetSystemDrive failed due to null searchApi.");
			throw ex2;
		}
		return searchApi.SystemDrive;
	}

	private static CrawlStoreSettings AddNewIndexDB(TopologySettings topologySettings)
	{
		CrawlStoreSettings crawlStoreSettings = new CrawlStoreSettings();
		crawlStoreSettings.Database = new DatabaseSettings();
		crawlStoreSettings.Database.Server = GetNewDatabaseServerName();
		crawlStoreSettings.Database.Name = GetNewIndexDatabaseName(topologySettings);
		topologySettings.CrawlTopology.CrawlStores.Add(crawlStoreSettings);
		return crawlStoreSettings;
	}

	private static LinksStoreSettings AddNewLinksDB(TopologySettings topologySettings)
	{
		LinksStoreSettings linksStoreSettings = new LinksStoreSettings();
		linksStoreSettings.Database = new DatabaseSettings();
		linksStoreSettings.Database.Server = GetNewDatabaseServerName();
		linksStoreSettings.Database.Name = GetNewLinksDatabaseName(topologySettings);
		topologySettings.CrawlTopology.LinksStores.Add(linksStoreSettings);
		return linksStoreSettings;
	}

	private static AnalyticsReportingStoreSettings AddNewAnalyticsReportingDB(TopologySettings topologySettings)
	{
		AnalyticsReportingStoreSettings analyticsReportingStoreSettings = new AnalyticsReportingStoreSettings();
		analyticsReportingStoreSettings.Database = new DatabaseSettings();
		analyticsReportingStoreSettings.Database.Server = GetNewDatabaseServerName();
		analyticsReportingStoreSettings.Database.Name = GetNewAnalyticsReportingDatabaseName(topologySettings);
		topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores.Add(analyticsReportingStoreSettings);
		return analyticsReportingStoreSettings;
	}

	private static string GetNewIndexServerName()
	{
		return ((SPPersistedObject)SPServer.Local).Name;
	}

	private static string GetNewQueryServerName()
	{
		return ((SPPersistedObject)SPServer.Local).Name;
	}

	private static void SuggestAdminComponent(TopologySettings suggestedTopology)
	{
		if (SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.AdminTopology.AdminComponentServer))
		{
			suggestedTopology.AdminTopology.AdminComponentServer = GetNewAdminComponentServer();
		}
		if (SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.AdminTopology.AdminDatabase.Server) || SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.AdminTopology.AdminDatabase.Server))
		{
			suggestedTopology.AdminTopology.AdminDatabase.Username = null;
			suggestedTopology.AdminTopology.AdminDatabase.Password = null;
		}
		if (SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.AdminTopology.AdminDatabase.Server))
		{
			suggestedTopology.AdminTopology.AdminDatabase.Server = GetNewAminComponentDBServer();
		}
		if (SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.AdminTopology.AdminDatabase.Name))
		{
			suggestedTopology.AdminTopology.AdminDatabase.Name = GetNewAminComponentDBName();
		}
	}

	private static void SuggestSearchSettingsDatabase(TopologySettings suggestedTopology)
	{
		if (SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.SearchSettingsTopology.Database.Server) || SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.SearchSettingsTopology.Database.Name))
		{
			suggestedTopology.SearchSettingsTopology.Database.Username = null;
			suggestedTopology.SearchSettingsTopology.Database.Password = null;
		}
		if (SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.SearchSettingsTopology.Database.Server))
		{
			suggestedTopology.SearchSettingsTopology.Database.Server = SearchAdminUtils.GetDefaultDBServer();
		}
		if (SearchAdminUtils.IsNullOrEmptyString(suggestedTopology.SearchSettingsTopology.Database.Name))
		{
			suggestedTopology.SearchSettingsTopology.Database.Name = GetNewSearchSettingsDBName();
		}
	}

	private static string GetNewSearchSettingsDBName()
	{
		return "SearchSettingsDB";
	}

	private static string GetNewAminComponentDBName()
	{
		return "SearchAdminDB";
	}

	private static string GetNewAminComponentDBServer()
	{
		return SearchAdminUtils.GetDefaultDBServer();
	}

	private static string GetNewAdminComponentServer()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)null)
		{
			return string.Empty;
		}
		if ((int)SPServer.Local.Role != 1 && (int)SPServer.Local.Role != 10)
		{
			return ((SPPersistedObject)SPServer.Local).Name;
		}
		foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)SPFarm.Local.Servers)
		{
			if ((int)item.Role != 1 && (int)item.Role != 10)
			{
				SPWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)item.ServiceInstances).GetValue<SPWebServiceInstance>("WSS_Administration");
				if ((SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 0)
				{
					return ((SPPersistedObject)item).Name;
				}
			}
		}
		return string.Empty;
	}

	private static void CheckTopologyScaleSize(TopologyScaleSize scale)
	{
		if (scale == TopologyScaleSize.TopologyScaleFirst || scale == TopologyScaleSize.TopologyScaleLast)
		{
			throw new ArgumentOutOfRangeException("scale", scale, string.Empty);
		}
	}

	internal SearchConfigurationJobDefinition GetSearchConfigurationTimerJob()
	{
		return null;
	}

	internal override List<SearchConfigWizardFinishStageId> GetSearchConfigurationActionList()
	{
		List<SearchConfigWizardFinishStageId> list = new List<SearchConfigWizardFinishStageId>();
		switch (ActionType)
		{
		case SearchConfigWizardActionType.CreateNewSSA:
			list.Add(SearchConfigWizardFinishStageId.SearchService);
			list.Add(SearchConfigWizardFinishStageId.SearchServiceApplication);
			break;
		case SearchConfigWizardActionType.ExtendTopology:
			list.Add(SearchConfigWizardFinishStageId.SearchServiceApplication);
			break;
		case SearchConfigWizardActionType.UpdateProperty:
			list.Add(SearchConfigWizardFinishStageId.UpdateProperty);
			break;
		default:
			throw new NotSupportedException();
		}
		return list;
	}

	internal override void UpdateProperties()
	{
		if ((SPPersistedObject)(object)SearchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("SearchApplication");
		}
		if ((SPPersistedObject)(object)SearchManagerWebServiceApplicationPool != (SPPersistedObject)null)
		{
			try
			{
				if ((SPPersistedObject)(object)((SPIisWebServiceApplication)SearchApplication).ApplicationPool == (SPPersistedObject)null || ((SPIisWebServiceApplication)SearchApplication).ApplicationPool.Name != SearchManagerWebServiceApplicationPool.Name)
				{
					SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("Update the application pool for SearchServiceApplication", delegate
					{
						((SPIisWebServiceApplication)SearchApplication).ApplicationPool = SearchManagerWebServiceApplicationPool;
						((SPPersistedObject)SearchApplication).Update();
						((SPPersistedObject)SearchApplication).Provision();
					}, delegate
					{
						SearchApplication = ((SPPersistedObject)SearchApplication).Clone() as SearchServiceApplication;
					});
				}
			}
			finally
			{
				UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.UpdateProperties: reset SearchManagerWebServiceApplicationPool to null.", delegate
				{
					SearchManagerWebServiceApplicationPool = null;
				});
			}
		}
		if ((SPPersistedObject)(object)SearchAdminWebServiceApplicationPool != (SPPersistedObject)null)
		{
			try
			{
				SearchAdminWebServiceApplication searchAdminWebServiceApp = SearchAdminWebService.GetApplication(SearchApplication);
				SPIisWebServiceApplicationPool val = null;
				if ((SPPersistedObject)(object)searchAdminWebServiceApp != (SPPersistedObject)null)
				{
					val = ((SPIisWebServiceApplication)searchAdminWebServiceApp).ApplicationPool;
				}
				if ((SPPersistedObject)(object)val == (SPPersistedObject)null || val.Name != SearchAdminWebServiceApplicationPool.Name)
				{
					SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("Update the search admin web service application pool for SearchServiceApplication", delegate
					{
						((SPIisWebServiceApplication)searchAdminWebServiceApp).ApplicationPool = SearchAdminWebServiceApplicationPool;
						((SPPersistedObject)searchAdminWebServiceApp).Update();
						((SPPersistedObject)searchAdminWebServiceApp).Provision();
					}, delegate
					{
						searchAdminWebServiceApp = searchAdminWebServiceApp;
					});
				}
			}
			finally
			{
				UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.UpdateProperties: reset SearchAdminWebServiceApplicationPool to null.", delegate
				{
					SearchAdminWebServiceApplicationPool = null;
				});
			}
		}
		if (SearchAdminUtils.IsMOSSEnterpriseSKU())
		{
			UpdateFastSearchSpecificProperties();
		}
	}

	private void UpdateFastSearchSpecificProperties()
	{
		UpdateExtendedQueryProperties(newSSA: false);
	}

	internal string ValidateTopologyDatabase(string database, string server, string connectionString, SharedDatabaseType sharedDatabaseType, bool isNewDB, int currentIndex)
	{
		string text = null;
		if (SearchAdminUtils.IsNullOrEmptyString(database) || SearchAdminUtils.IsNullOrEmptyString(database.Trim()))
		{
			text = StringResourceManager.GetString(LocStringId.SearchConfigWizard_ValidateTopologyDatabase_NullDatabaseName);
			ULS.SendTraceTag(1684746356u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.ValidateTopologyDatabase failed: {0}.", text);
			return text;
		}
		if (SearchAdminUtils.IsNullOrEmptyString(server) || SearchAdminUtils.IsNullOrEmptyString(server.Trim()))
		{
			text = StringResourceManager.GetString(LocStringId.SearchConfigWizard_ValidateTopologyDatabase_NullDatabaseServer);
			ULS.SendTraceTag(1684746357u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.ValidateTopologyDatabase failed: {0}.", text);
			return text;
		}
		switch (sharedDatabaseType)
		{
		case SharedDatabaseType.SearchDatabase:
		case SharedDatabaseType.SearchGathererDatabase:
		case SharedDatabaseType.SearchAdminDatabase:
		case SharedDatabaseType.SearchAnalyticsReportingDatabase:
		case SharedDatabaseType.SearchLinksDatabase:
		case SharedDatabaseType.SearchSettingsDatabase:
		{
			ULS.SendTraceTag(1684746358u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizard.ValidateTopologyDatabase sharedDatabaseType is {0}.", sharedDatabaseType.ToString());
			TopologySettings topologySettings = GetTopologySettings();
			if (!isNewDB && (sharedDatabaseType == SharedDatabaseType.SearchGathererDatabase || sharedDatabaseType == SharedDatabaseType.SearchAnalyticsReportingDatabase || sharedDatabaseType == SharedDatabaseType.SearchLinksDatabase))
			{
				int num = 0;
				switch (sharedDatabaseType)
				{
				case SharedDatabaseType.SearchGathererDatabase:
					num = topologySettings.CrawlTopology.CrawlStores.Count;
					break;
				case SharedDatabaseType.SearchAnalyticsReportingDatabase:
					num = topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores.Count;
					break;
				case SharedDatabaseType.SearchLinksDatabase:
					num = topologySettings.CrawlTopology.LinksStores.Count;
					break;
				}
				if (currentIndex < 0 || currentIndex >= num)
				{
					string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_ValidateTopologyDatabase_InvalidCurrentIndex), new object[3]
					{
						currentIndex,
						sharedDatabaseType.ToString(),
						num
					});
					ArgumentOutOfRangeException ex2 = new ArgumentOutOfRangeException("currentIndex", currentIndex, message);
					ULS.SendExceptionTag(1684746360u, ULSCat.msoulscat_SEARCH_Admin, ex2);
					throw ex2;
				}
			}
			List<DatabaseSettings> list = new List<DatabaseSettings>();
			if (sharedDatabaseType != SharedDatabaseType.SearchAdminDatabase)
			{
				list.Add(topologySettings.AdminTopology.AdminDatabase);
			}
			if (sharedDatabaseType != SharedDatabaseType.SearchSettingsDatabase)
			{
				list.Add(topologySettings.SearchSettingsTopology.Database);
			}
			for (int i = 0; i < topologySettings.CrawlTopology.CrawlStores.Count; i++)
			{
				if (isNewDB || sharedDatabaseType != SharedDatabaseType.SearchGathererDatabase || i != currentIndex)
				{
					list.Add(topologySettings.CrawlTopology.CrawlStores[i].Database);
				}
			}
			for (int j = 0; j < topologySettings.CrawlTopology.LinksStores.Count; j++)
			{
				if (isNewDB || sharedDatabaseType != SharedDatabaseType.SearchLinksDatabase || j != currentIndex)
				{
					list.Add(topologySettings.CrawlTopology.LinksStores[j].Database);
				}
			}
			for (int k = 0; k < topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores.Count; k++)
			{
				if (isNewDB || sharedDatabaseType != SharedDatabaseType.SearchAnalyticsReportingDatabase || k != currentIndex)
				{
					list.Add(topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores[k].Database);
				}
			}
			string a = (SearchAdminUtils.IsNullOrEmptyString(server) ? database : (server + "\\" + database));
			foreach (DatabaseSettings item in list)
			{
				if (string.Equals(a, item.FullName, StringComparison.OrdinalIgnoreCase))
				{
					text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_ValidateTopologyDatabase_DuplicateDatabaseError), new object[2] { database, server });
					ULS.SendTraceTag(1684746361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text);
					return text;
				}
			}
			ULS.SendTraceTag(1684746362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizard.ValidateTopologyDatabase the database {0} at server {1} does not have a duplicate in current topology. SearchAppId:{2}", database, server, SearchAppGuid.ToString());
			if (DatabaseExistsInSearchTopology(database, server, out var sharedDatabaseType2))
			{
				if (sharedDatabaseType2 == sharedDatabaseType)
				{
					text = SspUtility.ValidateExistingDatabase(connectionString);
					if (text != null)
					{
						text = SspUtility.ValidateNewOrExistingDatabase(connectionString, sharedDatabaseType);
					}
				}
				else
				{
					text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_ValidateTopologyDatabase_ExistingDBTypeNotMatch), database, server, sharedDatabaseType2.ToString(), sharedDatabaseType.ToString());
				}
			}
			else
			{
				text = EnsureDatabaseIsClean(connectionString);
			}
			ULS.SendTraceTag(1684746544u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, text);
			return text;
		}
		default:
		{
			ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException("sharedDatabaseType", sharedDatabaseType, StringResourceManager.GetString(LocStringId.SearchConfigWizard_ValidateTopologyDatabase_InvalidSharedDatabaseType));
			ULS.SendExceptionTag(1684746359u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw ex;
		}
		}
	}

	private bool DatabaseExistsInSearchTopology(string database, string server, out SharedDatabaseType sharedDatabaseType)
	{
		if (SearchAppGuid == Guid.Empty)
		{
			sharedDatabaseType = SharedDatabaseType.None;
			ULS.SendTraceTag(1684746547u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "This is creating new SSA. All databases should not exist.");
			return false;
		}
		TopologySettings topologySettings = new TopologySettings(SearchApplication);
		string a = (SearchAdminUtils.IsNullOrEmptyString(server) ? database : (server + "\\" + database));
		if (string.Equals(a, topologySettings.AdminTopology.AdminDatabase.FullName, StringComparison.OrdinalIgnoreCase))
		{
			sharedDatabaseType = SharedDatabaseType.SearchAdminDatabase;
			ULS.SendTraceTag(1684746548u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The database {0} of type {1} at server {2} exists in {3}'s topology.", database, sharedDatabaseType.ToString(), server, SearchAppName);
			return true;
		}
		if (string.Equals(a, topologySettings.SearchSettingsTopology.Database.FullName, StringComparison.OrdinalIgnoreCase))
		{
			sharedDatabaseType = SharedDatabaseType.SearchSettingsDatabase;
			ULS.SendTraceTag(6162512u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The database {0} of type {1} at server {2} exists in {3}'s topology.", database, sharedDatabaseType.ToString(), server, SearchAppName);
			return true;
		}
		foreach (CrawlStoreSettings crawlStore in topologySettings.CrawlTopology.CrawlStores)
		{
			if (string.Equals(a, crawlStore.Database.FullName, StringComparison.OrdinalIgnoreCase))
			{
				sharedDatabaseType = SharedDatabaseType.SearchGathererDatabase;
				ULS.SendTraceTag(1684746549u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The database {0} of type {1} at server {2} exists in {3}'s topology.", database, sharedDatabaseType.ToString(), server, SearchAppName);
				return true;
			}
		}
		foreach (LinksStoreSettings linksStore in topologySettings.CrawlTopology.LinksStores)
		{
			if (string.Equals(a, linksStore.Database.FullName, StringComparison.OrdinalIgnoreCase))
			{
				sharedDatabaseType = SharedDatabaseType.SearchLinksDatabase;
				ULS.SendTraceTag(1835693368u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The database {0} of type {1} at server {2} exists in {3}'s topology.", database, sharedDatabaseType.ToString(), server, SearchAppName);
				return true;
			}
		}
		foreach (AnalyticsReportingStoreSettings analyticsReportingStore in topologySettings.AnalyticsReportingStoreCollection.AnalyticsReportingStores)
		{
			if (string.Equals(a, analyticsReportingStore.Database.FullName, StringComparison.OrdinalIgnoreCase))
			{
				sharedDatabaseType = SharedDatabaseType.SearchAnalyticsReportingDatabase;
				ULS.SendTraceTag(1835693369u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The database {0} of type {1} at server {2} exists in {3}'s topology.", database, sharedDatabaseType.ToString(), server, SearchAppName);
				return true;
			}
		}
		sharedDatabaseType = SharedDatabaseType.None;
		ULS.SendTraceTag(1684746551u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "The database {0} at server {1} does NOT exist in {2}'s topology.", database, server, SearchAppName);
		return false;
	}

	internal override SearchServiceApplication ProvisionSearchServiceApplication()
	{
		UpdateIgnoreSPUpdatedConcurrencyException("Set ProvisioningSSAFailureMessage to String.Empty.", delegate
		{
			ProvisioningSSAFailureMessage = string.Empty;
		});
		bihConsumer.BehaveAndThrow("ProvisionSSPException", new InvalidOperationException(StringResourceManager.GetString(LocStringId.SearchConfigWizard_BIH_ProvisionSSP)));
		if (SearchAppGuid == Guid.Empty)
		{
			ULS.SendTraceTag(1684746594u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.ProvisionSearchServiceApplication: create new SSA with name: {0}.", NewSSAName);
			CreateSearchApp();
		}
		else
		{
			ULS.SendTraceTag(1684746595u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.ProvisionSearchServiceApplication: extend the topology of existing SSA: {0}.", ((SPPersistedObject)SearchApplication).Name);
			UpdateSearchApp();
		}
		SearchConfigWizard searchConfigWizard = new SearchConfigWizard(((SPPersistedObject)SearchApplication).Id);
		searchConfigWizard.CreateSearchConfigWizardContext();
		ULS.SendTraceTag(1684746596u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.ProvisionSearchServiceApplication returned SearchApplication with Id {0}.", ((SPPersistedObject)SearchApplication).Id);
		searchApplication = (SearchServiceApplication)((SPPersistedObject)SearchApplication).Clone();
		return searchApplication;
	}

	private void StopUnusedSearchServiceInstances()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		Dictionary<Guid, SearchServiceInstance> dictionary = new Dictionary<Guid, SearchServiceInstance>();
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SearchService.Service).Instances)
		{
			SearchServiceInstance searchServiceInstance = item as SearchServiceInstance;
			if (!((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null) && (int)((SPPersistedObject)searchServiceInstance).Status == 0)
			{
				dictionary.Add(((SPPersistedObject)searchServiceInstance).Id, searchServiceInstance);
			}
		}
		foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPServiceApplication)SearchApplication).Service.Applications)
		{
			SearchServiceApplication searchServiceApplication = item2 as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				continue;
			}
			foreach (SearchServiceInstance item3 in SearchAdminUtils.GetServiceInstancesForApplication(searchServiceApplication))
			{
				if (dictionary.ContainsKey(((SPPersistedObject)item3).Id))
				{
					dictionary.Remove(((SPPersistedObject)item3).Id);
				}
			}
		}
		foreach (SearchServiceInstance value in dictionary.Values)
		{
			ULS.SendTraceTag(1714911852u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizard.StopSearchServiceInstnaces: Creating timer job to stop Search Service on {1} as it is not used by any search application.", ((SPPersistedObject)((SPServiceInstance)value).Server).Name);
			SPServiceInstanceJobDefinition val = new SPServiceInstanceJobDefinition((SPServiceInstance)(object)value, false);
			((SPPersistedObject)val).Update(true);
		}
	}

	internal override void UpdateSearchService()
	{
		CommitUpdatingServiceAccount();
	}

	internal void UpdatePerformanceLevel()
	{
		SearchService local = SearchService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ArgumentNullException ex = new ArgumentNullException("SearchService.Local");
			ULS.SendExceptionTag(1684746597u, ULSCat.msoulscat_SEARCH_Admin, ex, "SearchConfigWizard.UpdatePerformanceLevel finds a null SearchService.Local.");
			throw ex;
		}
		SearchPerformanceLevel perfLevel = FarmSearchConfigWizard.PerformanceLevel;
		if (local.PerformanceLevel != perfLevel)
		{
			ULS.SendTraceTag(1684746598u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.UpdatePerformanceLevel from {0} to {1}.", local.PerformanceLevel.ToString(), perfLevel.ToString());
			RunIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.UpdatePerformanceLevel", delegate
			{
				SearchService local2 = SearchService.Local;
				if ((SPPersistedObject)(object)local2 == (SPPersistedObject)null)
				{
					ArgumentNullException ex2 = new ArgumentNullException("SearchService.Local");
					ULS.SendExceptionTag(1684746599u, ULSCat.msoulscat_SEARCH_Admin, ex2, "SearchConfigWizard.UpdatePerformanceLevel finds a null SearchService.Local.");
					throw ex2;
				}
				local2.PerformanceLevel = perfLevel;
				((SPPersistedObject)local2).Update();
			});
		}
		else
		{
			ULS.SendTraceTag(1684746600u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizard.UpdatePerformanceLevel ignore. Perf level is {0}", local.PerformanceLevel.ToString());
		}
	}

	internal override AbstractSearchConfigWizard GetFarmSearchConfigWizard()
	{
		return FarmSearchConfigWizard;
	}

	private void UpdateExtendedQueryProperties(bool newSSA)
	{
		if (SearchQueryServiceLocations != null)
		{
			((SPPersistedObject)searchApplication).Properties[FastServiceApplicationProperties.FASTSearchQueryServiceLocation.ToString()] = SearchQueryServiceLocations;
		}
		if (SearchAdminServiceLocation != null)
		{
			((SPPersistedObject)searchApplication).Properties[FastServiceApplicationProperties.FASTSearchAdminServiceLocation.ToString()] = SearchAdminServiceLocation;
		}
		if (SearchResourceStoreLocation != null)
		{
			((SPPersistedObject)searchApplication).Properties[FastServiceApplicationProperties.FASTSearchResourceStoreLocation.ToString()] = SearchResourceStoreLocation;
		}
		if (SearchAdminServiceAuthentication != null)
		{
			((SPPersistedObject)searchApplication).Properties[FastServiceApplicationProperties.FASTSearchAdminServiceAuthenticationUser.ToString()] = SearchAdminServiceAuthentication;
		}
		if (newSSA)
		{
			searchApplication.DefaultSearchProvider = SearchProvider.FASTSearch;
			((SPPersistedObject)searchApplication).Properties[FastServiceApplicationProperties.FASTSearchManagedPropertyResultMapping.ToString()] = "N/A";
		}
	}

	private void CreateFastSearchApp()
	{
		SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.CreateSearchApp() searchapp Update.", delegate
		{
			((SPPersistedObject)searchApplication).Update(true);
		}, delegate
		{
			searchApplication = ((SPPersistedObject)searchApplication).Clone() as SearchServiceApplication;
		});
	}

	private void CreateSearchApp()
	{
		try
		{
			string newSSAName = FarmSearchConfigWizard.NewSSAName;
			bool newSSACloudIndex = FarmSearchConfigWizard.NewSSACloudIndex;
			searchApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(newSSAName);
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				searchApplication = SearchService.Service.CreateApplicationWithDefaultTopology(newSSAName, newSSACloudIndex, SearchManagerWebServiceApplicationPool, SearchAdminWebServiceApplicationPool);
				if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(1684746607u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.CreateSearchApp() failed. SearchService.Service.CreateApplicationWithDefaultTopology returns null.");
					throw new ArgumentNullException("searchApplication");
				}
				ULS.SendTraceTag(1684746608u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigWizard.CreateSearchApp() created new SearchApplication with Id {0}.", ((SPPersistedObject)searchApplication).Id);
				if (SearchAdminUtils.IsMOSSEnterpriseSKU())
				{
					CreateFastSearchApp();
				}
				SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.CreateSearchApp() searchapp provision.", delegate
				{
					((SPPersistedObject)searchApplication).Provision();
				}, delegate
				{
					searchApplication = ((SPPersistedObject)searchApplication).Clone() as SearchServiceApplication;
				});
			}
			SearchServiceApplicationProxy newProxy = null;
			newProxy = SearchService.Service.CreateProxy(newSSAName, searchApplication, SPPartitionOptions.UnPartitioned);
			((SPPersistedObject)newProxy).Update();
			SearchAdminUtils.UpdateIgnoreSPUpdatedConcurrencyException("SearchConfigWizard.CreateSearchApp() newProxy provision.", delegate
			{
				((SPPersistedObject)newProxy).Provision();
			}, delegate
			{
				newProxy = ((SPPersistedObject)newProxy).Clone() as SearchServiceApplicationProxy;
			});
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			SearchServiceApplicationProxy searchServiceApplicationProxy = null;
			foreach (SPServiceApplicationProxy proxy in val.Proxies)
			{
				if (((object)proxy).GetType() == typeof(SearchServiceApplicationProxy))
				{
					searchServiceApplicationProxy = proxy as SearchServiceApplicationProxy;
					if ((SPPersistedObject)(object)searchServiceApplicationProxy != (SPPersistedObject)null)
					{
						break;
					}
				}
			}
			if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
			{
				val.Add((SPServiceApplicationProxy)(object)newProxy);
				((SPPersistedObject)val).Update();
			}
			ClearTopologySettings();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684746609u, ULSCat.msoulscat_SEARCH_Admin, ex, "CreateSearchApp failed with exception.");
			if ((SPPersistedObject)(object)searchApplication != (SPPersistedObject)null)
			{
				try
				{
					SearchServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)((SPPersistedObject)searchApplication).Farm.ServiceProxies).GetValue<SearchServiceProxy>();
					ULS.SendTraceTag(1684746610u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Get proxy for current SSA.");
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
					{
						ULS.SendTraceTag(1684746611u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Proxy is NOT null.");
						foreach (SearchServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies)
						{
							ULS.SendTraceTag(1684746612u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Delete proxyApps.");
							if ((SPPersistedObject)(object)item != (SPPersistedObject)null && ((SPServiceApplication)searchApplication).IsConnected((SPServiceApplicationProxy)(object)item))
							{
								((SPPersistedObject)item).Delete();
							}
						}
					}
					RefreshSSA();
					((SPServiceApplication)searchApplication).Unprovision(true);
					((SPPersistedObject)searchApplication).Delete();
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(1684746613u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Clearing SSA threw an exception. Ignore it.");
				}
				finally
				{
					ULS.SendTraceTag(1684746614u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Removing the new created SSA.");
					searchApplication = null;
				}
				ULS.SendTraceTag(1684746615u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Removed the new created SSA.");
			}
			throw;
		}
	}

	private void RefreshSSA()
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		searchApplication = (SearchServiceApplication)((SPPersistedObject)searchApplication).Clone();
	}

	private void UpdateSSAAccount(bool isNewCreatedSearchApp)
	{
		RefreshSSA();
		SearchConfigWizard scw = (isNewCreatedSearchApp ? FarmSearchConfigWizard : this);
		ULS.SendTraceTag(1684746617u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Sets SSA account: {0}.", scw.ApplicationAccountUsername);
		_ = ((SPPersistedObject)searchApplication).Name;
		RunIgnoreSPUpdatedConcurrencyException("UpdateSSAAccount", delegate
		{
			searchApplication = (SearchServiceApplication)((SPPersistedObject)searchApplication).Clone();
			SPCentralAdministrationSecurity administrationAccessControl = ((SPServiceApplication)searchApplication).GetAdministrationAccessControl();
			SecurityIdentifier securityIdentifier = (SecurityIdentifier)new NTAccount(scw.ApplicationAccountUsername).Translate(typeof(SecurityIdentifier));
			((SPAclSecurity<SPCentralAdministrationRights>)(object)administrationAccessControl).SetAccessRule(new SPAclAccessRule<SPCentralAdministrationRights>((IdentityReference)new SecurityIdentifier(securityIdentifier.Value), (SPCentralAdministrationRights)(-1)));
			((SPServiceApplication)searchApplication).SetAdministrationAccessControl(administrationAccessControl);
		});
	}

	private void UpdateSearchApp()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		if ((int)((SPPersistedObject)searchApplication).Status == 4)
		{
			((SPPersistedObject)searchApplication).Provision();
		}
		TopologySettings topologySettings = new TopologySettings(searchApplication);
		if (string.Equals(topologySettings.ToXml(TopologySettingsXmlOptions.None), GetTopologySettings().ToXml(TopologySettingsXmlOptions.None), StringComparison.InvariantCultureIgnoreCase))
		{
			ULS.SendTraceTag(1684746803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Nothing changed with topology. Return from UpdateSearchApp.");
			return;
		}
		TopologyCommitJobStatus statusObject = TopologyCommitJobStatus.GetStatusObject(searchApplication);
		TopologySettings topologySettings2 = GetTopologySettings();
		string text = topologySettings2.ToXml(TopologySettingsXmlOptions.None);
		ULS.SendTraceTag(1684746804u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "topologySettingsToUpdate's xml of TopologySettingsXmlOptions.None is {0}.", text);
		ULS.SendTraceTag(1684746805u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "topologySettingsToUpdate's xml of TopologySettingsXmlOptions.WriteComponentIds is {0}.", topologySettings2.ToXml(TopologySettingsXmlOptions.WriteComponentIds));
		switch (statusObject.State)
		{
		case TopologyCommitJobState.Inactive:
		case TopologyCommitJobState.Failed:
		case TopologyCommitJobState.Canceled:
		case TopologyCommitJobState.FailedCancel:
			TopologyCommitJobDefinition.Create(searchApplication, topologySettings2);
			break;
		case TopologyCommitJobState.Finished:
			if (!string.Equals(statusObject.TopologySettingsXml, text, StringComparison.InvariantCulture))
			{
				TopologyCommitJobDefinition.Create(searchApplication, topologySettings2);
			}
			break;
		default:
		{
			NotSupportedException ex = new NotSupportedException();
			ULS.SendExceptionTag(1684746806u, ULSCat.msoulscat_SEARCH_Admin, ex, "SearchConfigWizard.UpdateSearchApp() failed not supporting {0}.", statusObject.State.ToString());
			throw ex;
		}
		}
		WaitForTopologyTimerJobToFinish();
		StopUnusedSearchServiceInstances();
	}

	private void WaitForTopologyTimerJobToFinish()
	{
		TopologyCommitJobStatus currentState;
		while (true)
		{
			currentState = TopologyCommitJobStatus.GetStatusObject(searchApplication);
			if (currentState.State == TopologyCommitJobState.Finished)
			{
				return;
			}
			if (!SearchAdminUtils.IsNullOrEmptyString(currentState.FailureMessage))
			{
				ULS.SendTraceTag(1684746807u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology Timer job has failure message: {0}; but still in stage: {1}.", currentState.FailureMessage, currentState.State.ToString());
			}
			if (currentState.State == TopologyCommitJobState.Canceled)
			{
				ULS.SendTraceTag(1684746808u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology Timer job was cancelled for SearchServiceApplication Id: {0}.", ((SPPersistedObject)searchApplication).Id);
				UpdateIgnoreSPUpdatedConcurrencyException("Update ProvisioningSSAFailureMessage: " + currentState.FailureMessage, delegate
				{
					ProvisioningSSAFailureMessage = currentState.FailureMessage;
				});
				throw new SearchConfigWizardException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizardFinish_TopologyTimerJobCancelled), new object[1] { currentState.FailureMessage }));
			}
			if (currentState.State == TopologyCommitJobState.Failed || currentState.State == TopologyCommitJobState.FailedCancel)
			{
				break;
			}
			Thread.Sleep(1000);
		}
		ULS.SendTraceTag(1684746809u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology Timer job failed for SearchServiceApplication Id: {0}.", ((SPPersistedObject)searchApplication).Id);
		UpdateIgnoreSPUpdatedConcurrencyException("Update ProvisioningSSAFailureMessage:" + currentState.FailureMessage, delegate
		{
			ProvisioningSSAFailureMessage = currentState.FailureMessage;
		});
		throw new SearchConfigWizardException(StringResourceManager.GetString(LocStringId.SearchConfigWizardFinish_TopologyTimerJobFailed) + currentState.FailureMessage);
	}

	private void Update()
	{
		((SPPersistedObject)SCWContext).Update();
	}
}
