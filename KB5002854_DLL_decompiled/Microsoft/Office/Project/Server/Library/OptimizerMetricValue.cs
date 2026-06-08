using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Serializable]
public class OptimizerMetricValue
{
	public Guid SolutionUID;

	public Guid MetricUID;

	public string Name;

	public double value;
}
