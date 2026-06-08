using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices;

[Guid("DB1F9035-ACC7-4f04-9DEF-4902A49BCD10")]
[Serializable]
public sealed class XmlSerializationException : AmoException
{
	private int lineNumber;

	private int linePosition;

	public int LineNumber
	{
		get
		{
			return lineNumber;
		}
		set
		{
			lineNumber = value;
		}
	}

	public int LinePosition
	{
		get
		{
			return linePosition;
		}
		set
		{
			linePosition = value;
		}
	}

	public XmlSerializationException()
	{
	}

	public XmlSerializationException(string message)
		: base(message)
	{
	}

	public XmlSerializationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public XmlSerializationException(string message, Exception innerException, int lineNumber, int linePosition)
		: base(message, innerException)
	{
		this.lineNumber = lineNumber;
		this.linePosition = linePosition;
	}

	private XmlSerializationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		lineNumber = info.GetInt32("LineNumber");
		linePosition = info.GetInt32("LinePosition");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("LineNumber", lineNumber);
		info.AddValue("LinePosition", linePosition);
		base.GetObjectData(info, context);
	}
}
