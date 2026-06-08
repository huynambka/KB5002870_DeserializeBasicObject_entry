using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPObjectRights : IAccessRights
{
	internal SPObjectRights()
	{
	}

	public abstract bool IsSubsetOf(SPObjectRights objectRights);

	public abstract SPObjectRights Union(SPObjectRights objectRights);

	public abstract SPObjectRights Except(SPObjectRights objectRights);

	bool IAccessRights.IsSubsetOf(IAccessRights rights)
	{
		SPObjectRights objectRights = GetObjectRights(rights);
		return IsSubsetOf(objectRights);
	}

	IAccessRights IAccessRights.Union(IAccessRights rights)
	{
		SPObjectRights objectRights = GetObjectRights(rights);
		return Union(objectRights);
	}

	private SPObjectRights GetObjectRights(IAccessRights rights)
	{
		SPObjectRights result = rights as SPObjectRights;
		if (rights == null)
		{
			throw new NotSupportedException();
		}
		return result;
	}
}
