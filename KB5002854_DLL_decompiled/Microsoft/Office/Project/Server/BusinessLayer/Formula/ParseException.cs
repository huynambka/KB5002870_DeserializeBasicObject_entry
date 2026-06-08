using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

[Serializable]
internal class ParseException : ApplicationException
{
	private int endPosition = -1;

	private int startPosition = -1;

	public int StartPosition
	{
		get
		{
			return startPosition;
		}
		set
		{
			startPosition = value;
		}
	}

	public int EndPosition
	{
		get
		{
			return endPosition;
		}
		set
		{
			endPosition = value;
		}
	}

	public ParseException()
	{
	}

	public ParseException(string message)
		: base(message)
	{
	}

	public ParseException(string message, int startPosition)
		: this(message, startPosition, startPosition)
	{
	}

	public ParseException(string message, int startPosition, int endPosition)
		: base(message)
	{
		this.startPosition = startPosition;
		this.endPosition = endPosition;
	}

	public ParseException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ParseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
