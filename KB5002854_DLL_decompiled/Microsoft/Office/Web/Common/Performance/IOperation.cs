namespace Microsoft.Office.Web.Common.Performance;

public interface IOperation
{
	string Name { get; }

	PerfMeasurement Measurement { get; }
}
