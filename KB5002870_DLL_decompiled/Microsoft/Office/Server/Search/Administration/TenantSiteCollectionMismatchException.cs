using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class TenantSiteCollectionMismatchException : SchemaException
{
	public TenantSiteCollectionMismatchException(string message)
		: this(message, null)
	{
	}

	public TenantSiteCollectionMismatchException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private TenantSiteCollectionMismatchException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
