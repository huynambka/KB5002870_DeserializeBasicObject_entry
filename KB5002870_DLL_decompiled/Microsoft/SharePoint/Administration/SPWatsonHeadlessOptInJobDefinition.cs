using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("3144ED38-69E9-46ec-B89F-3037F8FFD1A9")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPWatsonHeadlessOptInJobDefinition : SPAdministrationServiceJobDefinition
{
	public override string Description => SPResource.GetString("WatsonHeadlessOptInJobDescription");

	public override string DisplayName => SPResource.GetString("WatsonHeadlessOptInTimerJobTitle");

	public SPWatsonHeadlessOptInJobDefinition()
	{
	}

	public SPWatsonHeadlessOptInJobDefinition(string name, SPService service, SPServer server)
		: base(name, service, server, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			bool errorReportingAutomaticUpload = SPDiagnosticsService.Local.ErrorReportingAutomaticUpload;
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationServiceUtilities.SetWatsonHeadless(errorReportingAutomaticUpload);
				return;
			}
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoSetWatsonHeadless(errorReportingAutomaticUpload);
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS5399.Send(SPResource.GetString("UnableToExecuteWatsonHeadlessOptInJob", ex.Message));
			throw;
		}
	}
}
