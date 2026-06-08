using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDuplicateObjectException : ArgumentException
{
	internal SPDuplicateObjectException(SPPersistedObject obj)
		: this(SPResource.GetString("AdminObjectExists", obj.GetType().ToString(), obj.Name, obj.Parent.GetType(), obj.Parent.Name, obj.Id))
	{
	}

	public SPDuplicateObjectException()
	{
	}

	public SPDuplicateObjectException(string error)
		: base(error)
	{
	}

	public SPDuplicateObjectException(string error, Exception e)
		: base(error, e)
	{
	}
}
