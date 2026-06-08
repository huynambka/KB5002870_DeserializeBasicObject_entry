using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetUpgradableObject(typeof(SPServiceInstance))]
internal sealed class SPServiceInstanceSequence : SPSequence
{
	private SPServiceInstance m_serviceInstance;

	private SPServiceInstance ServiceInstance
	{
		get
		{
			if (m_serviceInstance == null)
			{
				m_serviceInstance = base.UpgradableObject as SPServiceInstance;
			}
			return m_serviceInstance;
		}
	}

	public override bool CanUpgrade
	{
		get
		{
			if (ServiceInstance.Server.NeedsUpgrade)
			{
				return false;
			}
			return base.CanUpgrade;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		base.HierarchyManager.AddNextLevelObject(ServiceInstance, ServiceInstance.Service);
	}
}
