using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("C1A5A82A-AC38-401B-811B-CAB0CCB838C4")]
public sealed class TagCompletionJob : AnalyticsJobBase
{
	public const string AnalysisName = "TagCompletion";

	private const int JobVersion = 2;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(2.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.TagCompletion.TagCompletionAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public TagCompletionJob()
	{
		SetAnalysisSchedule();
	}

	public TagCompletionJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "TagCompletion", parent)
	{
		SetAnalysisSchedule();
	}

	internal override bool CanStart()
	{
		List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
		list.Add(new Tuple<string, bool>("Tags", item2: true));
		List<Tuple<string, bool>> deps = list;
		return HasAnyOfDependenciesRunSinceLastSchedule(deps);
	}
}
