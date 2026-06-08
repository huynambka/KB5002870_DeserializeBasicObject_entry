using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Mount", "SPStateServiceDatabase")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class MountStateServiceDatabaseCmdlet : CreateStateServiceDatabaseCmdlet
{
	protected override StateDatabase CreateDataObject()
	{
		StateDatabase stateDatabase = base.CreateDataObject();
		((SPPersistedObject)stateDatabase).Update();
		return stateDatabase;
	}
}
