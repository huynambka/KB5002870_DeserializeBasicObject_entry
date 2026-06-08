using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal sealed class EnsureSPWebExistsFailedException : Exception
{
	public EnsureSPWebExistsFailedException(string errorMessage, Exception innerException)
		: base(errorMessage, innerException)
	{
	}

	private EnsureSPWebExistsFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
