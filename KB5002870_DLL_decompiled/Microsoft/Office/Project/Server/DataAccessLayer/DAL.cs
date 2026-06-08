using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Caching;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using Cil;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class DAL : IProjectServerSqlSessionProvider, IDisposable
{
	internal enum AppLockType
	{
		MSP_Project_Metadata,
		MSP_Project_Calendar,
		MSP_Resource_Delete,
		MSP_Resource_Timesheet
	}

	internal enum AppLockMode
	{
		Shared,
		Exclusive
	}

	public interface IAppLockScope : IDisposable
	{
		void AcquireSessionAppLock(AppLockType lockType, AppLockMode lockMode, string additionalInfo = null);

		void ReleaseSessionAppLock(AppLockType lockType, string additionalInfo = null);
	}

	private sealed class AppLockScope : IAppLockScope, IDisposable
	{
		private IProjectServerTransactionedSqlSession _session;

		private HashSet<string> _heldAppLocks;

		private Dictionary<string, DateTime> _allAppLocksInContext;

		private Guid _siteId;

		private bool _disposing;

		internal AppLockScope(IProjectServerTransactionedSqlSession session, Dictionary<string, DateTime> allAppLocksInContext, Guid siteId)
		{
			_session = session;
			_heldAppLocks = new HashSet<string>();
			_allAppLocksInContext = allAppLocksInContext;
			_siteId = siteId;
		}

		private static string GetFullLockName(Guid siteId, AppLockType lockType, string additionalInfo)
		{
			if (!string.IsNullOrEmpty(additionalInfo))
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3]
				{
					lockType.ToString().Replace("_", " "),
					siteId,
					additionalInfo
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
			{
				lockType.ToString().Replace("_", " "),
				siteId
			});
		}

		public void AcquireSessionAppLock(AppLockType lockType, AppLockMode lockMode, string additionalInfo)
		{
			ThrowHelper.ThrowIfDisposed(_disposing, "AppLockScope");
			string fullLockName = GetFullLockName(_siteId, lockType, additionalInfo);
			AcquireSessionAppLock(lockMode, fullLockName);
		}

		private void AcquireSessionAppLock(AppLockMode lockMode, string fullLockName)
		{
			ULS.SendTraceTag(18383629u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Acquiring app lock {0}", fullLockName);
			SqlCommand sqlCommand = new SqlCommand("sp_getapplock");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.AddRange(new SqlParameter[4]
			{
				new SqlParameter("@Resource", fullLockName),
				new SqlParameter("@LockMode", lockMode.ToString()),
				new SqlParameter("@LockOwner", "Session"),
				new SqlParameter("@LockTimeout", 600000)
			});
			SqlParameter sqlParameter = new SqlParameter("RetVal", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.Add(sqlParameter);
			ULS.SendTraceTag(18383630u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Acquired app lock {0}", fullLockName);
			_session.ExecuteCommandNonQuery(sqlCommand);
			if ((int)sqlParameter.Value < 0)
			{
				throw new InvalidOperationException("Could not acquire app lock " + fullLockName);
			}
			if (!_allAppLocksInContext.ContainsKey(fullLockName))
			{
				_heldAppLocks.Add(fullLockName);
				_allAppLocksInContext.Add(fullLockName, DateTime.UtcNow);
			}
		}

		public void ReleaseSessionAppLock(AppLockType lockType, string additionalInfo)
		{
			ThrowHelper.ThrowIfDisposed(_disposing, "AppLockScope");
			string fullLockName = GetFullLockName(_siteId, lockType, additionalInfo);
			ReleaseSessionAppLock(fullLockName);
		}

		private void ReleaseSessionAppLock(string fullLockName)
		{
			if (_heldAppLocks.Contains(fullLockName))
			{
				double totalMilliseconds = (DateTime.UtcNow - _allAppLocksInContext[fullLockName]).TotalMilliseconds;
				ULS.SendTraceTag(18383632u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Releasing app lock {0}, held for {1} ms", fullLockName, totalMilliseconds);
				SqlCommand sqlCommand = new SqlCommand("sp_releaseapplock");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddRange(new SqlParameter[2]
				{
					new SqlParameter("@Resource", fullLockName),
					new SqlParameter("@LockOwner", "Session")
				});
				SqlParameter sqlParameter = new SqlParameter("RetVal", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add(sqlParameter);
				_session.ExecuteCommandNonQuery(sqlCommand);
				if ((int)sqlParameter.Value < 0)
				{
					throw new InvalidOperationException("Could not acquire app lock " + fullLockName);
				}
				_heldAppLocks.Remove(fullLockName);
				_allAppLocksInContext.Remove(fullLockName);
			}
			else
			{
				ULS.SendTraceTag(18383634u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Not releasing app lock {0} because it does not belong to the current session.", fullLockName);
			}
		}

		private void ReleaseAllSessionAppLocks()
		{
			string[] array = _heldAppLocks.ToArray();
			string[] array2 = array;
			foreach (string fullLockName in array2)
			{
				ReleaseSessionAppLock(fullLockName);
			}
		}

		public void Dispose()
		{
			if (!_disposing)
			{
				_disposing = true;
				ReleaseAllSessionAppLocks();
				GC.SuppressFinalize(this);
			}
		}
	}

	private sealed class DalTransaction : IDisposable
	{
		private static class TransactionDiagnostics
		{
			public static void SendTraceTag(uint ulsId, string action, string transactionName, int transactionRefCount)
			{
				ULS.SendTraceTag(ulsId, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "DalTransaction for Name '{0}', Ref Count {1}, Action {2}", transactionName, transactionRefCount, action);
			}
		}

		private int _sqlTransRefCount;

		private bool _sqlTransIsCommit;

		private Action _sqlTransCommitHandler;

		private string _callStack;

		private bool _isFinalizedUnexpected;

		private Guid _correlationId;

		private IProjectServerTransactionedSqlSession _activeTransaction;

		public DalTransaction()
		{
			_callStack = Environment.StackTrace;
			_correlationId = ULS.CorrelationGetVisibleID();
			_isFinalizedUnexpected = true;
		}

		~DalTransaction()
		{
			if (_isFinalizedUnexpected)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "[stackHash:{0:X8}] DalTransaction object was not disposed of properly. You must call Dispose on the DalTransaction object. CorrelationId when transaction began was: {1}. Callstack when transaction began: {2}", new object[3]
				{
					_callStack.GetHashCode(),
					_correlationId,
					_callStack
				});
				ULS.SendTraceTag(1905110u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, output);
				Dispose();
			}
		}

		public void AddOnCommitTransactionHandler(Action action)
		{
			if (_sqlTransRefCount != 0)
			{
				_sqlTransCommitHandler = ((_sqlTransCommitHandler == null) ? action : ((Action)Delegate.Combine(_sqlTransCommitHandler, action)));
			}
			else
			{
				action();
			}
		}

		private void TryExecuteTransactionCommitHandler()
		{
			if (_sqlTransCommitHandler != null)
			{
				_sqlTransCommitHandler();
				_sqlTransCommitHandler = null;
			}
		}

		public void AssertNoTransactions()
		{
			if (IsInTransaction())
			{
				ULS.SendTraceWithCallStackTag(2212932u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "The current operation must not be executed within a database transaction.  There may be a risk of database access deadlock or of creating a long-running transaction due to IO.");
			}
		}

		public bool IsInTransaction()
		{
			return _sqlTransRefCount != 0;
		}

		public void Begin(IsolationLevel isolationLevel, IProjectServerSqlSession session)
		{
			ULS.SendTraceTag(1905111u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "DalTransaction.Begin called {0}", Environment.StackTrace);
			try
			{
				if (_sqlTransRefCount == 0)
				{
					string transactionName = "PJServer " + Convert.ToBase64String(PSUtility.NewSequentialUid().ToByteArray()).TrimEnd('=');
					_sqlTransIsCommit = true;
					_sqlTransCommitHandler = null;
					_activeTransaction = session.GetTransactionedSqlSession(transactionName, isolationLevel);
				}
				_sqlTransRefCount++;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1905112u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "BeginTransaction threw exception: {0}.", ex);
				throw;
			}
			TransactionDiagnostics.SendTraceTag(1905113u, "Begin", _activeTransaction.TransactionName, _sqlTransRefCount);
		}

		public void Commit()
		{
			ULS.SendTraceTag(1905114u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "DalTransaction.Commit called  {0}", Environment.StackTrace);
			RequireActiveTransaction();
			if (!_sqlTransIsCommit)
			{
				ULS.SendTraceTag(1905115u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, "CommitTransaction called after RollbackTransaction called.");
				Rollback();
				return;
			}
			TransactionDiagnostics.SendTraceTag(1905116u, "Commit", _activeTransaction.TransactionName, _sqlTransRefCount);
			try
			{
				if (_sqlTransRefCount == 1)
				{
					_activeTransaction.CommitTransaction();
					_activeTransaction = null;
					_sqlTransRefCount--;
					TryExecuteTransactionCommitHandler();
				}
				else
				{
					_sqlTransRefCount--;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1905117u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, "CommitTransaction threw exception: {0}.", ex);
				throw;
			}
		}

		public void Rollback()
		{
			ULS.SendTraceTag(1905118u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "DalTransaction.Rollback called {0}", Environment.StackTrace);
			RequireActiveTransaction();
			TransactionDiagnostics.SendTraceTag(1905119u, "Rollback", _activeTransaction.TransactionName, _sqlTransRefCount);
			_sqlTransRefCount--;
			_sqlTransIsCommit = false;
			if (_sqlTransRefCount == 0)
			{
				_activeTransaction.Dispose();
				_activeTransaction = null;
			}
		}

		private void RequireActiveTransaction()
		{
			if (_sqlTransRefCount <= 0)
			{
				throw new InvalidOperationException("Mismatch transaction usage, a Commit/Rollback was called without a matching Begin. Current reference count " + _sqlTransRefCount + ".");
			}
			if (_activeTransaction == null)
			{
				throw new InvalidOperationException("Internal logic error, no active transaction object with a non-zero reference count. Current reference count " + _sqlTransRefCount + ".");
			}
		}

		internal bool TryGetSessionForExecute(out IProjectServerSqlSession session)
		{
			if (_activeTransaction == null)
			{
				session = null;
				return false;
			}
			TransactionDiagnostics.SendTraceTag(1905120u, "Execute", _activeTransaction.TransactionName, _sqlTransRefCount);
			session = _activeTransaction;
			return true;
		}

		public void Dispose()
		{
			try
			{
				if (_sqlTransRefCount > 0)
				{
					ULS.SendTraceTag(1905121u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, "Unmatched Transactions. _sqlTransCount should be 0 in but is actually {0}.", _sqlTransRefCount);
				}
				if (_activeTransaction != null)
				{
					ULS.SendTraceTag(1905123u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, "Transaction {0} was not Committed/Rolledback by caller. Rolling back transaction", _activeTransaction.TransactionName);
					_activeTransaction.Dispose();
					_activeTransaction = null;
				}
			}
			catch (Exception ex)
			{
				GeneralExceptionHandler.SendTraceTag(5641759u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, ex, "Exception encountered while disposing a DalTransation object.");
			}
			finally
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	internal class ReportingStoreDal
	{
		private ReportingProjectDal _reportingProjectDal;

		private ReportingResourceDal _reportingResourceDal;

		private ReportingLookupTableDal _reportingLookupTableDal;

		private ReportingTimesheetDal _reportingTimesheetDal;

		private ReportingFiscalPeriodDal _reportingFiscalPeriodDal;

		private ReportingWssDal _reportingWssDal;

		private ReportingMetadataDal _reportingMetadataDal;

		private ReportingPlatformReaderDal _reportingPlatformReaderDal;

		private ReportingCustomFieldValuesDal _reportingCustomFieldValuesDal;

		private ReportingWorkflowDal _reportingWorkflowDal;

		private DAL _dal;

		private DataStoreEnum _store;

		internal string SchemaName => _store.GetSchemaName(_dal);

		internal ReportingProjectDal ReportingProject
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingProjectDal == null)
				{
					_reportingProjectDal = new ReportingProjectDal(_dal, _store);
				}
				return _reportingProjectDal;
			}
		}

		internal ReportingResourceDal ReportingResource
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingResourceDal == null)
				{
					_reportingResourceDal = new ReportingResourceDal(_dal, _store);
				}
				return _reportingResourceDal;
			}
		}

		internal ReportingLookupTableDal ReportingLookupTable
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingLookupTableDal == null)
				{
					_reportingLookupTableDal = new ReportingLookupTableDal(_dal, _store);
				}
				return _reportingLookupTableDal;
			}
		}

		internal ReportingTimesheetDal ReportingTimesheet
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingTimesheetDal == null)
				{
					_reportingTimesheetDal = new ReportingTimesheetDal(_dal, _store);
				}
				return _reportingTimesheetDal;
			}
		}

		internal ReportingFiscalPeriodDal ReportingFiscalPeriod
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingFiscalPeriodDal == null)
				{
					_reportingFiscalPeriodDal = new ReportingFiscalPeriodDal(_dal, _store);
				}
				return _reportingFiscalPeriodDal;
			}
		}

		internal ReportingWssDal ReportingWss
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingWssDal == null)
				{
					_reportingWssDal = new ReportingWssDal(_dal, _store);
				}
				return _reportingWssDal;
			}
		}

		internal ReportingMetadataDal ReportingMetadata
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingMetadataDal == null)
				{
					_reportingMetadataDal = new ReportingMetadataDal(_dal, _store);
				}
				return _reportingMetadataDal;
			}
		}

		internal ReportingPlatformReaderDal ReportingPlatformReader
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingPlatformReaderDal == null)
				{
					_reportingPlatformReaderDal = new ReportingPlatformReaderDal(_dal, _store);
				}
				return _reportingPlatformReaderDal;
			}
		}

		internal ReportingCustomFieldValuesDal ReportingCustomFieldValues
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingCustomFieldValuesDal == null)
				{
					_reportingCustomFieldValuesDal = new ReportingCustomFieldValuesDal(_dal, _store);
				}
				return _reportingCustomFieldValuesDal;
			}
		}

		internal ReportingWorkflowDal ReportingWorkflow
		{
			[DebuggerStepThrough]
			get
			{
				if (_reportingWorkflowDal == null)
				{
					_reportingWorkflowDal = new ReportingWorkflowDal(_dal, _store);
				}
				return _reportingWorkflowDal;
			}
		}

		internal ReportingStoreDal(DAL dal, DataStoreEnum store)
		{
			_dal = dal;
			_store = store;
		}
	}

	internal class StoreDal
	{
		private ProjectDal _projectDal;

		private TaskDal _taskDal;

		private AssignmentDal _assignmentDal;

		private ResourceDal _resourceDal;

		private EngagementDal _engagementDal;

		private TimesheetDal _timesheetDal;

		private WinProjDal _winProjDal;

		private AdminDal _adminDal;

		private ObjectLinkProviderDal _objectLinkProviderDal;

		private StatusReportsDal _statusReportsDal;

		private StatusingDal _statusingDal;

		private NotificationsDal _notificationsDal;

		private RulesDal _rulesDal;

		private ViewDal _viewDal;

		private SecurityDal _securityDal;

		private SchedulingDal _schedulingDal;

		private CubeAdminDal _cubeadminDal;

		private DalDataAccess _dataeditDal;

		private OptimizerDal _optimizerDal;

		private DriverDal _driverDal;

		private WorkflowDal _workflowDal;

		private CustomFieldDal _customFieldDal;

		private ResourcePlanDal _resourcePlanDal;

		private CalendarDal _calendarDal;

		private UserDelegationDal _userDelegationDal;

		private DAL _dal;

		private DataStoreEnum _store;

		internal string SchemaName => _store.GetSchemaName(_dal);

		internal ObjectLinkProviderDal ObjectLinkProvider
		{
			[DebuggerStepThrough]
			get
			{
				if (_objectLinkProviderDal == null)
				{
					_objectLinkProviderDal = new ObjectLinkProviderDal(_dal, DataStoreEnum.PublishedStore);
				}
				return _objectLinkProviderDal;
			}
		}

		internal StatusReportsDal StatusReports
		{
			[DebuggerStepThrough]
			get
			{
				if (_statusReportsDal == null)
				{
					_statusReportsDal = new StatusReportsDal(_dal, DataStoreEnum.PublishedStore);
				}
				return _statusReportsDal;
			}
		}

		internal StatusingDal Statusing
		{
			[DebuggerStepThrough]
			get
			{
				if (_statusingDal == null)
				{
					_statusingDal = new StatusingDal(_dal, _store);
				}
				return _statusingDal;
			}
		}

		internal NotificationsDal Notifications
		{
			[DebuggerStepThrough]
			get
			{
				if (_notificationsDal == null)
				{
					_notificationsDal = new NotificationsDal(_dal, DataStoreEnum.PublishedStore);
				}
				return _notificationsDal;
			}
		}

		internal CustomFieldDal CustomField
		{
			[DebuggerStepThrough]
			get
			{
				if (_customFieldDal == null)
				{
					_customFieldDal = new CustomFieldDal(_dal, _store);
				}
				return _customFieldDal;
			}
		}

		internal RulesDal Rules
		{
			[DebuggerStepThrough]
			get
			{
				if (_rulesDal == null)
				{
					_rulesDal = new RulesDal(_dal, DataStoreEnum.PublishedStore);
				}
				return _rulesDal;
			}
		}

		internal ViewDal View
		{
			[DebuggerStepThrough]
			get
			{
				if (_viewDal == null)
				{
					_viewDal = new ViewDal(_dal, DataStoreEnum.PublishedStore);
				}
				return _viewDal;
			}
		}

		internal ProjectDal Project
		{
			[DebuggerStepThrough]
			get
			{
				if (_projectDal == null)
				{
					_projectDal = new ProjectDal(_dal, _store);
				}
				return _projectDal;
			}
		}

		internal SchedulingDal Scheduling
		{
			[DebuggerStepThrough]
			get
			{
				if (_schedulingDal == null)
				{
					_schedulingDal = new SchedulingDal(_dal, _store);
				}
				return _schedulingDal;
			}
		}

		internal TaskDal Task
		{
			[DebuggerStepThrough]
			get
			{
				if (_taskDal == null)
				{
					_taskDal = new TaskDal(_dal, _store);
				}
				return _taskDal;
			}
		}

		internal AssignmentDal Assignment
		{
			[DebuggerStepThrough]
			get
			{
				if (_assignmentDal == null)
				{
					_assignmentDal = new AssignmentDal(_dal, _store);
				}
				return _assignmentDal;
			}
		}

		internal ResourceDal Resource
		{
			[DebuggerStepThrough]
			get
			{
				if (_resourceDal == null)
				{
					_resourceDal = new ResourceDal(_dal, _store);
				}
				return _resourceDal;
			}
		}

		internal EngagementDal Engagement
		{
			[DebuggerStepThrough]
			get
			{
				if (_engagementDal == null)
				{
					_engagementDal = new EngagementDal(_dal);
				}
				return _engagementDal;
			}
		}

		internal WinProjDal WinProj
		{
			[DebuggerStepThrough]
			get
			{
				if (_winProjDal == null)
				{
					_winProjDal = new WinProjDal(_dal, _store);
				}
				return _winProjDal;
			}
		}

		internal TimesheetDal Timesheet
		{
			get
			{
				if (_timesheetDal == null)
				{
					_timesheetDal = new TimesheetDal(_dal, _store);
				}
				return _timesheetDal;
			}
		}

		internal CubeAdminDal CubeAdmin
		{
			get
			{
				if (_cubeadminDal == null)
				{
					_cubeadminDal = new CubeAdminDal(_dal, _store);
				}
				return _cubeadminDal;
			}
		}

		internal SecurityDal Security
		{
			[DebuggerStepThrough]
			get
			{
				if (_securityDal == null)
				{
					_securityDal = new SecurityDal(_dal);
				}
				return _securityDal;
			}
		}

		internal DalDataAccess Dataedit
		{
			[DebuggerStepThrough]
			get
			{
				if (_dataeditDal == null)
				{
					_dataeditDal = new DalDataAccess(_dal, _store);
				}
				return _dataeditDal;
			}
		}

		internal AdminDal Admin
		{
			[DebuggerStepThrough]
			get
			{
				if (_adminDal == null)
				{
					_adminDal = new AdminDal(_dal, _store);
				}
				return _adminDal;
			}
		}

		internal ResourcePlanDal ResourcePlan
		{
			[DebuggerStepThrough]
			get
			{
				if (_resourcePlanDal == null)
				{
					_resourcePlanDal = new ResourcePlanDal(_dal, _store);
				}
				return _resourcePlanDal;
			}
		}

		internal CalendarDal Calendar
		{
			[DebuggerStepThrough]
			get
			{
				if (_calendarDal == null)
				{
					_calendarDal = new CalendarDal(_dal, _store);
				}
				return _calendarDal;
			}
		}

		internal OptimizerDal Optimizer
		{
			get
			{
				if (_optimizerDal == null)
				{
					_optimizerDal = new OptimizerDal(_dal, _store);
				}
				return _optimizerDal;
			}
		}

		internal DriverDal Driver
		{
			get
			{
				if (_driverDal == null)
				{
					_driverDal = new DriverDal(_dal, _store);
				}
				return _driverDal;
			}
		}

		internal WorkflowDal Workflow
		{
			get
			{
				if (_workflowDal == null)
				{
					_workflowDal = new WorkflowDal(_dal, _store);
				}
				return _workflowDal;
			}
		}

		internal UserDelegationDal UserDelegation
		{
			get
			{
				if (_userDelegationDal == null)
				{
					_userDelegationDal = new UserDelegationDal(_dal, _store);
				}
				return _userDelegationDal;
			}
		}

		internal StoreDal(DAL dal, DataStoreEnum store)
		{
			_dal = dal;
			_store = store;
		}
	}

	internal class SqlBatchRequest : ISqlBatchRequest
	{
		internal sealed class PendingSqlCommandInfo
		{
			public Guid RequestId { get; private set; }

			public SqlCommand Command { get; private set; }

			public Action<IDataReader> Callback { get; private set; }

			public PendingSqlCommandInfo(Guid requestId, SqlCommand command, Action<IDataReader> commandHandler)
			{
				RequestId = requestId;
				Command = command;
				Callback = commandHandler;
			}
		}

		internal sealed class SqlBatchDataReader : IDataReader, IDisposable, IDataRecord
		{
			private const string RequestInfoColumnName = "SQLBatchRequestColumnName";

			internal const string DurationColumnNamePrefix = "DurationOf";

			private IDataReader Reader { get; set; }

			private bool IsAtEndOfWrappedReader { get; set; }

			public Guid CurrentRequestId { get; private set; }

			public bool IsClosed
			{
				get
				{
					if (!IsAtEndOfWrappedReader)
					{
						return IsOnBatchDelimiter();
					}
					return true;
				}
			}

			public int Depth => Reader.Depth;

			public int RecordsAffected => Reader.RecordsAffected;

			public int FieldCount => Reader.FieldCount;

			public object this[string name] => Reader[name];

			public object this[int i] => Reader[i];

			internal static string FormatRequestQuery(string requestIdParamName)
			{
				return string.Format(CultureInfo.InvariantCulture, "SELECT {0} AS {1};", new object[2] { requestIdParamName, "SQLBatchRequestColumnName" });
			}

			internal static string FormatLatencyColumnName(string commandText)
			{
				int num = commandText.IndexOf('.');
				if (num >= 0)
				{
					commandText = commandText.Substring(num + 1);
				}
				return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "DurationOf", commandText });
			}

			internal static string ExtractCmdNameFromColumnName(string columnName)
			{
				return columnName.Remove(0, "DurationOf".Length);
			}

			public SqlBatchDataReader(IDataReader reader)
			{
				Reader = reader;
			}

			public bool IsOnBatchDelimiter()
			{
				if (1 == Reader.FieldCount && "SQLBatchRequestColumnName" == Reader.GetName(0))
				{
					return typeof(Guid) == Reader.GetFieldType(0);
				}
				return false;
			}

			public bool TryGetLatencyRecord(out SqlBatchRequestLatency latency)
			{
				bool flag = 1 == Reader.FieldCount && Reader.GetName(0).StartsWith("DurationOf");
				latency = null;
				if (flag)
				{
					string name = ExtractCmdNameFromColumnName(Reader.GetName(0));
					Reader.Read();
					int @int = Reader.GetInt32(0);
					latency = new SqlBatchRequestLatency(name, TimeSpan.FromMilliseconds(@int));
				}
				return flag;
			}

			public bool TryReadRequestInfo()
			{
				if (IsOnBatchDelimiter())
				{
					Reader.Read();
					CurrentRequestId = Reader.GetGuid(0);
					return true;
				}
				return false;
			}

			public void Dispose()
			{
			}

			public void Close()
			{
			}

			public bool NextResult()
			{
				if (IsOnBatchDelimiter())
				{
					return false;
				}
				if (!Reader.NextResult())
				{
					IsAtEndOfWrappedReader = true;
					return false;
				}
				return !TryReadRequestInfo();
			}

			public DataTable GetSchemaTable()
			{
				return Reader.GetSchemaTable();
			}

			public bool Read()
			{
				return Reader.Read();
			}

			public bool GetBoolean(int i)
			{
				return Reader.GetBoolean(i);
			}

			public byte GetByte(int i)
			{
				return Reader.GetByte(i);
			}

			public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
			{
				return Reader.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
			}

			public char GetChar(int i)
			{
				return Reader.GetChar(i);
			}

			public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
			{
				return Reader.GetChars(i, fieldoffset, buffer, bufferoffset, length);
			}

			public IDataReader GetData(int i)
			{
				return Reader.GetData(i);
			}

			public string GetDataTypeName(int i)
			{
				return Reader.GetDataTypeName(i);
			}

			public DateTime GetDateTime(int i)
			{
				return Reader.GetDateTime(i);
			}

			public decimal GetDecimal(int i)
			{
				return Reader.GetDecimal(i);
			}

			public double GetDouble(int i)
			{
				return Reader.GetDouble(i);
			}

			public Type GetFieldType(int i)
			{
				return Reader.GetFieldType(i);
			}

			public float GetFloat(int i)
			{
				return Reader.GetFloat(i);
			}

			public Guid GetGuid(int i)
			{
				return Reader.GetGuid(i);
			}

			public short GetInt16(int i)
			{
				return Reader.GetInt16(i);
			}

			public int GetInt32(int i)
			{
				return Reader.GetInt32(i);
			}

			public long GetInt64(int i)
			{
				return Reader.GetInt64(i);
			}

			public string GetName(int i)
			{
				return Reader.GetName(i);
			}

			public int GetOrdinal(string name)
			{
				return Reader.GetOrdinal(name);
			}

			public string GetString(int i)
			{
				return Reader.GetString(i);
			}

			public object GetValue(int i)
			{
				return Reader.GetValue(i);
			}

			public int GetValues(object[] values)
			{
				return Reader.GetValues(values);
			}

			public bool IsDBNull(int i)
			{
				return Reader.IsDBNull(i);
			}
		}

		internal delegate bool TryOrderParametersForStoredProcedure(string storedProcedure, string[] parameters, out string[] orderedParamters);

		internal class SqlBatchRequestProcessor
		{
			private const string AddRequestSeperatorTrace = "Added request seperator for command using batch parameter {0}.";

			private const string AddStoredProcedureToCommandTrace = "Adding stored procedure command ({0}) to SQL batch.";

			private const string BatchParameterMappingTrace = "Using batch parameter {0} for parameter {1} in SQL command.";

			private const string AddSqlQueryDirectTrace = "Inlining SQL command text ({0}) in SQL batch, no parameter mapping needed.";

			private const string PassingSqlViaBatchParameter = "SQL text (command/parameter defintion) needs to be passed using a batch parameter. {0} = {1}";

			private const string AddSqlCommandViaSpExecuteTrace = "Adding SQL command text ({0}) using sp_executesql because it shares the same parameter name with at least one other SQL command.";

			private const string BuiltExecuteSqlStatementTrace = "Built sp_executesql statement ({0}) to execut SQL command.";

			private const string InvokeRequestCallbackTrace = "Invoking data reader callback.";

			private const string InitializeRequestTrace = "Initializing the SQL batch request, {0} total SQL commands requested.";

			private const string SqlCommandBuilt = "SQL batch request built. Command length = {0}, Parameter count = {1}.";

			private const string ExecuteStartTrace = "Executing SQL batch within monitored scope {0}.";

			private const string ExecuteFinishedTrace = "SQL batch has been executed.";

			private const string SplittingBatchTrace = "SQL paramter count has exceeded maximum, splitting into additional batch operation.";

			private const int MaxParamtersPerBatch = 2000;

			private int nextParameterIndex;

			private Dictionary<Guid, Action<IDataReader>> callbacks = new Dictionary<Guid, Action<IDataReader>>();

			private Dictionary<string, string> mapOfSqlToBatchParameter = new Dictionary<string, string>();

			protected HashSet<string> AllParameters { get; private set; }

			protected HashSet<string> DuplicatedParameters { get; private set; }

			protected string SqlCommandText { get; private set; }

			protected List<SqlParameter> SqlParameters { get; private set; }

			protected Dictionary<SqlParameter, SqlParameter> OutputParameterMap { get; private set; }

			private SqlBatchTrace Trace { get; set; }

			private string BatchName { get; set; }

			private bool InstrumentBatchRequest { get; set; }

			public SqlBatchRequestProcessor(SqlBatchTrace trace, string batchName, bool instrumentBatchRequest)
			{
				Trace = trace;
				BatchName = batchName;
				InstrumentBatchRequest = instrumentBatchRequest;
				AllParameters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				DuplicatedParameters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				SqlParameters = new List<SqlParameter>();
				OutputParameterMap = new Dictionary<SqlParameter, SqlParameter>();
			}

			private string NextSubstituteParameter()
			{
				string text;
				do
				{
					text = string.Format(CultureInfo.InvariantCulture, "@bp{0}", new object[1] { nextParameterIndex });
					nextParameterIndex++;
				}
				while (AllParameters.Contains(text));
				return text;
			}

			private void AddRequestSeperator(StringBuilder sqlBatchCommandText, Guid requestId)
			{
				string text = NextSubstituteParameter();
				SqlParameter item = new SqlParameter(text, requestId);
				SqlParameters.Add(item);
				sqlBatchCommandText.AppendLine(SqlBatchDataReader.FormatRequestQuery(text));
				Trace.SendTraceTag(902026u, SqlBatchTrace.Action.Building_AddRequestSeperator, requestId, ULSTraceLevel.VerboseEx, "Added request seperator for command using batch parameter {0}.", text);
			}

			private void AddSqlParameterToBatch(string paramName, SqlParameter param)
			{
				SqlParameter sqlParameter = new SqlParameter();
				sqlParameter.ParameterName = paramName;
				sqlParameter.SqlDbType = param.SqlDbType;
				sqlParameter.Size = param.Size;
				sqlParameter.Precision = param.Precision;
				sqlParameter.Scale = param.Scale;
				sqlParameter.Direction = param.Direction;
				sqlParameter.TypeName = param.TypeName;
				sqlParameter.UdtTypeName = param.UdtTypeName;
				sqlParameter.Value = param.Value;
				SqlParameter sqlParameter2 = sqlParameter;
				if (param.Direction != ParameterDirection.Input)
				{
					OutputParameterMap[sqlParameter2] = param;
				}
				SqlParameters.Add(sqlParameter2);
			}

			private string GetUniqueParameterNameForBatch(string parameterName)
			{
				if (!DuplicatedParameters.Contains(parameterName))
				{
					return parameterName;
				}
				return NextSubstituteParameter();
			}

			private void AddStoredProcedureToCommand(StringBuilder sqlBatchCommandText, PendingSqlCommandInfo info)
			{
				string commandText = info.Command.CommandText;
				Trace.SendTraceTag(902028u, SqlBatchTrace.Action.Building_AddStoredProcedure, info.RequestId, ULSTraceLevel.VerboseEx, "Adding stored procedure command ({0}) to SQL batch.", commandText);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SqlParameter item in info.Command.Parameters.OfType<SqlParameter>())
				{
					string uniqueParameterNameForBatch = GetUniqueParameterNameForBatch(item.ParameterName);
					switch (item.Direction)
					{
					case ParameterDirection.Output:
					case ParameterDirection.InputOutput:
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0}={1} OUTPUT,", new object[2] { item.ParameterName, uniqueParameterNameForBatch });
						break;
					case ParameterDirection.Input:
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0}={1},", new object[2] { item.ParameterName, uniqueParameterNameForBatch });
						break;
					default:
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Unsupported SQL paramter ({0}) direction specified for SQL batching", new object[1] { item.Direction });
						throw new InvalidOperationException(message);
					}
					}
					AddSqlParameterToBatch(uniqueParameterNameForBatch, item);
					Trace.SendTraceTag(902029u, SqlBatchTrace.Action.Building_ParameterMapping, info.RequestId, ULSTraceLevel.VerboseEx, "Using batch parameter {0} for parameter {1} in SQL command.", uniqueParameterNameForBatch, item.ParameterName);
				}
				if (InstrumentBatchRequest)
				{
					sqlBatchCommandText.AppendFormat(CultureInfo.InvariantCulture, "set @date1 = GETUTCDATE();{0}", new object[1] { Environment.NewLine });
				}
				sqlBatchCommandText.AppendFormat(CultureInfo.InvariantCulture, "EXEC {0}{1};{2}", new object[3]
				{
					commandText,
					stringBuilder.ToString().TrimEnd(','),
					Environment.NewLine
				});
				if (InstrumentBatchRequest)
				{
					sqlBatchCommandText.AppendFormat(CultureInfo.InvariantCulture, "set @date2 = GETUTCDATE();{0}", new object[1] { Environment.NewLine });
					sqlBatchCommandText.AppendFormat(CultureInfo.InvariantCulture, "SELECT DATEDIFF (millisecond, @date1, @date2) AS {0};{1}", new object[2]
					{
						SqlBatchDataReader.FormatLatencyColumnName(commandText),
						Environment.NewLine
					});
				}
			}

			private void AddSqlQueryToCommand(StringBuilder sqlBatchCommandText, PendingSqlCommandInfo info)
			{
				if ((from param in info.Command.Parameters.OfType<SqlParameter>()
					where DuplicatedParameters.Contains(param.ParameterName)
					select param).Any())
				{
					AddSqlQueryWithDuplicatedParametersToCommand(sqlBatchCommandText, info);
					return;
				}
				sqlBatchCommandText.AppendLine(info.Command.CommandText);
				foreach (SqlParameter parameter in info.Command.Parameters)
				{
					AddSqlParameterToBatch(parameter.ParameterName, parameter);
				}
				Trace.SendTraceTag(902030u, SqlBatchTrace.Action.Building_InlineSql, info.RequestId, "Inlining SQL command text ({0}) in SQL batch, no parameter mapping needed.", info.Command.CommandText);
			}

			private string SqlTypeDeclarationForParameter(SqlParameter parameter)
			{
				switch (parameter.SqlDbType)
				{
				case SqlDbType.Binary:
				case SqlDbType.Char:
				case SqlDbType.NChar:
				case SqlDbType.NVarChar:
				case SqlDbType.VarBinary:
				case SqlDbType.VarChar:
					if (parameter.Size <= 0)
					{
						return string.Format(CultureInfo.InvariantCulture, "{0}(MAX)", new object[1] { parameter.SqlDbType }).ToUpperInvariant();
					}
					return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2] { parameter.SqlDbType, parameter.Size }).ToUpperInvariant();
				case SqlDbType.Decimal:
					return string.Format(CultureInfo.InvariantCulture, "{0}({1},{2})", new object[3] { parameter.SqlDbType, parameter.Precision, parameter.Scale }).ToUpperInvariant();
				case SqlDbType.Structured:
					return string.Format(CultureInfo.InvariantCulture, "{0} READONLY", new object[1] { parameter.TypeName });
				case SqlDbType.Udt:
					return parameter.UdtTypeName;
				case SqlDbType.Variant:
					return "sql_variant";
				default:
					return string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { parameter.SqlDbType }).ToUpperInvariant();
				}
			}

			private void ProcessSqlQueryParametersForDuplicatedParameters(PendingSqlCommandInfo info, out string sqlParamDefintions, out string sqlParamAssignments)
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (SqlParameter parameter in info.Command.Parameters)
				{
					string uniqueParameterNameForBatch = GetUniqueParameterNameForBatch(parameter.ParameterName);
					string text = SqlTypeDeclarationForParameter(parameter);
					switch (parameter.Direction)
					{
					case ParameterDirection.Output:
					case ParameterDirection.InputOutput:
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1} OUTPUT,", new object[2] { parameter.ParameterName, text });
						stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0}={1} OUTPUT,", new object[2] { parameter.ParameterName, uniqueParameterNameForBatch });
						break;
					case ParameterDirection.Input:
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} {1},", new object[2] { parameter.ParameterName, text });
						stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, "{0}={1},", new object[2] { parameter.ParameterName, uniqueParameterNameForBatch });
						break;
					default:
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Unsupported SQL paramter ({0}) direction specified for SQL batching", new object[1] { parameter.Direction });
						throw new InvalidOperationException(message);
					}
					}
					AddSqlParameterToBatch(uniqueParameterNameForBatch, parameter);
				}
				sqlParamDefintions = stringBuilder.ToString().TrimEnd(',');
				sqlParamAssignments = stringBuilder2.ToString().TrimEnd(',');
			}

			private string BatchParameterNameForSqlText(string sqlText)
			{
				if (mapOfSqlToBatchParameter.TryGetValue(sqlText, out var value))
				{
					return value;
				}
				value = NextSubstituteParameter();
				SqlParameter item = new SqlParameter(value, sqlText);
				SqlParameters.Add(item);
				Trace.SendTraceTag(902031u, SqlBatchTrace.Action.Building_ParameterizingSql, "SQL text (command/parameter defintion) needs to be passed using a batch parameter. {0} = {1}", value, sqlText);
				mapOfSqlToBatchParameter[sqlText] = value;
				return value;
			}

			private void AddSqlQueryWithDuplicatedParametersToCommand(StringBuilder sqlBatchCommandText, PendingSqlCommandInfo info)
			{
				Trace.SendTraceTag(902032u, SqlBatchTrace.Action.Building_AddSqlViaExecute, info.RequestId, "Adding SQL command text ({0}) using sp_executesql because it shares the same parameter name with at least one other SQL command.", info.Command.CommandText);
				string text = BatchParameterNameForSqlText(info.Command.CommandText);
				ProcessSqlQueryParametersForDuplicatedParameters(info, out var sqlParamDefintions, out var sqlParamAssignments);
				string text2 = BatchParameterNameForSqlText(sqlParamDefintions);
				string text3 = string.Format(CultureInfo.InvariantCulture, "EXECUTE sp_executesql {0}, {1}, {2};", new object[3] { text, text2, sqlParamAssignments });
				sqlBatchCommandText.AppendLine(text3);
				Trace.SendTraceTag(902033u, SqlBatchTrace.Action.Building_AddSqlViaExecute, "Built sp_executesql statement ({0}) to execut SQL command.", text3);
			}

			private void UpdateOutputParameterValues()
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Expected O, but got Unknown
				SPMonitoredScope val = new SPMonitoredScope("SqlBatchRequestProcessor.UpdateOutputParameterValues");
				try
				{
					foreach (KeyValuePair<SqlParameter, SqlParameter> item in OutputParameterMap)
					{
						SqlParameter key = item.Key;
						SqlParameter value = item.Value;
						value.Value = key.Value;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}

			private void InvokeAllCallbacks(IDataReader reader, DAL dal)
			{
				Guid guid = default(Guid);
				SqlBatchDataReader sqlBatchDataReader = new SqlBatchDataReader(reader);
				while (true)
				{
					if (guid == sqlBatchDataReader.CurrentRequestId)
					{
						while (!sqlBatchDataReader.TryReadRequestInfo())
						{
							if (InstrumentBatchRequest)
							{
								LogBatchRequestLatencyToGeneva(sqlBatchDataReader, dal);
							}
							if (!reader.NextResult())
							{
								return;
							}
						}
					}
					else
					{
						if (sqlBatchDataReader.IsOnBatchDelimiter())
						{
							reader.NextResult();
						}
						guid = sqlBatchDataReader.CurrentRequestId;
						Trace.SendTraceTag(902034u, SqlBatchTrace.Action.ProcessingRequestResults, guid, ULSTraceLevel.VerboseEx, "Invoking data reader callback.");
						Action<IDataReader> action = callbacks[guid];
						action(sqlBatchDataReader);
					}
				}
			}

			private void LogBatchRequestLatencyToGeneva(SqlBatchDataReader batchReader, DAL dal)
			{
				if (batchReader.TryGetLatencyRecord(out var latency))
				{
					string operationIdSuffix = $"{BatchName}_{latency.Name}";
					GenevaLogger.LogGenevaEvent(dal.Context, SPFeatureId.Project_SqlBatchRequest, operationIdSuffix, (int)latency.Latency.TotalMilliseconds, (QosErrorType)0, "", dal.Context.CorrelationId);
				}
			}

			protected void InitializeParameterNameCollections(IEnumerable<PendingSqlCommandInfo> commands)
			{
				AllParameters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				DuplicatedParameters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (PendingSqlCommandInfo command in commands)
				{
					foreach (SqlParameter parameter in command.Command.Parameters)
					{
						string parameterName = parameter.ParameterName;
						if (!AllParameters.Contains(parameterName))
						{
							AllParameters.Add(parameterName);
						}
						else if (!DuplicatedParameters.Contains(parameterName))
						{
							DuplicatedParameters.Add(parameterName);
						}
					}
				}
			}

			public int Initialize(IReadOnlyList<PendingSqlCommandInfo> commands)
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPMonitoredScope val = new SPMonitoredScope("SqlBatchRequestProcesor.Initialize");
				try
				{
					Trace.SendTraceTag(902035u, SqlBatchTrace.Action.BuildStart, Guid.Empty, ULSTraceLevel.VerboseEx, "Initializing the SQL batch request, {0} total SQL commands requested.", commands.Count);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("-- BATCH: " + BatchName);
					if (InstrumentBatchRequest)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "DECLARE @date1 datetime;{0}", new object[1] { Environment.NewLine });
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "DECLARE @date2 datetime;{0}", new object[1] { Environment.NewLine });
					}
					InitializeParameterNameCollections(commands);
					int i;
					for (i = 0; i < commands.Count; i++)
					{
						PendingSqlCommandInfo pendingSqlCommandInfo = commands[i];
						if (i != 0 && SqlParameters.Count + pendingSqlCommandInfo.Command.Parameters.Count > 2000)
						{
							Trace.SendTraceTag(902036u, SqlBatchTrace.Action.SplitBatch, Guid.Empty, ULSTraceLevel.VerboseEx, "SQL paramter count has exceeded maximum, splitting into additional batch operation.");
							break;
						}
						AddRequestSeperator(stringBuilder, pendingSqlCommandInfo.RequestId);
						switch (pendingSqlCommandInfo.Command.CommandType)
						{
						case CommandType.StoredProcedure:
							AddStoredProcedureToCommand(stringBuilder, pendingSqlCommandInfo);
							break;
						case CommandType.Text:
							AddSqlQueryToCommand(stringBuilder, pendingSqlCommandInfo);
							break;
						default:
						{
							string message = string.Format(CultureInfo.InvariantCulture, "SQL Batching support is not provided for Sql commands of type {0}", new object[1] { pendingSqlCommandInfo.Command.CommandType });
							throw new InvalidOperationException(message);
						}
						}
						callbacks[pendingSqlCommandInfo.RequestId] = pendingSqlCommandInfo.Callback;
					}
					SqlCommandText = stringBuilder.ToString();
					Trace.SendTraceTag(902037u, SqlBatchTrace.Action.BuildFinish, "SQL batch request built. Command length = {0}, Parameter count = {1}.", SqlCommandText.Length, SqlParameters.Count);
					return i;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}

			public void Execute(DAL dal)
			{
				SPMonitoredScope instanceForBatch = SqlCommandMonitoredScope.GetInstanceForBatch(BatchName);
				try
				{
					dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						using SqlCommand sqlCommand = new SqlCommand(SqlCommandText);
						sqlCommand.Parameters.AddRange(SqlParameters.ToArray());
						try
						{
							Trace.SendTraceTag(902040u, SqlBatchTrace.Action.ExecuteStart, "Executing SQL batch within monitored scope {0}.", SPMonitoredScope.Current.Id);
							using (IDataReader reader = session.ExecuteCommandDataReader(sqlCommand))
							{
								InvokeAllCallbacks(reader, dal);
							}
							Trace.SendTraceTag(902041u, SqlBatchTrace.Action.ExecuteFinish, "SQL batch has been executed.");
						}
						catch
						{
							Trace.SendTraceTag(4216027u, SqlBatchTrace.Action.Exception, Guid.Empty, ULSTraceLevel.Monitorable, "Batch " + BuildCommandTextForLogging(sqlCommand));
							throw;
						}
					});
					UpdateOutputParameterValues();
				}
				finally
				{
					((IDisposable)instanceForBatch)?.Dispose();
				}
			}

			private static string BuildCommandTextForLogging(SqlCommand sqlCommand)
			{
				StringBuilder stringBuilder = new StringBuilder();
				try
				{
					string commandText = sqlCommand.CommandText;
					stringBuilder.AppendFormat("SqlCommand: '{0}'\r\n   CommandType: {1}", commandText, sqlCommand.CommandType);
					foreach (SqlParameter parameter in sqlCommand.Parameters)
					{
						string text = null;
						bool flag = false;
						if (!(parameter.Value is DBNull))
						{
							switch (parameter.SqlDbType)
							{
							case SqlDbType.BigInt:
							case SqlDbType.Bit:
							case SqlDbType.Char:
							case SqlDbType.DateTime:
							case SqlDbType.Decimal:
							case SqlDbType.Float:
							case SqlDbType.Int:
							case SqlDbType.Money:
							case SqlDbType.NChar:
							case SqlDbType.NText:
							case SqlDbType.NVarChar:
							case SqlDbType.Real:
							case SqlDbType.UniqueIdentifier:
							case SqlDbType.SmallDateTime:
							case SqlDbType.SmallInt:
							case SqlDbType.SmallMoney:
							case SqlDbType.Timestamp:
							case SqlDbType.TinyInt:
							case SqlDbType.VarChar:
								flag = true;
								if (parameter.Value != null)
								{
									text = parameter.Value.ToInvariantString();
								}
								break;
							}
						}
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n   Parameter: '{0}' Type: {1} Direction: {2} ", new object[3]
						{
							parameter.ParameterName,
							(parameter.SqlDbType == SqlDbType.Structured) ? parameter.TypeName : parameter.SqlDbType.ToString(),
							parameter.Direction
						});
						if (parameter.Size != 0)
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Size: {0} ", new object[1] { parameter.Size });
						}
						if (flag)
						{
							if (!string.IsNullOrEmpty(text) && text.Length >= 64)
							{
								text = text.Substring(0, 64) + "...";
							}
							if (!KillSwitch.PiiScrubSqlParameterValuesKillSwitch_IsActivated)
							{
								stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Value: '{0}' ", new object[1] { PIIUtility.FormatForPIIScrub(text) });
							}
							else
							{
								stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Value: '{0}' ", new object[1] { text });
							}
						}
					}
				}
				catch
				{
				}
				return stringBuilder.ToString();
			}
		}

		private SqlBatchTrace _trace;

		private DAL _dal;

		private string _batchName;

		private List<PendingSqlCommandInfo> _pendingCommands = new List<PendingSqlCommandInfo>();

		private List<Action> _callbacks = new List<Action>();

		private List<Action> _secondaryCallbacks;

		public bool IsBatchPending { get; private set; }

		public SqlBatchRequest(DAL dal, string name, SqlBatchTrace trace)
		{
			_trace = trace;
			IsBatchPending = true;
			_dal = dal;
			_batchName = name;
		}

		public void ProcessRequests(bool instrumentBatchRequest = false)
		{
			if (_pendingCommands.Count > 0)
			{
				_trace.SendTraceTag(902023u, SqlBatchTrace.Action.ExecutingBatch, "Execute SQL batch of {0} commands.", _pendingCommands.Count);
				int num = 0;
				int num2 = 1;
				while (num < _pendingCommands.Count)
				{
					string batchName = ((num2 == 1) ? _batchName : (_batchName + " [" + num2 + "]"));
					SqlBatchRequestProcessor sqlBatchRequestProcessor = new SqlBatchRequestProcessor(_trace, batchName, instrumentBatchRequest);
					PendingSqlCommandInfo[] commands = _pendingCommands.Skip(num).ToArray();
					num += sqlBatchRequestProcessor.Initialize(commands);
					sqlBatchRequestProcessor.Execute(_dal);
					num2++;
				}
			}
			else
			{
				_trace.SendTraceTag(902024u, SqlBatchTrace.Action.ExecutingBatch, "SQL batch request contains no pending commands. Closing batch without executing.");
			}
			IsBatchPending = false;
			foreach (Action callback in _callbacks)
			{
				ULS.SendTraceTag(5862048u, ULSCat.msoulscat_PS_Database_SQLBatch, ULSTraceLevel.Verbose, "Calling primary sqlbatch callback");
				callback();
			}
			if (_secondaryCallbacks == null)
			{
				return;
			}
			foreach (Action secondaryCallback in _secondaryCallbacks)
			{
				ULS.SendTraceTag(5862049u, ULSCat.msoulscat_PS_Database_SQLBatch, ULSTraceLevel.Verbose, "Calling secondary sqlbatch callback");
				secondaryCallback();
			}
		}

		public void RequestExecuteNonQuery(SqlCommand command, Action callback = null)
		{
			Guid requestId = PSUtility.NewSequentialUid();
			RequestCommand(requestId, command, delegate
			{
				_trace.SendTraceTag(902020u, SqlBatchTrace.Action.NonQueryResult, requestId, ULSTraceLevel.VerboseEx, "Request was for a non query, no tables will be loaded from reader.");
			});
			if (callback != null)
			{
				_callbacks.Add(callback);
			}
		}

		public T RequestExecuteNonQuery<T>(SqlCommand command, Action<T> callback = null) where T : BatchResultForNonQuery, new()
		{
			T result = new T();
			Guid requestId = PSUtility.NewSequentialUid();
			RequestCommand(requestId, command, delegate
			{
				ref T reference = ref result;
				SqlParameterCollection parameters = command.Parameters;
				reference.SetData(parameters);
			});
			if (callback != null)
			{
				_callbacks.Add(delegate
				{
					callback(result);
				});
			}
			return result;
		}

		public T RequestExecuteDataSet<T>(SqlCommand command, IReadOnlyList<string> tableNames = null, IReadOnlyList<IEnumerable<string>> primaryKeys = null, Action<T> callback = null, DataSet dataSetToFill = null) where T : BatchResultForQuery<DataSet>, new()
		{
			return RequestExecuteDataSetInternal<T, DataSet>(command, tableNames, primaryKeys, callback, dataSetToFill);
		}

		public T RequestExecuteTypedDataSet<T, DS>(SqlCommand command, IReadOnlyList<string> tableNames = null, Action<T> callback = null) where T : BatchResultForQuery<DS>, new() where DS : DataSet, new()
		{
			return RequestExecuteDataSetInternal<T, DS>(command, tableNames, null, callback);
		}

		private T RequestExecuteDataSetInternal<T, DS>(SqlCommand command, IReadOnlyList<string> tableNames = null, IReadOnlyList<IEnumerable<string>> primaryKeys = null, Action<T> callback = null, DataSet dataSetToFill = null) where T : BatchResultForQuery<DS>, new() where DS : DataSet, new()
		{
			if (primaryKeys != null)
			{
				if (dataSetToFill != null)
				{
					throw new ArgumentException("If dataSetToFill is specified, primaryKeys cannot be specified");
				}
				if (typeof(DS) != typeof(DataSet))
				{
					throw new ArgumentException("If a typed dataset is specified, primaryKeys cannot be specified");
				}
			}
			T result = new T();
			Guid requestId = PSUtility.NewSequentialUid();
			RequestCommand(requestId, command, delegate(IDataReader dataReader)
			{
				DS val = ((dataSetToFill == null) ? new DS() : (dataSetToFill as DS));
				bool originalDataSetHadTables = val.Tables.Count > 0;
				val.EnforceConstraints = false;
				int num = 0;
				while (!dataReader.IsClosed)
				{
					DataTable dataSetTableInstance = GetDataSetTableInstance(val, num, originalDataSetHadTables, tableNames, primaryKeys);
					dataSetTableInstance.Load(dataReader);
					num++;
				}
				_trace.SendTraceTag(902021u, SqlBatchTrace.Action.DataSetResult, requestId, "Loaded result dataset ({0}) for SQL query.", DescriptiveStringForDataSet(val));
				ref T reference = ref result;
				DS dataSet = val;
				SqlParameterCollection parameters = command.Parameters;
				reference.SetData(dataSet, parameters);
			});
			if (callback != null)
			{
				_callbacks.Add(delegate
				{
					callback(result);
				});
			}
			return result;
		}

		public void AddSecondaryCallback(Action callback)
		{
			if (_secondaryCallbacks == null)
			{
				_secondaryCallbacks = new List<Action>();
			}
			_secondaryCallbacks.Add(callback);
		}

		private void RequestCommand(Guid requestId, SqlCommand command, Action<IDataReader> commandHandler)
		{
			if (!IsBatchPending)
			{
				throw new SqlBatchClosedException();
			}
			_trace.SendTraceTag(902019u, SqlBatchTrace.Action.AddSqlRequest, requestId, ULSTraceLevel.VerboseEx, "SQL: {0}", command.CommandText);
			_dal.RunInNonTransactionedSession(delegate(IProjectServerSqlSession session)
			{
				SqlCommandSiteIdInjector.InjectSiteIdParameterIfNeeded(command, session, _dal.Context.SiteId);
			});
			PendingSqlCommandInfo item = new PendingSqlCommandInfo(requestId, command, commandHandler);
			lock (_pendingCommands)
			{
				_pendingCommands.Add(item);
			}
		}

		private string DescriptiveStringForDataSet(DataSet set)
		{
			if (set == null)
			{
				return "null";
			}
			return string.Join(",", (from table in set.Tables.OfType<DataTable>()
				select (table == null) ? "null" : string.Format(CultureInfo.InvariantCulture, "{0}[{1} Rows]", new object[2]
				{
					table.TableName,
					table.Rows.Count
				})).ToArray());
		}

		private DataTable GetDataSetTableInstance(DataSet dataSet, int index, bool originalDataSetHadTables, IReadOnlyList<string> tableNames, IReadOnlyList<IEnumerable<string>> primaryKeys)
		{
			if (originalDataSetHadTables)
			{
				if (tableNames == null || tableNames.Count == 0)
				{
					if (index < dataSet.Tables.Count)
					{
						return dataSet.Tables[index];
					}
				}
				else if (index < tableNames.Count && dataSet.Tables.Contains(tableNames[index]))
				{
					return dataSet.Tables[tableNames[index]];
				}
				ULS.SendTraceTag(5862050u, ULSCat.msoulscat_PS_Database_SQLBatch, ULSTraceLevel.Medium, "Failed to find a table in the input dataset - forced to create a new table.  index={0}, tableNames={1}", index, string.Join(",", tableNames));
			}
			DataTable table = new DataTable();
			if (tableNames != null && index < tableNames.Count)
			{
				table.TableName = tableNames[index];
			}
			else
			{
				table.TableName = ((index == 0) ? "Table" : ("Table" + index));
			}
			if (primaryKeys != null && index < primaryKeys.Count)
			{
				table.PrimaryKey = primaryKeys[index].Select((string columnName) => table.Columns[columnName]).ToArray();
			}
			dataSet.Tables.Add(table);
			return table;
		}
	}

	internal class SqlBatchRequestLatency
	{
		public string Name { get; set; }

		public TimeSpan Latency { get; set; }

		public SqlBatchRequestLatency(string name, TimeSpan latency)
		{
			Name = name;
			Latency = latency;
		}
	}

	internal class SubDal
	{
		internal class SqlDbTypeInfo
		{
			private SqlDbType _sqlDbType;

			private int _size;

			private byte _precision;

			private byte _scale;

			private bool _isNullable;

			private string _defaultValueExpr;

			private string _userDefinedDataTypeName;

			public SqlDbType sqlDbType => _sqlDbType;

			public int size => _size;

			public byte precision => _precision;

			public byte scale => _scale;

			public bool isNullable => _isNullable;

			public string defaultValueExpr => _defaultValueExpr;

			public string userDefinedDataTypeName => _userDefinedDataTypeName;

			public SqlDbTypeInfo(SqlDbType sqlDbType, int size, byte precision, byte scale, bool isNullable, string defaultValueExpr, string userDefinedDataTypeName)
			{
				_sqlDbType = sqlDbType;
				_size = size;
				_precision = precision;
				_scale = scale;
				_isNullable = isNullable;
				_defaultValueExpr = defaultValueExpr;
				_userDefinedDataTypeName = userDefinedDataTypeName;
			}
		}

		internal class SqlDbSprocParameterTypeInfo
		{
			private SqlDbType m_sqlDbType;

			private int m_size;

			private byte m_precision;

			private byte m_scale;

			public SqlDbType SqlDbType => m_sqlDbType;

			public int Size => m_size;

			public byte Precision => m_precision;

			public byte Scale => m_scale;

			public int Position { get; private set; }

			public string ParamterName { get; private set; }

			public SqlDbSprocParameterTypeInfo(string parameterName, SqlDbType parameterType, int stringSize, byte precision, byte scale, int position)
			{
				m_sqlDbType = parameterType;
				m_size = stringSize;
				m_precision = precision;
				m_scale = scale;
				Position = position;
				ParamterName = parameterName;
			}
		}

		internal class SqlInMemoryDataCache
		{
			public class SqlCacheKey
			{
				public string Procedure { get; private set; }

				public string Key { get; private set; }

				public SqlCacheKey(string procedureName, string parameters)
				{
					Procedure = procedureName;
					Key = procedureName + parameters;
				}
			}

			public class CachedData
			{
				public enum CachedDataType
				{
					Copied,
					Immutable
				}

				public CachedDataType CacheType { get; private set; }

				public DataSet CachedValue { get; private set; }

				public CachedData(CachedDataType cacheType, DataSet cachedData)
				{
					CacheType = cacheType;
					CachedValue = cachedData;
				}
			}

			private Dictionary<string, CachedData> _sqlResultsCache = new Dictionary<string, CachedData>();

			public static SqlInMemoryDataCache GetInstance()
			{
				return new SqlInMemoryDataCache();
			}

			protected SqlInMemoryDataCache()
			{
			}

			public SqlCacheKey CreateCacheKeyForSqlStoredProcedure(string procedure, params object[] parameters)
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				SPMonitoredScope val = new SPMonitoredScope("SqlInMemoryDataCache : Building Cache Key : " + procedure);
				try
				{
					List<object> graph = new List<object>(parameters);
					using MemoryStream memoryStream = new MemoryStream();
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.Serialize(memoryStream, graph);
					memoryStream.Flush();
					return new SqlCacheKey(procedure, Convert.ToBase64String(memoryStream.GetBuffer()));
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}

			public virtual bool TryGetCachedData(SqlCacheKey cacheKey, out DataSet cachedData)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected O, but got Unknown
				SPMonitoredScope val = new SPMonitoredScope("SqlInMemoryDataCache : GetCachedData : " + cacheKey.Procedure);
				try
				{
					if (_sqlResultsCache.TryGetValue(cacheKey.Key, out var value) && value.CachedValue != null)
					{
						switch (value.CacheType)
						{
						case CachedData.CachedDataType.Copied:
							cachedData = value.CachedValue.Copy();
							ULS.SendTraceTag(1675481u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "SqlInMemoryDataCache : Cache Hit : {0} cached data retrieved and copied.", cacheKey.Procedure);
							return true;
						case CachedData.CachedDataType.Immutable:
							cachedData = value.CachedValue;
							ULS.SendTraceTag(1675482u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "SqlInMemoryDataCache : Cache Hit : {0} cached immutable data retrieved.", cacheKey.Procedure);
							return true;
						default:
							ULS.SendTraceTag(1675483u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "SqlInMemoryDataCache : Cache Error : {0} cached data was of an unknown type {1}, data not retrieved.", cacheKey.Procedure, value.CacheType);
							break;
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				ULS.SendTraceTag(1675484u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "SqlInMemoryDataCache : Cache Miss : {0} cached data not found.", cacheKey.Procedure);
				cachedData = null;
				return false;
			}

			public virtual DataSet CacheImmutableData(SqlCacheKey cacheKey, DataSet data)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected O, but got Unknown
				SPMonitoredScope val = new SPMonitoredScope("SqlInMemoryDataCache : Caching Data : Immutable : " + cacheKey.Procedure);
				try
				{
					_sqlResultsCache[cacheKey.Key] = new CachedData(CachedData.CachedDataType.Immutable, data);
					return data;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}

			public virtual DataSet CacheData(SqlCacheKey cacheKey, DataSet data)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0016: Expected O, but got Unknown
				SPMonitoredScope val = new SPMonitoredScope("SqlInMemoryDataCache : Caching Data : Copied : " + cacheKey.Procedure);
				try
				{
					_sqlResultsCache[cacheKey.Key] = new CachedData(CachedData.CachedDataType.Copied, data);
					return data.Copy();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}

			public void ClearAllCachedData()
			{
				_sqlResultsCache.Clear();
			}
		}

		protected interface IIndexableUdt
		{
			object this[string index] { set; }
		}

		private static class DalStoredProcedure
		{
			public static class ColumnInfo
			{
				public const int COLUMN_NAME = 0;

				public const int DATA_TYPE = 1;

				public const int CHARACTER_MAXIMUM_LENGTH = 2;

				public const int NUMERIC_PRECISION = 3;

				public const int NUMERIC_SCALE = 4;

				public const int IS_NULLABLE = 5;

				public const int COLUMN_DEFAULT = 6;

				public const int DOMAIN_NAME = 7;
			}

			public static class ParameterInfo
			{
				public const int PARAMETER_NAME = 0;

				public const int DATA_TYPE = 1;

				public const int CHARACTER_MAXIMUM_LENGTH = 2;

				public const int NUMERIC_PRECISION = 3;

				public const int NUMERIC_SCALE = 4;

				public const int ORDINAL_POSITION = 5;
			}

			public const string GetColumnMetaDataForTable = "MSP_DAL_GetTableColumnInfo";

			public const string GetSprocParameterMetaDataForSproc = "MSP_DAL_GetSprocParameterInfo";
		}

		private class SqlDbTypeInfoByColumnName : Dictionary<string, SqlDbTypeInfo>
		{
		}

		private class SqlSprocParameterTypeByParameterName : Dictionary<string, SqlDbSprocParameterTypeInfo>
		{
		}

		internal const int DefaultTimeout = -1;

		private const int SqlMetaDataCommandTimeout = 60;

		protected DAL _dal;

		protected DataStoreEnum _store;

		protected SqlInMemoryDataCache _sqlDataCache = SqlInMemoryDataCache.GetInstance();

		private readonly string _deletedDateColumnName = "DELETED_DATE";

		private readonly string _modifiedDateColumnName = "MOD_DATE";

		private readonly string _createdRevCounter = "CREATED_REV_COUNTER";

		private readonly string _modRevCounter = "MOD_REV_COUNTER";

		private readonly string _deletedRevCounter = "DELETED_REV_COUNTER";

		private static CacheItemPolicy ExpirationPolicy = new CacheItemPolicy
		{
			SlidingExpiration = TimeSpan.FromHours(3.0)
		};

		private static Dictionary<string, SqlDbType> _sqlTypeMapping = CreateTypeMapping();

		public string SchemaName => _store.GetSchemaName(_dal);

		private static MemoryCache MetadataCache => PSMemoryCache.Default;

		protected SubDal(DAL dal, DataStoreEnum store)
		{
			_dal = dal;
			_store = store;
			_dal.OnClearAllCachedData += OnClearAllCachedData;
		}

		protected void FillTypedDataSet(DataSet typedDataSet, string[] tables, SqlCommand sqlCommand, bool enforceConstraints, string scopeName = null)
		{
			try
			{
				string commandContext = (string.IsNullOrEmpty(scopeName) ? "FillTypedDataSet" : ("FillTypedDataSet -- " + scopeName));
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance(commandContext, sqlCommand, _store, _dal, string.IsNullOrEmpty(scopeName));
				try
				{
					_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						session.FillTypedDataSet(typedDataSet, tables, sqlCommand, enforceConstraints);
					});
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.CheckConnectionValid(sqlCommand);
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
			finally
			{
				if (sqlCommand != null)
				{
					sqlCommand.Dispose();
				}
			}
		}

		internal void FillTypedDataSet(DataSet typedDataSet, string[] tables, SqlCommand sqlCommand)
		{
			FillTypedDataSet(typedDataSet, tables, sqlCommand, enforceConstraints: true);
		}

		protected void FillTypedDataSet(DataSet typedDataSet, string[] tables, string storedProcedureName, params SqlParameter[] parameters)
		{
			FillTypedDataSet(typedDataSet, tables, storedProcedureName, -1, parameters);
		}

		protected void FillTypedDataSet(DataSet typedDataSet, string[] tables, string storedProcedureName, int timeout, params SqlParameter[] parameters)
		{
			using SqlCommand sqlCommand = CreateStoredProcedureCommand(storedProcedureName, timeout, parameters);
			FillTypedDataSet(typedDataSet, tables, sqlCommand, enforceConstraints: false);
		}

		protected DataSet ExecuteStoredProcedureDataSet(string storedProcedureName, params SqlParameter[] parameters)
		{
			DataSet dataset = null;
			SqlCommand command = null;
			try
			{
				dataset = new DataSet();
				dataset.Locale = CultureInfo.InvariantCulture;
				string schemaQualifedProcedure = SchemaQualifyName(storedProcedureName);
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("ExecuteStoredProcedureDataSet", schemaQualifedProcedure, _store, _dal);
				try
				{
					_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						dataset = session.ExecuteStoredProcedureDataSet(schemaQualifedProcedure, parameters);
					});
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.CheckConnectionValid(command);
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
			return dataset;
		}

		protected IProjectServerDataReader ExecuteStoredProcedureDataReader(string storedProcedureName, params SqlParameter[] parameters)
		{
			return ExecuteStoredProcedureDataReader(storedProcedureName, CommandBehavior.Default, parameters);
		}

		protected IProjectServerDataReader ExecuteStoredProcedureDataReader(string storedProcedureName, CommandBehavior commandBehavior, params SqlParameter[] parameters)
		{
			string storedProcedureName2 = SchemaQualifyName(storedProcedureName);
			using SqlCommand sqlCommand = CreateStoredProcedureCommand(storedProcedureName2, parameters);
			return ExecuteCommandDataReader(sqlCommand, commandBehavior);
		}

		protected int ExecuteStoredProcedureNoResult(string storedProcedureName, params SqlParameter[] parameters)
		{
			int retVal = 0;
			try
			{
				string schemaQualifedProcedure = SchemaQualifyName(storedProcedureName);
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("ExecuteStoredProcedureNoResult", schemaQualifedProcedure, _store, _dal);
				try
				{
					_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						retVal = session.ExecuteStoredProcedureNonQuery(schemaQualifedProcedure, parameters);
					});
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
			return retVal;
		}

		protected object ExecuteStoredProcedureScalar(string storedProcedureName, params SqlParameter[] parameters)
		{
			object retVal = null;
			try
			{
				string schemaQualifedProcedure = SchemaQualifyName(storedProcedureName);
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("ExecuteStoredProcedureScalar", schemaQualifedProcedure, _store, _dal);
				try
				{
					_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						retVal = session.ExecuteStoredProcedureScalar(schemaQualifedProcedure, parameters);
					});
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
			return retVal;
		}

		protected int ExecuteStoredProcedureReturnVal(string storedProcedureName, params SqlParameter[] parameters)
		{
			int num = 0;
			SqlCommand command = null;
			try
			{
				using (command = CreateStoredProcedureCommand(storedProcedureName))
				{
					SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("ExecuteStoredProcedureReturnVal", command, _store, _dal);
					try
					{
						SqlParameter sqlParameter = CreateStoredProcedureParameter("RetVal", DbType.Int32, DbType.Int32, ParameterDirection.ReturnValue);
						if (parameters != null)
						{
							for (int i = parameters.GetLowerBound(0); i <= parameters.GetUpperBound(0); i++)
							{
								SqlParameter sqlParameter2 = parameters[i];
								if (sqlParameter2.Direction != ParameterDirection.ReturnValue)
								{
									command.Parameters.Add(sqlParameter2);
								}
							}
						}
						command.Parameters.Add(sqlParameter);
						_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
						{
							session.ExecuteCommandNonQuery(command);
						});
						return (int)sqlParameter.Value;
					}
					finally
					{
						((IDisposable)instance)?.Dispose();
					}
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.CheckConnectionValid(command);
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
		}

		protected int ExecuteSqlCommandNoResult(SqlCommand sqlCommand)
		{
			int retVal = 0;
			try
			{
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("SQL Command No Result", sqlCommand, _store, _dal);
				try
				{
					_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						retVal = session.ExecuteCommandNonQuery(sqlCommand);
					});
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.CheckConnectionValid(sqlCommand);
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
			return retVal;
		}

		protected object ExecuteCommandScalar(SqlCommand sqlCommand)
		{
			object retVal = null;
			try
			{
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("SQL Command Scalar", sqlCommand, _store, _dal);
				try
				{
					_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						retVal = session.ExecuteCommandScalar(sqlCommand);
					});
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.CheckConnectionValid(sqlCommand);
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
			return retVal;
		}

		protected IProjectServerDataReader ExecuteCommandDataReader(SqlCommand sqlCommand, CommandBehavior commandBehavior = CommandBehavior.Default)
		{
			IProjectServerDataReader dataReader = null;
			try
			{
				_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
				{
					if (dataReader != null)
					{
						dataReader.Dispose();
						dataReader = null;
					}
					dataReader = session.ExecuteCommandDataReader(sqlCommand);
				});
			}
			catch (SqlException sqlEx)
			{
				_dal.CheckConnectionValid(sqlCommand);
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
			catch (Exception ex)
			{
				_dal.Context.Error.AddGeneralErrorTag(82563u, ULSCat.msoulscat_PS_Database, ex.Message, PSErrorID.DatabaseUndefinedError);
				throw;
			}
			return dataReader;
		}

		protected static IEnumerable<SqlDataRecord> IEnumerableToSqlDataRecords(IEnumerable enumerable, SqlMetaData columnMetaData)
		{
			return PSDatabaseUtility.IEnumerableToSqlDataRecords(enumerable, columnMetaData);
		}

		protected static SqlParameter CreateStoredProcedureParameter(string parameterName, object objectValue, SqlDbType dbType, ParameterDirection direction)
		{
			SqlParameter sqlParameter = new SqlParameter(parameterName, (objectValue == null) ? DBNull.Value : objectValue);
			sqlParameter.SqlDbType = dbType;
			sqlParameter.Direction = direction;
			return sqlParameter;
		}

		protected static SqlParameter CreateStoredProcedureParameter(string parameterName, object objectValue, SqlDbType dbType, int parameterSize, ParameterDirection direction)
		{
			SqlParameter sqlParameter = new SqlParameter(parameterName, (objectValue == null) ? DBNull.Value : objectValue);
			sqlParameter.SqlDbType = dbType;
			sqlParameter.Size = parameterSize;
			sqlParameter.Direction = direction;
			return sqlParameter;
		}

		protected static SqlParameter CreateStoredProcedureParameter(string parameterName, SqlDbType dbType, ParameterDirection direction)
		{
			SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
			sqlParameter.Direction = direction;
			return sqlParameter;
		}

		protected static SqlParameter CreateStoredProcedureParameter(string parameterName, SqlDbType dbType, int parameterSize, ParameterDirection direction)
		{
			SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
			sqlParameter.Size = parameterSize;
			sqlParameter.Direction = direction;
			return sqlParameter;
		}

		protected static SqlParameter CreateStoredProcedureParameter(string parameterName, object objectValue, DbType dbType, ParameterDirection direction)
		{
			SqlParameter sqlParameter = new SqlParameter(parameterName, (objectValue == null) ? DBNull.Value : objectValue);
			sqlParameter.DbType = dbType;
			sqlParameter.Direction = direction;
			return sqlParameter;
		}

		internal SqlParameter CreateStoredProcedureTableParameter(string parameterName, IEnumerable<SqlDataRecord> parameterValue, string typeName)
		{
			return PSDatabaseUtility.CreateSqlTableParameter(parameterName, parameterValue, DataStoreEnum.TypeStore.GetSchemaName(_dal) + "." + typeName);
		}

		protected SqlCommand CreateStoredProcedureCommand(string storedProcedureName, params SqlParameter[] parameters)
		{
			return CreateStoredProcedureCommand(storedProcedureName, -1, parameters);
		}

		protected SqlCommand CreateStoredProcedureCommand(string storedProcedureName, int timeout, params SqlParameter[] parameters)
		{
			SqlCommand sqlCommand = new SqlCommand(SchemaQualifyName(storedProcedureName));
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (timeout != -1)
			{
				sqlCommand.CommandTimeout = timeout;
			}
			else
			{
				sqlCommand.CommandTimeout = _dal.Context.SqlCommandTimeout;
			}
			if (parameters != null)
			{
				for (int i = parameters.GetLowerBound(0); i <= parameters.GetUpperBound(0); i++)
				{
					SqlParameter value = parameters[i];
					sqlCommand.Parameters.Add(value);
				}
			}
			return sqlCommand;
		}

		private string SchemaQualifyName(string databaseObject)
		{
			return SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(SchemaName, databaseObject);
		}

		protected SqlCommand CreateSqlCommand(string sqlCommandString, DataStoreEnum store, params SqlParameter[] parameters)
		{
			SqlCommand sqlCommand = new SqlCommand(sqlCommandString);
			sqlCommand.CommandType = CommandType.Text;
			if (parameters != null)
			{
				for (int i = parameters.GetLowerBound(0); i <= parameters.GetUpperBound(0); i++)
				{
					SqlParameter value = parameters[i];
					sqlCommand.Parameters.Add(value);
				}
			}
			return sqlCommand;
		}

		protected SqlCommand CreateSqlCommand(string sqlCommandString, params SqlParameter[] parameters)
		{
			return CreateSqlCommand(sqlCommandString, _store, parameters);
		}

		protected static string GuidArrayToDbStringList(Guid[] guidList)
		{
			StringBuilder stringBuilder = new StringBuilder(37 * (guidList.GetUpperBound(0) - guidList.GetLowerBound(0)));
			for (int i = guidList.GetLowerBound(0); i <= guidList.GetUpperBound(0); i++)
			{
				stringBuilder.Append(guidList[i].ToString(string.Empty, CultureInfo.InvariantCulture));
				if (guidList.GetUpperBound(0) != i)
				{
					stringBuilder.Append(",");
				}
			}
			return stringBuilder.ToString();
		}

		internal DataTable FillDataTable(string sqlSelectText)
		{
			DataTable dataTable = new DataTable();
			using SqlCommand selectCommand = new SqlCommand(sqlSelectText);
			FillDataTable(selectCommand, dataTable);
			return dataTable;
		}

		protected void FillDataTable(SqlCommand selectCommand, DataTable dataTable)
		{
			try
			{
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("SQL Command Fill Data Table", selectCommand, _store, _dal);
				try
				{
					_dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
					{
						session.FillDataTable(selectCommand, dataTable);
					});
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (SqlException sqlEx)
			{
				_dal.CheckConnectionValid(selectCommand);
				_dal.HandleDalSqlException(sqlEx);
				throw;
			}
		}

		internal SqlDataAdapter GenerateDataAdapterForUpdates(TableInfo tableInfo, DataTable dt, bool ignoreNulls, int revisionCounter)
		{
			bool flag = true;
			bool flag2 = true;
			bool useColumnNameParams = true;
			int paramNum = 0;
			bool flag3 = false;
			string physicalTableName = tableInfo.PhysicalTableName;
			if (!tableInfo.HasPerRowRevisionCounters && tableInfo.HasShadowTable && revisionCounter == -1)
			{
				throw new ArgumentOutOfRangeException("revisionCounter", "revisionCounter must be set to a valid value.");
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			SqlCommand sqlCommand = null;
			SqlCommand sqlCommand2 = null;
			SqlCommand sqlCommand3 = null;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			StringBuilder stringBuilder5 = null;
			StringBuilder stringBuilder6 = null;
			if (tableInfo.HasShadowTable && physicalTableName != "MSP_CUSTOM_FIELDS")
			{
				stringBuilder5 = new StringBuilder();
				stringBuilder6 = new StringBuilder();
			}
			sqlCommand2 = new SqlCommand();
			sqlCommand = new SqlCommand();
			sqlCommand3 = new SqlCommand();
			string format = "UPDATE [{0}].{1} SET {2} WHERE {3}";
			string format2 = "DELETE FROM [{0}].{1} WHERE {2}";
			string text;
			string format3;
			string format4;
			if (TableHasSiteId(tableInfo))
			{
				text = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(physicalTableName);
				format3 = "INSERT INTO [{0}].{1} (SiteId, {2}) VALUES (@siteId, {3})";
				format4 = "DELETE FROM [{0}].{1} WHERE {2}; INSERT INTO [{0}].{3} (SiteId, {4}) VALUES (@siteId, {5})";
			}
			else
			{
				text = physicalTableName;
				format3 = "INSERT INTO [{0}].{1} ({2}) VALUES ({3})";
				format4 = "DELETE FROM [{0}].{1} WHERE {2}; INSERT INTO [{0}].{3} ({4}) VALUES ({5})";
			}
			string[] keyColumnNames = tableInfo.KeyColumnNames;
			foreach (string text2 in keyColumnNames)
			{
				if (!TryGetColumnTypeInfo(physicalTableName, text2, out var typeInfo))
				{
					_dal.Context.Error.SendTraceTag(885781u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Failed to find the SQL type for the key columns {0}.", text2);
					string message = string.Format(CultureInfo.InvariantCulture, "Failed to find column '{0}' in the table '{1}' for data store '{2}'. Cannot use column as a key colummn.", new object[3]
					{
						text2,
						physicalTableName,
						_store.ToString()
					});
					throw new DatabaseMetaDataNotFoundException(message);
				}
				string paramName = GetParamName(useColumnNameParams, text2, ref paramNum);
				if (!flag)
				{
					stringBuilder.Append(", ");
					stringBuilder2.Append(", ");
					stringBuilder4.Append(" AND ");
					if (tableInfo.HasShadowTable && physicalTableName != "MSP_CUSTOM_FIELDS")
					{
						stringBuilder5.AppendFormat(", ", text2);
						stringBuilder6.AppendFormat(", ", paramName);
					}
				}
				stringBuilder.AppendFormat("{0}", text2);
				stringBuilder2.AppendFormat("{0}", paramName);
				stringBuilder4.AppendFormat("{0} = {1}", text2, paramName);
				if (tableInfo.HasShadowTable && physicalTableName != "MSP_CUSTOM_FIELDS")
				{
					stringBuilder5.AppendFormat("{0}", text2);
					stringBuilder6.AppendFormat("{0}", paramName);
				}
				flag = false;
				sqlCommand2.Parameters.Add(GetSqlParamForColumn(paramName, typeInfo, text2, DataRowVersion.Current, null));
				sqlCommand.Parameters.Add(GetSqlParamForColumn(paramName, typeInfo, text2, DataRowVersion.Current, null));
				sqlCommand3.Parameters.Add(GetSqlParamForColumn(paramName, typeInfo, text2, DataRowVersion.Original, null));
				if ("PROJ_UID" == text2)
				{
					flag3 = true;
				}
			}
			foreach (DataColumn column in dt.Columns)
			{
				if (!tableInfo.ColumnNames.Contains(column.ColumnName))
				{
					continue;
				}
				string columnName = column.ColumnName;
				if (!TryGetColumnTypeInfo(physicalTableName, columnName, out var typeInfo2))
				{
					_dal.Context.Error.SendTraceTag(885782u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Skipping column {0}, it will not be updated.", columnName);
					continue;
				}
				if (dt.Columns[columnName] == null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The {0} column doesn't exist in the DataTable.", new object[1] { columnName }));
				}
				string paramName = GetParamName(useColumnNameParams, columnName, ref paramNum);
				stringBuilder.AppendFormat(", {0}", columnName);
				if (!typeInfo2.isNullable && !string.IsNullOrEmpty(typeInfo2.defaultValueExpr))
				{
					stringBuilder2.AppendFormat(", CASE WHEN {0} IS NULL THEN {1} ELSE {0} END ", paramName, typeInfo2.defaultValueExpr);
				}
				else
				{
					stringBuilder2.AppendFormat(", {0}", paramName);
				}
				if (flag2)
				{
					if (ignoreNulls)
					{
						stringBuilder3.AppendFormat("{0} = CASE WHEN {1} IS NULL THEN {0} ELSE {1} END", columnName, paramName);
					}
					else if (!typeInfo2.isNullable && !string.IsNullOrEmpty(typeInfo2.defaultValueExpr))
					{
						stringBuilder3.AppendFormat("{0} = CASE WHEN {1} IS NULL THEN {2} ELSE {1} END", columnName, paramName, typeInfo2.defaultValueExpr);
					}
					else
					{
						stringBuilder3.AppendFormat("{0} = {1}", columnName, paramName);
					}
					flag2 = false;
				}
				else if (ignoreNulls)
				{
					if (columnName == "PROJ_INFO_STATUS_DATE")
					{
						stringBuilder3.AppendFormat(", {0} = CASE WHEN {1} IS NULL THEN {0} WHEN {1} <= '" + ValidationConst.MinProjectDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "' THEN NULL ELSE {1} END", columnName, paramName);
					}
					else
					{
						stringBuilder3.AppendFormat(", {0} = CASE WHEN {1} IS NULL THEN {0} ELSE {1} END", columnName, paramName);
					}
				}
				else if (!typeInfo2.isNullable && !string.IsNullOrEmpty(typeInfo2.defaultValueExpr))
				{
					stringBuilder3.AppendFormat(", {0} = CASE WHEN {1} IS NULL THEN {2} ELSE {1} END", columnName, paramName, typeInfo2.defaultValueExpr);
				}
				else
				{
					stringBuilder3.AppendFormat(", {0} = {1}", columnName, paramName);
				}
				sqlCommand2.Parameters.Add(GetSqlParamForColumn(paramName, typeInfo2, columnName, DataRowVersion.Current, null));
				sqlCommand.Parameters.Add(GetSqlParamForColumn(paramName, typeInfo2, columnName, DataRowVersion.Current, null));
				if (tableInfo.HasShadowTable && !flag3 && "PROJ_UID" == columnName)
				{
					stringBuilder5.AppendFormat(", {0}", columnName);
					stringBuilder6.AppendFormat(", {0}", paramName);
					sqlCommand3.Parameters.Add(GetSqlParamForColumn(paramName, typeInfo2, columnName, DataRowVersion.Original, null));
				}
			}
			if (tableInfo.HasShadowTable || tableInfo.HasPerRowRevisionCounters)
			{
				string paramName = GetParamName(useColumnNameParams, _createdRevCounter, ref paramNum);
				stringBuilder.AppendFormat(", {0}", _createdRevCounter);
				stringBuilder2.AppendFormat(", {0}", paramName);
				if (dt.Columns.Contains(_createdRevCounter))
				{
					sqlCommand2.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, _createdRevCounter, _createdRevCounter, DataRowVersion.Current, null));
				}
				else
				{
					sqlCommand2.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, _createdRevCounter, string.Empty, DataRowVersion.Default, revisionCounter));
				}
				paramName = GetParamName(useColumnNameParams, _modRevCounter, ref paramNum);
				stringBuilder3.AppendFormat(", {0} = {1}", _modRevCounter, paramName);
				stringBuilder.AppendFormat(", {0}", _modRevCounter);
				stringBuilder2.AppendFormat(", {0}", paramName);
				if (dt.Columns.Contains(_modRevCounter))
				{
					sqlCommand2.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, _modRevCounter, _modRevCounter, DataRowVersion.Current, null));
					sqlCommand.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, _modRevCounter, _modRevCounter, DataRowVersion.Current, null));
				}
				else
				{
					sqlCommand2.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, _modRevCounter, string.Empty, DataRowVersion.Default, revisionCounter));
					sqlCommand.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, _modRevCounter, string.Empty, DataRowVersion.Default, revisionCounter));
				}
			}
			sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, format3, SchemaName, text, stringBuilder, stringBuilder2);
			sqlCommand2.UpdatedRowSource = UpdateRowSource.None;
			sqlDataAdapter.InsertCommand = sqlCommand2;
			if (tableInfo.HasTimestamps)
			{
				stringBuilder3.AppendFormat(", {0} = getutcdate()", _modifiedDateColumnName);
				stringBuilder.AppendFormat(", {0}", _modifiedDateColumnName);
				stringBuilder2.Append(", getutcdate()");
			}
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, format, SchemaName, text, stringBuilder3, stringBuilder4);
			sqlCommand.UpdatedRowSource = UpdateRowSource.None;
			sqlDataAdapter.UpdateCommand = sqlCommand;
			if (tableInfo.HasShadowTable && physicalTableName != "MSP_CUSTOM_FIELDS")
			{
				string text3 = physicalTableName + "_SHADOW";
				string text4 = (TableHasSiteId(tableInfo) ? PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(text3) : text3);
				string paramName = GetParamName(useColumnNameParams, _deletedRevCounter, ref paramNum);
				stringBuilder5.AppendFormat(", {0}", _deletedRevCounter);
				stringBuilder6.AppendFormat(", {0}", paramName);
				if (dt.Columns.Contains(_modRevCounter))
				{
					sqlCommand3.Parameters.Add(GetSqlParamForColumn(paramName, text3, _deletedRevCounter, _modRevCounter, DataRowVersion.Original, null));
				}
				else
				{
					sqlCommand3.Parameters.Add(GetSqlParamForColumn(paramName, text3, _deletedRevCounter, string.Empty, DataRowVersion.Default, revisionCounter));
				}
				stringBuilder5.AppendFormat(", {0}", _deletedDateColumnName);
				stringBuilder6.AppendFormat(", getutcdate()", paramName);
				if ("MSP_PROJ_CUSTOM_FIELD_VALUES" == physicalTableName || "MSP_ASSN_CUSTOM_FIELD_VALUES" == physicalTableName || "MSP_PROJ_RES_CUSTOM_FIELD_VALUES" == physicalTableName || "MSP_RES_CUSTOM_FIELD_VALUES" == physicalTableName || "MSP_TASK_CUSTOM_FIELD_VALUES" == physicalTableName || "MSP_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES" == physicalTableName)
				{
					string text5 = "MD_PROP_ID";
					paramName = GetParamName(useColumnNameParams, text5, ref paramNum);
					stringBuilder5.AppendFormat(", {0}", text5);
					stringBuilder6.AppendFormat(", {0}", paramName);
					sqlCommand3.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, text5, text5, DataRowVersion.Original, null));
					text5 = "MD_PROP_UID";
					paramName = GetParamName(useColumnNameParams, text5, ref paramNum);
					stringBuilder5.AppendFormat(", {0}", text5);
					stringBuilder6.AppendFormat(", {0}", paramName);
					sqlCommand3.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, text5, text5, DataRowVersion.Original, null));
					if ("MSP_PROJ_CUSTOM_FIELD_VALUES" != physicalTableName)
					{
						text5 = ((!("MSP_ASSN_CUSTOM_FIELD_VALUES" == physicalTableName) && !("MSP_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES" == physicalTableName)) ? ((!("MSP_PROJ_RES_CUSTOM_FIELD_VALUES" == physicalTableName) && !("MSP_RES_CUSTOM_FIELD_VALUES" == physicalTableName)) ? "TASK_UID" : "RES_UID") : "ASSN_UID");
						paramName = GetParamName(useColumnNameParams, text5, ref paramNum);
						stringBuilder5.AppendFormat(", {0}", text5);
						stringBuilder6.AppendFormat(", {0}", paramName);
						sqlCommand3.Parameters.Add(GetSqlParamForColumn(paramName, physicalTableName, text5, text5, DataRowVersion.Original, null));
					}
				}
				sqlCommand3.CommandText = string.Format(CultureInfo.InvariantCulture, format4, SchemaName, text, stringBuilder4, text4, stringBuilder5, stringBuilder6);
			}
			else
			{
				sqlCommand3.CommandText = string.Format(CultureInfo.InvariantCulture, format2, new object[3] { SchemaName, text, stringBuilder4 });
			}
			sqlCommand3.UpdatedRowSource = UpdateRowSource.None;
			sqlDataAdapter.DeleteCommand = sqlCommand3;
			sqlDataAdapter.AcceptChangesDuringUpdate = false;
			sqlCommand2 = null;
			sqlCommand = null;
			sqlCommand3 = null;
			return sqlDataAdapter;
		}

		private bool TableHasSiteId(TableInfo tableInfo)
		{
			SqlDbTypeInfo typeInfo;
			return TryGetColumnTypeInfo(tableInfo.PhysicalTableName, "SiteId", out typeInfo);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTable(TableInfo tableInfo, DataTable updates)
		{
			UpdateDataTable(tableInfo, updates, DataRowState.Added | DataRowState.Deleted | DataRowState.Modified);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTable(TableInfo tableInfo, DataTable updates, int revisionCounter)
		{
			UpdateDataTable(tableInfo, updates, DataRowState.Added | DataRowState.Deleted | DataRowState.Modified, revisionCounter);
		}

		private void HandleUpdateDataTable(SqlDataAdapter sqlDa, DataTable updates, DataRowState operations)
		{
			_dal.Context.Error.SendTraceTag(947481954u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Entering HandleUpdateDataTable for {0}.", updates.TableName);
			try
			{
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("HandleUpdateDataTable " + updates.TableName, sqlDa, _store, _dal);
				try
				{
					if (sqlDa.InsertCommand != null)
					{
						_dal.Context.Error.SendTraceTag(947481955u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "HandleUpdateDataTable: Insert command {0}.", sqlDa.InsertCommand.CommandText);
						if ((DataRowState.Added & operations) != DataRowState.Added)
						{
							SqlCommand insertCommand = sqlDa.InsertCommand;
							sqlDa.InsertCommand = null;
							insertCommand.Dispose();
							_dal.Context.Error.SendTraceTag(947481956u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "HandleUpdateDataTable: Ignoring inserts.");
						}
					}
					if (sqlDa.UpdateCommand != null)
					{
						_dal.Context.Error.SendTraceTag(947481957u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "HandleUpdateDataTable: Update command {0}.", sqlDa.UpdateCommand.CommandText);
						if ((DataRowState.Modified & operations) != DataRowState.Modified)
						{
							SqlCommand updateCommand = sqlDa.UpdateCommand;
							sqlDa.UpdateCommand = null;
							updateCommand.Dispose();
							_dal.Context.Error.SendTraceTag(947481958u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "HandleUpdateDataTable: Ignoring updates.");
						}
					}
					if (sqlDa.DeleteCommand != null)
					{
						_dal.Context.Error.SendTraceTag(947481959u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "HandleUpdateDataTable: Delete command {0}.", sqlDa.DeleteCommand.CommandText);
						if ((DataRowState.Deleted & operations) != DataRowState.Deleted)
						{
							SqlCommand deleteCommand = sqlDa.DeleteCommand;
							sqlDa.DeleteCommand = null;
							deleteCommand.Dispose();
							_dal.Context.Error.SendTraceTag(947481960u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "HandleUpdateDataTable: Ignoring deletes.");
						}
					}
					ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("Update Data Table : " + updates.TableName);
					foreach (DataRow row in updates.Rows)
					{
						switch (row.RowState)
						{
						case DataRowState.Added:
							if (sqlDa.InsertCommand != null)
							{
								AddDataRowToBatch(row, sqlBatchRequest, sqlDa.InsertCommand);
							}
							break;
						case DataRowState.Deleted:
							if (sqlDa.DeleteCommand != null)
							{
								AddDataRowToBatch(row, sqlBatchRequest, sqlDa.DeleteCommand);
							}
							break;
						case DataRowState.Modified:
							if (sqlDa.UpdateCommand != null)
							{
								AddDataRowToBatch(row, sqlBatchRequest, sqlDa.UpdateCommand);
							}
							break;
						}
					}
					sqlBatchRequest.ProcessRequests();
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			catch (DBConcurrencyException ex)
			{
				_dal.CheckConnectionValid(sqlDa);
				_dal.Context.Error.SendTraceTag(925987431u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "DBConcurrency exception for table: {0}. Error was: {1}", updates.TableName, ex.Message);
				_dal.Context.Error.AddRowErrorTag(925987432u, ULSCat.msoulscat_PS_Database, ex.Row, PSErrorID.GeneralDalNoRowsUpdated);
				throw;
			}
			finally
			{
				_dal.Context.Error.SendTraceTag(947481961u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Leaving HandleUpdateDataTable for {0}.", updates.TableName);
			}
		}

		private void AddDataRowToBatch(DataRow row, ISqlBatchRequest batch, SqlCommand sqlCommand)
		{
			SqlCommand sqlCommand2 = new SqlCommand();
			sqlCommand2.CommandText = sqlCommand.CommandText;
			sqlCommand2.CommandType = sqlCommand.CommandType;
			using SqlCommand sqlCommand3 = sqlCommand2;
			sqlCommand3.Parameters.AddRange((from template in sqlCommand.Parameters.OfType<SqlParameter>()
				select CreateSqlParameterFromSqlDataAdapterTemplate(row, template)).ToArray());
			batch.RequestExecuteNonQuery(sqlCommand3);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTableIgnoreNullValues(TableInfo tableInfo, DataTable updates, DataRowState operations, int revisionCounter)
		{
			if (!tableInfo.HasPerRowRevisionCounters && tableInfo.HasShadowTable && revisionCounter == -1)
			{
				throw new ArgumentOutOfRangeException("revisionCounter", "Revision counter must be a valid value.");
			}
			using SqlDataAdapter sqlDa = GenerateDataAdapterForUpdates(tableInfo, updates, ignoreNulls: true, revisionCounter);
			HandleUpdateDataTable(sqlDa, updates, operations);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTableIgnoreNullValues(TableInfo tableInfo, DataTable updates, DataRowState operations)
		{
			UpdateDataTableIgnoreNullValues(tableInfo, updates, operations, -1);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTable(TableInfo tableInfo, DataTable updates, DataRowState operations, int revisionCounter)
		{
			using SqlDataAdapter sqlDa = GenerateDataAdapterForUpdates(tableInfo, updates, ignoreNulls: false, revisionCounter);
			HandleUpdateDataTable(sqlDa, updates, operations);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTable(TableInfo tableInfo, DataTable updates, DataRowState operations)
		{
			UpdateDataTable(tableInfo, updates, operations, -1);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTables(TableInfo[] tableInfos, DataSet updates)
		{
			UpdateDataTables(tableInfos, updates, -1);
		}

		[Obsolete("Bulk updates should be done using a stored procedure and table valued parameters, the DbDepot tableupdate option can be used to provide this functionality.")]
		internal void UpdateDataTables(TableInfo[] tableInfos, DataSet updates, int revisionCounter)
		{
			if (tableInfos.Length == 1)
			{
				UpdateDataTable(tableInfos[0], updates.Tables[tableInfos[0].LogicalTableName], DataRowState.Added | DataRowState.Deleted | DataRowState.Modified);
				return;
			}
			if (updates.HasChanges(DataRowState.Added | DataRowState.Modified))
			{
				for (int i = 0; i < tableInfos.Length; i++)
				{
					DataTable dataTable = updates.Tables[tableInfos[i].LogicalTableName];
					DataTable changes = dataTable.GetChanges(DataRowState.Added | DataRowState.Modified);
					if (changes != null && changes.Rows.Count > 0)
					{
						UpdateDataTable(tableInfos[i], changes, DataRowState.Added | DataRowState.Modified, revisionCounter);
					}
				}
			}
			if (!updates.HasChanges(DataRowState.Deleted))
			{
				return;
			}
			for (int num = tableInfos.Length - 1; num >= 0; num--)
			{
				DataTable dataTable2 = updates.Tables[tableInfos[num].LogicalTableName];
				DataTable changes2 = dataTable2.GetChanges(DataRowState.Deleted);
				if (changes2 != null && changes2.Rows.Count > 0 && !tableInfos[num].DeletesHandledElsewhere)
				{
					UpdateDataTable(tableInfos[num], changes2, DataRowState.Deleted, revisionCounter);
				}
			}
		}

		private static SqlParameter GetSqlParamForColumn(string paramName, SqlDbTypeInfo sqlDbTypeInfo, string sourceColumn, DataRowVersion version, object value)
		{
			if (string.IsNullOrWhiteSpace(paramName))
			{
				throw new ArgumentException("Parameter name cannot be null or whitespace.", paramName);
			}
			if (sqlDbTypeInfo == null)
			{
				throw new ArgumentNullException("sqlDbTypeInfo", "Sql database type information was null, cannot build parameter " + paramName);
			}
			return new SqlParameter(paramName, sqlDbTypeInfo.sqlDbType, sqlDbTypeInfo.size, ParameterDirection.Input, sqlDbTypeInfo.isNullable, sqlDbTypeInfo.precision, sqlDbTypeInfo.scale, sourceColumn, version, value);
		}

		private SqlParameter GetSqlParamForColumn(string paramName, string tableName, string columnName, string sourceColumn, DataRowVersion version, object value)
		{
			if (!TryGetColumnTypeInfo(tableName, columnName, out var typeInfo))
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Failed to find the SQL type information for column {0} cannot build an SQL paramter for the column.", new object[1] { columnName });
				throw new DatabaseMetaDataNotFoundException(message);
			}
			return new SqlParameter(paramName, typeInfo.sqlDbType, typeInfo.size, ParameterDirection.Input, typeInfo.isNullable, typeInfo.precision, typeInfo.scale, sourceColumn, version, value);
		}

		private static string GetParamName(bool useColumnNameParams, string columnName, ref int paramNum)
		{
			if (useColumnNameParams)
			{
				return string.Format(CultureInfo.InvariantCulture, "@{0}", new object[1] { columnName });
			}
			return string.Format(CultureInfo.InvariantCulture, "@P{0}", new object[1] { paramNum++ });
		}

		[Obsolete("Bulk data transfers should be done using a stored procedure and table valued parameters.")]
		internal void TransferDataTableUsingSproc(DataTable sourceDataTable, string storedProcedureName)
		{
			TransferDataTableUsingSproc(sourceDataTable, storedProcedureName, null);
		}

		[Obsolete("Bulk data transfers should be done using a stored procedure and table valued parameters.")]
		internal void TransferDataTableUsingSproc(DataTable sourceDataTable, string storedProcedureName, List<string> excludedColumns)
		{
			Func<DataRow, SqlParameter[]> convertDataRowToParameters = GetRowToParameterConverterForSprocTransfer(excludedColumns: (excludedColumns != null) ? excludedColumns.Distinct().ToSet() : new HashSet<string>(), storedProcedureName: storedProcedureName, columns: sourceDataTable.Columns);
			HandleUpdateUsingSproc(convertDataRowToParameters, storedProcedureName, sourceDataTable);
		}

		private Func<DataRow, SqlParameter[]> GetRowToParameterConverterForSprocTransfer(string storedProcedureName, DataColumnCollection columns, HashSet<string> excludedColumns)
		{
			List<SqlParameter> parameterTemplate = new List<SqlParameter>();
			foreach (DataColumn column in columns)
			{
				string columnName = column.ColumnName;
				SqlDbSprocParameterTypeInfo sprocParameterTypeInfo;
				bool flag = TryGetParameterTypeInfo(storedProcedureName, columnName, out sprocParameterTypeInfo);
				if (excludedColumns.Contains(columnName))
				{
					if (flag)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid call to GenerateDataAdapterForSprocTransfer. The parameter '{0}' present in the stored procedure '{1}' is also present as a column in the source datatable but is marked as excluded.", new object[2] { columnName, storedProcedureName }));
					}
					continue;
				}
				if (sprocParameterTypeInfo == null || !flag)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid call to GenerateDataAdapterForSprocTransfer. The column '{0}' present in the source datatable and not marked for exclusion does not have any parameter in its corresponding stored procedure '{1}'.", new object[2] { columnName, storedProcedureName }));
				}
				parameterTemplate.Add(new SqlParameter
				{
					ParameterName = string.Format(CultureInfo.InvariantCulture, "@{0}", new object[1] { columnName }),
					SqlDbType = sprocParameterTypeInfo.SqlDbType,
					Size = sprocParameterTypeInfo.Size,
					Precision = sprocParameterTypeInfo.Precision,
					Scale = sprocParameterTypeInfo.Scale,
					SourceColumn = columnName
				});
			}
			return (DataRow row) => parameterTemplate.Select((SqlParameter template) => CreateSqlParameterFromSqlDataAdapterTemplate(row, template)).ToArray();
		}

		private SqlParameter CreateSqlParameterFromSqlDataAdapterTemplate(DataRow row, SqlParameter template)
		{
			object value = (string.IsNullOrEmpty(template.SourceColumn) ? template.Value : ((row.RowState != DataRowState.Deleted) ? row[template.SourceColumn] : row[template.SourceColumn, DataRowVersion.Original]));
			SqlParameter sqlParameter = new SqlParameter();
			sqlParameter.ParameterName = template.ParameterName;
			sqlParameter.SqlDbType = template.SqlDbType;
			sqlParameter.Size = template.Size;
			sqlParameter.Precision = template.Precision;
			sqlParameter.Direction = ParameterDirection.Input;
			sqlParameter.Scale = template.Scale;
			sqlParameter.TypeName = template.TypeName;
			sqlParameter.UdtTypeName = template.UdtTypeName;
			sqlParameter.Value = value;
			return sqlParameter;
		}

		private void HandleUpdateUsingSproc(Func<DataRow, SqlParameter[]> convertDataRowToParameters, string storedProcedureName, DataTable sourceDataTable)
		{
			_dal.Context.Error.SendTraceTag(959656566u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Entering HandleUpdateUsingSproc for {0}.", sourceDataTable.TableName);
			try
			{
				string text = SchemaQualifyName(storedProcedureName);
				SPMonitoredScope instance = SqlCommandMonitoredScope.GetInstance("HandleUpdateUsingSproc", text, _store, _dal);
				try
				{
					ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("Handle Update Using Sproc : " + storedProcedureName);
					sourceDataTable.AcceptChanges();
					foreach (DataRow row in sourceDataTable.Rows)
					{
						SqlCommand sqlCommand = new SqlCommand();
						sqlCommand.CommandText = text;
						sqlCommand.CommandType = CommandType.StoredProcedure;
						using SqlCommand sqlCommand2 = sqlCommand;
						sqlCommand2.Parameters.AddRange(convertDataRowToParameters(row));
						sqlBatchRequest.RequestExecuteNonQuery(sqlCommand2);
					}
					sqlBatchRequest.ProcessRequests();
				}
				finally
				{
					((IDisposable)instance)?.Dispose();
				}
			}
			finally
			{
				_dal.Context.Error.SendTraceTag(959656567u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Leaving HandleUpdateUsingSproc for {0}.", sourceDataTable.TableName);
			}
		}

		protected IEnumerable<SqlDataRecord> DataTableToSqlDataRecords(DataTable table, DataRowState rowState, params SqlMetaData[] columns)
		{
			SqlDataRecord record = new SqlDataRecord(columns);
			foreach (DataRow row in from dataRow in table.Rows.OfType<DataRow>()
				where (dataRow.RowState & rowState) != 0
				select dataRow)
			{
				DataRowVersion rowVersion = DataRowVersion.Current;
				if ((row.RowState & DataRowState.Deleted) == DataRowState.Deleted)
				{
					rowVersion = DataRowVersion.Original;
				}
				try
				{
					for (int num = 0; num < columns.Length; num++)
					{
						record.SetValue(num, row[columns[num].Name, rowVersion]);
					}
				}
				catch (ArgumentException)
				{
					string[] array = (from metadata in columns
						select metadata.Name into name
						where !table.Columns.Contains(name)
						orderby name
						select name).ToArray();
					if (array.Length > 0)
					{
						string message = "The DataTable " + table.TableName + " passed into the method is missing the following column(s): " + string.Join(", ", array);
						throw new ArgumentException(message);
					}
					throw;
				}
				yield return record;
			}
		}

		private void OnClearAllCachedData()
		{
			_sqlDataCache.ClearAllCachedData();
		}

		private static Dictionary<string, SqlDbType> CreateTypeMapping()
		{
			Dictionary<string, SqlDbType> dictionary = new Dictionary<string, SqlDbType>();
			string[] names = Enum.GetNames(typeof(SqlDbType));
			SqlDbType[] array = (SqlDbType[])Enum.GetValues(typeof(SqlDbType));
			for (int i = 0; i < names.Length; i++)
			{
				dictionary.Add(names[i].ToUpperInvariant(), array[i]);
			}
			dictionary.Add("NUMERIC", SqlDbType.Decimal);
			dictionary.Add("SQL_VARIANT", SqlDbType.Variant);
			dictionary.Add("TABLE TYPE", SqlDbType.Structured);
			return dictionary;
		}

		internal bool TryGetColumnTypeInfo(string table, string column, out SqlDbTypeInfo typeInfo)
		{
			string tableName = SchemaQualifiedUtilities.ConvertToSqlTableForm(table);
			string text = SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(_store.GetSchemaName(_dal), tableName);
			SchemaQualifiedUtilities.TryParseSchemaAndObjectName(text, out DataStoreEnum schema, out tableName);
			System.Version databaseVersion = DatabaseVersionManager.GetDatabaseVersion(_dal._sqlSession);
			string key = "SubDalSqlMetaData Table " + databaseVersion.ToString() + "_" + text;
			SqlDbTypeInfoByColumnName value = ((MetadataCache.AddOrGetExisting(key, new Lazy<SqlDbTypeInfoByColumnName>(() => LoadSqlTypeInfoForTable(tableName, schema)), ExpirationPolicy) ?? MetadataCache[key]) as Lazy<SqlDbTypeInfoByColumnName>).Value;
			if (value == null || !value.TryGetValue(column, out typeInfo))
			{
				_dal.Context.Error.SendTraceTag(2429895u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Failed to find the SQL type information for column {0} in schema {1}, table {2}, input {3}", column, schema, tableName, table);
				typeInfo = null;
				return false;
			}
			return true;
		}

		private SqlDbTypeInfoByColumnName LoadSqlTypeInfoForTable(string tableName, DataStoreEnum store)
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected O, but got Unknown
			SqlDbTypeInfoByColumnName sqlDbTypeInfoByColumnName = new SqlDbTypeInfoByColumnName();
			if (string.IsNullOrEmpty(tableName))
			{
				return null;
			}
			IProjectServerSqlSession sqlSession = _dal._sqlSession;
			string text = string.Format(CultureInfo.InvariantCulture, "Loading column metadata for table {0} in store {1} for db {2}", new object[3] { tableName, store, sqlSession.ConnectionStringForLogging });
			SPMonitoredScope val = new SPMonitoredScope(text);
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(store.GetSchemaName(sqlSession), "MSP_DAL_GetTableColumnInfo"));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = 60;
				sqlCommand.Parameters.AddWithValue("@TableName", tableName);
				using IProjectServerDataReader projectServerDataReader = sqlSession.ExecuteCommandDataReader(sqlCommand);
				while (projectServerDataReader.Read())
				{
					string key = projectServerDataReader.GetString(0);
					SqlDbType sqlDbType = _sqlTypeMapping[projectServerDataReader.GetString(1).ToUpperInvariant()];
					int size = ((!projectServerDataReader.IsDBNull(2)) ? projectServerDataReader.GetInt32(2) : 0);
					byte precision = (byte)((!projectServerDataReader.IsDBNull(3)) ? projectServerDataReader.GetByte(3) : 0);
					byte scale = (byte)((!projectServerDataReader.IsDBNull(4)) ? ((uint)projectServerDataReader.GetInt32(4)) : 0u);
					bool isNullable = projectServerDataReader.GetString(5) == "YES";
					string defaultValueExpr = string.Empty;
					if (!projectServerDataReader.IsDBNull(6))
					{
						string text2 = projectServerDataReader.GetString(6);
						defaultValueExpr = text2.Substring(1, text2.Length - 2);
					}
					string userDefinedDataTypeName = (projectServerDataReader.IsDBNull(7) ? string.Empty : projectServerDataReader.GetString(7));
					SqlDbTypeInfo value = new SqlDbTypeInfo(sqlDbType, size, precision, scale, isNullable, defaultValueExpr, userDefinedDataTypeName);
					sqlDbTypeInfoByColumnName.Add(key, value);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (!sqlDbTypeInfoByColumnName.Any())
			{
				return null;
			}
			return sqlDbTypeInfoByColumnName;
		}

		internal bool TryGetParameterTypeInfo(string storedProcedure, string parameterName, out SqlDbSprocParameterTypeInfo sprocParameterTypeInfo)
		{
			string text = SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(_store.GetSchemaName(_dal), storedProcedure);
			SchemaQualifiedUtilities.TryParseSchemaAndObjectName(text, out DataStoreEnum schema, out string storedProcedureName);
			System.Version databaseVersion = DatabaseVersionManager.GetDatabaseVersion(_dal._sqlSession);
			string key = "SubDalSqlMetaData Sproc " + databaseVersion.ToString() + "_" + text;
			SqlSprocParameterTypeByParameterName value = ((MetadataCache.AddOrGetExisting(key, new Lazy<SqlSprocParameterTypeByParameterName>(() => QuerySprocParameterTypes(storedProcedureName, schema)), ExpirationPolicy) ?? MetadataCache[key]) as Lazy<SqlSprocParameterTypeByParameterName>).Value;
			if (value == null || !value.TryGetValue(parameterName, out sprocParameterTypeInfo))
			{
				_dal.Context.Error.SendTraceTag(2429896u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Failed to find the SQL type information for parameter {0} in schema {1}, stored procedure {2}, input {3}", parameterName, schema, storedProcedureName, storedProcedure);
				sprocParameterTypeInfo = null;
				return false;
			}
			return true;
		}

		private SqlSprocParameterTypeByParameterName QuerySprocParameterTypes(string storedProcedure, DataStoreEnum store)
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected O, but got Unknown
			SqlSprocParameterTypeByParameterName sqlSprocParameterTypeByParameterName = new SqlSprocParameterTypeByParameterName();
			if (string.IsNullOrEmpty(storedProcedure))
			{
				return null;
			}
			IProjectServerSqlSession sqlSession = _dal._sqlSession;
			string text = string.Format(CultureInfo.InvariantCulture, "Loading paramter type information for stored procedure {0} in store {1} for db {2}", new object[3] { storedProcedure, store, sqlSession.ConnectionStringForLogging });
			SPMonitoredScope val = new SPMonitoredScope(text);
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(store.GetSchemaName(sqlSession), "MSP_DAL_GetSprocParameterInfo"));
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandTimeout = 60;
				sqlCommand.Parameters.AddWithValue("@ProcedureName", storedProcedure);
				using IProjectServerDataReader projectServerDataReader = sqlSession.ExecuteCommandDataReader(sqlCommand);
				while (projectServerDataReader.Read())
				{
					string text2 = projectServerDataReader.GetString(0);
					SqlDbType parameterType = _sqlTypeMapping[projectServerDataReader.GetString(1).ToUpperInvariant()];
					int stringSize = ((!projectServerDataReader.IsDBNull(2)) ? projectServerDataReader.GetInt32(2) : 0);
					byte precision = (byte)((!projectServerDataReader.IsDBNull(3)) ? projectServerDataReader.GetByte(3) : 0);
					byte scale = (byte)((!projectServerDataReader.IsDBNull(4)) ? ((uint)projectServerDataReader.GetInt32(4)) : 0u);
					int @int = projectServerDataReader.GetInt32(5);
					SqlDbSprocParameterTypeInfo value = new SqlDbSprocParameterTypeInfo(text2, parameterType, stringSize, precision, scale, @int);
					sqlSprocParameterTypeByParameterName.Add(text2.TrimStart('@'), value);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (!sqlSprocParameterTypeByParameterName.Any())
			{
				return null;
			}
			return sqlSprocParameterTypeByParameterName;
		}
	}

	public sealed class BuildVersionClassReferenceAttribute : Attribute
	{
		public BuildVersionClassReferenceAttribute(Type buildVersionClass)
		{
		}
	}

	protected const int MaxRetryableTransactionAttempts = 3;

	private const int SQL_ERROR_MAX_SEVERITY_LEVEL_PROGRAMMING_ERROR = 16;

	private const string _baseConfigRegKeyName = "SOFTWARE\\Microsoft\\Office\\16.0\\MS Project\\Server";

	private IProjectServerTransactionedSqlSession _appLockTransactionalSqlSession;

	private Dictionary<string, DateTime> _allAppLocksInCurrentContext = new Dictionary<string, DateTime>();

	private StoreDal _publishedStoreDal;

	private StoreDal _workingStoreDal;

	private StoreDal _versionsStoreDal;

	private ReportingStoreDal _reportingStoreDal;

	private bool _connectionValid = true;

	protected IPlatformContext _context;

	private AuthDal _authDal;

	private SecurityDal _securityDal;

	private MetadataDal _metadataDal;

	private LookupTableDal _lookupTableDal;

	private CustomFieldDal _customFieldDal;

	private ResourceDal _resourceDal;

	private ResourcePlanDal _resourcePlanDal;

	private ProjectDal _projectDal;

	private QueueDal _queueDal;

	private CubeAdminDal _cubeAdminDal;

	private AssignmentDal _assignmentDal;

	private ODataDal _odataDal;

	private IDBQuotaDal _quotaDal;

	private DiagnosticDal _diagnosticDal;

	private EngagementDal _engagementDal;

	private EntityLinkDal _entityLinkDal;

	private TaskPlanLinkDal _taskPlanLinkDal;

	private IProjectServerSqlSession _sqlSession;

	private DalTransaction _transaction;

	private bool _disposed;

	private string _disposedMessage;

	public IPlatformContext Context
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			return _context;
		}
	}

	public DatabaseAccessLevel CurrentDatabaseAccessLevel { get; private set; }

	public bool ConnectionValid
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			return _connectionValid;
		}
	}

	internal StoreDal Working
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_workingStoreDal == null)
			{
				_workingStoreDal = new StoreDal(this, DataStoreEnum.WorkingStore);
			}
			return _workingStoreDal;
		}
	}

	internal StoreDal Operational
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_publishedStoreDal == null)
			{
				_publishedStoreDal = new StoreDal(this, DataStoreEnum.PublishedStore);
			}
			return _publishedStoreDal;
		}
	}

	internal ReportingStoreDal Reporting
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_reportingStoreDal == null)
			{
				_reportingStoreDal = new ReportingStoreDal(this, DataStoreEnum.ReportingStore);
			}
			return _reportingStoreDal;
		}
	}

	internal StoreDal Versions
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_versionsStoreDal == null)
			{
				_versionsStoreDal = new StoreDal(this, DataStoreEnum.VersionsStore);
			}
			return _versionsStoreDal;
		}
	}

	internal AuthDal Auth
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_authDal == null)
			{
				_authDal = new AuthDal(this);
			}
			return _authDal;
		}
	}

	internal SecurityDal Security
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_securityDal == null)
			{
				_securityDal = new SecurityDal(this);
			}
			return _securityDal;
		}
	}

	internal MetadataDal Metadata
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_metadataDal == null)
			{
				_metadataDal = new MetadataDal(this);
			}
			return _metadataDal;
		}
	}

	internal LookupTableDal LookupTable
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_lookupTableDal == null)
			{
				_lookupTableDal = new LookupTableDal(this);
			}
			return _lookupTableDal;
		}
	}

	internal CustomFieldDal CustomField
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_customFieldDal == null)
			{
				_customFieldDal = new CustomFieldDal(this, DataStoreEnum.PublishedStore);
			}
			return _customFieldDal;
		}
	}

	internal ResourceDal Resource
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_resourceDal == null)
			{
				_resourceDal = new ResourceDal(this);
			}
			return _resourceDal;
		}
	}

	internal ResourcePlanDal ResourcePlan
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_resourcePlanDal == null)
			{
				_resourcePlanDal = new ResourcePlanDal(this, DataStoreEnum.WorkingStore);
			}
			return _resourcePlanDal;
		}
	}

	internal AssignmentDal Assignment
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL");
			if (_assignmentDal == null)
			{
				_assignmentDal = new AssignmentDal(this, DataStoreEnum.PublishedStore);
			}
			return _assignmentDal;
		}
	}

	internal ODataDal OData
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_odataDal == null)
			{
				_odataDal = new ODataDal(this, DataStoreEnum.ReportingStore);
			}
			return _odataDal;
		}
	}

	internal ProjectDal Project
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_projectDal == null)
			{
				_projectDal = new ProjectDal(this, DataStoreEnum.WorkingStore);
			}
			return _projectDal;
		}
	}

	internal QueueDal Queue
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_queueDal == null)
			{
				_queueDal = new QueueDal(this);
			}
			return _queueDal;
		}
	}

	internal CubeAdminDal CubeAdmin
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_cubeAdminDal == null)
			{
				_cubeAdminDal = new CubeAdminDal(this, DataStoreEnum.PublishedStore);
			}
			return _cubeAdminDal;
		}
	}

	internal DiagnosticDal Diagnostic
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_diagnosticDal == null)
			{
				_diagnosticDal = new DiagnosticDal(this);
			}
			return _diagnosticDal;
		}
	}

	internal EngagementDal Engagement
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_engagementDal == null)
			{
				_engagementDal = new EngagementDal(this);
			}
			return _engagementDal;
		}
	}

	internal EntityLinkDal EntityLink
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_entityLinkDal == null)
			{
				_entityLinkDal = new EntityLinkDal(this);
			}
			return _entityLinkDal;
		}
	}

	internal TaskPlanLinkDal TaskPlanLink
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_taskPlanLinkDal == null)
			{
				_taskPlanLinkDal = new TaskPlanLinkDal(this);
			}
			return _taskPlanLinkDal;
		}
	}

	internal IDBQuotaDal DBQuota
	{
		[DebuggerStepThrough]
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
			if (_quotaDal == null)
			{
				_quotaDal = new DBQuotaDal(this, _context, DataStoreEnum.PublishedStore);
			}
			return _quotaDal;
		}
	}

	internal event Action OnClearAllCachedData;

	internal IAppLockScope GetAppLockScope()
	{
		if (_appLockTransactionalSqlSession == null)
		{
			_appLockTransactionalSqlSession = GetSqlSession().GetTransactionedSqlSession("PJAppLock " + Convert.ToBase64String(PSUtility.NewSequentialUid().ToByteArray()).TrimEnd('='));
		}
		return new AppLockScope(_appLockTransactionalSqlSession, _allAppLocksInCurrentContext, _context.SiteId);
	}

	internal void ClearAllCachedData()
	{
		if (this.OnClearAllCachedData != null)
		{
			this.OnClearAllCachedData();
		}
	}

	public void AssertNoTransactions()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
		_transaction.AssertNoTransactions();
	}

	public bool IsInTransaction()
	{
		return _transaction.IsInTransaction();
	}

	public void Transact(Action action, Action failAction = null, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
		_transaction.Begin(isolationLevel, _sqlSession);
		try
		{
			action();
			_transaction.Commit();
		}
		catch
		{
			_transaction.Rollback();
			if (failAction != null)
			{
				try
				{
					failAction();
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(5854806u, ULSCat.msoulscat_PS_Database, ex, "Caught an exception while calling the transaction rollback failaction.");
				}
			}
			throw;
		}
	}

	public void BeginTransaction(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
		ULS.SendTraceTag(1905152u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Call made to deprecated method BeginTransaction, all transactioned operations should use the RetryableTransact method.");
		_transaction.Begin(isolationLevel, _sqlSession);
	}

	public void CommitTransaction()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
		_transaction.Commit();
		ULS.SendTraceTag(1905153u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Call made to deprecated method CommitTransaction, all transactioned operations should use the RetryableTransact method.");
	}

	public void AddOnCommitTransactionHandler(Action action)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
		_transaction.AddOnCommitTransactionHandler(action);
	}

	public void RollbackTransaction()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
		_transaction.Rollback();
		ULS.SendTraceTag(1905154u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Call made to deprecated method RollbackTransaction, all transactioned operations should use the RetryableTransact method.");
	}

	public void RetryableTransact(Action retryableAction, Action failAction = null, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "DAL", _disposedMessage);
		for (int i = 0; i < 3; i++)
		{
			_transaction.Begin(isolationLevel, _sqlSession);
			try
			{
				retryableAction();
				_transaction.Commit();
				break;
			}
			catch (Exception ex)
			{
				_transaction.Rollback();
				bool flag = i == 2;
				SqlException ex2 = ex as SqlException;
				if (!flag && ex2 != null && ex2.IsConnectionDroppedError())
				{
					ULS.SendTraceTag(1905155u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Monitorable, "Connection related exception while processing the transaction, operation will be retried. {0}", ex);
					continue;
				}
				if (failAction != null)
				{
					try
					{
						failAction();
					}
					catch (Exception ex3)
					{
						ULS.SendExceptionTag(5854807u, ULSCat.msoulscat_PS_Database, ex3, "Caught an exception while calling the transaction rollback failaction.");
					}
				}
				throw;
			}
		}
	}

	internal virtual ISqlBatchRequest GetSqlBatchRequest(string batchName)
	{
		if (string.IsNullOrWhiteSpace(batchName))
		{
			throw new ArgumentException("batchName must be specified.", "batchName");
		}
		return new SqlBatchRequest(this, batchName, SqlBatchTrace.GetInstance(Context));
	}

	protected void HandleDalSqlException(SqlException sqlEx)
	{
		if (sqlEx.PossiblyDueToStaleConnectionString())
		{
			_context.RefreshSiteAndDBCache();
		}
		if (sqlEx.IsReadOnlyException())
		{
			_context.AddGeneralErrorTag(2365025u, ULSCat.msoulscat_PS_Database, PSErrorID.GeneralDalDatabaseIsReadOnly.ToString(), PSErrorID.GeneralDalDatabaseIsReadOnly);
		}
		else if (sqlEx.IsCommunicationException())
		{
			_context.AddGeneralErrorTag(2365057u, ULSCat.msoulscat_PS_Database, PSErrorID.GeneralDatabaseCommunicationError.ToString(), PSErrorID.GeneralDatabaseCommunicationError);
		}
		else if (sqlEx.IsPrimaryKeyException())
		{
			_context.Error.AddGeneralErrorTag(6927369u, ULSCat.msoulscat_PS_Database, PSErrorID.DatabaseCannotInsertDuplicateKeyError.ToString(), PSErrorID.DatabaseCannotInsertDuplicateKeyError);
		}
		else if (sqlEx.IsForeignKeyConstraintViolation())
		{
			_context.Error.AddGeneralErrorTag(6927370u, ULSCat.msoulscat_PS_Database, PSErrorID.DatabaseForeignKeyViolationError.ToString(), PSErrorID.DatabaseForeignKeyViolationError);
		}
		else if (sqlEx.IsCheckConstraintViolation())
		{
			_context.Error.AddGeneralErrorTag(6927371u, ULSCat.msoulscat_PS_Database, PSErrorID.DatabaseCheckConstraintViolationError.ToString(), PSErrorID.DatabaseCheckConstraintViolationError);
		}
		else if (sqlEx.IsUniqueConstraintViolation())
		{
			_context.Error.AddGeneralErrorTag(6927372u, ULSCat.msoulscat_PS_Database, PSErrorID.DatabaseUniqueConstraintViolationError.ToString(), PSErrorID.DatabaseUniqueConstraintViolationError);
		}
		else if (sqlEx.IsMismatchedDatabaseVersionException())
		{
			_context.Error.AddGeneralErrorTag(7422287u, ULSCat.msoulscat_PS_Database, PSErrorID.DatabaseMismatchedVersion.ToString(), PSErrorID.DatabaseInvalidColumnNameError, DatabaseVersionManager.GetDatabaseVersion(_sqlSession));
		}
		else
		{
			_context.Error.AddGeneralErrorTag(6927373u, ULSCat.msoulscat_PS_Database, PSErrorID.DatabaseUndefinedError.ToString(), PSErrorID.DatabaseUndefinedError);
		}
	}

	protected void CheckConnectionValid(SqlDataAdapter dataAdapter)
	{
		if (dataAdapter != null && _connectionValid)
		{
			CheckConnectionValid(dataAdapter.SelectCommand);
			CheckConnectionValid(dataAdapter.InsertCommand);
			CheckConnectionValid(dataAdapter.UpdateCommand);
			CheckConnectionValid(dataAdapter.DeleteCommand);
		}
	}

	protected void CheckConnectionValid(SqlCommand command)
	{
		if (command != null && _connectionValid)
		{
			CheckConnectionValid(command.Connection);
		}
	}

	protected void CheckConnectionValid(SqlConnection connection)
	{
		if (_connectionValid && connection != null && (connection.State == ConnectionState.Closed || connection.State == ConnectionState.Broken))
		{
			_connectionValid = false;
		}
	}

	public static DAL GetInstanceWithReadWriteAccess(IPlatformContext context)
	{
		return new DAL(context, DatabaseAccessLevel.ReadWrite);
	}

	protected DAL(IPlatformContext context, DatabaseAccessLevel databaseAccessLevel)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_context = context;
		CurrentDatabaseAccessLevel = databaseAccessLevel;
		_transaction = new DalTransaction();
		_sqlSession = GetSqlSession();
	}

	protected virtual IProjectServerSqlSession GetSqlSession()
	{
		ProjectInstance projectInstance = _context.GetProjectInstance();
		if (projectInstance == null)
		{
			if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
			{
				throw new ProjectInstanceNotFoundException(string.Format(CultureInfo.InvariantCulture, "Could not create a new DAL instance because the platform context could not return the current project instance object. (SiteId = {0}, PwaWebId = {1}, Access level = {2})", new object[3]
				{
					_context.Site.ID,
					_context.PWAWebId,
					CurrentDatabaseAccessLevel
				}));
			}
			throw new ProjectInstanceNotFoundException(string.Format(CultureInfo.InvariantCulture, "Could not create a new DAL instance because the platform context could not return the current project instance object. (SiteId = {0}, PwaWebId = {1}, User name = {2}, Access level = {3})", _context.Site.ID, _context.PWAWebId, _context.UserName, CurrentDatabaseAccessLevel));
		}
		return SqlSessionManager.GetSession(projectInstance.ProjectServiceDatabase, _context.Site.ID, CurrentDatabaseAccessLevel, _context.SqlCommandTimeout);
	}

	public static void GetSqlNames(IPlatformContext context, DataStoreEnum store, out string strSqlServerInstanceName, out string strSqlServerName, out string strDatabaseName)
	{
		ProjectInstance projectInstance = context.GetProjectInstance();
		switch (store)
		{
		case DataStoreEnum.WorkingStore:
		case DataStoreEnum.PublishedStore:
		case DataStoreEnum.VersionsStore:
		case DataStoreEnum.ReportingStore:
		{
			SPDatabase sPDatabase = projectInstance.ProjectServiceDatabase.SPDatabase;
			strSqlServerInstanceName = ((SPPersistedObject)sPDatabase.ServiceInstance).Name;
			strSqlServerName = ((SPPersistedObject)sPDatabase.Server).Name;
			strDatabaseName = ((SPPersistedObject)sPDatabase).Name;
			break;
		}
		default:
			throw new ArgumentException("Call to GetSqlNames with illegal store: " + store);
		}
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_transaction != null)
			{
				_transaction.Dispose();
				_transaction = null;
			}
			if (_appLockTransactionalSqlSession != null)
			{
				_appLockTransactionalSqlSession.Dispose();
				_appLockTransactionalSqlSession = null;
			}
		}
		_disposed = true;
		_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
		{
			new StackTrace(),
			Thread.CurrentThread.ManagedThreadId
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal virtual void RunInActiveSession(Action<IProjectServerSqlSession> actionHandler)
	{
		if (_transaction.TryGetSessionForExecute(out var session))
		{
			_context.SendTraceTag(901985u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Running command within a transaction.");
		}
		else
		{
			_context.SendTraceTag(901986u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Running command using non-transactioned Sql session.");
			session = _sqlSession;
		}
		actionHandler(session);
	}

	public void RunInNonTransactionedSession(Action<IProjectServerSqlSession> actionHandler)
	{
		_context.SendTraceTag(3221213u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.VerboseEx, "Running command using non-transactioned Sql session.");
		actionHandler(_sqlSession);
	}
}
