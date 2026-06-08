using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
internal class SPIllegalStateException : SPUpgradeException
{
	public SPIllegalStateException()
	{
	}

	public SPIllegalStateException(string msg)
		: base(msg)
	{
	}

	public SPIllegalStateException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPIllegalStateException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
