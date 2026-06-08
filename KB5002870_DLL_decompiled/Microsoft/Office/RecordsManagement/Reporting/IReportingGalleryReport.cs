using System;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal interface IReportingGalleryReport
{
	Guid Id { get; }

	string Category { get; }

	string Subcategory { get; }

	string IconUrl { get; }

	string QueryBuilder { get; }
}
