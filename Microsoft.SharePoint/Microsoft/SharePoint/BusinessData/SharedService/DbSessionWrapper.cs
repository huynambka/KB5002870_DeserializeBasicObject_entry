using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003880 RID: 14464
	internal class DbSessionWrapper
	{
		// Token: 0x1700A884 RID: 43140
		// (get) Token: 0x06021718 RID: 136984 RVA: 0x00BA2B22 File Offset: 0x00BA0D22
		// (set) Token: 0x06021719 RID: 136985 RVA: 0x00BA2B2A File Offset: 0x00BA0D2A
		public string DatabaseSchema { get; private set; }

		// Token: 0x1700A885 RID: 43141
		// (get) Token: 0x0602171A RID: 136986 RVA: 0x00BA2B33 File Offset: 0x00BA0D33
		// (set) Token: 0x0602171B RID: 136987 RVA: 0x00BA2B3B File Offset: 0x00BA0D3B
		public Guid PartitionId { get; internal set; }

		// Token: 0x1700A886 RID: 43142
		// (get) Token: 0x0602171C RID: 136988 RVA: 0x00BA2B44 File Offset: 0x00BA0D44
		// (set) Token: 0x0602171D RID: 136989 RVA: 0x00BA2B4C File Offset: 0x00BA0D4C
		public BdcServiceDatabase ServiceDatabase { get; internal set; }

		// Token: 0x0602171E RID: 136990 RVA: 0x00BA2B55 File Offset: 0x00BA0D55
		public DbSessionWrapper(SqlSession sqlSession, int retries, BdcServiceApplication serviceApp)
			: this(sqlSession, retries, serviceApp, DbSessionWrapper.BdcServiceDatabaseSchema)
		{
		}

		// Token: 0x0602171F RID: 136991 RVA: 0x00BA2B65 File Offset: 0x00BA0D65
		public DbSessionWrapper(SqlSession sqlSession, int retries, BdcServiceApplication serviceApp, string dbSchema)
		{
			this.sqlSession = sqlSession;
			this.retryAttempts = retries;
			if (serviceApp != null)
			{
				this.serviceApplicationId = serviceApp.Id;
			}
			this.DatabaseSchema = dbSchema;
		}

		// Token: 0x1700A887 RID: 43143
		// (get) Token: 0x06021720 RID: 136992 RVA: 0x00BA2B98 File Offset: 0x00BA0D98
		public BdcServiceApplication ServiceApplication
		{
			get
			{
				if (this.serviceApplicationId == Guid.Empty)
				{
					return null;
				}
				BdcServiceApplication bdcServiceApplication = (BdcServiceApplication)SPFarm.LocalOrThrow.GetObject(this.serviceApplicationId);
				bdcServiceApplication.Uncache();
				return (BdcServiceApplication)SPFarm.LocalOrThrow.GetObject(this.serviceApplicationId);
			}
		}

		// Token: 0x06021721 RID: 136993 RVA: 0x00BA2BEC File Offset: 0x00BA0DEC
		public IDataReader ExecuteReader(IDbCommand command)
		{
			int num = this.retryAttempts;
			int num2 = 3;
			IDataReader dataReader2;
			try
			{
				IL_0009:
				ULS.SendTraceTag(1717728817U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.VerboseEx, "Bdc Entering: " + command.CommandText);
				IDataReader dataReader = null;
				using (new SPMonitoredScope("Bdc ExecuteReader: " + command.CommandText, 10000U, new ISPScopedPerformanceMonitor[0]))
				{
					dataReader = this.sqlSession.ExecuteReader((SqlCommand)command, CommandBehavior.CloseConnection);
				}
				ULS.SendTraceTag(1717728818U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Bdc Completed: " + command.CommandText);
				dataReader2 = dataReader;
			}
			catch (SqlException ex)
			{
				if (num2 > 0 && DbSessionWrapper.IsDeadlock(ex))
				{
					ULS.SendTraceTag(1702115633U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} deadlocked. {1} more deadlock retries allowed (out of {2}).", new object[] { command.CommandText, num2, 3 });
					this.WaitForDeadlockResolution();
					num2--;
				}
				else
				{
					if (num <= 0 || !DbSessionWrapper.ShouldRetry(ex))
					{
						if (num > 0)
						{
							ULS.SendTraceTag(3728151U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} was unable to connect. Unretryable exception with errorNumber: {1}.", new object[] { command.CommandText, ex.Number });
						}
						this.LogConnectionStringIfNecessary(ex);
						ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceSqlException, null, new object[] { ex.Server, ex.Message });
						throw;
					}
					ULS.SendTraceTag(1702115634U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} was unable to connect. {1} more connection retries allowed (out of {2}).", new object[] { command.CommandText, num, this.retryAttempts });
					num--;
				}
				goto IL_0009;
			}
			return dataReader2;
		}

		// Token: 0x06021722 RID: 136994 RVA: 0x00BA2DF4 File Offset: 0x00BA0FF4
		public void ExecuteNonQuery(IDbCommand command)
		{
			int num = this.retryAttempts;
			int num2 = 3;
			try
			{
				IL_0009:
				ULS.SendTraceTag(1717728819U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Bdc Entering: " + command.CommandText);
				using (new SPMonitoredScope("Bdc ExecuteNonQuery: " + command.CommandText, 10000U, new ISPScopedPerformanceMonitor[0]))
				{
					this.sqlSession.ExecuteNonQuery((SqlCommand)command);
				}
				ULS.SendTraceTag(1717728820U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Bdc Completed: " + command.CommandText);
			}
			catch (SqlException ex)
			{
				if (num2 > 0 && DbSessionWrapper.IsDeadlock(ex))
				{
					ULS.SendTraceTag(1702115635U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} deadlocked. {1} more deadlock retries allowed (out of {2}).", new object[] { command.CommandText, num2, 3 });
					this.WaitForDeadlockResolution();
					num2--;
				}
				else
				{
					if (num <= 0 || !DbSessionWrapper.ShouldRetry(ex))
					{
						this.LogConnectionStringIfNecessary(ex);
						ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcServiceSqlException, null, new object[] { ex.Server, ex.Message });
						throw;
					}
					ULS.SendTraceTag(1702115636U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Operation {0} was unable to connect. {1} more connection retries allowed (out of {2}).", new object[] { command.CommandText, num, this.retryAttempts });
					num--;
				}
				goto IL_0009;
			}
		}

		// Token: 0x06021723 RID: 136995 RVA: 0x00BA2F98 File Offset: 0x00BA1198
		private static bool ShouldRetry(SqlException e)
		{
			int number = e.Number;
			return number == -2 || number == 53 || number == 1205 || number == 4060 || number == 233 || number == 10052 || number == 10054 || number == 10060 || number == 10061;
		}

		// Token: 0x06021724 RID: 136996 RVA: 0x00BA2FF1 File Offset: 0x00BA11F1
		private static bool IsDeadlock(SqlException e)
		{
			return e.Number == 1205;
		}

		// Token: 0x06021725 RID: 136997 RVA: 0x00BA3000 File Offset: 0x00BA1200
		private void WaitForDeadlockResolution()
		{
			Thread.Sleep(5000);
		}

		// Token: 0x06021726 RID: 136998 RVA: 0x00BA300C File Offset: 0x00BA120C
		private void LogConnectionStringIfNecessary(Exception e)
		{
			if (this.ServiceApplication == null)
			{
				ULS.SendTraceTag(6132704U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "No service application associated for exceoption {0}", new object[] { e });
				return;
			}
			BdcServiceDatabase serviceDatabase = this.ServiceDatabase;
			if (serviceDatabase != null && serviceDatabase.FailoverServer == null)
			{
				ULS.SendTraceTag(4333825U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failover partener is absent in connection string : {0}. BDC Service sql exception is: {1}.", new object[] { serviceDatabase.DatabaseConnectionString, e });
			}
		}

		// Token: 0x0401B022 RID: 110626
		private const int deadlockRetryAttempts = 3;

		// Token: 0x0401B023 RID: 110627
		private SqlSession sqlSession;

		// Token: 0x0401B024 RID: 110628
		private readonly int retryAttempts;

		// Token: 0x0401B025 RID: 110629
		private readonly Guid serviceApplicationId;

		// Token: 0x0401B026 RID: 110630
		private static string BdcServiceDatabaseSchema = string.Empty;
	}
}
