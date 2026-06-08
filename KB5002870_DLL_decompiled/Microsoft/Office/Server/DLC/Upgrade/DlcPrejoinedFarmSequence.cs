using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[ActionBaseType(typeof(DlcPrejoinedFarmAction))]
[Guid("5CD504A3-AC00-482d-BFD0-E4297CF4B8C1")]
[TargetSchemaVersion("15.0.1.0")]
[TargetUpgradableObject(typeof(SPPrejoinedFarm))]
internal class DlcPrejoinedFarmSequence : SPPrejoinedFarmSequence
{
	private SPWindowsService m_launcher;

	private SPWindowsService m_loadBalancer;

	internal SPWindowsService LauncherService
	{
		get
		{
			if ((SPPersistedObject)(object)m_launcher == (SPPersistedObject)null)
			{
				foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)((SPPrejoinedFarmSequence)this).Farm.Services)
				{
					if (((SPPersistedObject)item).Name.Equals("DCLauncher", StringComparison.OrdinalIgnoreCase))
					{
						m_launcher = (SPWindowsService)(object)((item is SPWindowsService) ? item : null);
						if ((SPPersistedObject)(object)m_launcher != (SPPersistedObject)null)
						{
							break;
						}
					}
				}
			}
			return m_launcher;
		}
	}

	internal SPWindowsService LoadBalancerService
	{
		get
		{
			if ((SPPersistedObject)(object)m_loadBalancer == (SPPersistedObject)null)
			{
				foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)((SPPrejoinedFarmSequence)this).Farm.Services)
				{
					if (((SPPersistedObject)item).Name.Equals("DCLoadBalancer", StringComparison.OrdinalIgnoreCase))
					{
						m_loadBalancer = (SPWindowsService)(object)((item is SPWindowsService) ? item : null);
						if ((SPPersistedObject)(object)m_loadBalancer != (SPPersistedObject)null)
						{
							break;
						}
					}
				}
			}
			return m_loadBalancer;
		}
	}
}
