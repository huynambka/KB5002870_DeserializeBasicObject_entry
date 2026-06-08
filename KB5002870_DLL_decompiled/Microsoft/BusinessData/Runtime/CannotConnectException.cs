using System;
using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class CannotConnectException : RuntimeException
{
	public CannotConnectException()
	{
	}

	public CannotConnectException(string message)
		: base(message)
	{
	}

	public CannotConnectException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected CannotConnectException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221261;
	}

	public override string ToString()
	{
		string text = Message + ((base.InnerException != null) ? (" (" + base.InnerException.Message + ")\n") : "\n");
		text = text + "\nStack Trace: " + StackTrace + "\n";
		if (base.InnerException != null)
		{
			text += "\n------------------------\n";
			text += "Inner Exception: \n";
			text = text + base.InnerException.ToString() + "\n";
		}
		return text;
	}
}
