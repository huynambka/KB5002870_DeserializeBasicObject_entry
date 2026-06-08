using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("New", "SPStateServiceDatabase")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewStateServiceDatabaseCmdlet : CreateStateServiceDatabaseCmdlet
{
	protected override StateDatabase CreateDataObject()
	{
		StateDatabase stateDatabase = base.CreateDataObject();
		((SPPersistedObject)stateDatabase).Provision();
		return stateDatabase;
	}
}
