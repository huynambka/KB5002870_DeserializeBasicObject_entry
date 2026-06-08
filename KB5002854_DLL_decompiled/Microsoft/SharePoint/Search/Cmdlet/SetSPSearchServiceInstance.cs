using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Search.Administration;

namespace Microsoft.SharePoint.Search.Cmdlet;

[Cmdlet("Set", "SPSearchServiceInstance")]
internal sealed class SetSPSearchServiceInstance : SPSetCmdletBase<SPSearchServiceInstance>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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
	public string ProxyType
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["ProxyType"];
		}
		set
		{
			((SPCmdlet)this).Fields["ProxyType"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SPSearchServiceInstance>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (ProxyType != null)
		{
			base.DataObject.ProxyType = (ProxyType)Enum.Parse(typeof(ProxyType), ProxyType, ignoreCase: true);
		}
		((SPPersistedObject)base.DataObject).Update();
	}
}
