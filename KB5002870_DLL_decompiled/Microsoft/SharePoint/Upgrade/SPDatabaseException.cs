using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
internal class SPDatabaseException : SPUpgradeException
{
	public SPDatabaseException()
	{
	}

	public SPDatabaseException(string msg)
		: base(msg)
	{
	}

	public SPDatabaseException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPDatabaseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
