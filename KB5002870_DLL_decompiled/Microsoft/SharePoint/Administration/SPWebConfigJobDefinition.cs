using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("8646DD79-4BA5-43d1-A5F8-FA6B134B7EE4")]
internal sealed class SPWebConfigJobDefinition : SPJobDefinition
{
	private const string JobName = "job-webconfig-modification";

	public override string Description => SPResource.GetString("WebConfigModificationJobDescription");

	public override string DisplayName => SPResource.GetString("WebConfigModifyTimerJobTitle");

	public SPWebConfigJobDefinition()
	{
	}

	public SPWebConfigJobDefinition(SPService service)
		: base("job-webconfig-modification", service, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPWebService sPWebService = (SPWebService)base.Service;
		foreach (SPWebApplication webApplication in sPWebService.WebApplications)
		{
			try
			{
				webApplication.ApplyWebConfigModifications();
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS6870.Send(SPResource.GetString("JobExecuteException", "SPWebConfigJobDefinition", base.Id.ToString()), ex.Message);
				ULS.SendTraceTag(946303073u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", ex.StackTrace);
			}
		}
	}
}
