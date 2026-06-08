using System;
using System.Management.Automation;
using Microsoft.Office.Server.PowerPoint.Administration;
using Microsoft.Office.Server.PowerPoint.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.PowerPoint.PowerShell;

[Cmdlet("New", "SPPowerPointConversionServiceApplicationProxy", SupportsShouldProcess = true)]
internal sealed class NewSPPowerPointConversionServiceApplicationProxy : SPNewCmdletBase<PowerPointConversionServiceApplicationProxy>
{
	private bool m_addToDefaultGroup;

	private PowerPointConversionServiceApplication m_serviceApplication;

	[Parameter(Mandatory = true, Position = 0)]
	[ValidateLength(1, 128)]
	public string Name { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SPPowerPointConversionServiceApplicationPipeBind ServiceApplication { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter AddToDefaultGroup
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(m_addToDefaultGroup);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			m_addToDefaultGroup = SwitchParameter.op_Implicit(value);
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		PowerPointConversionServiceProxy local = PowerPointConversionServiceProxy.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException("Local PowerPointConversionServiceProxy not found"), (ErrorCategory)7, (object)this);
		}
		string message = null;
		bool flag = true;
		if (!PowerPointConversionServiceApplicationProxy.ValidateName(Name, local, out message))
		{
			flag = false;
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(message), (ErrorCategory)5, (object)this);
		}
		if (ServiceApplication != null)
		{
			m_serviceApplication = ((SPCmdletPipeBind<PowerPointConversionServiceApplication>)ServiceApplication).Read();
		}
		if ((SPPersistedObject)(object)m_serviceApplication == (SPPersistedObject)null)
		{
			flag = false;
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException("Invalid service application specified"), (ErrorCategory)5, (object)this);
		}
		if (!flag)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override PowerPointConversionServiceApplicationProxy CreateDataObject()
	{
		PowerPointConversionServiceApplicationProxy powerPointConversionServiceApplicationProxy = null;
		if (((Cmdlet)this).ShouldProcess(ResourceManager.GetString(Name)))
		{
			powerPointConversionServiceApplicationProxy = PowerPointConversionServiceApplicationProxy.CreateLocal(Name, m_serviceApplication);
			((SPPersistedObject)powerPointConversionServiceApplicationProxy).Provision();
			if (m_addToDefaultGroup)
			{
				SPServiceApplicationProxyGroup obj = SPServiceApplicationProxyGroup.Default;
				obj.Add((SPServiceApplicationProxy)(object)powerPointConversionServiceApplicationProxy);
				((SPPersistedObject)obj).Update();
			}
		}
		return powerPointConversionServiceApplicationProxy;
	}
}
