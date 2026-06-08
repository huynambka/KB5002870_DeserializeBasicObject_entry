using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class FarmAccountIsSharedWithUserServices : SPHealthAnalysisRule
{
	private enum AccountType
	{
		ApplicationPool,
		WindowsService
	}

	private Dictionary<string, AccountType> m_ServiceNames = new Dictionary<string, AccountType>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_FarmAccountIsSharedWithUserServices", new object[0]);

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
			return SPResource.GetString("HealthRule_Explanation_FarmAccountIsSharedWithUserServices", new object[2]
			{
				((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity.Username,
				stringBuilder.ToString()
			});
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_FarmAccountIsSharedWithUserServices", new object[1]
	{
		new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/FarmCredentialManagement.aspx")
	});

	public override SPHealthCategory Category => (SPHealthCategory)1;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override long KnowledgeBaseArticleId => 142685L;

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

	private static SecurityIdentifier GetSecurityIdentifier(SPProcessIdentity processIdentity)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		SecurityIdentifier securityIdentifier = null;
		IdentityType currentIdentityType = processIdentity.CurrentIdentityType;
		switch ((int)currentIdentityType)
		{
		case 1:
			return new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null);
		case 0:
			return new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
		case 2:
			return new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
		case 3:
		{
			NTAccount nTAccount = new NTAccount(processIdentity.Username);
			return (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
		}
		default:
			throw new ArgumentException("processIdentity");
		}
	}

	public override SPHealthCheckStatus Check()
	{
		SecurityIdentifier securityIdentifier = GetSecurityIdentifier(((SPWindowsService)SPFarm.Local.TimerService).ProcessIdentity);
		SPWriterService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWriterService>(SPConstants.VssWriterServiceName);
		foreach (SPService monitoredService in SPService.MonitoredServices)
		{
			SPWindowsService val = (SPWindowsService)(object)((monitoredService is SPWindowsService) ? monitoredService : null);
			SPWebService val2 = (SPWebService)(object)((monitoredService is SPWebService) ? monitoredService : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				if ((SPPersistedObject)(object)val != (SPPersistedObject)(object)SPFarm.Local.TimerService && (SPPersistedObject)(object)val != (SPPersistedObject)(object)value && GetSecurityIdentifier(val.ProcessIdentity) == securityIdentifier)
				{
					m_ServiceNames[((SPPersistedObject)monitoredService).DisplayName] = AccountType.WindowsService;
				}
			}
			else
			{
				if (!((SPPersistedObject)(object)val2 != (SPPersistedObject)null) || !((SPPersistedObject)(object)val2 != (SPPersistedObject)(object)((SPWebApplication)SPAdministrationWebApplication.Local).WebService))
				{
					continue;
				}
				foreach (SPApplicationPool item in (SPPersistedObjectCollection<SPApplicationPool>)(object)val2.ApplicationPools)
				{
					if (GetSecurityIdentifier((SPProcessIdentity)(object)item) == securityIdentifier)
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
