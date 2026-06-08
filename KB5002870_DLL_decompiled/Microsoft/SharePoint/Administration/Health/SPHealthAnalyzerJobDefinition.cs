using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Health;

[Guid("1C52BB8A-10F0-46be-9808-FAFDD1130891")]
internal class SPHealthAnalyzerJobDefinition : SPJobDefinition
{
	[Persisted]
	private SPHealthCheckSchedule m_HealthCheckSchedule;

	[Persisted]
	private SPHealthCheckScope m_HealthCheckScope;

	public override string DisplayName
	{
		get
		{
			GetScheduleString(m_HealthCheckSchedule, out var _, out var friendlyString);
			return SPResource.GetString("HealthAnalysisJobTitle", friendlyString, base.Service.TypeName, SPHealthAnalyzer.GetLocalizedScope(m_HealthCheckScope));
		}
	}

	public override string Description => SPResource.GetString("SPHealthAnalyzerJobDefinitionJobDescription");

	public SPHealthAnalyzerJobDefinition()
	{
	}

	internal SPHealthAnalyzerJobDefinition(SPService service, SPHealthCheckScope scope, SPHealthCheckSchedule schedule)
		: base("job-health-analyzer", service, null, (scope != SPHealthCheckScope.All) ? SPJobLockType.Job : SPJobLockType.None)
	{
		ULS.SendTraceTag(846083176u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating a new health analyzer job definition.");
		m_HealthCheckSchedule = schedule;
		m_HealthCheckScope = scope;
		GetScheduleString(schedule, out var systemSchedule, out var friendlyString);
		base.Schedule = systemSchedule;
		Name = GenerateName(service, scope, friendlyString);
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPHealthAnalyzer.ExecuteScheduledRulesFromLibrary(m_HealthCheckSchedule, m_HealthCheckScope, base.Service);
	}

	internal static void Ensure(string schedule, string scope, string serviceType)
	{
		if (!string.IsNullOrEmpty(schedule) && !string.IsNullOrEmpty(scope) && !string.IsNullOrEmpty(serviceType))
		{
			Ensure(SPHealthAnalyzer.ParseSchedule(schedule), SPHealthAnalyzer.ParseScope(scope), SPHealthAnalyzer.ParseService(serviceType));
		}
	}

	internal static void Ensure(SPHealthCheckSchedule schedule, SPHealthCheckScope scope, Type serviceType)
	{
		if (schedule == SPHealthCheckSchedule.OnDemand)
		{
			ULS.SendTraceTag(846083177u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Skipping timer job creation because the job schedule is set to {0}.", schedule.ToString());
			return;
		}
		ULS.SendTraceTag(846083178u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating a health rule timer job.");
		if (serviceType == null)
		{
			serviceType = typeof(SPTimerService);
		}
		if (!serviceType.IsSubclassOf(typeof(SPService)))
		{
			throw new ArgumentException("serviceType");
		}
		SPPersistedTypeCollection<SPService> sPPersistedTypeCollection = new SPPersistedTypeCollection<SPService>(SPFarm.Local, serviceType);
		foreach (SPService item in sPPersistedTypeCollection)
		{
			SPHealthAnalyzerJobDefinition sPHealthAnalyzerJobDefinition = new SPHealthAnalyzerJobDefinition(item, scope, schedule);
			sPHealthAnalyzerJobDefinition.Update(ensure: true);
		}
	}

	private static string GenerateName(SPService service, SPHealthCheckScope scope, string schedule)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}-health-analysis-job", new object[3]
		{
			schedule.ToLowerInvariant(),
			scope.ToString().ToLowerInvariant(),
			service.GetType().Name.ToLowerInvariant()
		});
		ULS.SendTraceTag(846083179u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The new health analyzer job definition will be named {0}.", text);
		return text;
	}

	private static void GetScheduleString(SPHealthCheckSchedule schedule, out SPSchedule systemSchedule, out string friendlyString)
	{
		friendlyString = SPHealthAnalyzer.GetLocalizedSchedule(schedule);
		switch (schedule)
		{
		case SPHealthCheckSchedule.Hourly:
			systemSchedule = new SPHourlySchedule();
			break;
		case SPHealthCheckSchedule.Daily:
			systemSchedule = new SPDailySchedule();
			break;
		case SPHealthCheckSchedule.Weekly:
			systemSchedule = new SPWeeklySchedule();
			break;
		case SPHealthCheckSchedule.Monthly:
			systemSchedule = new SPMonthlySchedule();
			break;
		default:
			throw new ArgumentException("schedule");
		}
	}
}
