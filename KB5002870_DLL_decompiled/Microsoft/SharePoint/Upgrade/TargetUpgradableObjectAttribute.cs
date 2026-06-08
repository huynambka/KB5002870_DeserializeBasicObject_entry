using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TargetUpgradableObjectAttribute : Attribute
{
	private Type m_type;

	public Type TargetUpgradableObjectType => m_type;

	public TargetUpgradableObjectAttribute(Type type)
	{
		m_type = type;
	}
}
