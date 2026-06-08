using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class IisWebServiceApplicationBackupBehaviorAttribute : IisWebServiceBackupBehaviorAttribute
{
	private SPIisWebServiceApplication m_Application;

	protected SPIisWebServiceApplication ServiceApplication => m_Application;

	public IisWebServiceApplicationBackupBehaviorAttribute()
		: this(initialFlagValue: true)
	{
	}

	internal IisWebServiceApplicationBackupBehaviorAttribute(bool initialFlagValue)
		: base(initialFlagValue)
	{
	}

	internal void SetServiceApplication(SPIisWebServiceApplication application)
	{
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		m_Application = application;
	}
}
