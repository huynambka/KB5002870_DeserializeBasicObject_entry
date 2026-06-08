namespace Microsoft.Office.Project.Conversion;

public interface IWorkRate
{
	double Value { get; set; }

	WorkRateFormatType Format { get; set; }
}
