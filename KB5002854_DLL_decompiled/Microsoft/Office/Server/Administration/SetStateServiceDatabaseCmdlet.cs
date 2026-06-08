using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Set", "SPStateServiceDatabase", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetStateServiceDatabaseCmdlet : SPSetCmdletBase<StateDatabase>
{
	private SPStateDatabasePipeBind _identity;

	private SPStateServiceApplicationPipeBind _app;

	private int? _weight;

	private PSCredential _creds;

	[Alias(new string[] { "Name" })]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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
	[Parameter(Mandatory = false, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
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

	[Parameter(Mandatory = false)]
	[ValidateRange(1, 10)]
	public int? Weight
	{
		get
		{
			return _weight;
		}
		set
		{
			_weight = value;
		}
	}

	[Parameter(Mandatory = false)]
	public PSCredential DatabaseCredentials
	{
		get
		{
			return _creds;
		}
		set
		{
			_creds = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override void UpdateDataObject()
	{
		StateServiceApplication stateServiceApplication = null;
		base.DataObject = ((SPCmdletPipeBind<StateDatabase>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ObjectNotFound"), "Identity"), (ErrorCategory)5, (object)this);
		}
		if (ServiceApplication != null)
		{
			stateServiceApplication = ((SPCmdletPipeBind<StateServiceApplication>)ServiceApplication).Read();
			if ((SPPersistedObject)(object)stateServiceApplication == (SPPersistedObject)null)
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ObjectNotFound"), "ServiceApplication"), (ErrorCategory)5, (object)this);
			}
		}
		bool flag = false;
		if (_creds != null)
		{
			CreateStateServiceDatabaseCmdlet.GetCredentials(_creds, out var userName, out var password);
			((SPDatabase)base.DataObject).Username = userName;
			((SPDatabase)base.DataObject).Password = password;
			flag = true;
		}
		if (Weight.HasValue)
		{
			flag |= base.DataObject.Weight != Weight;
			base.DataObject.Weight = Weight.Value;
		}
		if ((SPPersistedObject)(object)stateServiceApplication != (SPPersistedObject)null)
		{
			flag |= (SPPersistedObject)(object)base.DataObject.ServiceApplication != (SPPersistedObject)(object)stateServiceApplication;
			base.DataObject.ServiceApplication = stateServiceApplication;
		}
		if (flag)
		{
			((SPPersistedObject)base.DataObject).Update();
		}
	}
}
