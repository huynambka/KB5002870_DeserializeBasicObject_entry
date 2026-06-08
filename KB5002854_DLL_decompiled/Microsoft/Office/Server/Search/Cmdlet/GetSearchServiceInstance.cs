using System;
using System.Collections.Generic;
using System.IO;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchServiceInstance")]
internal sealed class GetSearchServiceInstance : SPGetCmdletBase<SearchServiceInstance>
{
	private SPFarm farm;

	[Parameter(Mandatory = false, Position = 0)]
	public SearchServiceInstancePipeBind Identity
	{
		get
		{
			return (SearchServiceInstancePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter Local
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ((SPCmdlet)this).Fields["Local"];
			if (obj == null)
			{
				return new SwitchParameter(false);
			}
			return (SwitchParameter)obj;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).Fields["Local"] = value;
		}
	}

	protected override void InternalValidate()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		farm = DataUtility.ResolveFarm();
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SearchServiceInstance>)Identity).Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		SwitchParameter local = Local;
		if (((SwitchParameter)(ref local)).IsPresent)
		{
			SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new FileNotFoundException(SPResource.GetString(StringResourceManager.GetString((LocStringId)2075), new object[0]));
			}
			base.DataObject = value;
		}
	}

	protected override IEnumerable<SearchServiceInstance> RetrieveDataObjects()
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
		foreach (SPServiceInstance instance in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)searchService).Instances)
		{
			SearchServiceInstance sInstance = (SearchServiceInstance)(object)((instance is SearchServiceInstance) ? instance : null);
			if ((SPPersistedObject)(object)sInstance != (SPPersistedObject)null)
			{
				yield return sInstance;
			}
		}
	}
}
