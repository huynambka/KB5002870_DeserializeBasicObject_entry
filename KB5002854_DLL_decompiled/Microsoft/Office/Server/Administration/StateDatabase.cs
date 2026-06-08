using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Administration;

[Guid("6fe9d8b7-4068-47ac-822e-03c3b7ecb13b")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class StateDatabase : SPDatabase, IBackupRestore
{
	internal enum PermissionsType
	{
		WSS_Content_Application_Pools,
		SPDataAccess,
		db_owner
	}

	internal const int DefaultSecondsUntilOnline = 20;

	internal const int MaxDatabaseWeight = 10;

	private Version _databaseVersion;

	[Persisted]
	private int _weight;

	[Persisted]
	private bool _paused;

	[Persisted]
	private DateTime _onlineTime;

	[Persisted]
	private StateServiceApplication _serviceApplication;

	internal Version DatabaseVersion
	{
		get
		{
			if (_databaseVersion == null)
			{
				_databaseVersion = ((SPDatabase)this).GetVersionForId(typeof(StateDatabaseSequence).GUID, new Version(1, 0, 0, 0));
			}
			return _databaseVersion;
		}
	}

	private SqlSession SqlSession
	{
		get
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(((SPDatabase)this).DatabaseConnectionString);
			sqlConnectionStringBuilder.Pooling = false;
			SqlSession session = SqlSession.GetSession(sqlConnectionStringBuilder.ConnectionString, SPFeatureId.SPDatabase_StateDatabase);
			session.ClearPool();
			return session;
		}
	}

	public string CatalogName => new SqlConnectionStringBuilder(((SPDatabase)this).DatabaseConnectionString).InitialCatalog;

	public string ServerName => new SqlConnectionStringBuilder(((SPDatabase)this).DatabaseConnectionString).DataSource;

	public string ApplicationName
	{
		get
		{
			if (!((SPPersistedObject)(object)ServiceApplication == (SPPersistedObject)null))
			{
				return ((SPPersistedObject)ServiceApplication).Name;
			}
			return string.Empty;
		}
	}

	public bool AcceptingNewConnections
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			if ((int)((SPPersistedObject)this).Status == 0 && !Paused)
			{
				return IsOnline;
			}
			return false;
		}
	}

	private bool IsOnline => DateTime.Now.ToUniversalTime().CompareTo(OnlineTime) >= 0;

	internal DateTime OnlineTime => _onlineTime;

	internal StateServiceApplication ServiceApplication
	{
		get
		{
			return _serviceApplication;
		}
		set
		{
			ThrowIfNonFarmAdministrator();
			_serviceApplication = value;
		}
	}

	public int Weight
	{
		get
		{
			return _weight;
		}
		set
		{
			ThrowIfNonFarmAdministrator();
			ValidateWeight(value);
			_weight = value;
		}
	}

	public bool Paused
	{
		get
		{
			return _paused;
		}
		set
		{
			ThrowIfNonFarmAdministrator();
			_paused = value;
		}
	}

	[Obsolete("This constructor is reserved for use by SharePoint.")]
	public StateDatabase()
	{
	}

	internal StateDatabase(StateServiceApplication dependent, SPDatabaseParameters parameters, int weight)
		: base(parameters)
	{
		ULS.SendTraceTag(946562615u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase(Weight={0}, Dependent={1}({2})) called.", weight, ((SPPersistedObject)(object)dependent == (SPPersistedObject)null) ? "<null>" : ((SPPersistedObject)dependent).Name, ((SPPersistedObject)(object)dependent == (SPPersistedObject)null) ? Guid.Empty.ToString() : ((SPPersistedObject)dependent).Id.ToString());
		ThrowIfNonFarmAdministrator();
		ValidateWeight(weight);
		_onlineTime = DateTime.UtcNow.Add(new TimeSpan(0, 0, 20));
		_weight = weight;
		_serviceApplication = dependent;
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
	}

	internal void GrantAccessInternal(IEnumerable<SecurityIdentifier> securityIdentifiers, PermissionsType type)
	{
		List<string> list = null;
		switch (type)
		{
		case PermissionsType.SPDataAccess:
		{
			List<string> list4 = new List<string>();
			list4.Add("SPDataAccess");
			list4.Add("db_securityadmin");
			list4.Add("db_accessadmin");
			list = list4;
			break;
		}
		case PermissionsType.WSS_Content_Application_Pools:
		{
			List<string> list3 = new List<string>();
			list3.Add("WSS_Content_Application_Pools");
			list = list3;
			break;
		}
		case PermissionsType.db_owner:
		{
			List<string> list2 = new List<string>();
			list2.Add("db_owner");
			list = list2;
			break;
		}
		default:
			list = new List<string>();
			ULS.SendTraceTag(2393862u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Unexpected, "Unknown permissions type: {0}", type.ToString());
			break;
		}
		foreach (SecurityIdentifier securityIdentifier in securityIdentifiers)
		{
			foreach (string item in list)
			{
				ULS.SendTraceTag(1647538998u, ULSCat.msoulscat_stateservice, ULSTraceLevel.High, "GrantAccessInternal({0}): Granting to DB {1}", securityIdentifier.ToString(), ((SPPersistedObject)this).Name);
				((SPDatabase)this).GrantAccess(securityIdentifier, item);
			}
		}
	}

	private static void ValidateWeight(int weight)
	{
		if (weight < 1 || weight > 10)
		{
			ULS.SendTraceTag(1651322935u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateDatabase.ValidateWeight: Weight out of range {0}", weight);
			throw new ArgumentOutOfRangeException(StringResourceManager.GetString("SessionStateWeightOutOfRange"));
		}
	}

	private void ThrowIfNonFarmAdministrator()
	{
		if (!((SPPersistedObject)this).Farm.CurrentUserIsAdministrator())
		{
			ULS.SendTraceTag(1651322936u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateDatabase.ThrowIfNonFarmAdministrator ({0}): Attempting to access farm admin restricted mode.", ((SPPersistedObject)this).Name);
			throw new SecurityException();
		}
	}

	public override void Update()
	{
		((SPDatabase)this).Update();
		ULS.SendTraceTag(1718891829u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase.Update() called (ConnectionString: {0})", SqlSession.GetConnectionStringForLogging(((SPDatabase)this).DatabaseConnectionString));
		if ((SPPersistedObject)(object)_serviceApplication != (SPPersistedObject)null)
		{
			_serviceApplication.ReGrantDefaultServiceAccess();
		}
	}

	public override void Provision()
	{
		ULS.SendTraceTag(946562616u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase.Provision() called.");
		ThrowIfNonFarmAdministrator();
		Dictionary<DatabaseOptions, bool> dictionary = new Dictionary<DatabaseOptions, bool>(1);
		dictionary.Add((DatabaseOptions)2, value: false);
		SPDatabase.Provision(new SqlConnectionStringBuilder(((SPDatabase)this).DatabaseConnectionString), (TextReader)new StringReader(""), dictionary);
		Initialize();
	}

	public void Initialize()
	{
		ULS.SendTraceTag(1718891830u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase.Initialize() called.");
		ThrowIfNonFarmAdministrator();
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("Template\\SQL\\OSRV\\StateServiceDB.sql");
		if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium))
		{
			ULS.SendTraceTag(1651650866u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase.Initialize() called, installing script to database {0} from {1} (Exists={2}).", SqlSession.GetConnectionStringForLogging(((SPDatabase)this).DatabaseConnectionString), currentGenericSetupPath, File.Exists(currentGenericSetupPath).ToString(CultureInfo.InvariantCulture));
		}
		SqlSession.ExecuteScript(currentGenericSetupPath);
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
		if ((SPPersistedObject)(object)_serviceApplication != (SPPersistedObject)null)
		{
			GrantAccessInternal(_serviceApplication.GetAdminProcessIdentities(), PermissionsType.db_owner);
			_serviceApplication.ReGrantDefaultServiceAccess();
		}
	}

	public override void Unprovision()
	{
		ULS.SendTraceTag(946562617u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase: Unprovision() called.");
		ThrowIfNonFarmAdministrator();
		((SPDatabase)this).Unprovision();
		((SPPersistedObject)this).Status = (SPObjectStatus)1;
		((SPPersistedObject)this).Update();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString("StateServiceBackupRestoreDatabaseType"));
		val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString("StateServiceBackupRestoreDatabaseDescription"));
		((SPDatabase)this).CanSelectForBackup = false;
		((SPDatabase)this).CanSelectForRestore = false;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override bool OnRestore(object sender, SPRestoreInformation args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		bool flag = ((SPDatabase)this).OnRestore(sender, args);
		if (flag)
		{
			StateServiceApplication stateServiceApplication = ((SPBackupRestoreInformation)args).Parent.IBackupRestore as StateServiceApplication;
			StateServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)StateService.GetService(SPFarm.Local)).Applications).GetValue<StateServiceApplication>(((SPPersistedObject)stateServiceApplication).Name);
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1719152999u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase: OnRestore found a live StateServiceApplication Name=\"{0}\", Id={1}.", ((SPPersistedObject)value).Name, ((SPPersistedObject)value).Id);
			}
			else
			{
				ULS.SendTraceTag(1719153000u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Unexpected, "StateDatabase: OnRestore was not able to find a live StateServiceApplication Name=\"{0}\".", ((SPPersistedObject)stateServiceApplication).Name);
			}
			StateDatabase stateDatabase = (StateDatabase)(object)SPFarm.Local.GetObject(((SPPersistedObject)this).Id);
			if ((SPPersistedObject)(object)stateDatabase != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1719153001u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase: OnRestore found a live StateDatabase Name=\"{0}\", Id={1}.", ((SPPersistedObject)stateDatabase).Name, ((SPPersistedObject)stateDatabase).Id);
			}
			else
			{
				ULS.SendTraceTag(1719153002u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Unexpected, "StateDatabase: OnRestore was not able to find a live StateDatabase Id=\"{0}\".", ((SPPersistedObject)this).Id);
			}
			if ((SPPersistedObject)(object)stateDatabase != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1719153003u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateDatabase: OnRestore associating database Id={0} with StateServiceApplication Name=\"{1}\".", ((SPPersistedObject)stateDatabase).Id, ((SPPersistedObject)(object)value == (SPPersistedObject)null) ? "<null>" : ((SPPersistedObject)value).Name);
				stateDatabase.ServiceApplication = value;
				((SPPersistedObject)stateDatabase).Update();
			}
		}
		return flag;
	}
}
