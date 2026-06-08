using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help;

[Guid("FF3D0E64-1B4F-40F9-B149-987534476FDC")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class HelpCollectionInstallerJob : SPServerJobDefinition
{
	internal const string JobNamePrefix = "HcInstall_JobDef";

	[Persisted]
	private string _pathToHelpCollections;

	[Persisted]
	private uint _lcid;

	[Persisted]
	private string[] _helpCabs;

	[Persisted]
	private bool _installOneCollection;

	public override string DisplayName => SPResource.GetString("TimerJobTitleHelpCollectionInstallation", (base.Server != null) ? base.Server.DisplayName : string.Empty);

	public override string Description => SPResource.GetString("TimerJobTitleHelpCollectionInstallationDescription");

	public HelpCollectionInstallerJob()
	{
	}

	public HelpCollectionInstallerJob(string jobName, SPServer server)
		: base(jobName, server)
	{
		_pathToHelpCollections = null;
		_lcid = 0u;
		_helpCabs = null;
	}

	public HelpCollectionInstallerJob(string jobName, SPServer server, string pathToHelpCabDirectory, uint locale, string[] hcCabNames)
		: base(jobName, server)
	{
		_pathToHelpCollections = pathToHelpCabDirectory;
		_lcid = locale;
		_helpCabs = hcCabNames;
	}

	public HelpCollectionInstallerJob(string jobName, SPServer server, string pathToHelpCab)
		: base(jobName, server)
	{
		_pathToHelpCollections = pathToHelpCab;
		_installOneCollection = true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void Execute(SPJobState jobState)
	{
		if (_installOneCollection)
		{
			UpdateProgress(0);
			HelpCollectionManager.InstallOneHelpCollection(_pathToHelpCollections);
			UpdateProgress(100);
			return;
		}
		List<string> helpCabsInPath = HelpCollectionManager.GetHelpCabsInPath(_pathToHelpCollections, _lcid, _helpCabs);
		if (helpCabsInPath.Count == 0)
		{
			return;
		}
		int num = (int)Math.Floor(100.0 / (double)helpCabsInPath.Count);
		int num2 = 0;
		Exception ex = null;
		UpdateProgress(num2);
		foreach (string item in helpCabsInPath)
		{
			try
			{
				HelpCollectionManager.InstallOneHelpCollection(item);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1664579446u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", ex2.ToString());
				ex = ex2;
			}
			num2 += num;
			UpdateProgress(num2);
		}
		if (num2 < 100)
		{
			num2 = 100;
			UpdateProgress(num2);
		}
		if (ex == null)
		{
			return;
		}
		throw ex;
	}
}
