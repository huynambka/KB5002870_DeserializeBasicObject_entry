using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Set", "SPServerScaleOutDatabaseDataSubRange", SupportsShouldProcess = true, DefaultParameterSetName = "AttachedDatabase")]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletSetScaleOutDatabaseDataSubRange : SPCmdlet
{
	private byte[] subRangePoint;

	private bool subRangePointDefined;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "AttachedDatabase")]
	[ValidateNotNull]
	public SPDatabasePipeBind Database { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "UnattachedDatabase")]
	[ValidateNotNullOrEmpty]
	public string ConnectionString { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "UnattachedDatabase")]
	public SwitchParameter IsAzureDatabase { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public SPScaleOutDataRange Range { get; set; }

	[Parameter(Mandatory = false)]
	public byte[] SubRangePoint
	{
		get
		{
			return subRangePoint;
		}
		set
		{
			subRangePoint = value;
			subRangePointDefined = true;
		}
	}

	[Parameter(Mandatory = true)]
	public SPScaleOutDatabaseSubRangeMode SubRangeMode { get; set; }

	[Parameter(Mandatory = true)]
	public bool IsUpperSubRange { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter IgnoreSubRangePointOnBoundary { get; set; }

	protected override void InternalValidate()
	{
		if (((PSCmdlet)this).ParameterSetName == "AttachedDatabase")
		{
			SPDatabase val = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read();
			SPScaleOutDatabase sPScaleOutDatabase = null;
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseNotFound")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			else
			{
				sPScaleOutDatabase = val as SPScaleOutDatabase;
				if ((SPPersistedObject)(object)sPScaleOutDatabase == (SPPersistedObject)null)
				{
					((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabase")), (ErrorCategory)5, (object)Database);
					((SPCmdlet)this).SkipProcessCurrentRecord();
				}
			}
		}
		if (Range == null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseRangeMissing")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (!subRangePointDefined)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseSubRangePointMissing")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		SwitchParameter ignoreSubRangePointOnBoundary = IgnoreSubRangePointOnBoundary;
		if (((SwitchParameter)(ref ignoreSubRangePointOnBoundary)).IsPresent)
		{
			SwitchParameter ignoreSubRangePointOnBoundary2 = IgnoreSubRangePointOnBoundary;
			if (((SwitchParameter)(ref ignoreSubRangePointOnBoundary2)).ToBool())
			{
				if (IsUpperSubRange)
				{
					if (SPScaleOutDatabaseMap.CompareCompositeKey(SubRangePoint, Range.RangeEnd) == 0 && Range.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadWrite)
					{
						return;
					}
				}
				else if (SPScaleOutDatabaseMap.CompareCompositeKey(SubRangePoint, Range.RangeStart) == 0 && Range.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadWrite)
				{
					return;
				}
			}
		}
		if (((PSCmdlet)this).ParameterSetName == "AttachedDatabase")
		{
			SPScaleOutDatabase sPScaleOutDatabase = ((SPCmdletPipeBind<SPDatabase>)(object)Database).Read() as SPScaleOutDatabase;
			if ((SPPersistedObject)(object)sPScaleOutDatabase != (SPPersistedObject)null)
			{
				DateTime uTCDateTime = sPScaleOutDatabase.GetUTCDateTime();
				sPScaleOutDatabase.MarkDataSubRange(SubRangePoint, SubRangeMode, IsUpperSubRange, Range.RangeStart, Range.RangeEnd, IsUpperSubRange ? Range.UpperSubRangePoint : Range.LowerSubRangePoint, IsUpperSubRange ? Range.UpperSubRangeMode : Range.LowerSubRangeMode, IsUpperSubRange ? Range.LowerSubRangePoint : Range.UpperSubRangePoint, IsUpperSubRange ? Range.LowerSubRangeMode : Range.UpperSubRangeMode, SPScaleOutDatabaseMajorAction.Recovery, Guid.NewGuid(), 0, uTCDateTime, null);
			}
		}
		else if (((PSCmdlet)this).ParameterSetName == "UnattachedDatabase")
		{
			SwitchParameter isAzureDatabase = IsAzureDatabase;
			int num;
			if (((SwitchParameter)(ref isAzureDatabase)).IsPresent)
			{
				SwitchParameter isAzureDatabase2 = IsAzureDatabase;
				num = (((SwitchParameter)(ref isAzureDatabase2)).ToBool() ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool isAzure = (byte)num != 0;
			DateTime uTCDateTime2 = SPScaleOutDatabase.GetUTCDateTime(ConnectionString, isAzure);
			SPScaleOutDatabase.MarkDataSubRange(SubRangePoint, SubRangeMode, IsUpperSubRange, Range.RangeStart, Range.RangeEnd, IsUpperSubRange ? Range.UpperSubRangePoint : Range.LowerSubRangePoint, IsUpperSubRange ? Range.UpperSubRangeMode : Range.LowerSubRangeMode, IsUpperSubRange ? Range.LowerSubRangePoint : Range.UpperSubRangePoint, IsUpperSubRange ? Range.LowerSubRangeMode : Range.UpperSubRangeMode, SPScaleOutDatabaseMajorAction.Recovery, Guid.NewGuid(), 0, uTCDateTime2, null, ConnectionString, isAzure);
		}
	}
}
