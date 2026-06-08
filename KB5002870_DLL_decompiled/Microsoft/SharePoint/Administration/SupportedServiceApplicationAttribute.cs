using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SupportedServiceApplicationAttribute : Attribute
{
	private Guid m_ClassId;

	private Version m_MinimumVersion;

	private Type m_ProxyType;

	public Guid ClassId => m_ClassId;

	public Version MinimumVersion => m_MinimumVersion;

	public Type ProxyType => m_ProxyType;

	public SupportedServiceApplicationAttribute(string classId, string minimumVersion, Type proxyType)
	{
		m_ClassId = new Guid(classId);
		m_MinimumVersion = new Version(minimumVersion);
		m_ProxyType = proxyType;
	}
}
