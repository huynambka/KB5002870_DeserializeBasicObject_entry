using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("E37DF25A-FFCA-4E69-9CD7-5BE2C436305A")]
public sealed class Doc2DocRecommendationsJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "Doc2DocRecommendations";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(12.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(2.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.Doc2DocRecommendations.Doc2DocRecommendationsAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public Doc2DocRecommendationsJob()
	{
		SetAnalysisSchedule();
	}

	public Doc2DocRecommendationsJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "Doc2DocRecommendations", parent)
	{
		SetAnalysisSchedule();
	}

	internal override bool CanStart()
	{
		List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
		list.Add(new Tuple<string, bool>("SignalStoreInput", item2: true));
		List<Tuple<string, bool>> deps = list;
		return HasAnyOfDependenciesRunSinceLastSchedule(deps);
	}
}
