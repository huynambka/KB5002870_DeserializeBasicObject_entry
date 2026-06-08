using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("New", "SPStateServiceApplication")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewStateServiceApplicationCmdlet : SPNewCmdletBase<StateServiceApplication>
{
	private string _name;

	private SPStateDatabasePipeBind _database;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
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

	[Parameter(Mandatory = false, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public SPStateDatabasePipeBind Database
	{
		get
		{
			return _database;
		}
		set
		{
			_database = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override StateServiceApplication CreateDataObject()
	{
		string errorMessage = null;
		StateDatabase stateDatabase = null;
		if (!StateService.GetService(SPFarm.Local).ValidateNewServiceApplicationName(Name, ref errorMessage))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(errorMessage, "Name"), (ErrorCategory)5, (object)this);
		}
		if (Database != null)
		{
			stateDatabase = ((SPCmdletPipeBind<StateDatabase>)Database).Read();
			if ((SPPersistedObject)(object)stateDatabase == (SPPersistedObject)null)
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ObjectNotFound"), "Database"), (ErrorCategory)5, (object)this);
			}
		}
		StateServiceApplication stateServiceApplication = (StateServiceApplication)(object)((IServiceAdministration)StateService.GetService(SPFarm.Local)).CreateApplication(Name, typeof(StateServiceApplication), (SPServiceProvisioningContext)null);
		if ((SPPersistedObject)(object)stateDatabase != (SPPersistedObject)null)
		{
			stateServiceApplication.Databases.Add(stateDatabase);
		}
		return stateServiceApplication;
	}
}
