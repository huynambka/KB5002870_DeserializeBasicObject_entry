using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

[Serializable]
internal class AntaresDeploymentException : InvalidOperationException
{
	public bool Recoverable { get; set; }

	public int ExtendedErrorCode { get; set; }

	public AntaresDeploymentException()
	{
	}

	public AntaresDeploymentException(string message)
		: base(message)
	{
	}

	public AntaresDeploymentException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public AntaresDeploymentException(string message, Exception innerException, bool recoverable)
		: base(message, innerException)
	{
		Recoverable = recoverable;
	}

	protected AntaresDeploymentException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Recoverable = info.GetBoolean("Recoverable");
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("Recoverable", Recoverable);
	}
}
