using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ActionBaseTypeAttribute : Attribute
{
	private Type m_type;

	public Type ActionBaseType => m_type;

	public ActionBaseTypeAttribute(Type type)
	{
		m_type = type;
	}
}
