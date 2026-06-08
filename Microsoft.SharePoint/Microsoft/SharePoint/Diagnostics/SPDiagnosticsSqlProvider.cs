using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019C4 RID: 6596
	[Guid("06B10257-9F4B-43b9-84B8-1EC26320EECD")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPDiagnosticsSqlProvider : SPDiagnosticsProvider
	{
		// Token: 0x1700526D RID: 21101
		// (get) Token: 0x060109FD RID: 68093
		protected abstract string Query { get; }

		// Token: 0x1700526E RID: 21102
		// (get) Token: 0x060109FE RID: 68094 RVA: 0x00660410 File Offset: 0x0065E610
		private int? LastExecutionTimeIndex
		{
			get
			{
				if (this.m_LastExecutionTimeIndex == null)
				{
					int num = 0;
					foreach (SPColumnDefinition spcolumnDefinition in this.Columns)
					{
						if (spcolumnDefinition.Name.Equals("Last_Execution_Time", StringComparison.OrdinalIgnoreCase))
						{
							this.m_LastExecutionTimeIndex = new int?(num);
							break;
						}
						num++;
					}
					if (this.m_LastExecutionTimeIndex == null)
					{
						this.m_LastExecutionTimeIndex = new int?(-2);
					}
				}
				return this.m_LastExecutionTimeIndex;
			}
		}

		// Token: 0x1700526F RID: 21103
		// (get) Token: 0x060109FF RID: 68095 RVA: 0x006604AC File Offset: 0x0065E6AC
		public virtual bool RunOnLocalSQL
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005270 RID: 21104
		// (get) Token: 0x06010A00 RID: 68096 RVA: 0x006604AF File Offset: 0x0065E6AF
		public virtual bool RunOnAzureSql
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005271 RID: 21105
		// (get) Token: 0x06010A01 RID: 68097 RVA: 0x006604B2 File Offset: 0x0065E6B2
		public virtual bool PerDatabaseInstanceAzureSql
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005272 RID: 21106
		// (get) Token: 0x06010A02 RID: 68098 RVA: 0x006604B5 File Offset: 0x0065E6B5
		public virtual bool PerDatabaseInstanceLocalSql
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06010A03 RID: 68099 RVA: 0x006604B8 File Offset: 0x0065E6B8
		protected SPDiagnosticsSqlProvider()
		{
		}

		// Token: 0x06010A04 RID: 68100 RVA: 0x006604CC File Offset: 0x0065E6CC
		protected SPDiagnosticsSqlProvider(string displayTitle, string name, string schedule, SPService service)
			: base(displayTitle, name, schedule, service, SPJobLockType.Job)
		{
		}

		// Token: 0x06010A05 RID: 68101 RVA: 0x006604E8 File Offset: 0x0065E6E8
		public override void Sync()
		{
			foreach (SPServiceInstance spserviceInstance in base.Farm.Services.GetValue<SPDatabaseService>().Instances)
			{
				SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserviceInstance;
				if (this.EnabledForSqlType(spdatabaseServiceInstance.Server.IsSqlAzure))
				{
					if (this.PerDatabaseInstance(spdatabaseServiceInstance.Server.IsSqlAzure))
					{
						ULS.SendTraceTag(942963043U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "SPDiagnosticsSqlProvider: Sync() for sql instance {0}", new object[] { spdatabaseServiceInstance.NormalizedDataSource });
						try
						{
							this.CollectData(spdatabaseServiceInstance.GetMasterSession(true), spdatabaseServiceInstance.NormalizedDataSource);
							continue;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(942963046U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "SPDiagnosticsSqlProvider: Sync() failed. {0}", new object[] { ex.Message });
							continue;
						}
					}
					ULS.SendTraceTag(3540934U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "SPDiagnosticsSqlProvider: Sync() per database for sql instance {0}", new object[] { spdatabaseServiceInstance.NormalizedDataSource });
					foreach (SPDatabase spdatabase in spdatabaseServiceInstance.Databases)
					{
						try
						{
							this.CollectData(spdatabase.SqlSession, spdatabaseServiceInstance.NormalizedDataSource + ":" + spdatabase.Name);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(3540935U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "SPDiagnosticsSqlProvider: Sync() failed {0} for database {1}", new object[] { ex2.Message, spdatabase });
						}
					}
				}
			}
		}

		// Token: 0x06010A06 RID: 68102 RVA: 0x006606F0 File Offset: 0x0065E8F0
		protected override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06010A07 RID: 68103 RVA: 0x006606F8 File Offset: 0x0065E8F8
		private void CollectData(SqlSession session, string serverName)
		{
			using (SPBulkUsageDBProcessor spbulkUsageDBProcessor = new SPBulkUsageDBProcessor(this.TableName, base.SqlSession))
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetQuery(SPDiagnosticsSqlProvider.s_LastExecutionTimeUTCConversionQueryPrefix);
					spsqlCommand.AppendQuery(this.Query);
					spsqlCommand.Parameters.AddWithValue("@LastExecutionTimeUTC", base.GetLastSyncUtc(serverName));
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.HasRows)
						{
							DateTime dateTime = DateTime.UtcNow;
							object[] array = new object[this.Columns.Count];
							while (sqlDataReader.Read())
							{
								for (int i = 0; i < sqlDataReader.FieldCount; i++)
								{
									if (i == this.LastExecutionTimeIndex)
									{
										dateTime = sqlDataReader.GetDateTime(i);
									}
									else
									{
										array[i] = sqlDataReader.GetValue(i);
									}
								}
								spbulkUsageDBProcessor.WriteToCache(dateTime, this.Columns, serverName, array);
							}
						}
					}
				}
				spbulkUsageDBProcessor.SubmitCacheDataToDatabase();
			}
		}

		// Token: 0x06010A08 RID: 68104 RVA: 0x00660840 File Offset: 0x0065EA40
		private bool PerDatabaseInstance(bool IsSqlAzure)
		{
			if (!IsSqlAzure)
			{
				return this.PerDatabaseInstanceLocalSql;
			}
			return this.PerDatabaseInstanceAzureSql;
		}

		// Token: 0x06010A09 RID: 68105 RVA: 0x00660852 File Offset: 0x0065EA52
		private bool EnabledForSqlType(bool IsSqlAzure)
		{
			if (!IsSqlAzure)
			{
				return this.RunOnLocalSQL;
			}
			return this.RunOnAzureSql;
		}

		// Token: 0x0400AA5B RID: 43611
		private int? m_LastExecutionTimeIndex = new int?(-1);

		// Token: 0x0400AA5C RID: 43612
		private static string s_LastExecutionTimeUTCConversionQueryPrefix = "            \r\nDECLARE @LastExecutionTime datetime;\r\nSET @LastExecutionTime = \r\n\tDATEADD(HOUR, DATEDIFF(HOUR, GetUTCDate(), GetDate()), @LastExecutionTimeUTC);\r\n";
	}
}
