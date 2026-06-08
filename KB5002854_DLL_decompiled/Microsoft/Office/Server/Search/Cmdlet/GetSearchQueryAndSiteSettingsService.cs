using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQueryAndSiteSettingsService")]
internal sealed class GetSearchQueryAndSiteSettingsService : SPGetCmdletBase<SearchQueryAndSiteSettingsService>
{
	private SPFarm farm;

	protected override void InternalValidate()
	{
		farm = DataUtility.ResolveFarm();
		base.DataObject = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchQueryAndSiteSettingsService>();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SearchQueryAndSiteSettingsService> RetrieveDataObjects()
	{
		return (IEnumerable<SearchQueryAndSiteSettingsService>)(object)new SearchQueryAndSiteSettingsService[1] { base.DataObject };
	}
}
