using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchHostController")]
internal sealed class GetHostController : SPGetCmdletBase<SearchRuntimeServiceInstance>
{
	private SPFarm farm;

	[Parameter(Mandatory = false)]
	public SearchServiceInstancePipeBind SearchServiceInstance
	{
		get
		{
			return (SearchServiceInstancePipeBind)((SPCmdlet)this).Fields["SearchServiceInstance"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchServiceInstance"] = value;
		}
	}

	protected override void InternalValidate()
	{
		farm = DataUtility.ResolveFarm();
		if (SearchServiceInstance != null)
		{
			SearchServiceInstance val = ((SPCmdletPipeBind<SearchServiceInstance>)SearchServiceInstance).Read();
			base.DataObject = ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPServiceInstance)val).Server.ServiceInstances).GetValue<SearchRuntimeServiceInstance>();
		}
	}

	protected override IEnumerable<SearchRuntimeServiceInstance> RetrieveDataObjects()
	{
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			yield return base.DataObject;
			yield break;
		}
		SearchRuntimeService service = SearchRuntimeService.GetService(farm);
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null || (int)((SPPersistedObject)service).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1354));
		}
		foreach (SPServiceInstance instance in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)service).Instances)
		{
			SearchRuntimeServiceInstance searchRuntimeServiceInstance = (SearchRuntimeServiceInstance)(object)((instance is SearchRuntimeServiceInstance) ? instance : null);
			if ((SPPersistedObject)(object)searchRuntimeServiceInstance != (SPPersistedObject)null)
			{
				yield return searchRuntimeServiceInstance;
			}
		}
	}
}
