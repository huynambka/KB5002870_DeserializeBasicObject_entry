using System;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class ResourcePlanHeaderData : IResourcePlanHeaderData
{
	public Guid projGuid { get; set; }

	public short utilizationType { get; set; }

	public DateTime utilizationDate { get; set; }

	public DateTime startDate { get; set; }

	public DateTime finishDate { get; set; }
}
