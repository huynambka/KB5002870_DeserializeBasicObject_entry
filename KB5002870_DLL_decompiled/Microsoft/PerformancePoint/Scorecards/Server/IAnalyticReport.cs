using System;
using Microsoft.PerformancePoint.Scorecards.Analytics;

namespace Microsoft.PerformancePoint.Scorecards.Server;

public interface IAnalyticReport : IDataSourceMetadataInternal
{
	int ShowDetailsSmallRowLimitSetting { get; }

	int ShowDetailsLargeRowLimitSetting { get; }

	int MaxMeasuresAndKPIsSetting { get; }

	int DecompositionTreeMaximum { get; }

	ReportView GetAnalyticReportView(RepositoryLocation reportLocation);

	AnalyticReportState GetAnalyticReport(RepositoryLocation analyticReportViewLocation);

	Guid SaveTemporaryAnalyticReport(ReportView reportView);

	MemberCollection GetQueryResultMembers(RepositoryLocation analyticReportViewLocation, string formattingDimensionName);

	string GetMdx(RepositoryLocation analyticReportViewLocation);

	AnalyticReportState ExecuteAnalyticReport(RepositoryLocation analyticReportViewLocation);

	AnalyticReportState ExecuteAnalyticReportWithParameters(RepositoryLocation analyticReportViewLocation, BIDataContainer biDataContainer);

	void SaveReportViewImageData(string externalkey, string effectiveUserName, DateTime controlCacheTimeout, string mimeType, string viewHtml, byte[] bytesImageData);
}
