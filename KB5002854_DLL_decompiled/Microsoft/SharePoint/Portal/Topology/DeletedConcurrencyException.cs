using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class DeletedConcurrencyException : ConcurrencyException
{
	internal DeletedConcurrencyException(int state, Guid objectId)
		: this(state, objectId, null)
	{
	}

	internal DeletedConcurrencyException(int state, Guid objectId, Exception innerException)
		: base("The object has been deleted by another user since it was last fetched.", state, objectId, innerException)
	{
	}
}
