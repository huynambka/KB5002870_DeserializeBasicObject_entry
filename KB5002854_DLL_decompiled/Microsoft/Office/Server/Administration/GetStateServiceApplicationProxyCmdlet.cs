using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Get", "SPStateServiceApplicationProxy", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class GetStateServiceApplicationProxyCmdlet : SPGetCmdletBase<StateServiceApplicationProxy>
{
	private class StateServiceApplicationProxyCollection : SPPersistedChildCollection<StateServiceApplicationProxy>
	{
		internal StateServiceApplicationProxyCollection(StateServiceProxy baseServiceProxy)
			: base((SPPersistedObject)(object)baseServiceProxy)
		{
		}
	}

	private SPStateServiceApplicationProxyPipeBind _identity;

	[Alias(new string[] { "Name" })]
	[Parameter(Mandatory = false, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public SPStateServiceApplicationProxyPipeBind Identity
	{
		get
		{
			return _identity;
		}
		set
		{
			_identity = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override IEnumerable<StateServiceApplicationProxy> RetrieveDataObjects()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<StateServiceApplicationProxy>)Identity).Read();
			if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
			{
				return new StateServiceApplicationProxy[1] { base.DataObject };
			}
			return null;
		}
		return (IEnumerable<StateServiceApplicationProxy>)new StateServiceApplicationProxyCollection(StateServiceProxy.GetServiceProxy(SPFarm.Local));
	}
}
