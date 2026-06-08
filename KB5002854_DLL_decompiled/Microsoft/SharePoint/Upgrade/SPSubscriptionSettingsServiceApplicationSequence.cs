using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Upgrade;

[Guid("6FF9FC58-D664-41b3-B4C4-B35AB051353A")]
[TargetUpgradableObject(typeof(SPSubscriptionSettingsServiceApplication))]
internal sealed class SPSubscriptionSettingsServiceApplicationSequence : SPSequence
{
	private SPSubscriptionSettingsServiceApplication m_serviceApp;

	private SPSubscriptionSettingsServiceApplication ServiceApplication
	{
		get
		{
			if (m_serviceApp == null)
			{
				m_serviceApp = base.UpgradableObject as SPSubscriptionSettingsServiceApplication;
			}
			return m_serviceApp;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		if (null != ServiceApplication.Database)
		{
			base.HierarchyManager.AddNextLevelObject(ServiceApplication, ServiceApplication.Database);
		}
	}
}
