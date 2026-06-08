using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.SmartStream;

[Serializable]
public class SmartStreamException : Exception
{
	[Flags]
	public enum ErrorType
	{
		None = 0,
		UnableToFindStream = 1
	}

	public ErrorType Error { get; private set; }

	public SmartStreamException(ErrorType error)
		: this(error, null)
	{
	}

	public SmartStreamException(ErrorType error, string message)
		: base(message)
	{
		Error = error;
	}

	public override string ToString()
	{
		return $"Error: {Error}{Environment.NewLine}{base.ToString()}";
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("Error", Error);
		base.GetObjectData(info, context);
	}
}
