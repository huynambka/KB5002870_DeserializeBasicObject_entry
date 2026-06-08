using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200091E RID: 2334
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPJobHistory
	{
		// Token: 0x060060E8 RID: 24808 RVA: 0x002DD4C4 File Offset: 0x002DB6C4
		internal SPJobHistory(long historyId, Guid jobDefinitionId, string jobDefinitionTitle, Guid webApplicationId, string webApplicationName, Guid serviceId, Guid serverId, string serverName, SPRunningJobStatus status, DateTime startTime, DateTime endTime, string databaseName, string errorMessage)
		{
			this.m_historyId = historyId;
			this.m_jobDefinitionId = jobDefinitionId;
			this.m_jobDefinitionTitle = jobDefinitionTitle;
			this.m_webApplicationId = webApplicationId;
			this.m_webApplicationName = webApplicationName;
			this.m_serviceId = serviceId;
			this.m_serverId = serverId;
			this.m_serverName = serverName;
			this.m_status = status;
			this.m_startTime = startTime;
			this.m_endTime = endTime;
			this.m_databaseName = databaseName;
			this.m_errorMessage = errorMessage;
		}

		// Token: 0x17001B4B RID: 6987
		// (get) Token: 0x060060E9 RID: 24809 RVA: 0x002DD53C File Offset: 0x002DB73C
		internal long HistoryId
		{
			get
			{
				return this.m_historyId;
			}
		}

		// Token: 0x17001B4C RID: 6988
		// (get) Token: 0x060060EA RID: 24810 RVA: 0x002DD544 File Offset: 0x002DB744
		public Guid JobDefinitionId
		{
			get
			{
				return this.m_jobDefinitionId;
			}
		}

		// Token: 0x17001B4D RID: 6989
		// (get) Token: 0x060060EB RID: 24811 RVA: 0x002DD54C File Offset: 0x002DB74C
		public string JobDefinitionTitle
		{
			get
			{
				return this.m_jobDefinitionTitle;
			}
		}

		// Token: 0x17001B4E RID: 6990
		// (get) Token: 0x060060EC RID: 24812 RVA: 0x002DD554 File Offset: 0x002DB754
		public Guid WebApplicationId
		{
			get
			{
				return this.m_webApplicationId;
			}
		}

		// Token: 0x17001B4F RID: 6991
		// (get) Token: 0x060060ED RID: 24813 RVA: 0x002DD55C File Offset: 0x002DB75C
		public string WebApplicationName
		{
			get
			{
				return this.m_webApplicationName;
			}
		}

		// Token: 0x17001B50 RID: 6992
		// (get) Token: 0x060060EE RID: 24814 RVA: 0x002DD564 File Offset: 0x002DB764
		public Guid ServiceId
		{
			get
			{
				return this.m_serviceId;
			}
		}

		// Token: 0x17001B51 RID: 6993
		// (get) Token: 0x060060EF RID: 24815 RVA: 0x002DD56C File Offset: 0x002DB76C
		public Guid ServerId
		{
			get
			{
				return this.m_serverId;
			}
		}

		// Token: 0x17001B52 RID: 6994
		// (get) Token: 0x060060F0 RID: 24816 RVA: 0x002DD574 File Offset: 0x002DB774
		public string ServerName
		{
			get
			{
				return this.m_serverName;
			}
		}

		// Token: 0x17001B53 RID: 6995
		// (get) Token: 0x060060F1 RID: 24817 RVA: 0x002DD57C File Offset: 0x002DB77C
		public SPRunningJobStatus Status
		{
			get
			{
				return this.m_status;
			}
		}

		// Token: 0x17001B54 RID: 6996
		// (get) Token: 0x060060F2 RID: 24818 RVA: 0x002DD584 File Offset: 0x002DB784
		public DateTime StartTime
		{
			get
			{
				return this.m_startTime;
			}
		}

		// Token: 0x17001B55 RID: 6997
		// (get) Token: 0x060060F3 RID: 24819 RVA: 0x002DD58C File Offset: 0x002DB78C
		public DateTime EndTime
		{
			get
			{
				return this.m_endTime;
			}
		}

		// Token: 0x17001B56 RID: 6998
		// (get) Token: 0x060060F4 RID: 24820 RVA: 0x002DD594 File Offset: 0x002DB794
		public string DatabaseName
		{
			get
			{
				return this.m_databaseName;
			}
		}

		// Token: 0x17001B57 RID: 6999
		// (get) Token: 0x060060F5 RID: 24821 RVA: 0x002DD59C File Offset: 0x002DB79C
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
		}

		// Token: 0x040039ED RID: 14829
		private long m_historyId;

		// Token: 0x040039EE RID: 14830
		private Guid m_jobDefinitionId;

		// Token: 0x040039EF RID: 14831
		private string m_jobDefinitionTitle;

		// Token: 0x040039F0 RID: 14832
		private Guid m_webApplicationId;

		// Token: 0x040039F1 RID: 14833
		private string m_webApplicationName;

		// Token: 0x040039F2 RID: 14834
		private Guid m_serviceId;

		// Token: 0x040039F3 RID: 14835
		private Guid m_serverId;

		// Token: 0x040039F4 RID: 14836
		private string m_serverName;

		// Token: 0x040039F5 RID: 14837
		private SPRunningJobStatus m_status;

		// Token: 0x040039F6 RID: 14838
		private DateTime m_startTime;

		// Token: 0x040039F7 RID: 14839
		private DateTime m_endTime;

		// Token: 0x040039F8 RID: 14840
		private string m_databaseName;

		// Token: 0x040039F9 RID: 14841
		private string m_errorMessage;
	}
}
