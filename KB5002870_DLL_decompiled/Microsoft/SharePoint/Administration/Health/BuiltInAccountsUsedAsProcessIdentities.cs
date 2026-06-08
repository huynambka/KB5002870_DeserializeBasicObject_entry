using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class BuiltInAccountsUsedAsProcessIdentities : SPHealthAnalysisRule
{
	private enum AccountType
	{
		ApplicationPool,
		WindowsService
	}

	private Dictionary<string, AccountType> m_ServiceNames = new Dictionary<string, AccountType>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_BuiltInAccountsUsedAsProcessIdentities", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, AccountType> serviceName in m_ServiceNames)
			{
				stringBuilder.AppendFormat("\t{0}", serviceName.Key);
				stringBuilder.AppendLine((serviceName.Value == AccountType.ApplicationPool) ? " (Application Pool)" : "(Windows Service)");
			}
			return SPResource.GetString("HealthRule_Explanation_BuiltInAccountsUsedAsProcessIdentities", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_FarmAccountIsSharedWithUserServices", new object[1]
	{
		new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/FarmCredentialManagement.aspx")
	});

	public override long KnowledgeBaseArticleId => 142699L;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)2;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Invalid comparison between Unknown and I4
		SPServer local = SPServer.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null && (int)local.Role == 3)
		{
			ULS.SendTraceTag(7905484u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			return (SPHealthCheckStatus)0;
		}
		SPTracingService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPTracingService>(SPConstants.TraceServiceName);
		foreach (SPService monitoredService in SPService.MonitoredServices)
		{
			SPWindowsService val = (SPWindowsService)(object)((monitoredService is SPWindowsService) ? monitoredService : null);
			SPWebService val2 = (SPWebService)(object)((monitoredService is SPWebService) ? monitoredService : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				if ((SPPersistedObject)(object)val != (SPPersistedObject)(object)value && (int)val.ProcessIdentity.CurrentIdentityType != 3)
				{
					m_ServiceNames[((SPPersistedObject)val).DisplayName] = AccountType.WindowsService;
				}
			}
			else
			{
				if (!((SPPersistedObject)(object)val2 != (SPPersistedObject)null))
				{
					continue;
				}
				foreach (SPApplicationPool item in (SPPersistedObjectCollection<SPApplicationPool>)(object)val2.ApplicationPools)
				{
					if ((int)((SPProcessIdentity)item).CurrentIdentityType != 3)
					{
						m_ServiceNames[((SPPersistedObject)item).DisplayName] = AccountType.ApplicationPool;
					}
				}
			}
		}
		if (m_ServiceNames.Count != 0)
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}
}
