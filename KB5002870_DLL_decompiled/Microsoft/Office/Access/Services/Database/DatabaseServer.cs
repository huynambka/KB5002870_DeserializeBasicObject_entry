using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Principal;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.Database.GeoReplication;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class DatabaseServer : IServer, IDisposable
{
	internal enum DatabaseServerOperationType
	{
		UserHasPrivilege
	}

	internal abstract class ServerDatabaseCollection : IDatabaseCollection
	{
		internal enum DatabaseOperationType
		{
			Create,
			Rename,
			Delete,
			Import,
			Export,
			Exists,
			List,
			Count
		}

		protected abstract IServer Server { get; }

		public abstract IDatabase Get(IDatabaseConfiguration databaseConfiguration);

		public IDatabase Get(string databaseName, int localeId = 0)
		{
			return Get(new DatabaseConfiguration(Server.Configuration, databaseName, localeId));
		}

		public void Create(IDatabaseConfiguration configuration)
		{
			ExecuteDatabaseOperation(delegate
			{
				CreateInternal(configuration);
			}, DatabaseOperationType.Create, configuration.DatabaseName);
		}

		public void Rename(string databaseName, string newDatabaseName)
		{
			ExecuteDatabaseOperation(delegate
			{
				RenameInternal(databaseName, newDatabaseName);
			}, DatabaseOperationType.Rename, databaseName);
		}

		public void Delete(string databaseName)
		{
			ExecuteDatabaseOperation(delegate
			{
				DeleteInternal(databaseName);
			}, DatabaseOperationType.Delete, databaseName);
		}

		public void Import(string databaseName, int localeId, Stream stream)
		{
			ExecuteDatabaseOperation(delegate
			{
				ImportInternal(databaseName, localeId, stream);
			}, DatabaseOperationType.Import, databaseName);
		}

		public void Export(string databaseName, int localeId, Stream stream)
		{
			ExecuteDatabaseOperation(delegate
			{
				ExportInternal(databaseName, localeId, stream);
			}, DatabaseOperationType.Export, databaseName);
		}

		public bool Exists(string databaseName)
		{
			bool exists = false;
			ExecuteDatabaseOperation(delegate
			{
				exists = CountInternal(databaseName) > 0;
			}, DatabaseOperationType.Exists, databaseName);
			ULS.SendTraceTag(7173007u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Databases.Exists: DatabaseName='{0}'; Exists='{1}'.", databaseName, exists);
			return exists;
		}

		public List<string> List(string pattern = null, DateTime? cutoffDate = null, bool orderByDate = false)
		{
			List<string> databases = new List<string>();
			ExecuteDatabaseOperation(delegate
			{
				databases = ListInternal(pattern, cutoffDate, orderByDate);
			}, DatabaseOperationType.List, string.Empty);
			ULS.SendTraceTag(7173009u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Databases.List: pattern='{0}'; cutoffDate='{1}'; DatabaseCount='{2}'.", pattern, cutoffDate, databases.Count);
			return databases;
		}

		public int Count(string pattern = null, DateTime? cutoffDate = null)
		{
			int databaseCount = 0;
			ExecuteDatabaseOperation(delegate
			{
				databaseCount = CountInternal(pattern, cutoffDate);
			}, DatabaseOperationType.Count, string.Empty);
			ULS.SendTraceTag(7173010u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Databases.Count: pattern='{0}'; cutoffDate='{1}'; DatabaseCount='{2}'.", pattern, cutoffDate, databaseCount);
			return databaseCount;
		}

		internal static int ValidateSize(string databaseSize)
		{
			Regex regex = new Regex("^(\\d)+ GB$");
			Match match = regex.Match(databaseSize);
			try
			{
				if (!match.Success)
				{
					throw new ArgumentException("Database size parameter is invalid");
				}
				return Convert.ToInt32(match.Groups[1].Value, CultureInfo.InvariantCulture);
			}
			catch
			{
				ULS.SendTraceTag(7173011u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DatabaseServer.Databases.ValidateSize: Validation failed. Database size '{0}' is not supported.", databaseSize);
				throw new DatabaseProviderException(DatabaseProviderError.InvalidArgument);
			}
		}

		internal void DeleteInternal(string databaseName)
		{
			if (Exists(databaseName))
			{
				Drop(databaseName);
			}
		}

		internal void ImportInternal(string databaseName, int localeId, Stream stream)
		{
			if (Exists(databaseName))
			{
				throw new ProvisioningException(AccessServerMessageId.ProvisioningApplicationAlreadyExists, databaseName);
			}
			try
			{
				IDatabase database = Get(databaseName, localeId);
				IDacManager dacManager = new DacManager(database.Configuration);
				dacManager.ImportBacpac(stream);
			}
			catch
			{
				if (Exists(databaseName))
				{
					ULS.SendTraceTag(7659853u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "DatabaseServer.Databases.ImportInternal: ImportBacpac failed but empty database '{0}' is created, which should be deleted.", databaseName);
					DeleteInternal(databaseName);
				}
				throw;
			}
		}

		internal void ExportInternal(string databaseName, int localeId, Stream stream)
		{
			IDatabase database = Get(databaseName, localeId);
			IDacManager dacManager = new DacManager(database.Configuration);
			dacManager.ExportBacpac(stream);
		}

		public void DeleteAll(string databaseName)
		{
			Delete(databaseName);
			if (Manager.ReplicationAvailable(Server.Configuration))
			{
				using (IServer server = Server.SecondaryServer)
				{
					server.Databases.Delete(databaseName);
				}
			}
		}

		protected abstract void CreateInternal(IDatabaseConfiguration configuration);

		protected abstract void RenameInternal(string databaseName, string newDatabaseName);

		protected abstract void Drop(string databaseName);

		protected abstract List<string> ListInternal(string pattern = null, DateTime? cutoffDate = null, bool orderByDate = false);

		protected abstract int CountInternal(string pattern = null, DateTime? cutoffDate = null);

		private void ExecuteDatabaseOperation(Action operation, DatabaseOperationType operationType, string databaseName)
		{
			ULS.SendTraceTag(7173012u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Databases.{0}: ServerName='{1}'; ServerType='{2}'; DatabaseName='{3}'. Start", operationType, Server.Name, Server.Type, databaseName);
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseServer, "Databases." + operationType))
			{
				monitoredScopeToLogResponseData.AppendNote("ServerName", Server.Name);
				monitoredScopeToLogResponseData.AppendNote("ServerType", Server.Type.ToString());
				monitoredScopeToLogResponseData.UsageData.DatabaseName = databaseName;
				try
				{
					operation();
				}
				catch (Exception ex)
				{
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					ULS.SendTraceTag(7173013u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Databases.{0}: ServerName='{1}'; ServerType='{2}'; DatabaseName='{3}'. Failed with exception: {4}", operationType, Server.Name, Server.Type, databaseName, ex);
					throw;
				}
			}
			ULS.SendTraceTag(7173014u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Databases.{0}: ServerName='{1}'; ServerType='{2}'; DatabaseName='{3}'. End", operationType, Server.Name, Server.Type, databaseName);
		}
	}

	internal abstract class ServerLoginCollection : ILoginCollection
	{
		internal enum LoginOperationType
		{
			Create,
			Delete,
			Update,
			Exists,
			List,
			Count,
			Enable,
			Disable,
			GetIdentifiers,
			IsEnabled
		}

		protected abstract IServer Server { get; }

		public void Create(NetworkCredential login, byte[] sid = null)
		{
			ExecuteLoginOperation(delegate
			{
				CreateInternal(login, sid);
			}, LoginOperationType.Create, login.UserName);
		}

		public void Update(NetworkCredential login)
		{
			ExecuteLoginOperation(delegate
			{
				UpdateInternal(login);
			}, LoginOperationType.Update, login.UserName);
		}

		public void Delete(string loginName)
		{
			ExecuteLoginOperation(delegate
			{
				DeleteInternal(loginName);
			}, LoginOperationType.Delete, loginName);
		}

		public void Enable(string loginName)
		{
			ExecuteLoginOperation(delegate
			{
				EnableInternal(loginName);
			}, LoginOperationType.Enable, loginName);
		}

		public void Disable(string loginName)
		{
			ExecuteLoginOperation(delegate
			{
				DisableInternal(loginName);
			}, LoginOperationType.Disable, loginName);
		}

		public bool Exists(string loginName)
		{
			bool exists = false;
			ExecuteLoginOperation(delegate
			{
				exists = CountInternal(loginName) > 0;
			}, LoginOperationType.Exists, loginName);
			ULS.SendTraceTag(7173015u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Logins.Exists: LoginName='{0}'; Exists='{1}'.", loginName, exists);
			return exists;
		}

		public List<string> List(string pattern = null, bool enabledOnly = false)
		{
			List<string> logins = new List<string>();
			ExecuteLoginOperation(delegate
			{
				logins = ListInternal(pattern, enabledOnly);
			}, LoginOperationType.List, string.Empty);
			ULS.SendTraceTag(7173016u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Logins.List: pattern='{0}'; enabledOnly='{1}'; LoginCount='{2}'.", pattern, enabledOnly, logins.Count);
			return logins;
		}

		public int Count(string pattern = null, bool enabledOnly = false)
		{
			int loginCount = 0;
			ExecuteLoginOperation(delegate
			{
				loginCount = CountInternal(pattern, enabledOnly);
			}, LoginOperationType.Count, string.Empty);
			ULS.SendTraceTag(7173017u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Logins.Count: pattern='{0}'; enabledOnly='{1}'; LoginCount='{2}'.", pattern, enabledOnly, loginCount);
			return loginCount;
		}

		public IDictionary<string, byte[]> GetIdentifiers(IEnumerable<string> loginNames)
		{
			IDictionary<string, byte[]> identifiers = new Dictionary<string, byte[]>();
			ExecuteLoginOperation(delegate
			{
				identifiers = GetIdentifiersInternal(loginNames);
			}, LoginOperationType.GetIdentifiers, string.Empty);
			return identifiers;
		}

		public bool IsEnabled(string loginName)
		{
			bool enabled = false;
			ExecuteLoginOperation(delegate
			{
				enabled = IsEnabledInternal(loginName);
			}, LoginOperationType.IsEnabled, loginName);
			ULS.SendTraceTag(7608483u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Logins.IsEnabled: LoginName='{0}'; Enabled='{1}'.", loginName, enabled);
			return enabled;
		}

		public void Recreate(NetworkCredential loginCredential, byte[] sid = null)
		{
			Delete(loginCredential.UserName);
			Create(loginCredential, sid);
		}

		public void Recreate(IEnumerable<NetworkCredential> credentials, IDictionary<string, SecurityIdentifier> sidsForLogins)
		{
			Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>(sidsForLogins.Count);
			foreach (KeyValuePair<string, SecurityIdentifier> sidsForLogin in sidsForLogins)
			{
				byte[] array = new byte[sidsForLogin.Value.BinaryLength];
				sidsForLogin.Value.GetBinaryForm(array, 0);
				dictionary.Add(sidsForLogin.Key, array);
			}
			Recreate(credentials, dictionary);
		}

		public void Recreate(IEnumerable<NetworkCredential> credentials, IDictionary<string, byte[]> sidsForLogins)
		{
			foreach (NetworkCredential credential in credentials)
			{
				if (sidsForLogins.TryGetValue(credential.UserName, out var value))
				{
					Recreate(credential, value);
					continue;
				}
				ULS.SendTraceTag(7173019u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseServer.Logins.Recreate: Identifier not supplied for login: {0}.", credential.UserName);
			}
		}

		public void Recreate(params NetworkCredential[] credentials)
		{
			foreach (NetworkCredential loginCredential in credentials)
			{
				Recreate(loginCredential);
			}
		}

		internal void DeleteInternal(string loginName)
		{
			if (Exists(loginName))
			{
				Drop(loginName);
			}
		}

		protected abstract void CreateInternal(NetworkCredential loginCredential, byte[] sid = null);

		protected abstract void Drop(string loginName);

		protected abstract List<string> ListInternal(string pattern = null, bool enabledOnly = false);

		protected abstract int CountInternal(string pattern = null, bool enabledOnly = false);

		protected abstract void UpdateInternal(NetworkCredential login);

		protected abstract void EnableInternal(string loginName);

		protected abstract void DisableInternal(string loginName);

		protected abstract IDictionary<string, byte[]> GetIdentifiersInternal(IEnumerable<string> loginNames);

		protected abstract bool IsEnabledInternal(string loginName);

		private void ExecuteLoginOperation(Action operation, LoginOperationType operationType, string loginName)
		{
			ULS.SendTraceTag(7173020u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Logins.{0}: ServerName='{1}'; ServerType='{2}'; LoginName='{3}'. Start", operationType, Server.Name, Server.Type, loginName);
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseServer, "Logins." + operationType))
			{
				monitoredScopeToLogResponseData.AppendNote("ServerName", Server.Name);
				monitoredScopeToLogResponseData.AppendNote("ServerType", Server.Type.ToString());
				monitoredScopeToLogResponseData.AppendNote("LoginName", loginName);
				try
				{
					operation();
				}
				catch (Exception ex)
				{
					monitoredScopeToLogResponseData.SetErrorDetails(ex);
					ULS.SendTraceTag(7173021u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Logins.{0}: ServerName='{1}'; ServerType='{2}'; LoginName='{3}'. Failed with exception: {4}", operationType, Server.Name, Server.Type, loginName, ex);
					throw;
				}
			}
			ULS.SendTraceTag(7173022u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.Logins.{0}: ServerName='{1}'; ServerType='{2}'; LoginName='{3}'. End", operationType, Server.Name, Server.Type, loginName);
		}
	}

	private readonly IDatabaseServerConfiguration m_configuration;

	public IDatabaseServerConfiguration Configuration => m_configuration;

	public string Name => Configuration.ServerName;

	public Guid ReferenceId => Configuration.ServerReferenceId;

	public IServer SecondaryServer => ServerFactory.Create(Configuration.GetSecondaryServerConfiguration());

	public abstract ServerType Type { get; }

	public abstract IDatabaseCollection Databases { get; }

	public abstract ILoginCollection Logins { get; }

	internal DatabaseServer(IDatabaseServerConfiguration configuration)
	{
		m_configuration = configuration;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public bool UserHasPrivilege(ServerPrivileges privilege)
	{
		bool hasPrivilege = false;
		ExecuteServerOperation(delegate
		{
			hasPrivilege = UserHasPrivilegeInternal(privilege);
		}, DatabaseServerOperationType.UserHasPrivilege);
		ULS.SendTraceTag(7608479u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.UserHasPrivileges: ServerName='{0}'; UserHasPrivilege='{1}'.", Name, hasPrivilege);
		return hasPrivilege;
	}

	protected abstract void Dispose(bool disposing);

	protected abstract bool UserHasPrivilegeInternal(ServerPrivileges privileges);

	private void ExecuteServerOperation(Action operation, DatabaseServerOperationType operationType)
	{
		ULS.SendTraceTag(7608480u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.{0}: ServerName='{1}'. Start", operationType, Name);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.DatabaseServer, operationType.ToString()))
		{
			monitoredScopeToLogResponseData.AppendNote("ServerName", Name);
			try
			{
				operation();
			}
			catch (Exception ex)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				ULS.SendTraceTag(7608481u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseServer.{0}: ServerName='{1}'. Failed with exception: {2}", operationType, Name, ex);
				throw;
			}
		}
		ULS.SendTraceTag(7608482u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseServer.{0}: ServerName='{1}'. End", operationType, Name);
	}
}
