using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentDeploymentJobOverrideSettings
{
	private SPExportMethodType exportMethod;

	private DateTime exportChangeSinceDate = DateTime.MinValue;

	private bool testRun;

	private string sourceDatabaseSnapshotName;

	public SPExportMethodType ExportMethod
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return exportMethod;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			exportMethod = value;
		}
	}

	public DateTime ExportChangesSinceDate
	{
		get
		{
			return exportChangeSinceDate;
		}
		set
		{
			exportChangeSinceDate = value;
		}
	}

	public bool TestRun
	{
		get
		{
			return testRun;
		}
		set
		{
			testRun = value;
		}
	}

	public string SourceDatabaseSnapshotName
	{
		get
		{
			return sourceDatabaseSnapshotName;
		}
		set
		{
			sourceDatabaseSnapshotName = value;
		}
	}
}
