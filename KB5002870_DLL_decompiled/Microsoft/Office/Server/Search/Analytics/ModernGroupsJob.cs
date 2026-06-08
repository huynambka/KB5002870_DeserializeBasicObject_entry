using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("1A84F1A3-C17A-47A0-8827-1FFBA46699CF")]
public sealed class ModernGroupsJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	private const int DaysToProcess = 14;

	private const string StartDateConfigKey = "StartDate";

	private const string EndDateConfigKey = "EndDate";

	public const string AnalysisName = "ModernGroups";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(24.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.ModernGroups.ModernGroups, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public ModernGroupsJob()
	{
		SetAnalysisSchedule();
	}

	public ModernGroupsJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "ModernGroups", parent)
	{
		SetAnalysisSchedule();
	}
}
