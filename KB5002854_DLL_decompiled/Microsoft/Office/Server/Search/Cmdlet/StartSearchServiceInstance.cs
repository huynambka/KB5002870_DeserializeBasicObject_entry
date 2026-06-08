using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Start", "SPEnterpriseSearchServiceInstance", SupportsShouldProcess = true)]
internal sealed class StartSearchServiceInstance : SPCmdlet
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

	protected override void InternalProcessRecord()
	{
		SearchServiceInstance val = null;
		if (Identity != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceInstance>)Identity).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		SearchAdminUtils.DeployLocalServiceInstance<SearchServiceInstance>(val);
	}
}
