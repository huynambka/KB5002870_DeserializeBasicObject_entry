using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet("Get", "SPContentDeploymentPath")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletGetContentDeploymentPath : SPGetCmdletBase<ContentDeploymentPath>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SPContentDeploymentPathPipeBind Identity
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPContentDeploymentPathPipeBind>("Identity");
		}
		set
		{
			((SPCmdlet)this).SetProp("Identity", (object)value);
		}
	}

	protected override IEnumerable<ContentDeploymentPath> RetrieveDataObjects()
	{
		IEnumerable<ContentDeploymentPath> enumerable = null;
		if (Identity != null)
		{
			List<ContentDeploymentPath> list = new List<ContentDeploymentPath>();
			ContentDeploymentPath item = ((SPCmdletPipeBind<ContentDeploymentPath>)Identity).Read();
			list.Add(item);
			return list;
		}
		return ContentDeploymentPath.GetAllPaths();
	}
}
