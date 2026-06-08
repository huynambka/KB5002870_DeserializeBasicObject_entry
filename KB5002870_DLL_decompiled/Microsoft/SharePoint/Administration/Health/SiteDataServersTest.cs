using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SiteDataServersTest : SPHealthAnalysisRule
{
	private Dictionary<SPWebApplication, List<Uri>> m_Failures = new Dictionary<SPWebApplication, List<Uri>>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_SiteDataServersTest", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_SiteDataServersTest", new object[0]));
			foreach (KeyValuePair<SPWebApplication, List<Uri>> failure in m_Failures)
			{
				foreach (Uri item in failure.Value)
				{
					stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_SiteDataServersTest_InvalidCrawlTarget", new object[2]
					{
						HttpUtility.HtmlEncode(item.ToString()),
						((SPPersistedObject)failure.Key).DisplayName
					}));
				}
			}
			return stringBuilder.ToString();
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_SiteDataServersTest", new object[0]);

	public override long KnowledgeBaseArticleId => 259528L;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPWebService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPHealthCheckStatus result = (SPHealthCheckStatus)0;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException();
		}
		if (HasInvalidSiteDataServer(local))
		{
			result = (SPHealthCheckStatus)1;
		}
		return result;
	}

	private bool HasInvalidSiteDataServer(SPFarm farm)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		m_Failures.Clear();
		foreach (SPWebService item in (SPPersistedObjectCollection<SPWebService>)new SPWebServiceCollection(farm))
		{
			foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)item.WebApplications)
			{
				foreach (KeyValuePair<SPUrlZone, List<Uri>> siteDataServer in item2.SiteDataServers)
				{
					List<Uri> value = siteDataServer.Value;
					foreach (Uri item3 in value)
					{
						CheckServer(farm, item2, item3);
					}
				}
			}
		}
		return m_Failures.Count > 0;
	}

	private void CheckServer(SPFarm farm, SPWebApplication webApplication, Uri uri)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		SPServer val = ((SPPersistedObjectCollection<SPServer>)(object)farm.Servers)[uri.Host];
		if (uri.AbsolutePath.Length > 1 || uri.Scheme.ToLower() != "http" || (SPPersistedObject)(object)val == (SPPersistedObject)null || (int)val.Role == 0)
		{
			ULS.SendTraceTag(2426820u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Invalid Uri for SiteDataServers - Uri: [{0}] WebApplication: [{1}] ServerRole: [{2}]", new object[3]
			{
				uri.ToString(),
				((SPPersistedObject)webApplication).DisplayName,
				((SPPersistedObject)(object)val != (SPPersistedObject)null) ? ((object)val.Role).ToString() : "N/A"
			});
			List<Uri> value = null;
			if (!m_Failures.TryGetValue(webApplication, out value))
			{
				value = new List<Uri>();
				m_Failures[webApplication] = value;
			}
			value.Add(uri);
		}
	}
}
