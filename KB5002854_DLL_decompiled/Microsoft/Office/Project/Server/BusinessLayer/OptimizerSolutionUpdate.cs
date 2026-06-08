using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[CLSCompliant(true)]
[Serializable]
public sealed class OptimizerSolutionUpdate
{
	public Guid ProjectUid { get; set; }

	public string FieldKey { get; set; }

	public string UpdatedValue { get; set; }
}
