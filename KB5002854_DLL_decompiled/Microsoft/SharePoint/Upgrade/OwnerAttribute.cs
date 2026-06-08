using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OwnerAttribute : Attribute
{
	private string m_strOwner;

	public string Owner => m_strOwner;

	public OwnerAttribute(string owner)
	{
		m_strOwner = owner;
	}
}
