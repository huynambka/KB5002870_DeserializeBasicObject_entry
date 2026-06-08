using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("69029626-D624-4E60-822F-A8765732C1DF")]
public sealed class PeopleDictionaryCompilationJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "PeopleDictionaryCompilation";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(12.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(2.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.PeopleDictionaryCompilation.PeopleDictionayCompletionAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public PeopleDictionaryCompilationJob()
	{
		SetAnalysisSchedule();
	}

	public PeopleDictionaryCompilationJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "PeopleDictionaryCompilation", parent)
	{
		SetAnalysisSchedule();
	}

	internal override bool CanStart()
	{
		List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
		list.Add(new Tuple<string, bool>("LinksStoreInput", item2: true));
		List<Tuple<string, bool>> deps = list;
		return HasAnyOfDependenciesRunSinceLastSchedule(deps);
	}
}
