using System.Runtime.InteropServices;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.BusinessData.Upgrade;

[Guid("F5035E23-C5C3-4DD7-9873-66C7C5D3584B")]
[TargetUpgradableObject(typeof(BdcServiceApplication))]
internal sealed class BdcServiceApplicationSequence : SPSequence
{
	private BdcServiceApplication m_serviceApplication;

	private BdcServiceApplication ServiceApplication
	{
		get
		{
			if (m_serviceApplication == null)
			{
				m_serviceApplication = base.UpgradableObject as BdcServiceApplication;
			}
			return m_serviceApplication;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		base.Log.DebugTag(7729948u, "Adding BDC Database into upgrade tree");
		if (ServiceApplication != null && ServiceApplication.Database != null)
		{
			base.Log.InfoTag(7729949u, "BdcServiceApplicationSequence: Adding BDC Database to the hierarchy tree. BCS service application name: {0}.", ServiceApplication.Name);
			base.HierarchyManager.AddNextLevelObject(ServiceApplication, ServiceApplication.Database);
			base.Log.DebugTag(7729950u, "Added BDC Database into upgrade tree");
		}
		else
		{
			base.Log.WarningTag(7729951u, "BdcServiceApplicationSequence: Unable to add BDC Database to the hierarchy.");
			base.Log.DebugTag(7729952u, "Unable to add BDC Database to the hierarchy. BCS Service Application: {0}", (ServiceApplication != null) ? ServiceApplication.Name : "Null");
		}
	}
}
