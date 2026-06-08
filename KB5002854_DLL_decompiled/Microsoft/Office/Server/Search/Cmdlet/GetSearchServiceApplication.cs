using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchServiceApplication")]
internal sealed class GetSearchServiceApplication : SPGetCmdletBase<SearchServiceApplication>
{
	private SPFarm farm;

	[Parameter(Mandatory = false, Position = 0)]
	public SearchServiceApplicationPipeBind Identity
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	protected override void InternalValidate()
	{
		farm = DataUtility.ResolveFarm();
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SearchServiceApplication>)Identity).Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override IEnumerable<SearchServiceApplication> RetrieveDataObjects()
	{
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			yield return base.DataObject;
			yield break;
		}
		SearchService searchService = SearchService.GetService(farm);
		if ((SPPersistedObject)(object)searchService == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1348));
		}
		foreach (SPServiceApplication app in (SPPersistedObjectCollection<SPServiceApplication>)(object)searchService.SearchApplications)
		{
			SearchServiceApplication searchApp = (SearchServiceApplication)(object)((app is SearchServiceApplication) ? app : null);
			if (!((SPPersistedObject)(object)searchApp == (SPPersistedObject)null))
			{
				yield return searchApp;
			}
		}
	}
}
