using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("7B7A5238-BD7E-4408-98BC-2C65C46A542C")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPWindowsServiceCredentialDeploymentJobDefinition : SPJobDefinition
{
	public override string DisplayName => SPResource.GetString("WindowsServiceCredentialDeploymentJobTitle", base.Service.Name);

	public override string Description => SPResource.GetString("WindowsServiceCredentialDeploymentJobDescription");

	public SPWindowsServiceCredentialDeploymentJobDefinition()
	{
	}

	public SPWindowsServiceCredentialDeploymentJobDefinition(SPWindowsService service)
		: base("windows-service-credentials-" + service.Name, service, null, SPJobLockType.None)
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
		ULS.SendTraceTag(926037097u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPWindowsServiceCredentialDeploymentJobDefinition.Execute({0},{1},{2})", new object[3]
		{
			Name,
			base.Service.Name,
			SPServer.Local.DisplayName
		}));
		SPWindowsService winSvc = base.Service as SPWindowsService;
		SPCredentialDeployment.ProvisionWindowsServiceCredentials(winSvc);
		ULS.SendTraceTag(926245498u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPWindowsServiceCredentialDeploymentJobDefinition.Execute");
	}
}
