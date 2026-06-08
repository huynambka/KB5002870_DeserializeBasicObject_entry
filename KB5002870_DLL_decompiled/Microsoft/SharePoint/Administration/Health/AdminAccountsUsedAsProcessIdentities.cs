using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AdminAccountsUsedAsProcessIdentities : SPHealthAnalysisRule
{
	private enum AccountType
	{
		ApplicationPool,
		WindowsService
	}

	private Dictionary<string, AccountType> m_ServiceNames = new Dictionary<string, AccountType>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_AdminAccountsUsedAsProcessIdentities", new object[0]);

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
			return SPResource.GetString("HealthRule_Explanation_AdminAccountsUsedAsProcessIdentities", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_FarmAccountIsSharedWithUserServices", new object[1]
	{
		new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/FarmCredentialManagement.aspx")
	});

	public override SPHealthCategory Category => (SPHealthCategory)1;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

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

	public override long KnowledgeBaseArticleId => 163445L;

	public override bool Enabled => false;

	public override SPHealthCheckStatus Check()
	{
		foreach (SPService monitoredService in SPService.MonitoredServices)
		{
			SPWindowsService val = (SPWindowsService)(object)((monitoredService is SPWindowsService) ? monitoredService : null);
			SPWebService val2 = (SPWebService)(object)((monitoredService is SPWebService) ? monitoredService : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				if (val.ProcessIdentity.IsMemberOfAdminGroup())
				{
					m_ServiceNames[((SPPersistedObject)val).Name] = AccountType.WindowsService;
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
					if (((SPProcessIdentity)item).IsMemberOfAdminGroup())
					{
						m_ServiceNames[((SPPersistedObject)item).Name] = AccountType.ApplicationPool;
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
