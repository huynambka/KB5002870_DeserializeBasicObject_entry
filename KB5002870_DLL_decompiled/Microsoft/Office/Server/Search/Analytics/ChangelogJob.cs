using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("525D0350-B8F3-4B84-ABAF-08C8440BF41D")]
public sealed class ChangelogJob : AnalyticsJobBase
{
	public const string AnalysisName = "Changelog";

	private const int JobVersion = 2;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(4.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.Changelog.ChangelogAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public ChangelogJob()
	{
	}

	public ChangelogJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "Changelog", parent)
	{
	}
}
