using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
internal class SPDuplicateSchemaVersionException : SPUpgradeException
{
	public SPDuplicateSchemaVersionException()
	{
	}

	public SPDuplicateSchemaVersionException(string msg)
		: base(msg)
	{
	}

	public SPDuplicateSchemaVersionException(string msg, Exception rootCause)
		: base(msg, rootCause)
	{
	}

	protected SPDuplicateSchemaVersionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
