using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Stop", "SPInfoPathFormTemplate", SupportsShouldProcess = true)]
internal sealed class StopFormTemplateCmdlet : SPSetCmdletBase<FormTemplate>
{
	private SPFormTemplatePipeBind _identity;

	private int? _timeLeft;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPFormTemplatePipeBind Identity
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
	[ValidateRange(0, 1440)]
	public int? TimeLeft
	{
		get
		{
			return _timeLeft;
		}
		set
		{
			_timeLeft = value;
		}
	}

	protected override void InternalValidate()
	{
		if (!TimeLeft.HasValue)
		{
			TimeLeft = 0;
		}
		((SPCmdlet)this).InternalValidate();
	}

	protected override void UpdateDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<FormTemplate>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			base.DataObject.Quiesce(TimeSpan.FromMinutes(Convert.ToDouble(TimeLeft.Value)));
			((SPPersistedObject)base.DataObject).Update();
		}
	}
}
