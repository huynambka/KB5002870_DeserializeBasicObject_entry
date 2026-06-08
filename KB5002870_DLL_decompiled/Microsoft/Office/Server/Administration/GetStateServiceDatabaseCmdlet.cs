using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Get", "SPStateServiceDatabase", SupportsShouldProcess = true, DefaultParameterSetName = "Default")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class GetStateServiceDatabaseCmdlet : SPGetCmdletBase<StateDatabase>
{
	private SPStateDatabasePipeBind _identity;

	private SPStateServiceApplicationPipeBind _app;

	[Alias(new string[] { "Name" })]
	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0, ParameterSetName = "Default")]
	public SPStateDatabasePipeBind Identity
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

	[Alias(new string[] { "Application" })]
	[Parameter(Mandatory = false, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0, ParameterSetName = "ServiceApplication")]
	public SPStateServiceApplicationPipeBind ServiceApplication
	{
		get
		{
			return _app;
		}
		set
		{
			_app = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override IEnumerable<StateDatabase> RetrieveDataObjects()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<StateDatabase>)Identity).Read();
			if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
			{
				return new StateDatabase[1] { base.DataObject };
			}
			return null;
		}
		if (ServiceApplication != null)
		{
			StateServiceApplication stateServiceApplication = ((SPCmdletPipeBind<StateServiceApplication>)ServiceApplication).Read();
			if ((SPPersistedObject)(object)stateServiceApplication != (SPPersistedObject)null)
			{
				return (IEnumerable<StateDatabase>)(object)stateServiceApplication.Databases;
			}
			return null;
		}
		return (IEnumerable<StateDatabase>)new SPPersistedTypeCollection<StateDatabase>(SPFarm.Local);
	}
}
