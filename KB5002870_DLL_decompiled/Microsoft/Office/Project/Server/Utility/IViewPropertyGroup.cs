using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Utility;

internal interface IViewPropertyGroup : IPropertyGroup
{
	int ZoomLevel { get; set; }

	int DividerPosition { get; set; }

	string[] GroupBy { get; }

	string GroupBy0 { get; set; }

	string GroupBy1 { get; set; }

	string GroupBy2 { get; set; }

	string SortBy { get; set; }

	int SortByOrder { get; set; }

	Guid TimeStampUID { get; set; }

	IEnumerable<PWAViewReportField> Fields { get; set; }

	string FilterXml { get; set; }

	Guid GanttSchemeUID { get; set; }

	int ViewOutlineLevel { get; set; }

	string FilterBy { get; set; }

	string SelectedFilterId { get; set; }

	bool FilterByRBS { get; set; }

	string JsGridFields { get; set; }

	string ViewName { get; set; }

	Guid ViewUID { get; set; }
}
