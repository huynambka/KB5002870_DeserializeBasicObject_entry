using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal abstract class SPAppDeploymentGroup : Task
{
	private const string PropertyKeyRollbackRestoreSkipped = "RollbackRestoreSkipped";

	private List<SPAppPart> appParts;

	protected SPAppDeploymentGroupTaskData taskState;

	private Guid deploymentId = Guid.Empty;

	private byte[] fingerprint;

	internal IEnumerable<SPAppPart> AppParts
	{
		get
		{
			if (appParts == null)
			{
				appParts = new List<SPAppPart>(4);
			}
			return appParts.AsReadOnly();
		}
	}

	internal virtual Guid DeploymentId
	{
		get
		{
			if (deploymentId == Guid.Empty)
			{
				GenerateDeploymentId();
			}
			return deploymentId;
		}
	}

	protected override ITaskData TaskState
	{
		get
		{
			return taskState;
		}
		set
		{
			SPAppDeploymentGroupTaskData sPAppDeploymentGroupTaskData = value as SPAppDeploymentGroupTaskData;
			taskState = sPAppDeploymentGroupTaskData;
		}
	}

	internal virtual byte[] Fingerprint => (byte[])fingerprint.Clone();

	internal virtual bool RunUpgradeWhenBytesIdentical => false;

	protected bool IsSiteRecycled
	{
		get
		{
			SPContentDatabase contentDatabase = TaskContext.Current.ContentDatabase;
			try
			{
				return contentDatabase.GetDeletedSite(base.SiteId) != null;
			}
			catch (FileNotFoundException)
			{
				return false;
			}
		}
	}

	internal SPAppDeploymentGroup(IEnumerable<SPAppPart> appParts, SPAppDeploymentGroupTaskData taskState)
	{
		if (appParts == null)
		{
			throw new ArgumentNullException("appParts");
		}
		if (taskState == null)
		{
			throw new ArgumentNullException("taskState");
		}
		this.taskState = taskState;
		this.appParts = new List<SPAppPart>(4);
		this.appParts.AddRange(appParts);
		Init();
	}

	public SPAppDeploymentGroup()
	{
	}

	private void Init()
	{
		foreach (SPAppPart appPart in appParts)
		{
			taskState.AppParts.Add(appPart.PathUri, appPart.ManifestRelationshipType);
			appPart.DeploymentGroup = this;
		}
	}

	public abstract override int GetEstimatedDurationMinutes();

	public abstract override TaskSuccess Deploy();

	public abstract override TaskSuccess Rollback();

	public abstract TaskSuccess SetReadOnly();

	public abstract TaskSuccess UnSetReadOnly();

	public abstract TaskSuccess Restore();

	public abstract TaskSuccess RollbackRestore();

	private void GenerateDeploymentId()
	{
		Guid g = Guid.Empty;
		foreach (SPAppPart appPart in AppParts)
		{
			g = SPPackageUtility.XorGuids(g, appPart.AppPartId);
		}
		deploymentId = g;
	}

	internal void CalculateAndStoreFingerprint()
	{
		using (new SPMonitoredScope("SPAppDeploymentGroup: CalculateFingerprint"))
		{
			fingerprint = CalculateFingerprint();
		}
	}

	private byte[] CalculateFingerprint()
	{
		byte[] array = new byte[64];
		foreach (SPAppPart appPart in AppParts)
		{
			byte[] partFingerprint = appPart.GetPartFingerprint();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] ^= partFingerprint[i];
			}
		}
		return array;
	}

	internal override Guid GenerateIsolationKey()
	{
		return DeploymentId;
	}

	protected void SetRollbackRestoreSkippedFlag(bool skipped)
	{
		SetAppInstallationProperty("RollbackRestoreSkipped", skipped ? "true" : "false");
	}
}
