using System;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("1A84F1A3-C17A-47A0-8827-1FFBA46699CF")]
public sealed class PeopleRelationsJob : AnalyticsJobBase
{
	private const int DaysToProcess = 14;

	private const string StartDateConfigKey = "StartDate";

	private const string EndDateConfigKey = "EndDate";

	public const string AnalysisName = "PeopleRelations";

	private const int JobVersion = 2;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(12.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(11.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.PeopleRelations.PeopleRelations, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public PeopleRelationsJob()
	{
		SetAnalysisSchedule();
	}

	public PeopleRelationsJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "PeopleRelations", parent)
	{
		SetAnalysisSchedule();
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		if (analysisEngine == null)
		{
			throw new ArgumentNullException("analysisEngine");
		}
		AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
		if (analysis.CacheClear)
		{
			ULS.SendTraceTag(7611148u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Detected cache clear, scheduling next run immediately", new object[1] { base.UlsPrefix });
			NextScheduledRun = DateTime.Now;
		}
		base.ExecuteInternal(analysisEngine);
	}
}
