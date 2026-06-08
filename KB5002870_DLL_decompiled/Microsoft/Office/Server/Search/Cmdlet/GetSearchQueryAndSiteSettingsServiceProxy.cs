using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchQueryAndSiteSettingsServiceProxy")]
internal sealed class GetSearchQueryAndSiteSettingsServiceProxy : SPGetCmdletBase<SearchQueryAndSiteSettingsServiceProxy>
{
	protected override void InternalValidate()
	{
		SPFarm val = DataUtility.ResolveFarm();
		base.DataObject = ((SPPersistedObjectCollection<SPServiceProxy>)(object)val.ServiceProxies).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<SearchQueryAndSiteSettingsServiceProxy> RetrieveDataObjects()
	{
		return (IEnumerable<SearchQueryAndSiteSettingsServiceProxy>)(object)new SearchQueryAndSiteSettingsServiceProxy[1] { base.DataObject };
	}
}
