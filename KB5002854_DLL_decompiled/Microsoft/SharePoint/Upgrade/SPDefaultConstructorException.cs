using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
internal class SPDefaultConstructorException : SPUpgradeException
{
	public SPDefaultConstructorException()
	{
	}

	public SPDefaultConstructorException(string msg)
		: base(msg)
	{
	}

	public SPDefaultConstructorException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPDefaultConstructorException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
