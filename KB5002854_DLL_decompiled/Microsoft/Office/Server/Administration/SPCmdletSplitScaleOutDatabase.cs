using System;
using System.Globalization;
using System.Management.Automation;
using System.Net;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[Cmdlet("Split", "SPServerScaleOutDatabase", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserFarmAdmin = true)]
internal class SPCmdletSplitScaleOutDatabase : SPCmdlet
{
	private const int DefaultSplitPercentage = 50;

	private const string ParameterSetNewDatabase = "NewDatabase";

	private const string ParameterSetExistingDatabase = "ExistingDatabase";

	private bool shouldInitializeTargetRange;

	[Parameter(Mandatory = true, ParameterSetName = "NewDatabase")]
	[ValidateNotNullOrEmpty]
	public string NewDatabaseName { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "NewDatabase")]
	[ValidateNotNullOrEmpty]
	public string NewDatabaseServer { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "NewDatabase")]
	[ValidateNotNullOrEmpty]
	public string NewDatabaseFailoverServer { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "NewDatabase")]
	[ValidateNotNull]
	public PSCredential NewDatabaseCredentials { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "ExistingDatabase")]
	[ValidateNotNull]
	public SPDatabasePipeBind TargetDatabase { get; set; }

	[Parameter(Mandatory = true)]
	public SPDatabasePipeBind SourceDatabase { get; set; }

	[Parameter(Mandatory = true)]
	public SPServiceApplicationPipeBind SourceServiceApplication { get; set; }

	[Parameter(Mandatory = false)]
	public int SourcePercentage { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter MoveLowerHalf { get; set; }

	public SPCmdletSplitScaleOutDatabase()
	{
		SourcePercentage = 50;
	}

	protected override void InternalValidate()
	{
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		if (((PSCmdlet)this).ParameterSetName == "NewDatabase")
		{
			if (string.IsNullOrEmpty(NewDatabaseName))
			{
				NewDatabaseName = string.Format(CultureInfo.CurrentCulture, "NewScaleOutDatabase_{0}", new object[1] { Guid.NewGuid().ToString("N") });
			}
			if (string.IsNullOrEmpty(NewDatabaseServer))
			{
				NewDatabaseServer = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
			}
			SPServiceApplication val = SourceServiceApplication.Read();
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseServiceApplicationNotFound")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			else
			{
				SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = val as SPScaleOutDatabaseServiceApplicationBase;
				if ((SPPersistedObject)(object)sPScaleOutDatabaseServiceApplicationBase == (SPPersistedObject)null)
				{
					((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabaseServiceApplication")), (ErrorCategory)5, (object)SourceServiceApplication);
					((SPCmdlet)this).SkipProcessCurrentRecord();
				}
			}
		}
		SPDatabase val2 = ((SPCmdletPipeBind<SPDatabase>)(object)SourceDatabase).Read();
		SPScaleOutDatabase sPScaleOutDatabase = null;
		if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseNotFound")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		else
		{
			sPScaleOutDatabase = val2 as SPScaleOutDatabase;
			if ((SPPersistedObject)(object)sPScaleOutDatabase == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabase")), (ErrorCategory)5, (object)SourceDatabase);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
		if (SourcePercentage < 1 || SourcePercentage > 100)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabaseSplitPercentage")), (ErrorCategory)5, (object)SourcePercentage);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (((PSCmdlet)this).ParameterSetName == "ExistingDatabase")
		{
			SPDatabase val3 = ((SPCmdletPipeBind<SPDatabase>)(object)TargetDatabase).Read();
			if ((SPPersistedObject)(object)val3 == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseNotFound")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
				return;
			}
			SPScaleOutDatabase sPScaleOutDatabase2 = val3 as SPScaleOutDatabase;
			if ((SPPersistedObject)(object)sPScaleOutDatabase2 == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabase")), (ErrorCategory)5, (object)TargetDatabase);
				((SPCmdlet)this).SkipProcessCurrentRecord();
				return;
			}
			SPScaleOutDataRange dataRange = sPScaleOutDatabase.GetDataRange();
			SPScaleOutDataRange dataRange2 = sPScaleOutDatabase2.GetDataRange();
			bool flag = false;
			if (dataRange2 != null)
			{
				if (SPScaleOutDatabaseMap.CompareCompositeKey(dataRange2.RangeStart, dataRange.RangeEnd) == 0)
				{
					flag = false;
				}
				else if (SPScaleOutDatabaseMap.CompareCompositeKey(dataRange2.RangeEnd, dataRange.RangeStart) == 0)
				{
					flag = true;
				}
				SwitchParameter moveLowerHalf = MoveLowerHalf;
				if (((SwitchParameter)(ref moveLowerHalf)).IsPresent)
				{
					bool num = flag;
					SwitchParameter moveLowerHalf2 = MoveLowerHalf;
					if (num != ((SwitchParameter)(ref moveLowerHalf2)).ToBool())
					{
						((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(PowershellStringResourceManagerWrapper.GetResourceString("InvalidScaleOutDatabaseDataPartSelection")), (ErrorCategory)5, (object)MoveLowerHalf);
						((SPCmdlet)this).SkipProcessCurrentRecord();
					}
				}
				else
				{
					MoveLowerHalf = SwitchParameter.op_Implicit(flag);
				}
			}
			else
			{
				shouldInitializeTargetRange = true;
				SwitchParameter moveLowerHalf3 = MoveLowerHalf;
				if (!((SwitchParameter)(ref moveLowerHalf3)).IsPresent)
				{
					MoveLowerHalf = SwitchParameter.op_Implicit(false);
				}
			}
		}
		else
		{
			shouldInitializeTargetRange = true;
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		SPScaleOutDatabase sPScaleOutDatabase = ((SPCmdletPipeBind<SPDatabase>)(object)SourceDatabase).Read() as SPScaleOutDatabase;
		SPScaleOutDatabaseServiceApplicationBase sPScaleOutDatabaseServiceApplicationBase = SourceServiceApplication.Read() as SPScaleOutDatabaseServiceApplicationBase;
		SPScaleOutDatabase sPScaleOutDatabase2 = null;
		if (((PSCmdlet)this).ParameterSetName == "NewDatabase")
		{
			NetworkCredential networkCredential = null;
			if (NewDatabaseCredentials != null)
			{
				networkCredential = (NetworkCredential)NewDatabaseCredentials;
			}
			if ((SPPersistedObject)(object)sPScaleOutDatabaseServiceApplicationBase != (SPPersistedObject)null)
			{
				SPDatabaseParameters parameters = SPDatabaseParameters.CreateParameters(NewDatabaseName, NewDatabaseServer, networkCredential, NewDatabaseFailoverServer, (SPDatabaseParameterOptions)0);
				sPScaleOutDatabase2 = sPScaleOutDatabaseServiceApplicationBase.AddDatabase(parameters);
			}
		}
		else
		{
			sPScaleOutDatabase2 = ((SPCmdletPipeBind<SPDatabase>)(object)TargetDatabase).Read() as SPScaleOutDatabase;
		}
		if (shouldInitializeTargetRange)
		{
			SPScaleOutDataRange dataRange = sPScaleOutDatabase.GetDataRange();
			byte[] array = (SwitchParameter.op_Implicit(MoveLowerHalf) ? dataRange.RangeStart : dataRange.RangeEnd);
			sPScaleOutDatabase2.CreateDataRange(array, array);
		}
		try
		{
			SPScaleOutDatabase targetDatabase = sPScaleOutDatabase2;
			int sourcePercentage = SourcePercentage;
			SwitchParameter moveLowerHalf = MoveLowerHalf;
			sPScaleOutDatabase.MoveData(targetDatabase, sourcePercentage, !((SwitchParameter)(ref moveLowerHalf)).ToBool());
		}
		catch (Exception ex)
		{
			SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
			if (ex2 != null && ((Exception)(object)ex2).Data.Contains("IsDataMoveInitializationError") && (bool)((Exception)(object)ex2).Data["IsDataMoveInitializationError"])
			{
				throw;
			}
			throw new SPException(PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseDataMoveFailed"), ex);
		}
		((Cmdlet)this).WriteObject((object)PowershellStringResourceManagerWrapper.GetResourceString("ScaleOutDatabaseMoveSuccessful"));
	}
}
