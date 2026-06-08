using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009AD RID: 2477
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRunningJobCollection : SPBaseCollection
	{
		// Token: 0x0600664C RID: 26188 RVA: 0x003039C8 File Offset: 0x00301BC8
		internal SPRunningJobCollection(SPFarm farm)
		{
			this.m_parent = farm;
		}

		// Token: 0x0600664D RID: 26189 RVA: 0x003039D7 File Offset: 0x00301BD7
		internal SPRunningJobCollection(SPService service)
		{
			this.m_parent = service;
		}

		// Token: 0x0600664E RID: 26190 RVA: 0x003039E6 File Offset: 0x00301BE6
		internal SPRunningJobCollection(SPWebApplication webApp)
		{
			this.m_parent = webApp;
		}

		// Token: 0x0600664F RID: 26191 RVA: 0x003039F5 File Offset: 0x00301BF5
		internal SPRunningJobCollection(SPServer server)
		{
			this.m_parent = server;
		}

		// Token: 0x06006650 RID: 26192 RVA: 0x00303A04 File Offset: 0x00301C04
		internal SPRunningJobCollection(SPJobDefinition jobDefinition)
		{
			this.m_parent = jobDefinition;
		}

		// Token: 0x17001D0F RID: 7439
		// (get) Token: 0x06006651 RID: 26193 RVA: 0x00303A13 File Offset: 0x00301C13
		public SPPersistedObject Parent
		{
			get
			{
				return this.m_parent;
			}
		}

		// Token: 0x17001D10 RID: 7440
		// (get) Token: 0x06006652 RID: 26194 RVA: 0x00303A1B File Offset: 0x00301C1B
		[Obsolete("Use Parent as SPService instead.", false)]
		public SPService Service
		{
			get
			{
				return this.m_parent as SPService;
			}
		}

		// Token: 0x17001D11 RID: 7441
		// (get) Token: 0x06006653 RID: 26195 RVA: 0x00303A28 File Offset: 0x00301C28
		[Obsolete("Use Parent as SPWebApplication instead.", false)]
		public SPWebApplication WebApplication
		{
			get
			{
				return this.m_parent as SPWebApplication;
			}
		}

		// Token: 0x17001D12 RID: 7442
		// (get) Token: 0x06006654 RID: 26196 RVA: 0x00303A35 File Offset: 0x00301C35
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureRunningJobsData();
				return this.m_runningJobs.Count;
			}
		}

		// Token: 0x17001D13 RID: 7443
		// (get) Token: 0x06006655 RID: 26197 RVA: 0x00303A48 File Offset: 0x00301C48
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bRunningJobsDataInited;
			}
		}

		// Token: 0x06006656 RID: 26198 RVA: 0x00303A53 File Offset: 0x00301C53
		internal override void Undirty()
		{
			this.EnsureRunningJobsData();
		}

		// Token: 0x06006657 RID: 26199 RVA: 0x00303A5B File Offset: 0x00301C5B
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x17001D14 RID: 7444
		public SPRunningJob this[int index]
		{
			get
			{
				this.EnsureRunningJobsData();
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.m_runningJobs[index];
			}
		}

		// Token: 0x06006659 RID: 26201 RVA: 0x00303A8C File Offset: 0x00301C8C
		public SPRunningJob GetInstance(Guid jobDefinitionId, string serverName)
		{
			this.EnsureRunningJobsData();
			foreach (SPRunningJob sprunningJob in this.m_runningJobs)
			{
				if (sprunningJob.JobDefinitionId == jobDefinitionId && sprunningJob.ServerName == serverName)
				{
					return sprunningJob;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x0600665A RID: 26202 RVA: 0x00303B08 File Offset: 0x00301D08
		private void EnsureRunningJobsData()
		{
			if (this.m_bRunningJobsDataInited)
			{
				return;
			}
			this.m_runningJobs = new List<SPRunningJob>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_GetTimerRunningJobs((this.Parent as SPService != null) ? new Guid?(this.Parent.Id) : null, (this.Parent as SPWebApplication != null) ? new Guid?(this.Parent.Id) : null, (this.Parent as SPServer != null) ? new Guid?(this.Parent.Id) : null, (this.Parent as SPJobDefinition != null) ? new Guid?(this.Parent.Id) : null))
			{
				using (SqlDataReader sqlDataReader = SPConfigurationDatabase.Local.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						int @int = sqlDataReader.GetInt32(7);
						int int2 = sqlDataReader.GetInt32(8);
						double num = (double)@int / (double)int2 * 100.0;
						if (@int < int2 && !sqlDataReader.IsDBNull(9))
						{
							int int3 = sqlDataReader.GetInt32(9);
							num += (double)(int3 / int2);
						}
						int num2 = (int)num;
						if (num2 < 0)
						{
							num2 = 0;
						}
						else if (num2 > 100)
						{
							num2 = 100;
						}
						Guid guid = Guid.Empty;
						if (!sqlDataReader.IsDBNull(1))
						{
							guid = sqlDataReader.GetGuid(1);
						}
						this.m_runningJobs.Add(new SPRunningJob(this, sqlDataReader.GetGuid(4), sqlDataReader.GetGuid(0), guid, sqlDataReader.GetGuid(2), sqlDataReader.GetString(3), (SPRunningJobStatus)sqlDataReader.GetInt32(5), sqlDataReader.GetDateTime(6), num2));
					}
				}
			}
			this.m_bRunningJobsDataInited = true;
		}

		// Token: 0x04003D13 RID: 15635
		private SPPersistedObject m_parent;

		// Token: 0x04003D14 RID: 15636
		private List<SPRunningJob> m_runningJobs;

		// Token: 0x04003D15 RID: 15637
		private bool m_bRunningJobsDataInited;

		// Token: 0x020009AE RID: 2478
		internal enum RunningJobFields
		{
			// Token: 0x04003D17 RID: 15639
			Min,
			// Token: 0x04003D18 RID: 15640
			ServiceId = 0,
			// Token: 0x04003D19 RID: 15641
			WebApplicationId,
			// Token: 0x04003D1A RID: 15642
			JobDefinitionId,
			// Token: 0x04003D1B RID: 15643
			JobDefinitionTitle,
			// Token: 0x04003D1C RID: 15644
			ServerId,
			// Token: 0x04003D1D RID: 15645
			Status,
			// Token: 0x04003D1E RID: 15646
			StartTime,
			// Token: 0x04003D1F RID: 15647
			CurrentTarget,
			// Token: 0x04003D20 RID: 15648
			TargetCount,
			// Token: 0x04003D21 RID: 15649
			CurrentTargetPercentDone,
			// Token: 0x04003D22 RID: 15650
			Max
		}
	}
}
