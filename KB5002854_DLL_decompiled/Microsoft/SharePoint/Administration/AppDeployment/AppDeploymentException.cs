using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[Serializable]
internal class AppDeploymentException : Exception
{
	public AppDeploymentException()
	{
	}

	public AppDeploymentException(string message)
		: base(message)
	{
	}

	public AppDeploymentException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected AppDeploymentException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
