using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class CanaryValidationException : Exception
{
	public CanaryValidationException()
	{
	}

	protected CanaryValidationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
