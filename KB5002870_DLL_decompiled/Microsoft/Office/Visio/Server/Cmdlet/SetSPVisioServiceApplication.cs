using System;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Set", "SPVisioServiceApplication", SupportsShouldProcess = true)]
internal sealed class SetSPVisioServiceApplication : SPSetCmdletBase<VisioGraphicsServiceApplication>
{
	private SPIisWebServiceApplicationPool resolvedApplicationPool;

	private SPVisioServiceApplicationPipeBind identity;

	private SPIisWebServiceApplicationPoolPipeBind applicationPool;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	[ValidateNotNullOrEmpty]
	public SPVisioServiceApplicationPipeBind Identity
	{
		get
		{
			return identity;
		}
		set
		{
			identity = value;
		}
	}

	[Parameter(Position = 1, Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	[ValidateNotNullOrEmpty]
	public SPIisWebServiceApplicationPoolPipeBind ServiceApplicationPool
	{
		get
		{
			return applicationPool;
		}
		set
		{
			applicationPool = value;
		}
	}

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	private static Exception ApplicationPoolNotFound => new ArgumentException(StringResourceManager.GetString("ApplicationPoolNotFound"));

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<VisioGraphicsServiceApplication>)Identity).Read();
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
		{
			((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)Identity);
		}
		resolvedApplicationPool = applicationPool.Read();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)resolvedApplicationPool)
		{
			((SPCmdlet)this).ThrowTerminatingError(ApplicationPoolNotFound, (ErrorCategory)5, (object)Identity);
		}
	}

	protected override void UpdateDataObject()
	{
		((SPIisWebServiceApplication)base.DataObject).ApplicationPool = resolvedApplicationPool;
		((SPPersistedObject)base.DataObject).Update(true);
	}
}
