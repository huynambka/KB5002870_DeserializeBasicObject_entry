using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
public class SsoException : Exception
{
	private Exception _innerException;

	public Exception RealSsoException => _innerException;

	public SsoException(Exception innerException)
	{
		_innerException = innerException;
	}

	public SsoException()
	{
	}

	public SsoException(string message)
		: base(message)
	{
	}

	protected SsoException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public SsoException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
