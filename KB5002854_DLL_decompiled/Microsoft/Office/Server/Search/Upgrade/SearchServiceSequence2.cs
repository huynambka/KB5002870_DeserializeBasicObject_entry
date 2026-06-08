using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchService2Action))]
[Guid("8933831E-FEAA-49c3-937B-1046FF5F108E")]
[TargetSchemaVersion("15.0.1.0")]
[TargetUpgradableObject(typeof(SPPrejoinedFarm))]
internal sealed class SearchServiceSequence2 : SPPrejoinedFarmSequence
{
	private SearchService m_service;

	internal SearchService SearchService
	{
		get
		{
			if ((SPPersistedObject)(object)m_service == (SPPersistedObject)null)
			{
				SPFarm farm = ((SPPrejoinedFarmSequence)this).Farm;
				m_service = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchService>("OSearch");
				if ((SPPersistedObject)(object)m_service == (SPPersistedObject)null)
				{
					m_service = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchService>("OSearch16");
				}
			}
			return m_service;
		}
	}

	public override bool IsApplicable
	{
		get
		{
			if ((SPPersistedObject)(object)SearchService == (SPPersistedObject)null)
			{
				return false;
			}
			return 0 != string.Compare(((SPPersistedObject)SearchService).Name, "OSearch16", StringComparison.OrdinalIgnoreCase);
		}
	}

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.SearchApplications)
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)SearchService, (object)item);
		}
	}
}
