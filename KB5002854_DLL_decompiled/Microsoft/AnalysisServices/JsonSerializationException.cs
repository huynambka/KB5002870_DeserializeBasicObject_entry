using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices;

[Serializable]
public class JsonSerializationException : AmoException
{
	public bool HasLineInfo { get; internal set; }

	public int LineNumber { get; internal set; }

	public int LinePosition { get; internal set; }

	public JsonSerializationException()
	{
	}

	public JsonSerializationException(string message)
		: base(message)
	{
	}

	public JsonSerializationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected JsonSerializationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		HasLineInfo = (bool)info.GetValue("HasLineInfo", typeof(bool));
		LineNumber = (int)info.GetValue("LineNumber", typeof(int));
		LinePosition = (int)info.GetValue("LinePosition", typeof(int));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("HasLineInfo", HasLineInfo, typeof(bool));
		info.AddValue("LineNumber", LineNumber, typeof(int));
		info.AddValue("LinePosition", LinePosition, typeof(int));
		base.GetObjectData(info, context);
	}
}
