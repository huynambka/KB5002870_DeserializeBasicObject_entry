using System;
using System.Management.Automation;
using Microsoft.Office.ConversionServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.TranslationServices.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class TranslationServiceApplicationProxySet : SPSetCmdletBase<TranslationServiceApplicationProxy>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public TranslationServiceApplicationProxyPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumGroupSize { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaximumItemCount { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter DefaultProxyGroup { get; set; }

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<TranslationServiceApplicationProxy>)Identity).Read();
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(ResourceHelper.GetString(LocStringId.CmdletServiceAppProxyIdentityInvalid)), (ErrorCategory)5, (object)null);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (!TranslationServiceApplicationSet.Check(MaximumGroupSize, 131072, 10485760, LocStringId.CmdletInvalidMaxGroupSize, out var error) || !TranslationServiceApplicationSet.Check(MaximumItemCount, 1, 40960, LocStringId.CmdletInvalidMaxItemCount, out error))
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(error), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (((Cmdlet)this).ShouldProcess(((SPPersistedObject)base.DataObject).Name))
		{
			if (MaximumGroupSize.HasValue)
			{
				base.DataObject.MaximumGroupSize = MaximumGroupSize.Value;
			}
			if (MaximumItemCount.HasValue)
			{
				base.DataObject.MaximumItemCount = MaximumItemCount.Value;
			}
			Log.TraceTag(1360005u, Log.Category.PowerShell, Log.Level.Info, "Updating config for {1:T}", base.DataObject);
			((SPPersistedObject)base.DataObject).Update();
			SwitchParameter defaultProxyGroup = DefaultProxyGroup;
			if (((SwitchParameter)(ref defaultProxyGroup)).IsPresent)
			{
				Log.TraceTag(1623259u, Log.Category.PowerShell, Log.Level.Info, "Adding {1:T} to the default proxy group", base.DataObject);
				SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
				val.Add((SPServiceApplicationProxy)(object)base.DataObject);
				((SPPersistedObject)val).Update();
			}
		}
	}
}
