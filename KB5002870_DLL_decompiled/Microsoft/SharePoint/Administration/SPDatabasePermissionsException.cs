using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPDatabasePermissionsException : Exception
{
	internal SPDatabasePermissionsException()
		: base(SPResource.GetString("DatabasePermissionsException"))
	{
	}

	private SPDatabasePermissionsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
