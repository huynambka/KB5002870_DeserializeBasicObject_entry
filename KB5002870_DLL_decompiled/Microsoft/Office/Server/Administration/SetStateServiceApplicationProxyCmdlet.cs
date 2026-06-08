using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Set", "SPStateServiceApplicationProxy", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetStateServiceApplicationProxyCmdlet : SPSetCmdletBase<StateServiceApplicationProxy>
{
	private SPStateServiceApplicationProxyPipeBind _identity;

	private string _name;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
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

	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override void UpdateDataObject()
	{
		string errorMessage = null;
		base.DataObject = ((SPCmdletPipeBind<StateServiceApplicationProxy>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ObjectNotFound"), "Identity"), (ErrorCategory)5, (object)this);
		}
		if (Name != ((SPPersistedObject)base.DataObject).Name && !StateServiceProxy.GetServiceProxy(SPFarm.Local).ValidateNewServiceApplicationProxyName(Name, ref errorMessage))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(errorMessage, "Name"), (ErrorCategory)5, (object)this);
		}
		if (Name != null)
		{
			((SPPersistedObject)base.DataObject).Name = Name;
			((SPPersistedObject)base.DataObject).Update();
		}
	}
}
