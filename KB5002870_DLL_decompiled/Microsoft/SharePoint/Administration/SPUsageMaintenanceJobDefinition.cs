using System;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("C2498847-2E2C-4F58-A4E2-6406E2B08A03")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageMaintenanceJobDefinition : SPJobDefinition
{
	private const string s_defaultJobName = "job-usage-data-maintenance";

	public override string DisplayName => SPResource.GetString("SPUsageMaintenanceJobDefinitionTitle");

	public override string Description => SPResource.GetString("SPUsageMaintenanceJobDefinitionDescription");

	public static string DefaultJobName => "job-usage-data-maintenance";

	public SPUsageMaintenanceJobDefinition()
	{
	}

	public SPUsageMaintenanceJobDefinition(SPUsageService service)
		: base(DefaultJobName, service, null, SPJobLockType.Job)
	{
		SPHourlySchedule schedule = new SPHourlySchedule();
		base.Schedule = schedule;
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(6320158u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage service data maintenance job.");
		RolloverPartitions();
		SPUsageProvider.EnsureUsageProviders();
		SPDiagnosticsProvider.EnsureDiagnosticsProviders();
		SPDiagnosticsMetricsProvider local = SPDiagnosticsMetricsProvider.Local;
		if (local != null)
		{
			local.EnsureAppPoolPermissions();
		}
		ULS.SendTraceTag(6320159u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service data maintenance job.");
	}

	private void RolloverPartitions()
	{
		int num = 3;
		DateTime utcNow = DateTime.UtcNow;
		SPUsageService local = SPUsageService.Local;
		if (!(local != null))
		{
			return;
		}
		foreach (SPServiceApplication application in local.Applications)
		{
			SPUsageApplication sPUsageApplication = application as SPUsageApplication;
			if (!(sPUsageApplication != null))
			{
				continue;
			}
			SPUsageManager local2 = SPUsageManager.Local;
			if (!(local2 != null))
			{
				continue;
			}
			foreach (SPUsageDefinition registeredUsageDefinition in local2.RegisteredUsageDefinitions)
			{
				SPUsageProvider sPUsageProvider = registeredUsageDefinition as SPUsageProvider;
				if (!(sPUsageProvider != null))
				{
					continue;
				}
				for (int i = 0; i < num; i++)
				{
					try
					{
						using SPBulkUsageDBProcessor sPBulkUsageDBProcessor = new SPBulkUsageDBProcessor(sPUsageProvider.TableName, sPUsageApplication.UsageDatabase.SqlSession);
						sPBulkUsageDBProcessor.RollOverTable(utcNow);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6320160u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error rolling over Usage Provider partition {0}: {1}", sPUsageProvider.TableName, ex);
						if (ex is SqlException && !SqlSession.ShouldRetryForException(sPUsageApplication.UsageDatabase.IsSqlAzure, (SqlException)ex))
						{
							break;
						}
						continue;
					}
					break;
				}
			}
			if (!(local2.Farm != null) || local2.Farm.DiagnosticsProviders == null)
			{
				continue;
			}
			foreach (SPDiagnosticsProvider diagnosticsProvider in local2.Farm.DiagnosticsProviders)
			{
				if (!(diagnosticsProvider != null))
				{
					continue;
				}
				for (int j = 0; j < num; j++)
				{
					try
					{
						using SPBulkUsageDBProcessor sPBulkUsageDBProcessor2 = new SPBulkUsageDBProcessor(diagnosticsProvider.TableName, sPUsageApplication.UsageDatabase.SqlSession);
						sPBulkUsageDBProcessor2.RollOverTable(utcNow);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(9000070u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error rolling over Diagnostics Provider partition {0} : {1}", diagnosticsProvider.TableName, ex2);
						if (ex2 is SqlException && !SqlSession.ShouldRetryForException(sPUsageApplication.UsageDatabase.IsSqlAzure, (SqlException)ex2))
						{
							break;
						}
						continue;
					}
					break;
				}
			}
		}
	}
}
