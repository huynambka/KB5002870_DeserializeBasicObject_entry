using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[ActionBaseType(typeof(SearchServiceAction))]
[Guid("C8A0B463-1852-4F3B-8FD3-216C4D19585A")]
[TargetSchemaVersion("15.0.1.0")]
[TargetUpgradableObject(typeof(SPFarm))]
internal sealed class SearchServiceSequence : SPPersistedObjectSequence
{
	private SearchService m_service;

	internal SearchService SearchService
	{
		get
		{
			if ((SPPersistedObject)(object)m_service == (SPPersistedObject)null)
			{
				object upgradableObject = ((SPSequence)this).UpgradableObject;
				SPFarm val = (SPFarm)((upgradableObject is SPFarm) ? upgradableObject : null);
				m_service = ((SPPersistedObjectCollection<SPService>)(object)val.Services).GetValue<SearchService>("OSearch");
				if ((SPPersistedObject)(object)m_service == (SPPersistedObject)null)
				{
					m_service = ((SPPersistedObjectCollection<SPService>)(object)val.Services).GetValue<SearchService>("OSearch16");
				}
			}
			return m_service;
		}
	}

	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		object upgradableObject = ((SPSequence)this).UpgradableObject;
		SPFarm val = (SPFarm)((upgradableObject is SPFarm) ? upgradableObject : null);
		SearchQueryAndSiteSettingsService searchQueryAndSiteSettingsService = (SearchQueryAndSiteSettingsService)(object)val.GetObject(string.Empty, ((SPPersistedObject)val).Id, typeof(SearchQueryAndSiteSettingsService));
		if (!((SPPersistedObject)(object)searchQueryAndSiteSettingsService != (SPPersistedObject)null))
		{
			return;
		}
		foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)searchQueryAndSiteSettingsService).Applications)
		{
			((SPSequence)this).HierarchyManager.AddNextLevelObject((object)SearchService, (object)item);
		}
	}

	public override void PostUpgrade()
	{
		if ((SPPersistedObject)(object)SearchService != (SPPersistedObject)null)
		{
			SearchService.ResetHealthRulesRegistration();
		}
		((SPActionSequence)this).PostUpgrade();
	}
}
