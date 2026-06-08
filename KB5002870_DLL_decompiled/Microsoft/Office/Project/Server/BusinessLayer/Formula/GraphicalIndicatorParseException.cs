using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class GraphicalIndicatorParseException : ApplicationException
{
	private int startIndex;

	private int endIndex;

	public int StartIndex => startIndex;

	public int EndIndex => endIndex;

	public GraphicalIndicatorParseException(int startIndex, int endIndex)
	{
		this.startIndex = startIndex;
		this.endIndex = endIndex;
	}

	protected GraphicalIndicatorParseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
