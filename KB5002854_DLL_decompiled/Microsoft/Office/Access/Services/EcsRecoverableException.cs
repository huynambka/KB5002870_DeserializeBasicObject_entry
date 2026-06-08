using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal class EcsRecoverableException : Exception, ICloneable
{
	internal EcsRecoverableException()
	{
	}

	internal EcsRecoverableException(string message)
		: base(message)
	{
	}

	internal EcsRecoverableException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected EcsRecoverableException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public virtual object Clone()
	{
		return new EcsRecoverableException(Message, this);
	}
}
