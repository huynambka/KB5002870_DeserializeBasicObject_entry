using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
internal class SPDuplicateAttributeException : SPUpgradeException
{
	public SPDuplicateAttributeException()
	{
	}

	public SPDuplicateAttributeException(string msg)
		: base(msg)
	{
	}

	public SPDuplicateAttributeException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPDuplicateAttributeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
