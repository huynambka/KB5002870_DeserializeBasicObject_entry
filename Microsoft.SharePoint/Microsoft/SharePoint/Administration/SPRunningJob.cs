using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009AC RID: 2476
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRunningJob
	{
		// Token: 0x06006640 RID: 26176 RVA: 0x003037A0 File Offset: 0x003019A0
		internal SPRunningJob(SPRunningJobCollection runjobs, Guid serverId, Guid serviceId, Guid webApplicationId, Guid jobDefintionId, string jobDefintionTitle, SPRunningJobStatus status, DateTime startTime, int percentageDone)
		{
			this.m_runjobs = runjobs;
			this.m_serverId = serverId;
			this.m_serviceId = serviceId;
			this.m_webApplicationId = webApplicationId;
			this.m_jobDefinitionId = jobDefintionId;
			this.m_jobDefinitionTitle = jobDefintionTitle;
			this.m_status = status;
			this.m_startTime = startTime;
			this.m_percentageDone = percentageDone;
			if (this.m_serverId != Guid.Empty)
			{
				SPServer spserver = SPFarm.Local.Servers[this.m_serverId];
				if (spserver != null)
				{
					this.m_serverName = spserver.DisplayName;
				}
			}
		}

		// Token: 0x17001D04 RID: 7428
		// (get) Token: 0x06006641 RID: 26177 RVA: 0x00303840 File Offset: 0x00301A40
		public SPPersistedObject Parent
		{
			get
			{
				if (this.WebApplicationId == Guid.Empty)
				{
					return this.m_runjobs.Parent.Farm.GetObject(this.ServiceId);
				}
				return this.m_runjobs.Parent.Farm.GetObject(this.WebApplicationId);
			}
		}

		// Token: 0x17001D05 RID: 7429
		// (get) Token: 0x06006642 RID: 26178 RVA: 0x00303896 File Offset: 0x00301A96
		public Guid ServiceId
		{
			get
			{
				return this.m_serviceId;
			}
		}

		// Token: 0x17001D06 RID: 7430
		// (get) Token: 0x06006643 RID: 26179 RVA: 0x0030389E File Offset: 0x00301A9E
		public Guid WebApplicationId
		{
			get
			{
				return this.m_webApplicationId;
			}
		}

		// Token: 0x17001D07 RID: 7431
		// (get) Token: 0x06006644 RID: 26180 RVA: 0x003038A8 File Offset: 0x00301AA8
		public SPJobDefinition JobDefinition
		{
			get
			{
				if (this.WebApplicationId == Guid.Empty)
				{
					return (this.Parent as SPService).JobDefinitions[this.JobDefinitionId];
				}
				return (this.Parent as SPWebApplication).JobDefinitions[this.JobDefinitionId];
			}
		}

		// Token: 0x17001D08 RID: 7432
		// (get) Token: 0x06006645 RID: 26181 RVA: 0x003038FE File Offset: 0x00301AFE
		public Guid JobDefinitionId
		{
			get
			{
				return this.m_jobDefinitionId;
			}
		}

		// Token: 0x17001D09 RID: 7433
		// (get) Token: 0x06006646 RID: 26182 RVA: 0x00303906 File Offset: 0x00301B06
		public string JobDefinitionTitle
		{
			get
			{
				return this.m_jobDefinitionTitle;
			}
		}

		// Token: 0x17001D0A RID: 7434
		// (get) Token: 0x06006647 RID: 26183 RVA: 0x0030390E File Offset: 0x00301B0E
		public string ServerName
		{
			get
			{
				return this.m_serverName;
			}
		}

		// Token: 0x17001D0B RID: 7435
		// (get) Token: 0x06006648 RID: 26184 RVA: 0x00303916 File Offset: 0x00301B16
		public SPRunningJobStatus Status
		{
			get
			{
				return this.m_status;
			}
		}

		// Token: 0x17001D0C RID: 7436
		// (get) Token: 0x06006649 RID: 26185 RVA: 0x0030391E File Offset: 0x00301B1E
		public DateTime StartTime
		{
			get
			{
				return this.m_startTime;
			}
		}

		// Token: 0x17001D0D RID: 7437
		// (get) Token: 0x0600664A RID: 26186 RVA: 0x00303926 File Offset: 0x00301B26
		public int PercentageDone
		{
			get
			{
				return this.m_percentageDone;
			}
		}

		// Token: 0x17001D0E RID: 7438
		// (get) Token: 0x0600664B RID: 26187 RVA: 0x00303930 File Offset: 0x00301B30
		public Guid? TargetInstanceId
		{
			get
			{
				Guid? guid = null;
				if (SPConfigurationDatabase.Local.SupportsGetTimerTargetInstanceId)
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetTimerTargetInstanceId(new Guid?(this.m_jobDefinitionId)))
					{
						using (SqlDataReader sqlDataReader = SPConfigurationDatabase.Local.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
						{
							if (sqlDataReader.Read())
							{
								guid = new Guid?(sqlDataReader.GetGuid(0));
							}
						}
					}
				}
				return guid;
			}
		}

		// Token: 0x04003D09 RID: 15625
		private SPRunningJobCollection m_runjobs;

		// Token: 0x04003D0A RID: 15626
		private Guid m_serviceId;

		// Token: 0x04003D0B RID: 15627
		private Guid m_webApplicationId;

		// Token: 0x04003D0C RID: 15628
		private Guid m_jobDefinitionId;

		// Token: 0x04003D0D RID: 15629
		private string m_jobDefinitionTitle;

		// Token: 0x04003D0E RID: 15630
		private Guid m_serverId;

		// Token: 0x04003D0F RID: 15631
		private string m_serverName = string.Empty;

		// Token: 0x04003D10 RID: 15632
		private DateTime m_startTime;

		// Token: 0x04003D11 RID: 15633
		private int m_percentageDone;

		// Token: 0x04003D12 RID: 15634
		private SPRunningJobStatus m_status;
	}
}
