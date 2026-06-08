using System;
using Microsoft.SharePoint;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPQuery
{
	bool AllowIncrementalResults { get; set; }

	bool AutoHyperlink { get; set; }

	DateTime CalendarDate { get; set; }

	bool ExpandRecurrence { get; set; }

	bool ExpandUserField { get; set; }

	ISPFolder Folder { get; set; }

	bool IncludeAllUserPermissions { get; set; }

	bool IncludeAttachmentUrls { get; set; }

	bool IncludeAttachmentVersion { get; set; }

	bool IncludeMandatoryColumns { get; set; }

	bool IncludePermissions { get; set; }

	bool IndividualProperties { get; set; }

	bool ItemIdQuery { get; set; }

	string Joins { get; set; }

	int MeetingInstanceId { get; set; }

	string Method { get; set; }

	string ProjectedFields { get; set; }

	string Query { get; set; }

	SPQueryThrottleOption QueryThrottleMode { get; set; }

	bool RecurrenceOrderBy { get; set; }

	ResourceHandle ResourceHandle { get; set; }

	uint RowLimit { get; set; }

	string ViewAttributes { get; set; }

	string ViewFields { get; set; }

	bool ViewFieldsOnly { get; set; }

	string ViewXml { get; set; }
}
