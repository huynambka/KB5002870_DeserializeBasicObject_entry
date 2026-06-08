using System;
using System.IdentityModel.Tokens;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SecurityTokenServiceNotAvailable : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("STSHealthCheck_Summary", new object[0]);

	public override string Explanation => SPResource.GetString("STSHealthCheck_Explanation", new object[0]);

	public override string Remedy => SPResource.GetString("STSHealthCheck_Remedy", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 160531L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPSecurityTokenService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPWebApplication val = null;
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)new SPWebServiceCollection(SPFarm.Local))
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				val = item2;
			}
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		try
		{
			SecurityToken securityToken = SPSecurityContext.SecurityTokenForLegacyLoginContext(val.GetResponseUri((SPUrlZone)0));
			if (securityToken != null)
			{
				return (SPHealthCheckStatus)0;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718040954u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SecurityTokenServiceNotAvailable: Error checking BPA rule: {0}.", new object[1] { ex });
		}
		return (SPHealthCheckStatus)1;
	}
}
