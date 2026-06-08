using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AutoUpdateSettings : SPHealthAnalysisRule
{
	private Dictionary<string, bool> m_dictServer = new Dictionary<string, bool>();

	public override string Summary => SPResource.GetString("HealthRule_Summary_AutoUpdateSettings", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_AutoUpdateSettings", new object[0]));
			foreach (KeyValuePair<string, bool> item in m_dictServer)
			{
				if (item.Value)
				{
					stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_AutoUpdateSettings_ServerOn", new object[1] { item.Key }));
				}
				else
				{
					stringBuilder.AppendLine(SPResource.GetString("HealthRule_Explanation_AutoUpdateSettings_ServerOff", new object[1] { item.Key }));
				}
			}
			return stringBuilder.ToString();
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_AutoUpdateSettings", new object[0]);

	public override long KnowledgeBaseArticleId => 142701L;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckStatus Check()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPFarm local = SPFarm.Local;
		bool? flag2 = null;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)local.Servers)
			{
				ULS.SendTraceTag(1684484710u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "checking auto update settings on server [{0}].", new object[1] { ((SPPersistedObject)item).Name });
				SPWebServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)item.ServiceInstances).GetValue<SPWebServiceInstance>();
				if ((SPPersistedObject)(object)value == (SPPersistedObject)null || (int)((SPPersistedObject)value).Status != 0)
				{
					ULS.SendTraceTag(1684484711u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Server [{0}] is not a WFE, skipping.", new object[1] { ((SPPersistedObject)item).Name });
					return (SPHealthCheckStatus)0;
				}
				ULS.SendTraceTag(1684484712u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Server [{0}] AutoUpdateEnabled = [{1}].", new object[2]
				{
					((SPPersistedObject)item).Name,
					item.AutoUpdateEnabled
				});
				m_dictServer[((SPPersistedObject)item).Name] = item.AutoUpdateEnabled;
				if (flag2.HasValue)
				{
					if (flag2 != item.AutoUpdateEnabled)
					{
						flag = true;
					}
				}
				else
				{
					flag2 = item.AutoUpdateEnabled;
				}
			}
		}
		if (flag)
		{
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}
}
