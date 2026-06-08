using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("1AB5620D-6C3F-454b-8E13-7C8FC1126B14")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAdminAppPoolCredentialDeploymentJobDefinition : SPAdministrationServiceJobDefinition
{
	internal new const string Name = "job-admin-apppool-change";

	[Persisted]
	private SPManagedAccount m_Account;

	public override string DisplayName => SPResource.GetString("AdminAppPoolCredentialDeploymentJobTitle");

	public override string Description => SPResource.GetString("AdminAppPoolCredentialDeploymentDescription");

	public SPManagedAccount Account
	{
		get
		{
			return m_Account;
		}
		set
		{
			m_Account = value;
		}
	}

	public SPAdminAppPoolCredentialDeploymentJobDefinition()
	{
	}

	public SPAdminAppPoolCredentialDeploymentJobDefinition(SPFarm farm)
		: base("job-admin-apppool-change", farm.TimerService, null, SPJobLockType.None)
	{
		base.SkipOriginatingServer = true;
	}

	protected override void Validate()
	{
		if (!(base.Schedule is SPOneTimeSchedule))
		{
			throw new SPException(SPResource.GetString("ScheduleNotAllowed"));
		}
		base.Validate();
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(943208569u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPAdminAppPoolCredentialDeploymentJobDefinition.Execute({0})", new object[1] { SPServer.Local.DisplayName }));
		bool isRunningInTimer = SPSecurity.CurrentProcessIsTimerService();
		if (!m_Account.DeployFarmAdminCredentials(throwIfNoAdminPool: false, isRunningInTimer))
		{
			throw new SPException(SPResource.GetString("AdminAppPoolCredentialDeploymentError"));
		}
		ULS.SendTraceTag(926037102u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPAdminAppPoolCredentialDeploymentJobDefinition.Execute");
	}
}
