using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPIisWebSiteSequence : SPActionSequence, IBuildVersioned
{
	private SPWebApplication m_webApp;

	public SPIisWebSite IisWebSite => (SPIisWebSite)base.UpgradableObject;

	public SPWebApplication WebApplication
	{
		get
		{
			if (m_webApp == null)
			{
				m_webApp = IisWebSite.UpgradeContext[typeof(SPWebApplication)] as SPWebApplication;
			}
			return m_webApp;
		}
	}

	public virtual Version TargetBuildVersion => SPUtility.CurrentBuildVersion;

	public virtual Version BuildVersion
	{
		get
		{
			return SPProvisioningAssistant.GetBuildVersionOnIisWebSite(IisWebSite.InstanceId);
		}
		set
		{
		}
	}

	public virtual Version MinSupportedBuildVersion => SPConstant.MinSupportedBuildVersion;

	internal override bool LocalOnly => true;
}
