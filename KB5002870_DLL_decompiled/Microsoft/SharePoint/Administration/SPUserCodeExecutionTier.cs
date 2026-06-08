using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("2501FF93-B778-4a81-9D60-F72E978B8B22")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeExecutionTier : SPUserCodeProvider, IBackupRestoreConfiguration, IBackupRestore
{
	internal const int MAX_APPDOMAINS_PER_PROCESS = 100;

	[Persisted]
	private double resourceMaxValue;

	[Persisted]
	private int maximumWorkerProcesses = 1;

	[Persisted]
	private int maximumAppDomainsPerProcess = 10;

	[Persisted]
	private int maximumConnectionsPerProcess = 1;

	[Persisted]
	private int priorityPerProcess = 32;

	public double ResourceMaxValue
	{
		get
		{
			return resourceMaxValue;
		}
		set
		{
			resourceMaxValue = value;
		}
	}

	public int MaximumWorkerProcesses
	{
		get
		{
			return maximumWorkerProcesses;
		}
		set
		{
			maximumWorkerProcesses = value;
		}
	}

	public int MaximumAppDomainsPerProcess
	{
		get
		{
			return maximumAppDomainsPerProcess;
		}
		set
		{
			Verify.ArgumentWithinRangeTag(1717908837u, ULSCat.msoulscat_WSS_UserCode, value, "value", 1, 100);
			maximumAppDomainsPerProcess = value;
			if (MaximumAppDomainsPerProcess < MaximumConnectionsPerProcess)
			{
				MaximumConnectionsPerProcess = MaximumAppDomainsPerProcess;
			}
		}
	}

	public int MaximumConnectionsPerProcess
	{
		get
		{
			return maximumConnectionsPerProcess;
		}
		set
		{
			if (value < 1 || value > MaximumAppDomainsPerProcess)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717974372u, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("value", SPResource.GetString("UserCodeTierMaximumConnectionsPerProcessOutOfRange", value, 1, MaximumAppDomainsPerProcess)), null);
			}
			maximumConnectionsPerProcess = value;
		}
	}

	public int PriorityPerProcess
	{
		get
		{
			return priorityPerProcess;
		}
		set
		{
			if (Enum.GetName(typeof(ProcessPriorityClass), value) == null)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			priorityPerProcess = value;
		}
	}

	protected override bool CanSelectForBackupRestore => false;

	public SPUserCodeExecutionTier()
	{
	}

	public SPUserCodeExecutionTier(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908839u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		base.OnRestore(sender, info);
		SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
		if (service != null)
		{
			SPUserCodeExecutionTier child = service.GetChild<SPUserCodeExecutionTier>(Name);
			if (null == child)
			{
				info.ChangePersistedObjectParentId(service.Id);
				Update();
			}
			else
			{
				info.MergeSPPersistedObjectState(child);
				child.Update();
			}
		}
		return true;
	}

	protected override void OnAddBackupObjects(SPBackupRestoreObject self)
	{
		Verify.ArgumentNotNullTag(1717908840u, ULSCat.msoulscat_WSS_UserCode, self, "self");
		self.Information.ObjectGroup = SPResource.GetString("ExecutionTiersGroup");
		self.AddSPPersistedChildren();
	}
}
