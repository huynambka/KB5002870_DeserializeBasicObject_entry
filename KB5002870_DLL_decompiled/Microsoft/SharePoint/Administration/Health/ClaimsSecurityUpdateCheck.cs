using System;
using System.Diagnostics;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ClaimsSecurityUpdateCheck : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_ClaimsSecurityUpdate", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_ClaimsSecurityUpdate", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ClaimsSecurityUpdate", new object[0]);

	public override long KnowledgeBaseArticleId => 184705L;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)1;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		SPWebService contentService = SPWebService.ContentService;
		if ((SPPersistedObject)(object)contentService == (SPPersistedObject)null)
		{
			throw new InvalidOperationException();
		}
		bool flag = false;
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)contentService.WebApplications)
		{
			if (item.UseClaimsAuthentication)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Assembly assembly = Assembly.GetAssembly(typeof(HttpContext));
			if (assembly != null)
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
				if (versionInfo != null)
				{
					Version version = new Version(versionInfo.ProductVersion);
					if (version != null)
					{
						if (version.Major < 2)
						{
							return (SPHealthCheckStatus)1;
						}
						if (version.Major != 2)
						{
							return (SPHealthCheckStatus)0;
						}
						if (version.Minor > 0)
						{
							return (SPHealthCheckStatus)0;
						}
						if (version.Build < 50727)
						{
							return (SPHealthCheckStatus)1;
						}
						if (version.Build > 50727)
						{
							return (SPHealthCheckStatus)0;
						}
						Version version2 = Environment.OSVersion.Version;
						if (version2.Major > 6)
						{
							return (SPHealthCheckStatus)0;
						}
						if (version2.Major == 6 && version2.Minor >= 1)
						{
							if (version.Revision >= 5007)
							{
								return (SPHealthCheckStatus)0;
							}
						}
						else if (version.Revision >= 4435)
						{
							return (SPHealthCheckStatus)0;
						}
					}
				}
			}
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}
}
