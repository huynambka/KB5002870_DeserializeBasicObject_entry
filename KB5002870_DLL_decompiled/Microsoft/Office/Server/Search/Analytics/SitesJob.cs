using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("E9F999A7-E5F1-4AA1-B6E3-DECA9BB0F386")]
public sealed class SitesJob : AnalyticsJobBase
{
	public const string AnalysisName = "Sites";

	private const int JobVersion = 2;

	private const string AnalysisRuntimeConfigKey = "AnalysisRuntime";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(1.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.Sites.SitesAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public SitesJob()
	{
		SetAnalysisSchedule();
	}

	public SitesJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "Sites", parent)
	{
		SetAnalysisSchedule();
	}

	internal override void DoStartAnalysis()
	{
		DateTime utcNow = DateTime.UtcNow;
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("Sites");
		analysisConfiguration["AnalysisRuntime"] = utcNow.ToString(CultureInfo.InvariantCulture);
		base.AnalysisEngineAgent.SetAnalysisConfiguration("Sites", analysisConfiguration);
		base.DoStartAnalysis();
	}

	internal override void OnAnalysisCompleted()
	{
		base.OnAnalysisCompleted();
	}
}
