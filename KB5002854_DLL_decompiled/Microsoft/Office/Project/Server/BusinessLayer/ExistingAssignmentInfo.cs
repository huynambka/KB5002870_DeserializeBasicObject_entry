using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[CLSCompliant(true)]
[Serializable]
public class ExistingAssignmentInfo
{
	public Guid AssignmentUid { get; set; }

	public int LastProjectRevision { get; set; }

	public int LastStatusingRevision { get; set; }
}
