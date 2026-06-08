using System;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class XmlaMessageLocation
{
	private int startLine = -1;

	private int startColumn = -1;

	private int endLine = -1;

	private int endColumn = -1;

	private int lineOffset = -1;

	private int textLength = -1;

	private XmlaLocationReference sourceObject;

	private XmlaLocationReference dependsOnObject;

	private long rowNumber = -1L;

	public int StartLine => startLine;

	public int StartColumn => startColumn;

	public int EndLine => endLine;

	public int EndColumn => endColumn;

	public int LineOffset => lineOffset;

	public int TextLength => textLength;

	public XmlaLocationReference SourceObject => sourceObject;

	public XmlaLocationReference DependsOnObject => dependsOnObject;

	public long RowNumber => rowNumber;

	internal XmlaMessageLocation(int startLine, int startColumn, int endLine, int endColumn, int lineOffset, int textLength, XmlaLocationReference sourceObject, XmlaLocationReference dependsOnObject, long rowNumber)
	{
		this.startLine = startLine;
		this.startColumn = startColumn;
		this.endLine = endLine;
		this.endColumn = endColumn;
		this.lineOffset = lineOffset;
		this.textLength = textLength;
		this.sourceObject = sourceObject;
		this.dependsOnObject = dependsOnObject;
		this.rowNumber = rowNumber;
	}
}
