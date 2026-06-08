using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class ConnectionException : Exception
{
	private const string ExceptionCauseSerializeName = "ExceptionCauseProperty";

	private ConnectionExceptionCause exceptionCause;

	public ConnectionExceptionCause ExceptionCause => exceptionCause;

	internal ConnectionException()
	{
	}

	private ConnectionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		exceptionCause = (ConnectionExceptionCause)info.GetValue("ExceptionCauseProperty", typeof(ConnectionExceptionCause));
	}

	internal ConnectionException(string message)
		: base(message)
	{
	}

	internal ConnectionException(string message, Exception innerException)
		: base(message, (innerException is XmlaStreamException && (innerException.Message == null || innerException.Message.Length == 0)) ? innerException.InnerException : innerException)
	{
		if (innerException is XmlaStreamException)
		{
			exceptionCause = ((XmlaStreamException)innerException).ConnectionExceptionCause;
		}
	}

	internal ConnectionException(string message, Exception innerException, ConnectionExceptionCause exceptionCause)
		: this(message, innerException)
	{
		this.exceptionCause = exceptionCause;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("ExceptionCauseProperty", exceptionCause, typeof(ConnectionExceptionCause));
		base.GetObjectData(info, context);
	}
}
