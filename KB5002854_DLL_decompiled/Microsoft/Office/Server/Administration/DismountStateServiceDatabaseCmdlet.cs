using System.Management.Automation;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Administration;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class DismountStateServiceDatabaseCmdlet : DeleteStateServiceDatabaseCmdlet
{
	protected override void DeleteDataObject()
	{
		DeleteDataObject(dropDb: false);
	}
}
