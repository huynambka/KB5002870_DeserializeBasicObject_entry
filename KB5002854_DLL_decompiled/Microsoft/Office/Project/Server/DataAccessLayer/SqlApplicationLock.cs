using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SqlApplicationLock
{
	private DAL dal;

	private string resourceName;

	private SqlApplicationLockMode lockMode;

	public SqlApplicationLock(DAL dal, string resourceName, SqlApplicationLockMode lockMode)
	{
		if (dal == null)
		{
			throw new ArgumentNullException("dal");
		}
		if (string.IsNullOrEmpty(resourceName))
		{
			throw new ArgumentNullException("resourceName");
		}
		this.resourceName = resourceName;
		this.lockMode = lockMode;
		this.dal = dal;
	}

	public int Acquire()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (!dal.IsInTransaction())
		{
			throw new InvalidOperationException("can't acquire a transaction scoped application lock because there is no current transaction");
		}
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Acquiring app lock {0} {1}", new object[2] { lockMode, resourceName }), (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SqlParameter sqlParameter = new SqlParameter("@Resource", resourceName);
			SqlParameter sqlParameter2 = new SqlParameter("@LockMode", lockMode.ToString());
			SqlParameter sqlParameter3 = new SqlParameter("@LockOwner", "Transaction");
			SqlParameter sqlParameter4 = new SqlParameter("@LockTimeout", 90000);
			int num = 0;
			int num2 = 5;
			for (int i = 0; i < num2; i++)
			{
				num = ExecuteStoredProcedureWithReturnValue("sp_getapplock", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4);
				if (num != -1)
				{
					break;
				}
				if (i < num2 - 1)
				{
					dal.Context.Error.SendTraceTag(20231265u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Timeout while running sp_getapplock - retrying");
				}
				else
				{
					dal.Context.Error.SendTraceTag(20231266u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Timeout while running sp_getapplock - out of retries, returning timeout result");
				}
			}
			return num;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void AcquireOrThrow()
	{
		int num = Acquire();
		if (num != 0 && num != 1)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Failed to acquire application lock. [LockName={0}][LockMode={1}][Result={2}]", new object[3] { resourceName, lockMode, num });
			dal.Context.Error.SendTraceTag(6906695u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, text);
			throw new SqlApplicationLockFailureException(text);
		}
	}

	public int Release()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		if (!dal.IsInTransaction())
		{
			throw new InvalidOperationException("can't release a transaction scoped application lock because there is no current transaction");
		}
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Releasing app lock {0} {1}", new object[2] { lockMode, resourceName }), (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SqlParameter sqlParameter = new SqlParameter("@Resource", resourceName);
			return ExecuteStoredProcedureWithReturnValue("sp_releaseapplock", sqlParameter);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void ReleaseOrThrow()
	{
		int num = Release();
		if (num != 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Failed to release application lock. [LockName={0}][LockMode={1}][Result={2}]", new object[3] { resourceName, lockMode, num });
			dal.Context.Error.SendTraceTag(6906696u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Unexpected, text);
			throw new SqlApplicationLockFailureException(text);
		}
	}

	private int ExecuteStoredProcedureWithReturnValue(string storedProcedureName, params SqlParameter[] resourceParams)
	{
		SqlParameter sqlParameter = new SqlParameter("@RetVal", DbType.Int32);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		SqlParameter[] finalParameters = new SqlParameter[resourceParams.Length + 1];
		resourceParams.CopyTo(finalParameters, 0);
		finalParameters[finalParameters.Length - 1] = sqlParameter;
		dal.RunInActiveSession(delegate(IProjectServerSqlSession session)
		{
			session.ExecuteStoredProcedureNonQuery(storedProcedureName, finalParameters);
		});
		return (int)sqlParameter.Value;
	}
}
