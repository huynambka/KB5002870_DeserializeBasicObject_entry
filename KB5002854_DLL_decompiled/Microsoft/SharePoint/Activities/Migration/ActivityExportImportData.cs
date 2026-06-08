using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities.Migration;

internal class ActivityExportImportData
{
	public List<ActivityPeopleExportImportData> Audience;

	public long Id { get; set; }

	public int? UIVersion { get; set; }

	public byte? Level { get; set; }

	public int UserId { get; set; }

	public long Type { get; set; }

	public int ObjectType { get; set; }

	public DateTime Time { get; set; }

	public string ActivityProperties { get; set; }

	public int? Int0 { get; set; }

	public string Text0 { get; set; }

	public string ContentText0 { get; set; }

	public string ContentBin0 { get; set; }

	public DateTime? Time1 { get; set; }

	public string ClientContentId { get; set; }

	public int? AppId { get; set; }

	public string People { get; set; }

	public DateTime? ParentTime { get; set; }

	public long? ParentId { get; set; }

	public long? Size { get; set; }

	public string NavigationId { get; set; }

	public string Url0 { get; set; }

	public int? CommentId { get; set; }

	internal SPActivityToken Token => new SPActivityToken(Time, Id);
}
