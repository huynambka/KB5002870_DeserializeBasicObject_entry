using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchServiceInstance", SupportsShouldProcess = true)]
internal sealed class SetSearchServiceInstance : SPSetCmdletBase<SearchServiceInstance>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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
	public string DefaultIndexLocation
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DefaultIndexLocation"];
		}
		set
		{
			((SPCmdlet)this).Fields["DefaultIndexLocation"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = ((SPCmdletPipeBind<SearchServiceInstance>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		if (DefaultIndexLocation != null)
		{
			base.DataObject.DefaultIndexLocation = DefaultIndexLocation;
		}
		((SPPersistedObject)base.DataObject).Update();
	}
}
