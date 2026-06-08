using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ServiceIsNotRunning : SPRepairableHealthAnalysisRule
{
	private List<SPWindowsServiceInstance> m_Failures;

	public override string Summary => SPResource.GetString("HealthRule_Summary_ServiceIsNotRunning", new object[0]);

	public override string Explanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPWindowsServiceInstance failure in m_Failures)
			{
				stringBuilder.Append(((SPPersistedObject)((SPServiceInstance)failure).Service).Name);
				stringBuilder.Append(", ");
			}
			if (stringBuilder.Length > 3)
			{
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
			}
			return SPResource.GetString("HealthRule_Explanation_ServiceIsNotRunning", new object[1] { stringBuilder.ToString() });
		}
	}

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_ServiceIsNotRunning", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)3;

	public override long KnowledgeBaseArticleId => 142683L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			val.RepairAutomatically = true;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Invalid comparison between Unknown and I4
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Invalid comparison between Unknown and I4
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		SPServer local = SPServer.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1634154294u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Cannot obtain the local server object.");
			throw new InvalidOperationException();
		}
		m_Failures = new List<SPWindowsServiceInstance>();
		if (!AdminServiceIsOnline())
		{
			ULS.SendTraceTag(1651979380u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Service states cannot be checked because the admin service is not running on the local machine.");
			if ((int)local.Role == 3)
			{
				ULS.SendTraceTag(7905486u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				return (SPHealthCheckStatus)0;
			}
			ULS.SendTraceTag(1651979381u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Service states cannot be checked because the admin service is not running on the local machine.  To enable this check, start the SPAdminV4 service.");
			SPAdministrationServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)local.ServiceInstances).GetValue<SPAdministrationServiceInstance>();
			m_Failures.Add((SPWindowsServiceInstance)(object)value);
			return (SPHealthCheckStatus)1;
		}
		SPWindowsServiceInstanceCollection val = new SPWindowsServiceInstanceCollection(local);
		ULS.SendTraceTag(1634154295u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Found {0} windows service instances on the local machine.", new object[1] { ((SPPersistedObjectCollection<SPWindowsServiceInstance>)(object)val).Count });
		foreach (SPWindowsServiceInstance item in (SPPersistedObjectCollection<SPWindowsServiceInstance>)(object)val)
		{
			SPService service = ((SPServiceInstance)item).Service;
			SPWindowsService val2 = (SPWindowsService)(object)((service is SPWindowsService) ? service : null);
			ULS.SendTraceTag(1634154296u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "Checking the {0} windows service instance.", new object[1] { ((SPPersistedObject)val2).TypeName });
			bool flag;
			bool flag2;
			try
			{
				flag = SPWindowsServiceInstance.IsDisabled(((SPPersistedObject)val2).Name);
				flag2 = !flag && item.IsRunning();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1698259557u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The running status of the {0} service could not be determined.  It may not be in it's expected state.  {1}", new object[2]
				{
					((SPPersistedObject)val2).TypeName,
					ex.Message
				});
				continue;
			}
			if ((int)((SPPersistedObject)item).Status == 0)
			{
				ULS.SendTraceTag(1634154337u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The service should be online.");
				if (flag)
				{
					ULS.SendTraceTag(1634154338u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The service is disabled and should not be.");
					m_Failures.Add(item);
				}
				else if (!flag2)
				{
					ULS.SendTraceTag(1634154339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The service is not running, but should be.");
					m_Failures.Add(item);
				}
			}
			else if (((int)((SPPersistedObject)item).Status == 2 || (int)((SPPersistedObject)item).Status == 1) && !flag)
			{
				ULS.SendTraceTag(1634154340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "The service is not disabled, but should be.");
				m_Failures.Add(item);
			}
		}
		if (m_Failures.Count <= 0)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		if (!AdminServiceIsOnline())
		{
			return (SPHealthRepairStatus)1;
		}
		foreach (SPWindowsServiceInstance failure in m_Failures)
		{
			try
			{
				if ((int)((SPPersistedObject)failure).Status == 0)
				{
					SPWindowsServiceInstance.Enable(((SPPersistedObject)((SPServiceInstance)failure).Service).Name, true);
					failure.Start();
				}
				else if ((int)((SPPersistedObject)failure).Status == 1 || (int)((SPPersistedObject)failure).Status == 2)
				{
					failure.Stop();
					SPWindowsServiceInstance.Disable(((SPPersistedObject)((SPServiceInstance)failure).Service).Name);
				}
			}
			catch (Exception ex)
			{
				result = (SPHealthRepairStatus)1;
				ULS.SendExceptionTag(1634154341u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex, "An error occured while turning the {0} service {1}: {2}", new object[3]
				{
					((SPPersistedObject)((SPServiceInstance)failure).Service).TypeName,
					((int)((SPPersistedObject)failure).Status == 0) ? "on" : "off",
					ex.ToString()
				});
			}
		}
		return result;
	}

	private static bool AdminServiceIsOnline()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		SPAdministrationServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SPAdministrationServiceInstance>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null || (int)((SPPersistedObject)value).Status != 0)
		{
			flag = false;
		}
		else
		{
			try
			{
				flag = ((SPWindowsServiceInstance)value).IsRunning();
			}
			catch (InvalidOperationException)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(1651979382u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "The admin service is not enabled.  Service states cannot be automatically repaired.");
		}
		return flag;
	}
}
