using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[CLSCompliant(true)]
[Serializable]
public class AssignmentUpdate
{
	public Guid AssignmentUid { get; internal set; }

	public Guid TaskUid { get; internal set; }

	public string Name { get; internal set; }

	public Guid? WssListItemUid { get; internal set; }

	public Guid? WssSiteUid { get; internal set; }

	public string WssSubWebName { get; internal set; }

	public Guid ProjectUid { get; internal set; }

	public string ProjectName { get; internal set; }

	public int? PercentComplete { get; internal set; }

	public decimal? TotalWork { get; internal set; }

	public decimal? ActualWork { get; internal set; }

	public DateTime? StartDate { get; internal set; }

	public DateTime? FinishDate { get; internal set; }

	public int LastProjectRevision { get; internal set; }

	public int LastStatusingRevision { get; set; }

	public DateTime? LastModified { get; internal set; }

	public DateTime? CreatedDate { get; internal set; }
}
