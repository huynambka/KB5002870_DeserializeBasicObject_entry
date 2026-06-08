using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("266F0EE3-922F-440f-9447-BBA8342FA279")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPResourceMeasure : SPPersistedObject, IBackupRestoreConfiguration, IBackupRestore
{
	[Persisted]
	private double minimumThreshold;

	[Persisted]
	private double resourcesPerPoint;

	[Persisted]
	private double resourceAbsoluteLimit;

	[Persisted]
	private Type aggregatorType;

	public double MinimumThreshold
	{
		get
		{
			return minimumThreshold;
		}
		set
		{
			minimumThreshold = value;
		}
	}

	public double ResourcesPerPoint
	{
		get
		{
			return resourcesPerPoint;
		}
		set
		{
			resourcesPerPoint = value;
		}
	}

	public double AbsoluteLimit
	{
		get
		{
			return resourceAbsoluteLimit;
		}
		set
		{
			resourceAbsoluteLimit = value;
		}
	}

	public ulong DiskSizeRequired => 0uL;

	public bool CanSelectForBackup
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	public bool CanSelectForRestore
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool CanBackupRestoreAsConfiguration => true;

	public SPResourceMeasure()
	{
	}

	internal SPResourceMeasure(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	public override void Update()
	{
		if (MinimumThreshold > AbsoluteLimit)
		{
			throw new InvalidOperationException(SPResource.GetString("ResourceMinimumThresholdGreaterThanAbsoluteLimit"));
		}
		base.Update();
	}

	public SPSolutionResourceUsageAggregator CreateAggregator()
	{
		return Activator.CreateInstance(aggregatorType) as SPSolutionResourceUsageAggregator;
	}

	public void SetAggregatorType(SPSolutionResourceUsageAggregator prototypeAggregator)
	{
		aggregatorType = prototypeAggregator.GetType();
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908787u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908788u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 50;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		Verify.ArgumentNotNullTag(1717908789u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 100;
		return true;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908790u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 50;
		SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
		if (service != null)
		{
			SPResourceMeasure child = service.GetChild<SPResourceMeasure>(Name);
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

	public bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908791u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		info.CurrentProgress = 100;
		return true;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		Verify.ArgumentNotNullTag(1717908792u, ULSCat.msoulscat_WSS_UserCode, parent, "parent");
		SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
		sPBackupRestoreObject.Information.ObjectGroup = SPResource.GetString("ResourceMeasuresGroup");
		sPBackupRestoreObject.AddSPPersistedChildren();
	}
}
