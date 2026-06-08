using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("E376988D-6E2F-45a3-93E0-269721DD69F3")]
internal sealed class SPWebApplicationMigrateUsersJobDefinition : SPFirstAvailableServiceJobDefinition
{
	[Persisted]
	private Guid m_WebApplicationId;

	[Persisted]
	private bool m_ConvertToClaims;

	public override string DisplayName => SPResource.GetString("WebApplicationMigrateUserEventJobTitle", m_WebApplicationId);

	public SPWebApplicationMigrateUsersJobDefinition()
	{
	}

	public SPWebApplicationMigrateUsersJobDefinition(SPWebApplication webApplication, bool convertToClaims)
		: base("WebApplicationMigrateUsers-" + webApplication.Id.ToString(), webApplication.Farm.TimerService)
	{
		m_WebApplicationId = webApplication.Id;
		m_ConvertToClaims = convertToClaims;
	}

	protected override void Validate()
	{
		if (!(base.Schedule is SPOneTimeSchedule))
		{
			throw new SPException(SPResource.GetString("ScheduleNotAllowed"));
		}
		base.Validate();
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute(SPJobState jobState)
	{
		ULS.SendTraceTag(1668231546u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWebApplicationMigrateUsersJob converting WebApplication ID='{0}' {1} claims authentication.", m_WebApplicationId, m_ConvertToClaims ? "to" : "from");
		SPWebApplication sPWebApplication = null;
		try
		{
			SPWebApplicationCollection webApplications = SPFarm.Local.Services.GetValue<SPWebService>(string.Empty).WebApplications;
			sPWebApplication = webApplications[m_WebApplicationId];
			if (sPWebApplication == null)
			{
				throw new ArgumentException("webApplicationId");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1668231728u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPWebApplicationMigrateUsersJob could not find WebApplication with ID='{0}': {1}.", m_WebApplicationId, ex);
			throw;
		}
		try
		{
			string name = WindowsIdentity.GetCurrent().Name;
			NTAccount account = new NTAccount(name);
			sPWebApplication.MigrateUsersToClaims(account, removePermissionsAfter: true);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1668231729u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPWebApplicationMigrateUsersJob encountered an error while processing WebApplication with ID='{0}': {1}.", m_WebApplicationId, ex2);
			throw;
		}
		ULS.SendTraceTag(1668231730u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWebApplicationMigrateUsersJob completed for WebApplication ID='{0}'.", m_WebApplicationId);
	}
}
