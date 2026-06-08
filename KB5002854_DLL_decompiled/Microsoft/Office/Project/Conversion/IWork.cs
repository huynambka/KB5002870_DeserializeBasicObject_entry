namespace Microsoft.Office.Project.Conversion;

public interface IWork
{
	double Value { get; set; }

	WorkFormatType Format { get; set; }
}
