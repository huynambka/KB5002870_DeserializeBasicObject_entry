using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[CLSCompliant(true)]
[Serializable]
public sealed class AnalysisPriorityData
{
	public Guid CustomFieldUid { get; set; }

	public double Weight { get; set; }

	public decimal MinimumValue { get; set; }

	public decimal MaximumValue { get; set; }
}
