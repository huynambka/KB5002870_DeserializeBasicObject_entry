using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
internal class SPMissingAttributeException : SPUpgradeException
{
	public SPMissingAttributeException()
	{
	}

	public SPMissingAttributeException(string msg)
		: base(msg)
	{
	}

	public SPMissingAttributeException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPMissingAttributeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
