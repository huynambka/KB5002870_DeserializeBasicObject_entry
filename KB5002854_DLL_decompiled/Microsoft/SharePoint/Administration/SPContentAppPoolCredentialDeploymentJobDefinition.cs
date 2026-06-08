using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("829994AF-0041-4d7f-9F68-3229E3FCBD85")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPContentAppPoolCredentialDeploymentJobDefinition : SPJobDefinition
{
	[Persisted]
	private SPApplicationPool m_ApplicationPool;

	public override string DisplayName => SPResource.GetString("ContentAppPoolCredentialDeploymentJobTitle", m_ApplicationPool.Name);

	public override string Description => SPResource.GetString("ContentAppPoolCredentialDeploymentDescription");

	public SPContentAppPoolCredentialDeploymentJobDefinition()
	{
	}

	public SPContentAppPoolCredentialDeploymentJobDefinition(SPApplicationPool pool)
		: base("content-apppool-credentials-" + pool.Name, pool.Parent as SPWebService, null, SPJobLockType.None)
	{
		m_ApplicationPool = pool;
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
		ULS.SendTraceTag(926037099u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPContentAppPoolCredentialDeploymentJobDefinition.Execute({0},{1},{2})", new object[3]
		{
			Name,
			m_ApplicationPool.Name,
			SPServer.Local.DisplayName
		}));
		SPCredentialDeployment.ProvisionApplicationPoolCredentials(m_ApplicationPool);
		ULS.SendTraceTag(926245680u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPContentAppPoolCredentialDeploymentJobDefinition.Execute");
	}
}
