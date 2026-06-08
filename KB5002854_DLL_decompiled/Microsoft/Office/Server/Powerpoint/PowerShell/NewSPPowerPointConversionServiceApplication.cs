using System;
using System.Management.Automation;
using Microsoft.Office.Server.PowerPoint.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.PowerPoint.PowerShell;

[Cmdlet("New", "SPPowerPointConversionServiceApplication", SupportsShouldProcess = true)]
internal sealed class NewSPPowerPointConversionServiceApplication : SPNewCmdletBase<PowerPointConversionServiceApplication>
{
	private SPIisWebServiceApplicationPool m_applicationPool;

	[Parameter(Mandatory = true, Position = 0)]
	[ValidateLength(1, 128)]
	public string Name { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool { get; set; }

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		PowerPointConversionService local = PowerPointConversionService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException("Local PowerPointConversionService not found"), (ErrorCategory)7, (object)this);
		}
		string message = null;
		bool flag = true;
		if (!PowerPointConversionServiceApplication.ValidateName(Name, local, out message))
		{
			flag = false;
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(message), (ErrorCategory)5, (object)this);
		}
		m_applicationPool = ApplicationPool.Read();
		if ((SPPersistedObject)(object)m_applicationPool == (SPPersistedObject)null)
		{
			flag = false;
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException("Invalid application pool specified"), (ErrorCategory)5, (object)this);
		}
		if (!flag)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override PowerPointConversionServiceApplication CreateDataObject()
	{
		PowerPointConversionServiceApplication powerPointConversionServiceApplication = null;
		if (((Cmdlet)this).ShouldProcess(Name))
		{
			powerPointConversionServiceApplication = PowerPointConversionServiceApplication.CreateLocal(Name, m_applicationPool);
			((SPPersistedObject)powerPointConversionServiceApplication).Provision();
		}
		return powerPointConversionServiceApplication;
	}
}
