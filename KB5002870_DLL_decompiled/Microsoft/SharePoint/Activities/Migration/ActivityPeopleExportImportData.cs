using System;

namespace Microsoft.SharePoint.Activities.Migration;

internal class ActivityPeopleExportImportData
{
	public DateTime ActivityTime { get; set; }

	public long ActivityId { get; set; }

	public int PeopleType { get; set; }

	public int IdType { get; set; }

	public int UserId { get; set; }

	public string IdText { get; set; }
}
