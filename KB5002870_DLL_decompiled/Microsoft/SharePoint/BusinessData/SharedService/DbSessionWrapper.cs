using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class DbSessionWrapper
{
	private const int deadlockRetryAttempts = 3;

	private SqlSession sqlSession;

	private readonly int retryAttempts;

	private readonly Guid serviceApplicationId;

	private static string BdcServiceDatabaseSchema = string.Empty;

	public string DatabaseSchema { get; private set; }

	public Guid PartitionId { get; internal set; }

	public BdcServiceDatabase ServiceDatabase { get; internal set; }

	public BdcServiceApplication ServiceApplication
	{
		get
		{
			if (serviceApplicationId == Guid.Empty)
			{
				return null;
			}
			BdcServiceApplication bdcServiceApplication = (BdcServiceApplication)SPFarm.LocalOrThrow.GetObject(serviceApplicationId);
			bdcServiceApplication.Uncache();
			return (BdcServiceApplication)SPFarm.LocalOrThrow.GetObject(serviceApplicationId);
		}
	}

	public DbSessionWrapper(SqlSession sqlSession, int retries, BdcServiceApplication serviceApp)
		: this(sqlSession, retries, serviceApp, BdcServiceDatabaseSchema)
	{
	}

	public DbSessionWrapper(SqlSession sqlSession, int retries, BdcServiceApplication serviceApp, string dbSchema)
	{
		this.sqlSession = sqlSession;
		retryAttempts = retries;
		if (serviceApp != null)
		{
			serviceApplicationId = serviceApp.Id;
		}
		DatabaseSchema = dbSchema;
	}

	public IDataReader ExecuteReader(IDbCommand command)
	{
		int num = retryAttempts;
		int num2 = 3;
		while (true)
		{
			try
			{
				ULS.SendTraceTag(1717728817u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.VerboseEx, "Bdc Entering: " + command.CommandText);
				IDataReader result = null;
				using (new SPMonitoredScope("Bdc ExecuteReader: " + command.CommandText, 10000u))
				{
					result = sqlSession.ExecuteReader((SqlCommand)command, CommandBehavior.CloseConnection);
				}
				ULS.SendTraceTag(1717728818u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Bdc Completed: " + command.CommandText);
				return result;
			}
			catch (SqlException ex)
			{
				if (num2 > 0 && IsDeadlock(ex))
				{
					ULS.SendTraceTag(1702115633u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} deadlocked. {1} more deadlock retries allowed (out of {2}).", command.CommandText, num2, 3);
					WaitForDeadlockResolution();
					num2--;
					continue;
				}
				if (num > 0 && ShouldRetry(ex))
				{
					ULS.SendTraceTag(1702115634u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} was unable to connect. {1} more connection retries allowed (out of {2}).", command.CommandText, num, retryAttempts);
					num--;
					continue;
				}
				if (num > 0)
				{
					ULS.SendTraceTag(3728151u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} was unable to connect. Unretryable exception with errorNumber: {1}.", command.CommandText, ex.Number);
				}
				LogConnectionStringIfNecessary(ex);
				ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceSqlException, null, ex.Server, ex.Message);
				throw;
			}
		}
	}

	public void ExecuteNonQuery(IDbCommand command)
	{
		int num = retryAttempts;
		int num2 = 3;
		while (true)
		{
			try
			{
				ULS.SendTraceTag(1717728819u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Bdc Entering: " + command.CommandText);
				using (new SPMonitoredScope("Bdc ExecuteNonQuery: " + command.CommandText, 10000u))
				{
					sqlSession.ExecuteNonQuery((SqlCommand)command);
				}
				ULS.SendTraceTag(1717728820u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Bdc Completed: " + command.CommandText);
				break;
			}
			catch (SqlException ex)
			{
				if (num2 > 0 && IsDeadlock(ex))
				{
					ULS.SendTraceTag(1702115635u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} deadlocked. {1} more deadlock retries allowed (out of {2}).", command.CommandText, num2, 3);
					WaitForDeadlockResolution();
					num2--;
					continue;
				}
				if (num > 0 && ShouldRetry(ex))
				{
					ULS.SendTraceTag(1702115636u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} was unable to connect. {1} more connection retries allowed (out of {2}).", command.CommandText, num, retryAttempts);
					num--;
					continue;
				}
				LogConnectionStringIfNecessary(ex);
				ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceSqlException, null, ex.Server, ex.Message);
				throw;
			}
		}
	}

	private static bool ShouldRetry(SqlException e)
	{
		int number = e.Number;
		if (number == -2 || number == 53 || number == 1205 || number == 4060 || number == 233 || number == 10052 || number == 10054 || number == 10060 || number == 10061)
		{
			return true;
		}
		return false;
	}

	private static bool IsDeadlock(SqlException e)
	{
		return e.Number == 1205;
	}

	private void WaitForDeadlockResolution()
	{
		Thread.Sleep(5000);
	}

	private void LogConnectionStringIfNecessary(Exception e)
	{
		if (ServiceApplication == null)
		{
			ULS.SendTraceTag(6132704u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "No service application associated for exceoption {0}", e);
			return;
		}
		BdcServiceDatabase serviceDatabase = ServiceDatabase;
		if (serviceDatabase != null && serviceDatabase.FailoverServer == null)
		{
			ULS.SendTraceTag(4333825u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failover partener is absent in connection string : {0}. BDC Service sql exception is: {1}.", serviceDatabase.DatabaseConnectionString, e);
		}
	}
}
