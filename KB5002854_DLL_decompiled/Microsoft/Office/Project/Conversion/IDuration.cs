namespace Microsoft.Office.Project.Conversion;

public interface IDuration
{
	int Value { get; set; }

	DurationFormatType Format { get; set; }
}
