using System.Runtime.InteropServices;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint.Upgrade;

[Guid("ee752d3b-b391-4260-bc8a-535014668e5c")]
[TargetUpgradableObject(typeof(AppManagementServiceApplication))]
internal sealed class AppManagementServiceApplicationSequence : SPSequence
{
	private AppManagementServiceApplication m_serviceApp;

	private AppManagementServiceApplication ServiceApplication
	{
		get
		{
			if (m_serviceApp == null)
			{
				m_serviceApp = base.UpgradableObject as AppManagementServiceApplication;
			}
			return m_serviceApp;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		base.Log.DebugTag(2459550u, "Adding app management databases into upgrade tree");
		int num = 0;
		foreach (AppManagementServiceDatabase database in ServiceApplication.Databases)
		{
			base.HierarchyManager.AddNextLevelObject(ServiceApplication, database);
			num++;
		}
		base.Log.DebugTag(2459551u, "Added {0} app management databases into the upgrade tree", num);
	}
}
