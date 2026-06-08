using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SearchDatabase : SPScaleOutDatabase, ITwoPhaseBackup
{
	private SqlSession sqlSession;

	private SqlDatabaseManager sqlDatabaseManager;

	private string sqlDatabaseManagerConnectionString;

	private Guid oldGuid = Guid.Empty;

	private Thread backupThread;

	private Exception backupException;

	private bool? isSqlExpress = null;

	public string FullName
	{
		get
		{
			string name = ((SPPersistedObject)this).Name;
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(((SPDatabase)this).DatabaseConnectionString);
			return sqlConnectionStringBuilder.DataSource + ":" + name;
		}
	}

	protected abstract string FriendlyName { get; }

	protected abstract string Description { get; }

	internal abstract DatabaseManager DatabaseManager { get; }

	internal SqlSession SqlSession
	{
		get
		{
			if (sqlSession == null || sqlSession.ConnectionString != SearchDatabaseConnectionString)
			{
				sqlSession = SqlSession.GetSession(SearchDatabaseConnectionString);
			}
			return sqlSession;
		}
	}

	internal IDbSession FailoverSqlSession => new FailoverSqlSession(SqlSession);

	internal string SearchDatabaseConnectionString => ((SPDatabase)this).DatabaseConnectionString;

	private SqlDatabaseManager SqlDatabaseManager
	{
		get
		{
			if (sqlDatabaseManager == null || ((SPDatabase)this).DatabaseConnectionString != sqlDatabaseManagerConnectionString)
			{
				sqlDatabaseManager = SqlDatabaseManager.FromConnectionString(((SPDatabase)this).DatabaseConnectionString);
				sqlDatabaseManagerConnectionString = ((SPDatabase)this).DatabaseConnectionString;
			}
			return sqlDatabaseManager;
		}
	}

	internal Guid OldGuid => oldGuid;

	protected abstract Guid VersionGuid { get; }

	protected abstract string InvalidDatabaseLocalizedExceptionMessage { get; }

	public override bool IncludeInVssBackup => false;

	private bool DatabaseExists => ((SPDatabase)this).Exists;

	public SearchDatabase()
	{
	}

	public SearchDatabase(string name, SPDatabaseServiceInstance databaseService)
		: base(name, databaseService)
	{
	}

	public override void Provision()
	{
		Provision(sqlRestore: false);
	}

	public void Provision(bool sqlRestore)
	{
		if (!sqlRestore || !DatabaseExists)
		{
			BaseProvision();
		}
		SqlConnection.ClearAllPools();
		DatabaseManager databaseManager = DatabaseManager;
		databaseManager.NeedsRestore = sqlRestore;
		databaseManager.Install();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		BaseUpdate();
	}

	protected virtual void WriteInitialValues()
	{
	}

	private void BaseProvision()
	{
		Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
		dictionary.Add((DatabaseOptions)2, value: false);
		dictionary.Add((DatabaseOptions)7, value: true);
		dictionary.Add((DatabaseOptions)23, value: true);
		string databaseConnectionString = ((SPDatabase)this).DatabaseConnectionString;
		SPDatabase.Provision(new SqlConnectionStringBuilder(databaseConnectionString), (TextReader)new StringReader(""), dictionary);
	}

	private void BaseUpdate()
	{
		((SPPersistedObject)this).Update();
		((SPPersistedObject)((SPDatabase)this).ServiceInstance).Update();
	}

	internal void InitAndValidate(ISearchDatabaseParameters databaseParameters, SPDatabaseValidation validationParameters)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		((SPDatabase)this).CanSelectForBackup = false;
		((SPDatabase)this).CanSelectForRestore = false;
		if (databaseParameters != null)
		{
			((SPDatabase)this).Username = databaseParameters.Username;
			((SPDatabase)this).Password = databaseParameters.Password;
		}
		((SPDatabase)this).AddFailoverServiceInstance(databaseParameters.FailoverPartner);
		if ((int)validationParameters == 2)
		{
			ValidateDatabase();
		}
	}

	internal void ValidateDatabase()
	{
		Version versionForId = ((SPDatabase)this).GetVersionForId(VersionGuid, (Version)null);
		if (versionForId == null || versionForId.Major <= int.Parse("12"))
		{
			Type type = ((object)this).GetType();
			ULS.SendTraceTag(6616080u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}.{1} is not a valid {2}", ((SPPersistedObject)((SPDatabase)this).Server).Name, ((SPPersistedObject)this).Name, type.Name);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, InvalidDatabaseLocalizedExceptionMessage, new object[2]
			{
				((SPPersistedObject)((SPDatabase)this).Server).Name,
				((SPPersistedObject)this).Name
			}));
		}
	}

	internal void UpdateAccessRules(SearchServiceApplication searchApp)
	{
		EnsureServiceAccountExist(((SPWindowsService)((SPPersistedObject)this).Farm.TimerService).ProcessIdentity);
		SearchDatabaseRoleManager.UpdateSearchRolesForDatabase(SqlSession);
		AddUsersToSearchAdminRole(searchApp);
	}

	internal void SynchronizeAccessRules(SearchServiceApplication searchApp)
	{
		EnsureServiceAccountExist(((SPWindowsService)((SPPersistedObject)this).Farm.TimerService).ProcessIdentity);
		SearchDatabaseRoleManager.AddSearchRolesToDatabase(SqlSession);
		AddUsersToSearchAdminRole(searchApp);
	}

	private void EnsureServiceAccountExist(SPProcessIdentity account)
	{
		if (SqlDatabaseManager.IntegratedSecurity)
		{
			string username = account.Username;
			SqlDatabaseManager.ServerManager.GrantLogin(username);
			SqlDatabaseManager.GrantAccess(username);
			SqlDatabaseManager.ServerManager.AddRoleMember(SqlServerRole.DatabaseCreator, username);
			SqlDatabaseManager.ServerManager.AddRoleMember(SqlServerRole.SecurityAdministrator, username);
		}
		((SPPersistedObject)((SPDatabase)this).ServiceInstance).Update();
	}

	private void AddUsersToSearchAdminRole(SearchServiceApplication searchApp)
	{
		SPCentralAdministrationSecurity administrationAccessControl = ((SPServiceApplication)searchApp).GetAdministrationAccessControl();
		foreach (SPAclAccessRule<SPCentralAdministrationRights> accessRule in ((SPAclSecurity<SPCentralAdministrationRights>)(object)administrationAccessControl).GetAccessRules())
		{
			if (SPClaimProviderManager.IsEncodedClaim(((SPAccessRule)accessRule).Name))
			{
				SPClaim val = SPClaimProviderManager.Local.DecodeClaim(((SPAccessRule)accessRule).Name);
				GrantDatabaseRole(val.Value, SearchDatabaseRoleManager.RoleNames.SPSearchDBAdmin);
			}
			else
			{
				GrantDatabaseRole(((SPAccessRule)accessRule).Name, SearchDatabaseRoleManager.RoleNames.SPSearchDBAdmin);
			}
		}
		string username = ((SPWindowsService)searchApp.SearchService).ProcessIdentity.Username;
		GrantDatabaseRole(username, SearchDatabaseRoleManager.RoleNames.SPSearchDBAdmin);
		NTAccount nTAccount = (NTAccount)((SPIisWebServiceApplication)searchApp).ApplicationPool.GetSecurityIdentifier().Translate(typeof(NTAccount));
		GrantDatabaseRole(nTAccount.ToString(), SearchDatabaseRoleManager.RoleNames.SPSearchDBAdmin);
		string username2 = ((SPWindowsService)((SPPersistedObject)this).Farm.TimerService).ProcessIdentity.Username;
		GrantDatabaseRole(username2, SearchDatabaseRoleManager.RoleNames.SPSearchDBAdmin);
	}

	internal void GrantDatabaseRole(string username, string role)
	{
		if (SqlDatabaseManager.IntegratedSecurity)
		{
			SqlDatabaseManager.ServerManager.GrantLogin(username);
			SqlDatabaseManager.GrantAccess(username);
			SqlDatabaseManager.AddRoleMember(role, username);
		}
		else
		{
			ULS.SendTraceTag(591369u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchDatabase::GrantDatabaseRole - SQL auth mode, skip granting access to NT user.");
		}
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)FriendlyName);
		val.Information.SetParameter("SPDescription", (object)Description);
	}

	public override bool OnBackup(object sender, SPBackupInformation args)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		if ((int)((SPBackupRestoreInformation)args).Parent.CurrentPhase == -2)
		{
			return ((SPDatabase)this).OnBackup(sender, args);
		}
		return true;
	}

	public override bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		if ((int)((SPBackupRestoreInformation)args).Parent.CurrentPhase == -2)
		{
			return ((SPDatabase)this).OnBackupComplete(sender, args);
		}
		return true;
	}

	public override bool OnRestore(object sender, SPRestoreInformation args)
	{
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		oldGuid = ((SPPersistedObject)this).Id;
		((SPDatabase)this).OnRestore(sender, args);
		return true;
	}

	void ITwoPhaseBackup.StartFirstPhaseBackup(SPBackupInformation args)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		backupException = null;
		if ((int)((SPBackupRestoreInformation)args).BackupMethod == 1)
		{
			backupThread = new Thread(DoFullBackup);
			backupThread.Start(args);
		}
		TwoPhaseBackupHelper.StartFirstPhaseBackupChildren(args);
	}

	void ITwoPhaseBackup.WaitFirstPhaseBackupComplete(SPBackupInformation args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		TwoPhaseBackupHelper.WaitFirstPhaseBackupCompleteChildren(args);
		if ((int)((SPBackupRestoreInformation)args).BackupMethod == 1)
		{
			backupThread.Join();
			if (backupException != null)
			{
				throw Extensions.PreserveStackTrace(backupException);
			}
			args.IsDifferentialBackupRequested = true;
		}
	}

	void ITwoPhaseBackup.StartSecondPhaseBackup(SPBackupInformation args)
	{
		backupThread = new Thread(DoDiffBackup);
		backupThread.Start(args);
		TwoPhaseBackupHelper.StartSecondPhaseBackupChildren(args);
	}

	void ITwoPhaseBackup.WaitSecondPhaseBackupComplete(SPBackupInformation args)
	{
		TwoPhaseBackupHelper.WaitSecondPhaseBackupCompleteChildren(args);
		backupThread.Join();
		if (backupException != null)
		{
			throw Extensions.PreserveStackTrace(backupException);
		}
	}

	void ITwoPhaseBackup.AbortBackup(SPBackupInformation args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		TwoPhaseBackupHelper.AbortBackupChildren(args);
		if ((int)((SPBackupRestoreInformation)args).BackupMethod == 1 && backupException != null)
		{
			((SPDatabase)this).OnAbort((object)null, (SPBackupRestoreInformation)(object)args);
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
		}
	}

	internal void DoFullBackup(object obj)
	{
		try
		{
			SPBackupInformation val = (SPBackupInformation)((obj is SPBackupInformation) ? obj : null);
			((SPDatabase)this).OnBackup((object)null, val);
		}
		catch (Exception ex)
		{
			backupException = ex;
		}
	}

	internal void DoDiffBackup(object obj)
	{
		try
		{
			SPBackupInformation val = (SPBackupInformation)((obj is SPBackupInformation) ? obj : null);
			((SPDatabase)this).OnBackup((object)null, val);
			((SPDatabase)this).OnBackupComplete((object)null, val);
		}
		catch (Exception ex)
		{
			backupException = ex;
		}
	}

	internal bool IsSqlExpress()
	{
		if (!isSqlExpress.HasValue)
		{
			using SqlCommand sqlCommand = new SqlCommand("select SERVERPROPERTY('edition')");
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
			sqlDataReader.Read();
			string text = sqlDataReader.GetString(0);
			int num = text.IndexOf("Express Edition", StringComparison.OrdinalIgnoreCase);
			isSqlExpress = num != -1;
		}
		return isSqlExpress.Value;
	}

	internal float RetrieveDBDataSizeInMB()
	{
		using SqlCommand sqlCommand = new SqlCommand("select sum(convert(bigint,case when status & 64 = 0 then size else 0 end)) from dbo.sysfiles; select sum(a.total_pages) from sys.partitions p join sys.allocation_units a on p.partition_id = a.container_id left join sys.internal_tables it on p.object_id = it.object_id");
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
		sqlDataReader.Read();
		long num = (long)sqlDataReader.GetValue(0);
		sqlDataReader.NextResult();
		sqlDataReader.Read();
		long num2 = (long)sqlDataReader.GetValue(0);
		return (float)((num > num2) ? num2 : num) * (1f / 128f);
	}

	internal override int GetMoveChunkWeight(long partitionWeightToMove)
	{
		return 10;
	}

	internal static T CreateInstance<T>(ISearchDatabaseParameters databaseParameters, SPDatabaseValidation validationParameters) where T : SearchDatabase
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (databaseParameters == null)
		{
			throw new ArgumentNullException("databaseParameters");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { databaseParameters.Server, databaseParameters.Database });
		Type typeFromHandle = typeof(T);
		ULS.SendTraceTag(6616081u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Registering new '{0}' database with name '{1}' in configuration database.", typeFromHandle.Name, text);
		databaseParameters.Validate(validationParameters);
		SPDatabaseServiceInstance val = databaseParameters.EnsureServiceInstance();
		T result = (T)Activator.CreateInstance(typeof(T), databaseParameters.Database, val);
		result.InitAndValidate(databaseParameters, validationParameters);
		ULS.SendTraceTag(6616082u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "New database entry '{0}' assigned id '{1}'.", text, ((SPPersistedObject)result).Id.ToString());
		return result;
	}

	internal static T CreateCleanDatabase<T>(string searchApplicationName, ISearchDatabaseParameters databaseParameters) where T : SearchDatabase
	{
		ULS.SendTraceTag(6616083u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Creating {0} for search application '{1}'", typeof(T).Name, searchApplicationName);
		T result = CreateInstance<T>(databaseParameters, (SPDatabaseValidation)0);
		result.EnsureCleanDatabase();
		((SPPersistedObject)result/*cast due to .constrained prefix*/).Provision();
		result.WriteInitialValues();
		ULS.SendTraceTag(6616084u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully created '{0}' for search application '{1}'", typeof(T).Name, searchApplicationName);
		return result;
	}

	private void EnsureCleanDatabase()
	{
		if (DatabaseExists)
		{
			ULS.SendTraceTag(6616085u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Database '{0}' already exists. Trying to clean it before provisioning.", ((SPPersistedObject)this).Name);
			((SPPersistedObject)this).Unprovision();
			if (DatabaseExists)
			{
				throw new InvalidOperationException($"Unprovisioning of database '{((SPPersistedObject)this).Name}' failed.");
			}
		}
	}

	internal void CleanupDatabase()
	{
		((SPPersistedObject)this).Unprovision();
		try
		{
			((SPPersistedObject)this).Delete();
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(6616086u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Ignoring exception: {0}", Logs.ExceptionInfo((Exception)ex));
		}
	}
}
