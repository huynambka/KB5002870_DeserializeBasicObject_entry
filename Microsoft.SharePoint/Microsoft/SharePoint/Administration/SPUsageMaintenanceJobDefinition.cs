using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C1B RID: 3099
	[Guid("C2498847-2E2C-4F58-A4E2-6406E2B08A03")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageMaintenanceJobDefinition : SPJobDefinition
	{
		// Token: 0x170027BF RID: 10175
		// (get) Token: 0x06008594 RID: 34196 RVA: 0x003B8999 File Offset: 0x003B6B99
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPUsageMaintenanceJobDefinitionTitle", new object[0]);
			}
		}

		// Token: 0x170027C0 RID: 10176
		// (get) Token: 0x06008595 RID: 34197 RVA: 0x003B89AB File Offset: 0x003B6BAB
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUsageMaintenanceJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170027C1 RID: 10177
		// (get) Token: 0x06008596 RID: 34198 RVA: 0x003B89BD File Offset: 0x003B6BBD
		public static string DefaultJobName
		{
			get
			{
				return "job-usage-data-maintenance";
			}
		}

		// Token: 0x06008597 RID: 34199 RVA: 0x003B89C4 File Offset: 0x003B6BC4
		public SPUsageMaintenanceJobDefinition()
		{
		}

		// Token: 0x06008598 RID: 34200 RVA: 0x003B89CC File Offset: 0x003B6BCC
		public SPUsageMaintenanceJobDefinition(SPUsageService service)
			: base(SPUsageMaintenanceJobDefinition.DefaultJobName, service, null, SPJobLockType.Job)
		{
			SPHourlySchedule sphourlySchedule = new SPHourlySchedule();
			base.Schedule = sphourlySchedule;
		}

		// Token: 0x06008599 RID: 34201 RVA: 0x003B89F4 File Offset: 0x003B6BF4
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(6320158U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage service data maintenance job.");
			this.RolloverPartitions();
			SPUsageProvider.EnsureUsageProviders();
			SPDiagnosticsProvider.EnsureDiagnosticsProviders();
			SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
			if (local != null)
			{
				local.EnsureAppPoolPermissions();
			}
			ULS.SendTraceTag(6320159U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service data maintenance job.");
		}

		// Token: 0x0600859A RID: 34202 RVA: 0x003B8A54 File Offset: 0x003B6C54
		private void RolloverPartitions()
		{
			int num = 3;
			DateTime utcNow = DateTime.UtcNow;
			SPUsageService local = SPUsageService.Local;
			if (local != null)
			{
				foreach (SPServiceApplication spserviceApplication in local.Applications)
				{
					SPUsageApplication spusageApplication = spserviceApplication as SPUsageApplication;
					if (spusageApplication != null)
					{
						SPUsageManager local2 = SPUsageManager.Local;
						if (local2 != null)
						{
							foreach (SPUsageDefinition spusageDefinition in local2.RegisteredUsageDefinitions)
							{
								SPUsageProvider spusageProvider = spusageDefinition as SPUsageProvider;
								if (spusageProvider != null)
								{
									for (int i = 0; i < num; i++)
									{
										try
										{
											using (SPBulkUsageDBProcessor spbulkUsageDBProcessor = new SPBulkUsageDBProcessor(spusageProvider.TableName, spusageApplication.UsageDatabase.SqlSession))
											{
												spbulkUsageDBProcessor.RollOverTable(utcNow);
											}
											break;
										}
										catch (Exception ex)
										{
											ULS.SendTraceTag(6320160U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error rolling over Usage Provider partition {0}: {1}", new object[] { spusageProvider.TableName, ex });
											if (ex is SqlException && !SqlSession.ShouldRetryForException(spusageApplication.UsageDatabase.IsSqlAzure, (SqlException)ex))
											{
												break;
											}
										}
									}
								}
							}
							if (local2.Farm != null && local2.Farm.DiagnosticsProviders != null)
							{
								foreach (SPDiagnosticsProvider spdiagnosticsProvider in local2.Farm.DiagnosticsProviders)
								{
									if (spdiagnosticsProvider != null)
									{
										for (int j = 0; j < num; j++)
										{
											try
											{
												using (SPBulkUsageDBProcessor spbulkUsageDBProcessor2 = new SPBulkUsageDBProcessor(spdiagnosticsProvider.TableName, spusageApplication.UsageDatabase.SqlSession))
												{
													spbulkUsageDBProcessor2.RollOverTable(utcNow);
												}
												break;
											}
											catch (Exception ex2)
											{
												ULS.SendTraceTag(9000070U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error rolling over Diagnostics Provider partition {0} : {1}", new object[] { spdiagnosticsProvider.TableName, ex2 });
												if (ex2 is SqlException && !SqlSession.ShouldRetryForException(spusageApplication.UsageDatabase.IsSqlAzure, (SqlException)ex2))
												{
													break;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04004ADE RID: 19166
		private const string s_defaultJobName = "job-usage-data-maintenance";
	}
}
