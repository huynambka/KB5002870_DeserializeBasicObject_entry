using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
internal class SPUnrecoverableException : SPUpgradeException
{
	public SPUnrecoverableException()
	{
	}

	public SPUnrecoverableException(string msg)
		: base(msg)
	{
	}

	public SPUnrecoverableException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPUnrecoverableException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
