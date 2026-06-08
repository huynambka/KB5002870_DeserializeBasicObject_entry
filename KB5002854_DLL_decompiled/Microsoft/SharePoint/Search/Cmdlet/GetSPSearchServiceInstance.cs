using System;
using System.Collections.Generic;
using System.IO;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Search.Administration;

namespace Microsoft.SharePoint.Search.Cmdlet;

[Cmdlet("Get", "SPSearchServiceInstance")]
internal sealed class GetSPSearchServiceInstance : SPGetCmdletBase<SPSearchServiceInstance>
{
	private SPFarm farm;

	[Parameter(Mandatory = false, Position = 0)]
	public SPSearchServiceInstancePipeBind Identity
	{
		get
		{
			return (SPSearchServiceInstancePipeBind)((SPCmdlet)this).Fields["Identity"];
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
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		farm = SPFarm.Local;
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2054));
		}
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SPSearchServiceInstance>)Identity).Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		SwitchParameter local = Local;
		if (((SwitchParameter)(ref local)).IsPresent)
		{
			SPSearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SPSearchServiceInstance>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				string message = StringResourceManager.GetString((LocStringId)2076);
				throw new FileNotFoundException(message);
			}
			base.DataObject = value;
		}
	}

	protected override IEnumerable<SPSearchServiceInstance> RetrieveDataObjects()
	{
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			yield return base.DataObject;
			yield break;
		}
		SPSearchService searchService = SPSearchService.GetService(farm);
		if ((SPPersistedObject)(object)searchService == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1349));
		}
		foreach (SPServiceInstance instance in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)searchService).Instances)
		{
			SPSearchServiceInstance sInstance = (SPSearchServiceInstance)(object)((instance is SPSearchServiceInstance) ? instance : null);
			if ((SPPersistedObject)(object)sInstance != (SPPersistedObject)null)
			{
				yield return sInstance;
			}
		}
	}
}
