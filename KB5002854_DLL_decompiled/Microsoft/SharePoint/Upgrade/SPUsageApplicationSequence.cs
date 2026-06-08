using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[Guid("929A0A87-4357-4055-B98A-0CA8C9BCDE0B")]
[TargetUpgradableObject(typeof(SPUsageApplication))]
internal sealed class SPUsageApplicationSequence : SPSequence
{
	private SPUsageApplication m_serviceApp;

	private SPUsageApplication UsageApplication
	{
		get
		{
			if (m_serviceApp == null)
			{
				m_serviceApp = base.UpgradableObject as SPUsageApplication;
			}
			return m_serviceApp;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		if (null != UsageApplication.UsageDatabase)
		{
			base.HierarchyManager.AddNextLevelObject(UsageApplication, UsageApplication.UsageDatabase);
		}
	}
}
