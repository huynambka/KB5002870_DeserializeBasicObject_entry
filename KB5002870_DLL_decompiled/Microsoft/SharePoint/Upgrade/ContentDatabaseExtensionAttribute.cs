using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDatabaseExtensionAttribute : Attribute
{
	private Type m_type;

	public Type ContentDatabaseExtensionType => m_type;

	public ContentDatabaseExtensionAttribute(Type type)
	{
		m_type = type;
	}
}
