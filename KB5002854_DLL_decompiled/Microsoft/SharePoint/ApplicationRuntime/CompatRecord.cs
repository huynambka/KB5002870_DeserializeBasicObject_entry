namespace Microsoft.SharePoint.ApplicationRuntime;

internal abstract class CompatRecord
{
	private int _lineNumber;

	private int _linePosition;

	internal abstract int StartPos { get; }

	internal abstract int Length { get; }

	internal abstract string OriginalMarkup { get; }

	internal int LineNumber => _lineNumber;

	internal int LinePosition => _linePosition;

	internal abstract string GetText(CompatibilityParser compatParser);

	internal abstract bool WriteRecord(CompatibilityParser compatParser);

	internal void SetOutputInformation(int outputLineNumber, int outputLinePosition)
	{
		_lineNumber = outputLineNumber;
		_linePosition = outputLinePosition;
	}
}
