using System;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("9C07D0DF-2972-4A91-8B60-B8A5A2522569")]
public sealed class QueryCompletionPersonalizationAnalysisJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "QueryCompletionPersonalization";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(2.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(2.0);

	protected override int CurrentStateVersion => 2;

	internal override ULSCat UlsCategory => ULSCat.msoulscat_SEARCH_Linguistics;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.QueryCompletionPersonalizationAnalysis.QueryCompletionPersonalizationAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public QueryCompletionPersonalizationAnalysisJob()
	{
		SetAnalysisSchedule();
	}

	public QueryCompletionPersonalizationAnalysisJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "QueryCompletionPersonalization", parent)
	{
		SetAnalysisSchedule();
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		ULS.SendTraceTag(4048355u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Starting analysis.", new object[1] { base.UlsPrefix });
		base.ExecuteInternal(analysisEngine);
	}
}
