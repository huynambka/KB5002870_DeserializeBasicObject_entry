using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.OM;

internal class Application
{
	private RequestApplication m_app;

	private string m_dataserverName;

	private readonly ApplicationProperties m_properties;

	private readonly HostProperties m_hostProperties;

	private ApplicationConfiguration m_databaseConfiguration;

	private Lazy<CollationInfo> m_lazyCollation;

	private bool? m_fullTextEnabled;

	public LoginConfiguration LoginConfiguration
	{
		get
		{
			if (m_app.ApplicationSecretId != null)
			{
				return RequestCache.GetSecureStoreLogin(m_app.ApplicationSecretId, LoginType.ApplicationLogin);
			}
			return null;
		}
	}

	public IDatabaseConfiguration DatabaseConfiguration
	{
		get
		{
			if (m_databaseConfiguration == null)
			{
				m_databaseConfiguration = new ApplicationConfiguration(this);
			}
			return m_databaseConfiguration;
		}
	}

	public string Name => m_app.Name;

	public string AppDatabaseName => m_app.DatabaseName;

	public string Title => m_app.Title;

	public string DataServerName
	{
		get
		{
			if (string.IsNullOrEmpty(m_dataserverName))
			{
				m_dataserverName = DatabaseConfiguration.ServerName;
			}
			return m_dataserverName;
		}
	}

	public Uri Url => m_app.Url;

	public Uri AlternateUrl => m_app.AlternateUrl;

	public Uri ServerRelativeUrl => m_app.ServerRelativeUrl;

	public CultureInfo Culture => m_app.Culture;

	public CollationInfo Collation => m_lazyCollation.Value;

	public ApplicationProperties Properties => m_properties;

	public HostProperties HostProperties => m_hostProperties;

	public int UIVersion => m_app.UIVersion;

	public DateTime? LastAccessedDate => m_app.LastAccessedDate;

	public string ApplicationType => HostProperties.Select(HostProperty.PackageType);

	public bool IsAlchemy
	{
		get
		{
			if (ApplicationType != null)
			{
				return ApplicationType.Equals("Alchemy", StringComparison.Ordinal);
			}
			return false;
		}
	}

	public string ApplicationTemplateType => HostProperties.Select(HostProperty.AppTemplate);

	public AnonymousAccessMode AnonymousAccessMode
	{
		get
		{
			ULS.SendTraceTag(1401736u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Getting anonymous access mode. Application: '{0}'.", Name);
			AnonymousAccessMode? cachedAnonymousAccessMode = m_app.CachedAnonymousAccessMode;
			if (!cachedAnonymousAccessMode.HasValue)
			{
				return AnonymousAccessMode.None;
			}
			return cachedAnonymousAccessMode.Value;
		}
	}

	public Guid ID => m_app.Id;

	public Guid SiteId => m_app.SiteId;

	public uint LocaleId => m_app.LocaleId;

	public uint UserLocaleId => m_app.UserLocaleId;

	public TimeZoneInfo TimeZoneInformation => m_app.TimeZoneInfo;

	public bool ReadOnly
	{
		get
		{
			if (!m_app.ReadOnly)
			{
				return DatabaseConfiguration.ReadOnly;
			}
			return true;
		}
	}

	public Guid ServerReferenceId => m_app.ServerReferenceId;

	public string DatabaseName => m_app.DatabaseName;

	public string ApplicationSecretId => m_app.ApplicationSecretId;

	public bool FullTextEnabled
	{
		get
		{
			if (!m_fullTextEnabled.HasValue)
			{
				ApplicationCommandScope commandScope = GetCommandScope(UserPrivileges.Read);
				m_fullTextEnabled = FtsCatalogManager.HasFullTextCatalog(commandScope.Connection);
			}
			return m_fullTextEnabled.Value;
		}
		set
		{
			m_fullTextEnabled = value;
		}
	}

	public string LayoutsFolder => m_app.LayoutsFolder;

	public Application(RequestApplication app, CollationInfo collation = null)
	{
		Application application = this;
		m_app = app;
		m_properties = new ApplicationProperties();
		m_hostProperties = new HostProperties();
		Func<CollationInfo> valueFactory = () => collation ?? application.GetCollationInfo(ContextScope.Current.User);
		m_lazyCollation = new Lazy<CollationInfo>(valueFactory, LazyThreadSafetyMode.ExecutionAndPublication);
	}

	public string GetInternalCollationName(CurrentUser user)
	{
		return GetCollationName(user);
	}

	public ApplicationCommandScope GetCommandScope(UserPrivileges requestedPrivileges)
	{
		return GetCommandScope(ContextScope.Current.User, requestedPrivileges);
	}

	public ApplicationCommandScope GetCommandScope(CurrentUser user, UserPrivileges requestedPrivileges)
	{
		return ApplicationCommandScope.Get(this, user, requestedPrivileges);
	}

	public ApplicationCommandScope OpenMetricsCommandScope()
	{
		return ElevatedMetricsCommandScope.Open(this);
	}

	public string GetDatabaseConnectionString()
	{
		return DataHost.GetConnectionStringForApplication(DatabaseConfiguration);
	}

	public List<AccessObject> GetAllObjects()
	{
		return AccessObjectCollection.GetAll(this);
	}

	public IEnumerable<AccessObject> GetAllObjects(AccessObjectType type)
	{
		List<AccessObject> list = new List<AccessObject>();
		foreach (AccessObject allObject in GetAllObjects())
		{
			if (allObject.ObjectType == type)
			{
				list.Add(allObject);
			}
		}
		return list;
	}

	public void GetChangedObjects(List<AccessObjectIdentity> knownObjects, out List<AccessObject> newObjects, out List<AccessObject> updatedObjects, out List<int> deletedObjects)
	{
		AccessObjectCollection.GetChanges(this, knownObjects, out newObjects, out updatedObjects, out deletedObjects);
	}

	public List<AccessObject> GetObjectAndItsChildren(int id, bool validateColumnsInTableCsdl = true)
	{
		return AccessObjectCollection.GetParentAndChildren(this, id, validateColumnsInTableCsdl);
	}

	public List<Notification> GetApplicationNotifications(HashSet<MessageSeverity> severities)
	{
		List<Notification> list = new List<Notification>();
		UserRole role = ContextScope.Current.User.GetRole(this);
		using IServer server = ServerFactory.Create(DatabaseConfiguration);
		using IDatabase database = server.Databases.Get(DatabaseConfiguration);
		List<INotifier> list2 = new List<INotifier>();
		list2.Add(new DatabaseSizeLimitNotifier(database, role));
		list2.Add(new DeprecationNotifier(role, SiteId));
		List<INotifier> list3 = list2;
		foreach (INotifier item in list3)
		{
			IEnumerable<Notification> notifications = item.GetNotifications(severities);
			list.AddRange(notifications);
		}
		return list;
	}

	public void Validate()
	{
		if (DatabaseConfiguration == null)
		{
			throw new InvalidOperationException("Application validation failed. The Locator is invalid.");
		}
	}

	public IEnumerable<string> GetTableNamesFromSchema(string schemaName)
	{
		List<string> list = new List<string>();
		ApplicationCommandScope commandScope = GetCommandScope(UserPrivileges.Read);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("SELECT name FROM sys.tables WHERE schema_name(schema_id) = {0};", SqlString.Value(schemaName));
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetTableNamesFromSchema");
			monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
			using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					list.Add(sqlDataReader.GetString(0));
				}
			}
		}
		return list;
	}

	public static HashSet<string> GetReadOnlyObjects(SecureSqlCommand command, bool includeExternalLinks)
	{
		ULS.SendTraceTag(4539078u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Application.GetReadOnlyObjects: Begin. includeExternalLinks: {0}.", includeExternalLinks);
		HashSet<string> hashSet = new HashSet<string>(SqlIdentifierComparer.Comparer);
		if (!ContextScope.Current.Application.Properties.IsReadOnlyColumnPresent)
		{
			if (!includeExternalLinks)
			{
				return hashSet;
			}
			command.CommandType = CommandType.Text;
			command.CommandText = SqlString.Constant("SELECT [ObjectName] FROM [AccessSystem].[Objects] WHERE [ObjectTypeNumber] = 101");
		}
		else
		{
			command.CommandType = CommandType.Text;
			command.CommandText = SqlString.Constant("SELECT [ObjectName] FROM [AccessSystem].[Objects] WHERE [IsReadOnly] = 1 AND [ObjectTypeNumber] = 100");
			if (includeExternalLinks)
			{
				command.CommandText += SqlString.Constant(" OR [ObjectTypeNumber] = 101");
			}
		}
		using (SqlDataReader sqlDataReader = command.ExecuteReader())
		{
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					hashSet.Add(sqlDataReader.GetString(0));
				}
			}
		}
		ULS.SendTraceTag(4539079u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Application.GetReadOnlyObjects: Finished. Count of read only objects: {0}.", hashSet.Count);
		return hashSet;
	}

	public DateTime UtcToLocalTime(DateTime dateTime)
	{
		return TimeZoneInfo.ConvertTimeFromUtc(dateTime, m_app.TimeZoneInfo);
	}

	public DateTime LocalTimeToUtc(DateTime dateTime)
	{
		return TimeZoneInfo.ConvertTimeToUtc(dateTime, m_app.TimeZoneInfo);
	}

	public string GetStaticPageUrl(string pageName)
	{
		return string.Concat(m_app.StaticPageBaseUrl, "/", pageName);
	}

	public void ValidateApplicationDatabaseUserObjects()
	{
		ULS.SendTraceTag(2144219u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "Application.ValidateApplicationDatabaseUserObjects: Begin.");
		try
		{
			List<SqlString> list = new List<SqlString>();
			ApplicationCommandScope commandScope = GetCommandScope(UserPrivileges.Author);
			using (SecureSqlCommand command = commandScope.CreateCommand())
			{
				list.AddRange(Query.GetScriptForUserQueries(command, encloseScriptWithTryCatch: true));
				list.AddRange(DataMacro.GetScriptForDependentDataMacros(null, null, command, isIgnoreRecompilationFailures: false, encloseScriptWithTryCatch: true));
			}
			if (list.Count <= 0)
			{
				return;
			}
			int num = 6;
			bool flag = false;
			while (!flag || list.Count > 0)
			{
				List<SqlString> range = list.GetRange(0, (num <= list.Count) ? num : list.Count);
				using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
				{
					secureSqlCommand.CommandType = CommandType.Text;
					secureSqlCommand.CommandText = range.SeparateBy("\n");
					secureSqlCommand.ExecuteNonQueryLogged();
				}
				flag = true;
				list.RemoveRange(0, range.Count);
			}
			ULS.SendTraceTag(2144222u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "Application.ValidateApplicationDatabaseUserObjects: Finished.");
		}
		catch (Exception ex)
		{
			if ((ex is AccessServerMessageIdException && ((ex as AccessServerMessageIdException).ExceptionMessage.Id == AccessServerMessageId.ValidateApplicationException_InvalidUserObjectDefinition || (ex as AccessServerMessageIdException).ExceptionMessage.Id == AccessServerMessageId.ValidateApplicationException_InvalidEventDatamacroDefinition)) || (ex is SqlException && new AccessSqlExceptionHandler(ex as SqlException, designTime: true).AccessException.ExceptionMessage.Id != AccessServerMessageId.AccessSqlException_GenericError))
			{
				throw;
			}
			ULS.SendTraceTag(2144221u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "Application.ValidateApplicationDatabaseUserObjects: Validating the app threw an exception that can't be fixed by the user. Skipping validation of the spapp. Exception: {0}", ex.Message);
		}
	}

	internal DateTimeFormatInfo GetCurrentDateTimeFormat()
	{
		return m_app.DateTimeFormatInfo;
	}

	internal string GetLocalizedString(string source)
	{
		return GetLocalizedString(source, ApplicationHost.Resources.DefaultResourceFile);
	}

	internal string GetLocalizedString(string source, string resource)
	{
		return ApplicationHost.GetLocalizedString(source, resource, (uint)m_app.Culture.LCID);
	}

	private string GetCollationName(CurrentUser user)
	{
		ApplicationCommandScope commandScope = GetCommandScope(user, UserPrivileges.Read);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("SELECT {0}();", SqlString.QualifiedIdentifier("AccessSystem", "DatabaseCollationSelect"));
		return secureSqlCommand.ExecuteScalarLogged(commandScope) as string;
	}

	private CollationInfo GetCollationInfo(CurrentUser user)
	{
		ApplicationCommandScope commandScope = GetCommandScope(user, UserPrivileges.Read);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "DatabaseCollationInfoSelect");
		SqlParameter sqlParameter = secureSqlCommand.Parameters.Add("@ComparisonStyle", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = secureSqlCommand.Parameters.Add("@LCID", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Output;
		secureSqlCommand.ExecuteNonQueryLogged(commandScope);
		int comparisonStyles = (int)sqlParameter.Value;
		int culture = (int)sqlParameter2.Value;
		return new CollationInfo(new CultureInfo(culture), CollationInfo.ConvertSqlComparisonStyles(comparisonStyles));
	}

	public void GetChangedObjectsOnRename(int objectID, out List<AccessObject> updatedObjects)
	{
		AccessObjectCollection.GetDependentObjectsForRename(this, objectID, out updatedObjects);
	}

	public void GetObjectsToBeClosedForRename(int objectID, List<AccessObjectIdentity> openObjects, out List<AccessObject> objectsForClosing)
	{
		objectsForClosing = new List<AccessObject>();
		AccessObjectCollection.GetDependentObjectsForRename(this, objectID, out objectsForClosing);
		Dictionary<int, AccessObjectIdentity> openObjectsIdentities = openObjects.ToDictionary((AccessObjectIdentity a) => a.ID);
		objectsForClosing = objectsForClosing.Where((AccessObject k) => openObjectsIdentities.ContainsKey(k.ID) && k.ID != objectID).ToList();
	}

	public void SetAppDatabaseAsAccessed()
	{
		DateTime date = DateTime.UtcNow.Date;
		ULS.SendTraceTag(4334051u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Application.SetAppDatabaseAsAccessed: ApplicationName='{0}'. LastAccessedDate='{1}'; CurrentDate='{2}'. Start.", Name, LastAccessedDate, date);
		if (!LastAccessedDate.HasValue || LastAccessedDate < date)
		{
			try
			{
				using IDatabaseStorageHost databaseStorageHost = ApplicationHost.GetDatabaseStorageHost(DatabaseStorageType.Cold, SiteId, ID);
				databaseStorageHost.UpdateAccessedDate();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6635860u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "Application.SetAppDatabaseAsAccessed: ApplicationName='{0}'; Failed with Exception: {1}", Name, ex);
			}
		}
		ULS.SendTraceTag(4494538u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Application.SetAppDatabaseAsAccessed: ApplicationName='{0}'. End.", Name);
	}

	public void EnsureAppDatabaseIsActive()
	{
		ULS.SendTraceTag(4494539u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Application.EnsureAppDatabaseIsActive: ApplicationName='{0}'. Start.", Name);
		if (Enum.TryParse<DatabaseStorageState>(m_app.StorageState, out var result) && !DatabaseStorageHost.IsActive(result))
		{
			using IDatabaseStorageHost databaseStorageHost = ApplicationHost.GetDatabaseStorageHost(DatabaseStorageType.Cold, SiteId, ID);
			databaseStorageHost.Activate(asyncRestore: true);
		}
		ULS.SendTraceTag(4494541u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Application.EnsureAppDatabaseIsActive: ApplicationName='{0}'. End.", Name);
	}

	public void ResetPassword()
	{
		ULS.SendTraceTag(5325334u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Application.ResetPassword: ApplicationId='{0}'. Start.", ID);
		ResetPassword(DatabaseConfiguration, DatabaseConfiguration.DatabaseLogin);
		ULS.SendTraceTag(5325335u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Application.ResetPassword: ApplicationId='{0}'. End.", ID);
	}

	internal static void ResetPassword(IDatabaseConfiguration databaseConfiguration, LoginConfiguration loginConfiguration)
	{
		if (loginConfiguration != null)
		{
			ULS.SendTraceTag(5325336u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Application.ResetPassword: ServerName='{0}'; DatabaseName='{1}'; UserName='{2}'. Start.", databaseConfiguration, databaseConfiguration.DatabaseName, loginConfiguration.UserName);
			databaseConfiguration.DatabaseLogin.SecurePassword = PasswordManager.GeneratePassword();
			ApplicationHost.GetSecureStoreManager(LoginType.ApplicationLogin).SetLogin(loginConfiguration.LoginTargetApplicationId, loginConfiguration.UserName, loginConfiguration.SecurePassword);
			using (IServer server = ServerFactory.Create(databaseConfiguration))
			{
				server.Logins.Update(databaseConfiguration.DatabaseLogin);
			}
			ULS.SendTraceTag(5325337u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Application.ResetPassword: ServerName='{0}'; DatabaseName='{1}'; UserName='{2}'. End.", databaseConfiguration.ServerName, databaseConfiguration.DatabaseName, loginConfiguration.UserName);
		}
	}
}
