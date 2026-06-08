using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("F0F617EE-EF93-4322-B7FE-BB97E90B7B46")]
public sealed class PopularWithPeopleJob : AnalyticsJobBase
{
	public const string AnalysisName = "PopularWithPeople";

	private const int JobVersion = 2;

	private const string TenantWideItemRankingEnabledConfigKey = "TenantWideRankingEnabled";

	private const string ForceRunOfTenantWideRankingConfigKey = "ForceRunOfTenantWideRanking";

	private const string LastCompletedStartTimeForPopularWithPeopleConfigKey = "LastCompletedStartTimeForPopularWithPeople";

	private const string CurrentStartTimeForPopularWithPeopleConfigKey = "CurrentStartTimeForPopularWithPeople";

	private const string LastCompletedStartTimeForPeopleRelationsConfigKey = "LastCompletedStartTimeForPeopleRelations";

	private const string PerformTenantWideItemRankingConfigKey = "PerformTenantWideItemRanking";

	private const string AnalysisRuntimeConfigKey = "AnalysisRuntime";

	private TimeSpan intervalForTenantWideItemRanking = new TimeSpan(24, 0, 0);

	[Persisted]
	private DateTime lastTenantWideItemRankingRuntimeUtc = DateTime.MinValue;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(2.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.PopularWithPeople.PopularWithPeople, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public PopularWithPeopleJob()
	{
		SetAnalysisSchedule();
	}

	public PopularWithPeopleJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "PopularWithPeople", parent)
	{
		SetAnalysisSchedule();
	}

	internal override void DoStartAnalysis()
	{
		DateTime result = DateTime.UtcNow;
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("PopularWithPeople");
		analysisConfiguration["AnalysisRuntime"] = result.ToString(CultureInfo.InvariantCulture);
		try
		{
			AnalysisInfo analysis = base.AnalysisEngineAgent.GetAnalysis("PopularWithPeople");
			AnalysisInfo analysis2 = base.AnalysisEngineAgent.GetAnalysis("PeopleRelations");
			string dateTimeStringFromNullableDateTime = AnalyticsJobUtils.GetDateTimeStringFromNullableDateTime(analysis.LastRunCompletedStartTime);
			string dateTimeStringFromNullableDateTime2 = AnalyticsJobUtils.GetDateTimeStringFromNullableDateTime(analysis.CurrentRunStartedTime);
			string dateTimeStringFromNullableDateTime3 = AnalyticsJobUtils.GetDateTimeStringFromNullableDateTime(analysis2.LastRunCompletedStartTime);
			analysisConfiguration["LastCompletedStartTimeForPopularWithPeople"] = dateTimeStringFromNullableDateTime;
			analysisConfiguration["CurrentStartTimeForPopularWithPeople"] = (string.IsNullOrEmpty(dateTimeStringFromNullableDateTime2) ? result.ToString(CultureInfo.InvariantCulture) : dateTimeStringFromNullableDateTime2);
			analysisConfiguration["LastCompletedStartTimeForPeopleRelations"] = dateTimeStringFromNullableDateTime3;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4764679u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Error setting analysis runtime timestamps required for DataExtractor subanalysis. This will cause those targets to be skipped. Error was: {0}", new object[1] { ex.Message });
		}
		if (DateTime.TryParse(analysisConfiguration["CurrentStartTimeForPopularWithPeople"], CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
		{
			SetupTenantWideRankingFlags(analysisConfiguration, result);
		}
		base.AnalysisEngineAgent.SetAnalysisConfiguration("PopularWithPeople", analysisConfiguration);
		base.DoStartAnalysis();
	}

	internal override void OnAnalysisCompleted()
	{
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("PopularWithPeople");
		if (analysisConfiguration.ContainsKey("PerformTenantWideItemRanking") && bool.Parse(analysisConfiguration["PerformTenantWideItemRanking"]))
		{
			AnalysisInfo analysis = base.AnalysisEngineAgent.GetAnalysis("PopularWithPeople");
			lastTenantWideItemRankingRuntimeUtc = DateTime.Parse(AnalyticsJobUtils.GetDateTimeStringFromNullableDateTime(analysis.LastRunCompletedStartTime), CultureInfo.InvariantCulture);
			ULS.SendTraceTag(6685255u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, $"Analysis ran successfully with flag for setting analysis to calculate tenant wide item rankings set. Updating timestamp to {lastTenantWideItemRankingRuntimeUtc.ToString(CultureInfo.InvariantCulture)}");
		}
		base.OnAnalysisCompleted();
	}

	private void SetupTenantWideRankingFlags(Dictionary<string, string> analysisConfig, DateTime currentTime)
	{
		bool flag = false;
		if (analysisConfig.ContainsKey("TenantWideRankingEnabled"))
		{
			try
			{
				if (bool.Parse(analysisConfig["TenantWideRankingEnabled"]))
				{
					flag = currentTime > lastTenantWideItemRankingRuntimeUtc + intervalForTenantWideItemRanking;
					if (!flag)
					{
						flag = currentTime.AddMinutes(base.SchedulingInterval.TotalMinutes / 2.0) - lastTenantWideItemRankingRuntimeUtc >= intervalForTenantWideItemRanking;
					}
					if (analysisConfig.ContainsKey("ForceRunOfTenantWideRanking") && bool.Parse(analysisConfig["ForceRunOfTenantWideRanking"]))
					{
						flag = true;
						analysisConfig["ForceRunOfTenantWideRanking"] = false.ToString(CultureInfo.InvariantCulture);
					}
					else if (base.AnalysisEngineAgent.GetAnalysis("PopularWithPeople").CacheClear)
					{
						flag = true;
					}
				}
				ULS.SendTraceTag(6685256u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, $"Flag for setting analysis to calculate tenant wide item rankings set to: {flag}. Last tenant wide ranking performed (UTC) {lastTenantWideItemRankingRuntimeUtc.ToString(CultureInfo.InvariantCulture)}");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6685257u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Error setting analysis runtime timestamps required for tenant wide ranking. Falling back to not performing tenant wide ranking. Error was: {0}", new object[1] { ex.Message });
				flag = false;
			}
		}
		analysisConfig["PerformTenantWideItemRanking"] = flag.ToString(CultureInfo.InvariantCulture);
	}
}
