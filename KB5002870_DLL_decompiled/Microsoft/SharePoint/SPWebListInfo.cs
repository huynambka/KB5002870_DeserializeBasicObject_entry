using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWebListInfo
{
	public string Url { get; private set; }

	public Guid WebId { get; private set; }

	public string Title { get; private set; }

	public SPObjectType Type { get; private set; }

	public Guid ListId { get; private set; }

	public bool HasUniqueRoleAssignments { get; private set; }

	internal SPWebListInfo(string url, Guid webId, string title, SPObjectType type, Guid listId, bool HasUniqueRoleAssignments)
	{
		Url = url;
		WebId = webId;
		Title = title;
		Type = type;
		ListId = listId;
		this.HasUniqueRoleAssignments = HasUniqueRoleAssignments;
	}
}
