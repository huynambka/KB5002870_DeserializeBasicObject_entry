using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[Guid("79A20317-F345-47f9-9F58-46315966D185")]
[TargetUpgradableObject(typeof(StateService))]
internal sealed class StateServiceSequence : SPSequence
{
	private StateService m_service;

	internal StateService UpgradingService
	{
		get
		{
			if ((SPPersistedObject)(object)m_service == (SPPersistedObject)null)
			{
				m_service = ((SPSequence)this).UpgradableObject as StateService;
			}
			return m_service;
		}
	}

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)UpgradingService))
		{
			return;
		}
		foreach (StateDatabase item in new SPPersistedTypeCollection<StateDatabase>(((SPPersistedObject)UpgradingService).Farm))
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)UpgradingService, (object)item);
		}
	}
}
