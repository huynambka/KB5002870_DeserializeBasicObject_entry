using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[Serializable]
internal class SqlAzureDeploymentException : AppDeploymentException
{
	public SqlAzureDeploymentException()
	{
	}

	public SqlAzureDeploymentException(string message)
		: base(message)
	{
	}

	public SqlAzureDeploymentException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SqlAzureDeploymentException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
