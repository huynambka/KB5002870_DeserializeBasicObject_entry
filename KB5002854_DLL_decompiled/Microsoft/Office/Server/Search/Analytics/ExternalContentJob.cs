using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.TenantMapping;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("1F3ADCA4-7B52-4FC0-AB6E-5297DA8014B3")]
public sealed class ExternalContentJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "ExternalContent";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(6.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(5.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.ExternalContent.ExternalContent, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public ExternalContentJob()
	{
		SetAnalysisSchedule();
	}

	public ExternalContentJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "ExternalContent", parent)
	{
		SetAnalysisSchedule();
	}

	internal override void PreStartTasks()
	{
		base.PreStartTasks();
		SearchServiceApplicationAccessor ssa = new SearchServiceApplicationAccessor(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("ExternalContent");
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa);
		analysisConfiguration["TenantRefeedList"] = AnalyticsJobUtils.GetPendingTenantIdsForRefeed(tenantRepository, "ExternalContent");
	}

	internal override void OnAnalysisCompleted()
	{
		base.OnAnalysisCompleted();
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("ExternalContent");
		if (analysisConfiguration.ContainsKey("TenantRefeedList"))
		{
			SearchServiceApplicationAccessor ssa = new SearchServiceApplicationAccessor(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
			ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa);
			string tenants = analysisConfiguration["TenantRefeedList"];
			AnalyticsJobUtils.ClearTenantsFromRefeedList(tenantRepository, "ExternalContent", tenants);
		}
	}
}
