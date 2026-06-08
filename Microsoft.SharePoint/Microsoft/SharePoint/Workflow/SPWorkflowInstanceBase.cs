using System;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024BF RID: 9407
	internal class SPWorkflowInstanceBase : SPWorkflowInstance, IDisposable
	{
		// Token: 0x06016FB8 RID: 94136 RVA: 0x008C5790 File Offset: 0x008C3990
		public SPWorkflowInstanceBase(SPWorkflowHostService host, SPWorkflowEngine engine, SPWorkflow workflow)
		{
			if (engine == null || workflow == null)
			{
				throw new ArgumentNullException("workflow");
			}
			this.m_host = host;
			this.m_engine = engine;
			this.m_workflow = workflow;
			SPWorkflowManager.CheckTrackHttpContextWorkflow(this);
		}

		// Token: 0x17006DF8 RID: 28152
		// (get) Token: 0x06016FB9 RID: 94137 RVA: 0x008C57E2 File Offset: 0x008C39E2
		public SPList ParentList
		{
			get
			{
				return this.m_workflow.ParentList;
			}
		}

		// Token: 0x17006DF9 RID: 28153
		// (get) Token: 0x06016FBA RID: 94138 RVA: 0x008C57EF File Offset: 0x008C39EF
		public SPListItem ParentItem
		{
			get
			{
				return this.m_workflow.ParentItem;
			}
		}

		// Token: 0x06016FBB RID: 94139 RVA: 0x008C57FC File Offset: 0x008C39FC
		public int GetReservedItemId(SPList list, Guid taskId)
		{
			return this.m_workflow.GetReservedItemId(list, taskId, true);
		}

		// Token: 0x17006DFA RID: 28154
		// (get) Token: 0x06016FBC RID: 94140 RVA: 0x008C580C File Offset: 0x008C3A0C
		public SPWorkflowAssociation ParentAssociation
		{
			get
			{
				return this.m_workflow.ParentAssociation;
			}
		}

		// Token: 0x17006DFB RID: 28155
		// (get) Token: 0x06016FBD RID: 94141 RVA: 0x008C5819 File Offset: 0x008C3A19
		public Guid ListId
		{
			get
			{
				return this.m_workflow.ListId;
			}
		}

		// Token: 0x17006DFC RID: 28156
		// (get) Token: 0x06016FBE RID: 94142 RVA: 0x008C5826 File Offset: 0x008C3A26
		public Guid SiteId
		{
			get
			{
				return this.m_workflow.SiteId;
			}
		}

		// Token: 0x17006DFD RID: 28157
		// (get) Token: 0x06016FBF RID: 94143 RVA: 0x008C5833 File Offset: 0x008C3A33
		public Guid WebId
		{
			get
			{
				return this.m_workflow.WebId;
			}
		}

		// Token: 0x17006DFE RID: 28158
		// (get) Token: 0x06016FC0 RID: 94144 RVA: 0x008C5840 File Offset: 0x008C3A40
		public int ItemId
		{
			get
			{
				return this.m_workflow.ItemId;
			}
		}

		// Token: 0x17006DFF RID: 28159
		// (get) Token: 0x06016FC1 RID: 94145 RVA: 0x008C584D File Offset: 0x008C3A4D
		public Guid ItemGuid
		{
			get
			{
				return this.m_workflow.ItemGuid;
			}
		}

		// Token: 0x17006E00 RID: 28160
		// (get) Token: 0x06016FC2 RID: 94146 RVA: 0x008C585A File Offset: 0x008C3A5A
		public int Author
		{
			get
			{
				return this.m_workflow.Author;
			}
		}

		// Token: 0x17006E01 RID: 28161
		// (get) Token: 0x06016FC3 RID: 94147 RVA: 0x008C5867 File Offset: 0x008C3A67
		public SPUser OwnerUser
		{
			get
			{
				return this.m_workflow.OwnerUser;
			}
		}

		// Token: 0x17006E02 RID: 28162
		// (get) Token: 0x06016FC4 RID: 94148 RVA: 0x008C5874 File Offset: 0x008C3A74
		public SPUser AuthorUser
		{
			get
			{
				return this.m_workflow.AuthorUser;
			}
		}

		// Token: 0x17006E03 RID: 28163
		// (get) Token: 0x06016FC5 RID: 94149 RVA: 0x008C5881 File Offset: 0x008C3A81
		public DateTime Modified
		{
			get
			{
				return this.m_workflow.Modified;
			}
		}

		// Token: 0x17006E04 RID: 28164
		// (get) Token: 0x06016FC6 RID: 94150 RVA: 0x008C588E File Offset: 0x008C3A8E
		public DateTime Created
		{
			get
			{
				return this.m_workflow.Created;
			}
		}

		// Token: 0x17006E05 RID: 28165
		// (get) Token: 0x06016FC7 RID: 94151 RVA: 0x008C589B File Offset: 0x008C3A9B
		internal SPWorkflowPendingEventCollection PendingEvents
		{
			get
			{
				return this.m_workflow.PendingEvents;
			}
		}

		// Token: 0x17006E06 RID: 28166
		// (get) Token: 0x06016FC8 RID: 94152 RVA: 0x008C58A8 File Offset: 0x008C3AA8
		public bool IsLocked
		{
			get
			{
				return this.m_workflow.IsLocked;
			}
		}

		// Token: 0x17006E07 RID: 28167
		// (get) Token: 0x06016FC9 RID: 94153 RVA: 0x008C58B5 File Offset: 0x008C3AB5
		public bool IsCompleted
		{
			get
			{
				return this.m_workflow.IsCompleted;
			}
		}

		// Token: 0x17006E08 RID: 28168
		// (get) Token: 0x06016FCA RID: 94154 RVA: 0x008C58C2 File Offset: 0x008C3AC2
		public bool HasNewEvents
		{
			get
			{
				return this.m_workflow.HasNewEvents;
			}
		}

		// Token: 0x17006E09 RID: 28169
		// (get) Token: 0x06016FCB RID: 94155 RVA: 0x008C58CF File Offset: 0x008C3ACF
		public override Guid InstanceId
		{
			get
			{
				return this.m_workflow.InstanceId;
			}
		}

		// Token: 0x17006E0A RID: 28170
		// (get) Token: 0x06016FCC RID: 94156 RVA: 0x008C58DC File Offset: 0x008C3ADC
		public override SPWorkflowState State
		{
			get
			{
				return this.m_workflow.InternalState;
			}
		}

		// Token: 0x06016FCD RID: 94157 RVA: 0x008C58EC File Offset: 0x008C3AEC
		public override void Hydrate()
		{
			lock (base.SyncRoot)
			{
				this.m_dehydrated = false;
				this.m_DoneProcessingEvents.Reset();
			}
		}

		// Token: 0x06016FCE RID: 94158 RVA: 0x008C593C File Offset: 0x008C3B3C
		public override bool IsHydrated()
		{
			return !this.m_dehydrated;
		}

		// Token: 0x06016FCF RID: 94159 RVA: 0x008C5948 File Offset: 0x008C3B48
		public override ManualResetEvent Dehydrate()
		{
			if (!this.m_dehydrated)
			{
				bool flag = false;
				lock (base.SyncRoot)
				{
					if (!this.m_dehydrated)
					{
						this.m_dehydrated = true;
						flag = true;
						if (this.WorkflowHostServices != null)
						{
							this.m_DoneProcessingEvents.Reset();
						}
					}
				}
				if (flag && this.WorkflowHostServices != null && !this.WorkflowHostServices.DehydrateInstance(this))
				{
					this.m_DoneProcessingEvents.Set();
				}
			}
			else
			{
				this.m_DoneProcessingEvents.Set();
			}
			return this.m_DoneProcessingEvents;
		}

		// Token: 0x06016FD0 RID: 94160 RVA: 0x008C59EC File Offset: 0x008C3BEC
		public override bool ProcessMoreEvents()
		{
			bool flag = false;
			lock (base.SyncRoot)
			{
				if (!this.m_disposed && !this.m_dehydrated)
				{
					if (this.m_workflow.CanFetchInstanceData && !this.m_workflow.IsLocked)
					{
						this.m_workflow.MakeDirty();
					}
					if (this.m_workflow.HasInstanceData && this.m_workflow.IsLocked && this.m_workflow.ProcessMoreEvents())
					{
						this.m_DoneProcessingEvents.Reset();
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06016FD1 RID: 94161 RVA: 0x008C5A94 File Offset: 0x008C3C94
		public override void DoneProcessingEvents()
		{
			this.m_dehydrated = this.m_dehydrated | this.m_processingTerminated | this.IsCompleted;
			this.m_DoneProcessingEvents.Set();
		}

		// Token: 0x06016FD2 RID: 94162 RVA: 0x008C5ABC File Offset: 0x008C3CBC
		public override void TerminateProcessing()
		{
			this.m_processingTerminated = true;
		}

		// Token: 0x06016FD3 RID: 94163 RVA: 0x008C5AC5 File Offset: 0x008C3CC5
		public override bool WaitUntilInstanceIdle(TimeSpan timeout)
		{
			return this.m_DoneProcessingEvents.WaitOne(timeout, false);
		}

		// Token: 0x17006E0B RID: 28171
		// (get) Token: 0x06016FD4 RID: 94164 RVA: 0x008C5AD4 File Offset: 0x008C3CD4
		public override Guid TaskListId
		{
			get
			{
				return this.m_workflow.TaskListId;
			}
		}

		// Token: 0x17006E0C RID: 28172
		// (get) Token: 0x06016FD5 RID: 94165 RVA: 0x008C5AE1 File Offset: 0x008C3CE1
		public override Guid HistoryListId
		{
			get
			{
				return this.m_workflow.HistoryListId;
			}
		}

		// Token: 0x17006E0D RID: 28173
		// (get) Token: 0x06016FD6 RID: 94166 RVA: 0x008C5AEE File Offset: 0x008C3CEE
		public override SPList TaskList
		{
			get
			{
				return this.m_workflow.TaskList;
			}
		}

		// Token: 0x17006E0E RID: 28174
		// (get) Token: 0x06016FD7 RID: 94167 RVA: 0x008C5AFB File Offset: 0x008C3CFB
		public override SPList HistoryList
		{
			get
			{
				return this.m_workflow.HistoryList;
			}
		}

		// Token: 0x17006E0F RID: 28175
		// (get) Token: 0x06016FD8 RID: 94168 RVA: 0x008C5B08 File Offset: 0x008C3D08
		public override SPWorkflowHostService WorkflowHostServices
		{
			get
			{
				return this.m_host;
			}
		}

		// Token: 0x17006E10 RID: 28176
		// (get) Token: 0x06016FD9 RID: 94169 RVA: 0x008C5B10 File Offset: 0x008C3D10
		public override SPWorkflowEngine WorkflowEngine
		{
			get
			{
				return this.m_engine;
			}
		}

		// Token: 0x06016FDA RID: 94170 RVA: 0x008C5B18 File Offset: 0x008C3D18
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Dispose()
		{
			try
			{
				if (!this.m_disposed)
				{
					bool flag = false;
					lock (base.SyncRoot)
					{
						if (!this.m_disposed)
						{
							flag = true;
							this.m_disposed = true;
						}
					}
					if (flag)
					{
						SPWorkflowManager.CheckReleaseHttpContextWorkflow(this);
						TimeSpan timeSpan = new TimeSpan(0, 1, 0);
						ManualResetEvent manualResetEvent = this.Dehydrate();
						manualResetEvent.WaitOne(timeSpan, false);
						if (this.m_host != null)
						{
							this.m_host.ReleaseInstance(this.InstanceId);
						}
						if (this.m_host != null && !this.m_host.IsReentrant)
						{
							IDisposable disposable = this.m_host as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
							this.m_host = null;
						}
						if (this.m_engine != null && !this.m_engine.IsReentrant)
						{
							IDisposable disposable2 = this.m_engine as IDisposable;
							if (disposable2 != null)
							{
								disposable2.Dispose();
							}
							this.m_engine = null;
						}
						this.m_DoneProcessingEvents.Set();
					}
				}
			}
			finally
			{
				base.Dispose();
			}
		}

		// Token: 0x0400EF0D RID: 61197
		protected ManualResetEvent m_DoneProcessingEvents = new ManualResetEvent(false);

		// Token: 0x0400EF0E RID: 61198
		private SPWorkflow m_workflow;

		// Token: 0x0400EF0F RID: 61199
		private SPWorkflowEngine m_engine;

		// Token: 0x0400EF10 RID: 61200
		private SPWorkflowHostService m_host;

		// Token: 0x0400EF11 RID: 61201
		private bool m_disposed;

		// Token: 0x0400EF12 RID: 61202
		private bool m_processingTerminated;

		// Token: 0x0400EF13 RID: 61203
		private bool m_dehydrated = true;
	}
}
