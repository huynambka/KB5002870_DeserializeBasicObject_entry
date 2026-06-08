using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

[Serializable]
public sealed class WorkbookModifiedException : Exception, ISerializable
{
	public WorkbookModifiedException()
	{
	}

	public WorkbookModifiedException(string message)
		: base(message)
	{
	}

	public WorkbookModifiedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	private WorkbookModifiedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
