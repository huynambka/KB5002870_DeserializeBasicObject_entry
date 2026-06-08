using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Stop", "SPEnterpriseSearchQueryAndSiteSettingsServiceInstance", SupportsShouldProcess = true)]
internal sealed class StopSearchQueryAndSiteSettingsServiceInstance : SPCmdlet
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SearchQueryAndSiteSettingsServiceInstancePipeBind Identity
	{
		get
		{
			return (SearchQueryAndSiteSettingsServiceInstancePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SearchQueryAndSiteSettingsServiceInstance val = null;
		if (Identity != null)
		{
			val = ((SPCmdletPipeBind<SearchQueryAndSiteSettingsServiceInstance>)Identity).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if ((SPPersistedObject)(object)((SPServiceInstance)val).Server == (SPPersistedObject)(object)SPServer.Local)
		{
			((SPPersistedObject)val).Unprovision();
			return;
		}
		SPServiceInstanceJobDefinition val2 = new SPServiceInstanceJobDefinition((SPServiceInstance)(object)val, false);
		((SPPersistedObject)val2).Update(true);
	}
}
