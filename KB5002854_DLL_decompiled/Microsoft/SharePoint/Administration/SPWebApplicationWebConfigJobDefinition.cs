using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("C975D4E8-741C-4EC0-80B4-EBABB429C879")]
internal sealed class SPWebApplicationWebConfigJobDefinition : SPJobDefinition
{
	private const string JobName = "job-webapp-webconfig-modification";

	public override string Description => SPResource.GetString("WebConfigModificationJobDescription");

	public override string DisplayName => SPResource.GetString("WebConfigModifyTimerJobTitle");

	public SPWebApplicationWebConfigJobDefinition()
	{
	}

	public SPWebApplicationWebConfigJobDefinition(SPWebApplication webApp)
		: base("job-webapp-webconfig-modification", webApp, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPWebApplication webApplication = base.WebApplication;
		try
		{
			webApplication.ApplyWebConfigModifications();
		}
		catch (Exception ex)
		{
			ULSEvent.eventULS6870.Send(SPResource.GetString("JobExecuteException", "SPWebApplicationWebConfigJobDefinition", base.Id.ToString()), ex.Message);
			ULS.SendTraceTag(509223580u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception stack trace: {0}", ex.StackTrace);
		}
	}
}
