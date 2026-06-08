using System;

namespace Microsoft.AnalysisServices.AdomdClient;

[Serializable]
public class AdomdErrorLocation
{
	private int startLine = -1;

	private int startColumn = -1;

	private int endLine = -1;

	private int endColumn = -1;

	private int lineOffset = -1;

	private int textLength = -1;

	public int StartLine => startLine;

	public int StartColumn => startColumn;

	public int EndLine => endLine;

	public int EndColumn => endColumn;

	public int LineOffset => lineOffset;

	public int TextLength => textLength;

	internal AdomdErrorLocation(int startLine, int startColumn, int endLine, int endColumn, int lineOffset, int textLength)
	{
		this.startLine = startLine;
		this.startColumn = startColumn;
		this.endLine = endLine;
		this.endColumn = endColumn;
		this.lineOffset = lineOffset;
		this.textLength = textLength;
	}

	internal AdomdErrorLocation(XmlaMessageLocation location)
		: this(location.StartLine, location.StartColumn, location.EndLine, location.EndColumn, location.LineOffset, location.TextLength)
	{
	}
}
