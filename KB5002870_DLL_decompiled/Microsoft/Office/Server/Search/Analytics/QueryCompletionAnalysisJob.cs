using System;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("6FF3E024-A270-46C2-A724-35E3FC48D492")]
public sealed class QueryCompletionAnalysisJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "QueryCompletionAnalysis";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(2.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override ULSCat UlsCategory => ULSCat.msoulscat_SEARCH_Linguistics;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.QueryCompletionAnalysis.QueryCompletionAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public QueryCompletionAnalysisJob()
	{
		SetAnalysisSchedule();
	}

	public QueryCompletionAnalysisJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "QueryCompletionAnalysis", parent)
	{
		SetAnalysisSchedule();
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		ULS.SendTraceTag(3678429u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Starting analysis.", new object[1] { base.UlsPrefix });
		base.ExecuteInternal(analysisEngine);
	}
}
