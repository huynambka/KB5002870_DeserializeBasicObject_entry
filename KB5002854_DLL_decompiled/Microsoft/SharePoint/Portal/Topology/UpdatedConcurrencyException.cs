using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class UpdatedConcurrencyException : ConcurrencyException
{
	internal UpdatedConcurrencyException(int state, Guid objectId)
		: this(state, objectId, null)
	{
	}

	internal UpdatedConcurrencyException(int state, Guid objectId, Exception innerException)
		: base("The object has been updated by another user since it was last fetched.", state, objectId, innerException)
	{
	}
}
