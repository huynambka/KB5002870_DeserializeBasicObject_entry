using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class IisWebServiceApplicationProxyBackupBehaviorAttribute : IisWebServiceBackupBehaviorAttribute
{
	private SPIisWebServiceApplicationProxy m_ApplicationProxy;

	protected SPIisWebServiceApplicationProxy ServiceApplicationProxy => m_ApplicationProxy;

	public IisWebServiceApplicationProxyBackupBehaviorAttribute()
		: this(initialFlagValue: true)
	{
	}

	internal IisWebServiceApplicationProxyBackupBehaviorAttribute(bool initialFlagValue)
		: base(initialFlagValue)
	{
	}

	internal void SetServiceApplicationProxy(SPIisWebServiceApplicationProxy applicationProxy)
	{
		if (null == applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		m_ApplicationProxy = applicationProxy;
	}
}
