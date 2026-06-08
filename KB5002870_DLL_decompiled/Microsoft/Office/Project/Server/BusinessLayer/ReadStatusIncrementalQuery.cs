using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[CLSCompliant(true)]
[Serializable]
public class ReadStatusIncrementalQuery
{
	public ExistingAssignmentInfo[] ExistingAssignments { get; set; }
}
