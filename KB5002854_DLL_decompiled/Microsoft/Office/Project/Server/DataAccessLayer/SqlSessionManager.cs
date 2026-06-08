using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Data;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal static class SqlSessionManager
{
	private class SqlSessionAdapter : IProjectServerSqlSession
	{
		private sealed class SqlSessionCommand : IDisposable
		{
			public SqlCommand SqlCmd { get; private set; }

			public static implicit operator SqlCommand(SqlSessionCommand sessionCommand)
			{
				return sessionCommand.SqlCmd;
			}

			public SqlSessionCommand()
			{
				SqlCmd = new SqlCommand();
			}

			public void Dispose()
			{
				if (SqlCmd != null)
				{
					SqlCmd.Parameters.Clear();
					SqlCmd.Dispose();
					SqlCmd = null;
				}
			}
		}

		private SqlSession _session;

		private Guid? _siteAffinity;

		private int _sqlCommandTimeout;

		private bool _inOnExecuteHandler;

		private static Lazy<Type> s_faultInjectionSessionType = new Lazy<Type>(() => GetFaultInjectionSessionType("MS.Internal.Test.Automation.Office.OSG.Project.Tests.Common.FaultInjection.Decorators.FaultInjectionProjectServerSqlSession"));

		public string ConnectionStringForLogging => "[" + SqlSession.GetConnectionStringForLogging(_session.ConnectionString) + "]";

		public bool IsSqlAzure => _session.IsSqlAzure;

		public int MaxRecommendedCommandTextLength
		{
			get
			{
				return _session.MaxRecommendedCommandTextLength;
			}
			set
			{
				_session.MaxRecommendedCommandTextLength = value;
			}
		}

		internal static IProjectServerSqlSession GetInstance(string connectionString, Guid? siteAffinity, int sqlCommandTimeout)
		{
			SqlSession session = new SqlSession(connectionString);
			SqlSessionAdapter sessionToDecorate = new SqlSessionAdapter(session, siteAffinity, sqlCommandTimeout);
			return GetDecoratedFaultInjectionSessionInstance(sessionToDecorate);
		}

		protected SqlSessionAdapter(SqlSession session, Guid? siteAffinity, int sqlCommandTimeout)
		{
			_session = session;
			_siteAffinity = siteAffinity;
			_sqlCommandTimeout = sqlCommandTimeout;
			session.OnExecuteCommandEvent += OnExecuteCommand;
		}

		public void FillTypedDataSet(DataSet typedDataSet, string[] tableNames, SqlCommand command, bool enforceConstraints)
		{
			typedDataSet.EnforceConstraints = false;
			if (typedDataSet.Tables.Count == 0)
			{
				FillDataSetAndSetTableNames(typedDataSet, tableNames, command);
			}
			else
			{
				FillDataSetUsingExistingTables(typedDataSet, tableNames, command);
			}
			if (enforceConstraints)
			{
				typedDataSet.EnforceConstraints = true;
			}
		}

		public DataSet ExecuteStoredProcedureDataSet(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters)
		{
			using SqlSessionCommand sqlSessionCommand = CreateStoredProcedureCommand(schemaQualifiedStoredProcedureName, parameters);
			return ExecuteDataSet(sqlSessionCommand);
		}

		public IProjectServerDataReader ExecuteStoredProcedureDataReader(string schemaQualifiedStoredProcedureName, CommandBehavior behavior, params SqlParameter[] parameters)
		{
			using SqlSessionCommand sqlSessionCommand = CreateStoredProcedureCommand(schemaQualifiedStoredProcedureName, parameters);
			return ExecuteCommandDataReader(sqlSessionCommand, behavior);
		}

		public int ExecuteStoredProcedureNonQuery(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters)
		{
			int i = 0;
			LogSpecificSqlExceptions(delegate
			{
				using SqlSessionCommand sqlSessionCommand = CreateStoredProcedureCommand(schemaQualifiedStoredProcedureName, parameters);
				i = _session.ExecuteNonQuery(sqlSessionCommand);
			});
			return i;
		}

		public int ExecuteStoredProcedureReturnVal(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters)
		{
			int num = 0;
			SqlCommand command = null;
			using (command = CreateStoredProcedureCommand(schemaQualifiedStoredProcedureName, parameters))
			{
				SqlParameter sqlParameter = new SqlParameter("RetVal", DBNull.Value);
				sqlParameter.DbType = DbType.Int32;
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				command.Parameters.Add(sqlParameter);
				LogSpecificSqlExceptions(delegate
				{
					_session.ExecuteNonQuery(command);
				});
				return (int)sqlParameter.Value;
			}
		}

		public object ExecuteStoredProcedureScalar(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters)
		{
			using SqlSessionCommand sqlSessionCommand = CreateStoredProcedureCommand(schemaQualifiedStoredProcedureName, parameters);
			return ExecuteCommandScalar(sqlSessionCommand);
		}

		public IProjectServerDataReader ExecuteCommandDataReader(SqlCommand command, CommandBehavior behavior = CommandBehavior.Default)
		{
			return new ProjectServerDataReaderAdapter(_session.ExecuteReader(command, behavior));
		}

		public int ExecuteCommandNonQuery(SqlCommand command)
		{
			int i = 0;
			LogSpecificSqlExceptions(delegate
			{
				i = _session.ExecuteNonQuery(command);
			});
			return i;
		}

		public object ExecuteCommandScalar(SqlCommand command)
		{
			object o = null;
			LogSpecificSqlExceptions(delegate
			{
				o = _session.ExecuteScalar(command);
			});
			return o;
		}

		public void ExecuteScript(TextReader textReader)
		{
			LogSpecificSqlExceptions(delegate
			{
				_session.ExecuteScript(textReader, _sqlCommandTimeout);
			});
		}

		public void FillDataTable(SqlCommand command, DataTable dataTable)
		{
			LogSpecificSqlExceptions(delegate
			{
				using SqlDataReader reader = _session.ExecuteReader(command);
				dataTable.Load(reader);
			});
		}

		public virtual IProjectServerTransactionedSqlSession GetTransactionedSqlSession(string transactionName, IsolationLevel isolation)
		{
			return TransactionalSqlSessionAdapter.GetInstance(_session, _siteAffinity, _sqlCommandTimeout, transactionName, isolation);
		}

		public void TestConnection()
		{
			_session.TestConnection();
		}

		private DataSet ExecuteDataSet(SqlCommand command)
		{
			DataSet dataset = new DataSet();
			dataset.Locale = CultureInfo.InvariantCulture;
			LogSpecificSqlExceptions(delegate
			{
				_session.Fill(dataset, command, retryForDeadlock: true);
			});
			return dataset;
		}

		private SqlSessionCommand CreateStoredProcedureCommand(string schemaQualifiedStoredProcedureName, params SqlParameter[] parameters)
		{
			SqlSessionCommand sqlSessionCommand = new SqlSessionCommand();
			sqlSessionCommand.SqlCmd.CommandText = schemaQualifiedStoredProcedureName;
			sqlSessionCommand.SqlCmd.CommandType = CommandType.StoredProcedure;
			sqlSessionCommand.SqlCmd.CommandTimeout = _sqlCommandTimeout;
			if (parameters != null)
			{
				sqlSessionCommand.SqlCmd.Parameters.AddRange(parameters);
			}
			return sqlSessionCommand;
		}

		private void FillDataSetAndSetTableNames(DataSet typedDataSet, string[] tableNames, SqlCommand command)
		{
			_session.Fill(typedDataSet, command, retryForDeadlock: true);
			if (typedDataSet.Tables != null)
			{
				for (int i = 0; i < tableNames.Length && i < typedDataSet.Tables.Count; i++)
				{
					typedDataSet.Tables[i].TableName = tableNames[i];
				}
			}
		}

		private void FillDataSetUsingExistingTables(DataSet typedDataSet, string[] tableNames, SqlCommand command)
		{
			LogSpecificSqlExceptions(delegate
			{
				_session.Fill(typedDataSet, tableNames, command, CommandBehavior.Default, retryForDeadlock: true);
			});
		}

		private void OnExecuteCommand(SqlSession session, SqlCommand cmd)
		{
			if (!_inOnExecuteHandler)
			{
				_inOnExecuteHandler = true;
				SqlCommandSiteIdInjector.InjectSiteIdParameterIfNeeded(cmd, this, _siteAffinity);
				_inOnExecuteHandler = false;
			}
		}

		private void LogSpecificSqlExceptions(Action action)
		{
			try
			{
				RetryableExecuteHandlerWithSession(action, allowRetry: true);
			}
			catch (SqlException ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SqlException occurred in DAL ({0}): class {1}, state {2}, line {3}, number {4}, procedure {5}, error code {6}", ConnectionStringForLogging, ex.Class, ex.State, ex.LineNumber, ex.Number, ex.Procedure, ex.ErrorCode);
				if (ex.IsReadOnlyException())
				{
					ULS.SendTraceTag(6927374u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "The database call failed because the Project Server database is in Read-Only mode. " + text);
				}
				else if (ex.IsMonitorableCommunicationException())
				{
					ULS.SendTraceTag(6927375u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "The database call failed because of a SQL communication issue. " + text);
				}
				else if (ex.IsCommunicationException())
				{
					ULS.SendTraceTag(6927376u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "The database call failed because of a SQL communication issue. " + text);
				}
				else if (ex.IsForeignKeyConstraintViolation())
				{
					ULS.SendTraceTag(5841610u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "The database call failed because of a foreign key violation: {0}", ex.Message);
				}
				else if (ex.IsCheckConstraintViolation())
				{
					ULS.SendTraceTag(6927377u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "The database call failed because of a check constraint violation: {0}", ex.Message);
				}
				else if (ex.IsPrimaryKeyException())
				{
					ULS.SendTraceTag(5841611u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "The database call failed because of a primary key violation. " + text);
				}
				else if (ex.IsUniqueConstraintViolation())
				{
					ULS.SendTraceTag(6927378u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "The database call failed because of a unique constraint violation. " + text);
				}
				else if (ex.IsDeadlockError())
				{
					ULS.SendTraceTag(6927379u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "The database call failed because of a deadlock exception. " + text);
				}
				else
				{
					GeneralExceptionHandler.SendExceptionTag(6927380u, ULSCat.msoulscat_PS_Database, ex, text);
				}
				throw;
			}
		}

		private void RetryableExecuteHandlerWithSession(Action retryableAction, bool allowRetry)
		{
			try
			{
				retryableAction();
			}
			catch (SqlException ex)
			{
				bool flag = ex.IsConnectionDroppedError();
				if (!ex.IsReadOnlyException() && !flag && !ex.IsCommunicationException())
				{
					ULS.SendTraceTag(6927381u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Checking if the database version changed [SiteId={0}].", _siteAffinity ?? Guid.Empty);
					if (DatabaseVersionManager.IsVersionStale(this))
					{
						ULS.SendTraceTag(6927382u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Database version changed. Clearing cached database version and metadata for site [SiteId={0}].", _siteAffinity ?? Guid.Empty);
						DatabaseVersionManager.ClearCache();
					}
					else
					{
						ULS.SendTraceTag(6927383u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Database version is not stale. [SiteId={0}].", _siteAffinity ?? Guid.Empty);
					}
				}
				bool flag2 = _session is IProjectServerTransactionedSqlSession;
				if (flag && allowRetry && !flag2)
				{
					ULS.SendTraceTag(6927384u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Database Connection Error was received, and the operation was not in a transaction so we retry the operation once");
					RetryableExecuteHandlerWithSession(retryableAction, allowRetry: false);
					ULS.SendTraceTag(6927385u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "The operation retry was successful");
					return;
				}
				if (flag && flag2)
				{
					ULS.SendTraceTag(6927386u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Did not retry the SQL operation because it was part of a transaction");
				}
				throw;
			}
		}

		protected static Type GetFaultInjectionSessionType(string typeName)
		{
			AssemblyName name = Assembly.GetExecutingAssembly().GetName();
			AssemblyName assemblyName = new AssemblyName("MS.Internal.Test.Automation.Office.OSG.Project.Tests.Common, PublicKeyToken=48e046c834625a88");
			assemblyName.Version = name.Version;
			assemblyName.CultureInfo = CultureInfo.InvariantCulture;
			AssemblyName assemblyName2 = assemblyName;
			Assembly assembly;
			try
			{
				assembly = Assembly.Load(assemblyName2);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(3007051u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.VerboseEx, "Fault Injection Assembly [{0}] not found on the current system. Fault Injection is disabled. Error: {1}, Missing file: {2}", assemblyName2.FullName, ex.Message, ex.FileName);
				return null;
			}
			catch (FileLoadException ex2)
			{
				ULS.SendTraceTag(3007052u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.VerboseEx, "Fault Injection Assembly [{0}] not found on the current system. Fault Injection is disabled. Error: {1}, Missing file: {2}", assemblyName2.FullName, ex2.Message, ex2.FileName);
				return null;
			}
			try
			{
				return assembly.GetType(typeName, throwOnError: true, ignoreCase: false);
			}
			catch (TypeLoadException ex3)
			{
				ULS.SendTraceTag(3007053u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.VerboseEx, "Fault Injection Session Decorator type could not be found. Fault Injection is disabled. Error: {1}", assemblyName2.FullName, ex3.Message);
				return null;
			}
			catch (FileNotFoundException ex4)
			{
				ULS.SendTraceTag(3007054u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.VerboseEx, "Fault Injection Session Decorator type could not be found. Fault Injection is disabled. Error: {1}", assemblyName2.FullName, ex4.Message);
				return null;
			}
			catch (FileLoadException ex5)
			{
				ULS.SendTraceTag(3007055u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.VerboseEx, "Fault Injection Session Decorator type could not be found. Fault Injection is disabled. Error: {1}", assemblyName2.FullName, ex5.Message);
				return null;
			}
			catch (BadImageFormatException ex6)
			{
				ULS.SendTraceTag(3007056u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.VerboseEx, "Fault Injection Session Decorator type could not be found. Fault Injection is disabled. Error: {1}", assemblyName2.FullName, ex6.Message);
				return null;
			}
		}

		private static IProjectServerSqlSession GetDecoratedFaultInjectionSessionInstance(IProjectServerSqlSession sessionToDecorate)
		{
			if (s_faultInjectionSessionType.Value == null)
			{
				return sessionToDecorate;
			}
			return (IProjectServerSqlSession)Activator.CreateInstance(s_faultInjectionSessionType.Value, sessionToDecorate);
		}
	}

	private sealed class TransactionalSqlSessionAdapter : SqlSessionAdapter, IProjectServerTransactionedSqlSession, IProjectServerSqlSession, IDisposable
	{
		private class SqlSessionInterfaceImpl : ISqlSession, IDisposable
		{
			private TransactionalSqlSessionAdapter _adapter;

			public SqlSessionInterfaceImpl(TransactionalSqlSessionAdapter adapter)
			{
				_adapter = adapter;
			}

			public void ChangeToOriginalDatabase()
			{
				_adapter._transactionalSession.ChangeToOriginalDatabase();
			}

			public void Commit()
			{
				_adapter.CommitTransaction();
			}

			public void Rollback()
			{
				_adapter.RollbackTransaction();
			}

			public int ExecuteNonQuery(SqlCommand command)
			{
				return _adapter.ExecuteCommandNonQuery(command);
			}

			public SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior)
			{
				return _adapter.ExecuteCommandDataReader(command, behavior).SqlDataReader;
			}

			public SqlDataReader ExecuteReader(SqlCommand command)
			{
				return _adapter.ExecuteCommandDataReader(command).SqlDataReader;
			}

			public void ExecuteScript(TextReader textReader, int commandTimeout)
			{
				_adapter._transactionalSession.ExecuteScript(textReader, commandTimeout);
			}

			public void ExecuteScript(string path, int commandTimeout)
			{
				_adapter._transactionalSession.ExecuteScript(path, commandTimeout);
			}

			public void ExecuteScript(string path)
			{
				_adapter._transactionalSession.ExecuteScript(path);
			}

			public void Dispose()
			{
				_adapter.CleanupTransaction();
			}
		}

		private TransactionalSqlSession _transactionalSession;

		private static Lazy<Type> s_faultInjectionSessionType = new Lazy<Type>(() => SqlSessionAdapter.GetFaultInjectionSessionType("MS.Internal.Test.Automation.Office.OSG.Project.Tests.Common.FaultInjection.Decorators.FaultInjectionProjectServerTransactionedSqlSession"));

		public string TransactionName { get; private set; }

		public ISqlSession ISqlSession => (ISqlSession)(object)new SqlSessionInterfaceImpl(this);

		internal static IProjectServerTransactionedSqlSession GetInstance(SqlSession session, Guid? siteAffinity, int sqlCommandTimeout, string transactionName, IsolationLevel isolation)
		{
			SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("Project Server SubDal:Begin Transaction: " + transactionName, (TraceSeverity)50);
			TransactionalSqlSession session2;
			try
			{
				session2 = TransactionalSqlSession.GetSession(session, allowCommit: true, transactionName, isolation);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			TransactionalSqlSessionAdapter sessionToDecorate = new TransactionalSqlSessionAdapter(session2, siteAffinity, transactionName, sqlCommandTimeout);
			return GetDecoratedFaultInjectionSessionInstance(sessionToDecorate);
		}

		private TransactionalSqlSessionAdapter(TransactionalSqlSession session, Guid? siteAffinity, string transactionName, int sqlCommandTimeout)
			: base(session, siteAffinity, sqlCommandTimeout)
		{
			_transactionalSession = session;
			TransactionName = transactionName ?? "<none>";
		}

		public override IProjectServerTransactionedSqlSession GetTransactionedSqlSession(string transactionName, IsolationLevel isolation)
		{
			throw new NotSupportedException("Nested transactions are not supported by the Project Server Database adapter.");
		}

		public void CommitTransaction()
		{
			if (_transactionalSession == null)
			{
				throw new InvalidOperationException("Attempted to commit a transaction that has already been closed [transaction name = " + TransactionName + "]");
			}
			SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests("Project Server SubDal:Commit Transaction: " + TransactionName, (TraceSeverity)50);
			try
			{
				_transactionalSession.Commit();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			CleanupTransaction();
		}

		private void RollbackTransaction()
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			if (_transactionalSession == null)
			{
				throw new InvalidOperationException("Attempted to rollback a transaction that has already been closed [transaction name = " + TransactionName + "]");
			}
			SPMonitoredScope val = new SPMonitoredScope("Project Server SubDal:Rollback Transaction: " + TransactionName, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				_transactionalSession.Rollback();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			CleanupTransaction();
		}

		private void CleanupTransaction()
		{
			if (_transactionalSession != null)
			{
				_transactionalSession.Dispose();
				_transactionalSession = null;
			}
		}

		public void Dispose()
		{
			CleanupTransaction();
		}

		private static IProjectServerTransactionedSqlSession GetDecoratedFaultInjectionSessionInstance(IProjectServerTransactionedSqlSession sessionToDecorate)
		{
			if (s_faultInjectionSessionType.Value == null)
			{
				return sessionToDecorate;
			}
			return (IProjectServerTransactionedSqlSession)Activator.CreateInstance(s_faultInjectionSessionType.Value, sessionToDecorate);
		}
	}

	public const int SqlCommandTimeoutDefaultSeconds = 30;

	internal static IProjectServerSqlSession GetSession(IProjectDataStorage projectDataStorage, Guid siteAffinity, DatabaseAccessLevel databaseAccessLevel, int sqlCommandTimeoutSeconds = 30)
	{
		if (siteAffinity == Guid.Empty)
		{
			throw new ArgumentException("A SqlSession with site affinity cannot be created with an empty SiteId", "siteAffinity");
		}
		string connectionString = projectDataStorage.GetConnectionString(databaseAccessLevel);
		return GetSessionInternal(connectionString, siteAffinity, sqlCommandTimeoutSeconds);
	}

	internal static IProjectServerSqlSession GetSession(string connectionString, Guid siteAffinity, int sqlCommandTimeoutSeconds = 30)
	{
		if (siteAffinity == Guid.Empty)
		{
			throw new ArgumentException("A SqlSession with site affinity cannot be created with an empty SiteId", "siteAffinity");
		}
		return GetSessionInternal(connectionString, siteAffinity, sqlCommandTimeoutSeconds);
	}

	internal static IProjectServerSqlSession GetSessionWithoutSiteAffinity(IProjectDataStorage projectDataStorage, DatabaseAccessLevel databaseAccessLevel, int sqlCommandTimeoutSeconds = 30)
	{
		string connectionString = projectDataStorage.GetConnectionString(databaseAccessLevel);
		return GetSessionInternal(connectionString, null, sqlCommandTimeoutSeconds);
	}

	internal static IProjectServerSqlSession GetSessionWithoutSiteAffinity(string connectionString, int sqlCommandTimeoutSeconds = 30)
	{
		return GetSessionInternal(connectionString, null, sqlCommandTimeoutSeconds);
	}

	private static IProjectServerSqlSession GetSessionInternal(string connectionString, Guid? siteAffinity, int sqlCommandTimeoutSeconds = 30)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx))
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			string text = string.Format(CultureInfo.InvariantCulture, "Server {0}, Database {1}, Timeout {2}", new object[3] { sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.InitialCatalog, sqlCommandTimeoutSeconds });
			ULS.SendTraceTag(3221218u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Creating a new Project Server SQL Session object ({0}).", text);
		}
		return SqlSessionAdapter.GetInstance(connectionString, siteAffinity, sqlCommandTimeoutSeconds);
	}
}
