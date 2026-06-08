using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Search.Cmdlet;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPSearchServicePipeBind : SPCmdletPipeBind<SPSearchService>
{
	private SPSearchService pipedObject;

	public SPSearchServicePipeBind(string inputString)
	{
	}

	public SPSearchServicePipeBind(SPSearchService inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SPSearchService searchService)
	{
		pipedObject = searchService;
	}

	public override SPSearchService Read()
	{
		if ((SPPersistedObject)(object)pipedObject != (SPPersistedObject)null)
		{
			return pipedObject;
		}
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2054));
		}
		SPSearchService service = SPSearchService.GetService(local);
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1349));
		}
		return service;
	}
}
