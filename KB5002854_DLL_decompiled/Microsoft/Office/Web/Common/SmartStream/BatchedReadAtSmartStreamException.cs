using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.SmartStream;

[Serializable]
public class BatchedReadAtSmartStreamException : Exception
{
	[Flags]
	public enum ErrorType
	{
		None = 0,
		NullResponse = 1,
		GeneralFailure = 2,
		InvalidReadAtFunction = 4,
		InvalidReadAtInputs = 8,
		InvalidReadAtOutputs = 0x10,
		ReadFromWrongStream = 0x20,
		ReadWrongNumberOfBytes = 0x40,
		ReadAtWrongOffset = 0x80
	}

	public ErrorType Error { get; private set; }

	public BatchedReadAtSmartStreamException(ErrorType error)
		: this(error, null)
	{
	}

	public BatchedReadAtSmartStreamException(ErrorType error, string message)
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
