using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchServiceApplicationProxy")]
internal sealed class GetSearchServiceApplicationProxy : SPGetCmdletBase<SearchServiceApplicationProxy>
{
	private SPFarm farm;

	[Parameter(Mandatory = false, Position = 0)]
	public SearchServiceApplicationProxyPipeBind Identity
	{
		get
		{
			return (SearchServiceApplicationProxyPipeBind)((SPCmdlet)this).Fields["Identity"];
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
			base.DataObject = ((SPCmdletPipeBind<SearchServiceApplicationProxy>)Identity).Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override IEnumerable<SearchServiceApplicationProxy> RetrieveDataObjects()
	{
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			yield return base.DataObject;
			yield break;
		}
		SearchQueryAndSiteSettingsServiceProxy webServiceProxy = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
		if ((SPPersistedObject)(object)webServiceProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2048));
		}
		foreach (SPServiceApplicationProxy appProxy in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)webServiceProxy).ApplicationProxies)
		{
			SearchServiceApplicationProxy searchAppProxy = (SearchServiceApplicationProxy)(object)((appProxy is SearchServiceApplicationProxy) ? appProxy : null);
			if (!((SPPersistedObject)(object)searchAppProxy == (SPPersistedObject)null))
			{
				yield return searchAppProxy;
			}
		}
	}
}
