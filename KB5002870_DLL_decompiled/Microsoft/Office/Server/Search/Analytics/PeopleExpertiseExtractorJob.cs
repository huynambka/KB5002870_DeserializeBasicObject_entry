using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("24111424-BDEC-4237-9A91-2D15D476E523")]
public sealed class PeopleExpertiseExtractorJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "PeopleExpertiseExtractor";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(12.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(2.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.PeopleExpertiseExtractor.PeopleExpertiseExtractorAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public PeopleExpertiseExtractorJob()
	{
		SetAnalysisSchedule();
	}

	public PeopleExpertiseExtractorJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "PeopleExpertiseExtractor", parent)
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
