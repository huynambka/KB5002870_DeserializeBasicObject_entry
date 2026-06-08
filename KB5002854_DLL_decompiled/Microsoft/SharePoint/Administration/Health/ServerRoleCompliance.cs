using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ServerRoleCompliance : SPRepairableHealthAnalysisRule
{
	private bool m_IsServerCompliant = true;

	private SPServer m_LocalServer;

	private SPServerRoleManager m_ServerRoleManager;

	public override string Summary => SPResource.GetString("HealthRule_Summary_ServerRoleCompliance", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_ServerRoleCompliance", new object[0]);

	public override string Remedy
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Automatic", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Manual_Repair_Intro", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Manual_Repair_Step1", new object[1]
			{
				new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/FarmServers.aspx")
			}));
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Manual_Repair_Step2", new object[0]));
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Manual_Repair_Step3", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Identify_Services_Intro", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Manual_Repair_Step1", new object[1]
			{
				new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/FarmServers.aspx")
			}));
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Manual_Repair_Step2", new object[0]));
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Identify_Services_Step3", new object[0]));
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Identify_Services_Step4", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Reassign_Server_Role_Intro", new object[0]));
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Reassign_Server_Role_Step1", new object[1]
			{
				new Uri(((SPWebApplication)SPAdministrationWebApplication.Local).GetResponseUri((SPUrlZone)0), "/_admin/RoleConversion.aspx")
			}));
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Reassign_Server_Role_Step2", new object[0]));
			stringBuilder.AppendLine(SPResource.GetString("HealthRule_Remedy_ServerRoleCompliance_Reassign_Server_Role_Step3", new object[0]));
			stringBuilder.AppendLine();
			return stringBuilder.ToString();
		}
	}

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override long KnowledgeBaseArticleId => 532348L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.RepairAutomatically = true;
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPTimerService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		m_IsServerCompliant = true;
		m_LocalServer = SPServer.Local;
		if (!SPFarm.Joined)
		{
			ULS.SendTraceTag(7946522u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)15, "This server is not joined to a farm.  Cannot run server role compliance check.");
			throw new InvalidOperationException();
		}
		if ((SPPersistedObject)(object)m_LocalServer == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(7946523u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)15, "This server object is null.  Cannot run server role compliance check.");
			throw new InvalidOperationException();
		}
		if (SPServerRoleManager.IsServerCompliantWithRole(m_LocalServer) == false)
		{
			m_IsServerCompliant = false;
			return (SPHealthCheckStatus)1;
		}
		return (SPHealthCheckStatus)0;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		if (!SPServerRoleManager.IsMinRoleFeatureEnabled())
		{
			ULS.SendTraceTag(7946527u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "MinRole is not available in this farm.  Skipping server role repair.");
			return (SPHealthRepairStatus)2;
		}
		if (!SPFarm.Joined)
		{
			ULS.SendTraceTag(7946528u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)15, "This server is not joined to a farm.  Cannot run server role repair.");
			throw new InvalidOperationException();
		}
		if ((SPPersistedObject)(object)m_LocalServer == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(7946529u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)15, "This server object is null.  Cannot run server role repair.");
			throw new InvalidOperationException();
		}
		if (!m_IsServerCompliant)
		{
			try
			{
				ULS.SendTraceTag(7946530u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Repairing the server configuration on server {0} to comply with the {1} server role.", new object[2]
				{
					((SPPersistedObject)m_LocalServer).Name,
					m_LocalServer.Role
				});
				m_ServerRoleManager = new SPServerRoleManager(m_LocalServer);
				m_ServerRoleManager.ConfigureServer(false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7946531u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Failed to repair the server configuration on server {0}.  Exception: {1}", new object[2]
				{
					((SPPersistedObject)m_LocalServer).Name,
					ex.ToString()
				});
			}
			((SPHealthAnalysisRule)this).Check();
			if (!m_IsServerCompliant)
			{
				return (SPHealthRepairStatus)1;
			}
			return (SPHealthRepairStatus)0;
		}
		return (SPHealthRepairStatus)2;
	}
}
