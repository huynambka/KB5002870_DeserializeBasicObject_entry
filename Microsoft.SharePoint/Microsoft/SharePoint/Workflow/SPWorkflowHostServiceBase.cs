using System;
using System.IO;
using System.Threading;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C2 RID: 9410
	internal class SPWorkflowHostServiceBase : SPWorkflowHostService
	{
		// Token: 0x06016FEF RID: 94191 RVA: 0x008C5D94 File Offset: 0x008C3F94
		internal SPWorkflowHostServiceBase(string hostId, SPSite parentSite, SPWeb parentWeb, SPWorkflowManager manager, SPWorkflowEngine engine)
		{
			if (manager == null || hostId == null || hostId.Length == 0 || parentSite == null)
			{
				throw new ArgumentException();
			}
			this.m_manager = manager;
			this.m_parentSite = parentSite;
			this.m_parentWeb = parentWeb;
			this.m_engine = engine;
			this.m_hostId = hostId;
		}

		// Token: 0x17006E19 RID: 28185
		// (get) Token: 0x06016FF0 RID: 94192 RVA: 0x008C5DF0 File Offset: 0x008C3FF0
		public SPWorkflowEngine Engine
		{
			get
			{
				return this.m_engine;
			}
		}

		// Token: 0x17006E1A RID: 28186
		// (get) Token: 0x06016FF1 RID: 94193 RVA: 0x008C5DF8 File Offset: 0x008C3FF8
		public SPWorkflowManager Manager
		{
			get
			{
				return this.m_manager;
			}
		}

		// Token: 0x17006E1B RID: 28187
		// (get) Token: 0x06016FF2 RID: 94194 RVA: 0x008C5E00 File Offset: 0x008C4000
		public SPSite ParentSite
		{
			get
			{
				return this.m_parentSite;
			}
		}

		// Token: 0x17006E1C RID: 28188
		// (get) Token: 0x06016FF3 RID: 94195 RVA: 0x008C5E08 File Offset: 0x008C4008
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_parentWeb;
			}
		}

		// Token: 0x17006E1D RID: 28189
		// (get) Token: 0x06016FF4 RID: 94196 RVA: 0x008C5E10 File Offset: 0x008C4010
		public override string Id
		{
			get
			{
				return this.m_hostId;
			}
		}

		// Token: 0x17006E1E RID: 28190
		// (get) Token: 0x06016FF5 RID: 94197 RVA: 0x008C5E18 File Offset: 0x008C4018
		public override bool IsGlobal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006E1F RID: 28191
		// (get) Token: 0x06016FF6 RID: 94198 RVA: 0x008C5E1B File Offset: 0x008C401B
		public override bool IsReentrant
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06016FF7 RID: 94199 RVA: 0x008C5E20 File Offset: 0x008C4020
		public override SPWorkflowInstance CreateInstance(SPWorkflow workflow)
		{
			if (workflow == null)
			{
				return null;
			}
			lock (base.SyncRoot)
			{
				if (this.m_lastTrackedInstance == workflow.InstanceId)
				{
					return null;
				}
				int num = Interlocked.Increment(ref this.m_trackingCount);
				if (num == 1)
				{
					this.m_zeroHydratedInstances.Reset();
				}
				this.m_lastTrackedInstance = workflow.InstanceId;
			}
			return null;
		}

		// Token: 0x06016FF8 RID: 94200 RVA: 0x008C5EA4 File Offset: 0x008C40A4
		public override void ReleaseInstance(Guid instanceId)
		{
			lock (base.SyncRoot)
			{
				if (!(this.m_lastTrackedInstance == Guid.Empty))
				{
					if (Interlocked.Decrement(ref this.m_trackingCount) == 0)
					{
						this.m_zeroHydratedInstances.Set();
					}
					this.m_lastTrackedInstance = Guid.Empty;
				}
			}
		}

		// Token: 0x06016FF9 RID: 94201 RVA: 0x008C5F18 File Offset: 0x008C4118
		public override void TerminateInstance(Guid instanceId)
		{
		}

		// Token: 0x06016FFA RID: 94202 RVA: 0x008C5F1A File Offset: 0x008C411A
		public override bool WaitUntilInstanceIdle(SPWorkflowInstance workflow, TimeSpan timeOut)
		{
			return workflow.WaitUntilInstanceIdle(timeOut);
		}

		// Token: 0x06016FFB RID: 94203 RVA: 0x008C5F23 File Offset: 0x008C4123
		public override bool DehydrateInstance(SPWorkflowInstance workflow)
		{
			return false;
		}

		// Token: 0x06016FFC RID: 94204 RVA: 0x008C5F26 File Offset: 0x008C4126
		public override bool WaitUntilAllInstancesIdle(TimeSpan timeOut)
		{
			return this.m_zeroHydratedInstances.WaitOne(timeOut, false);
		}

		// Token: 0x06016FFD RID: 94205 RVA: 0x008C5F35 File Offset: 0x008C4135
		public override bool Stop(TimeSpan timeOut)
		{
			return this.WaitUntilAllInstancesIdle(timeOut);
		}

		// Token: 0x06016FFE RID: 94206 RVA: 0x008C5F3E File Offset: 0x008C413E
		public SPWorkflow FetchRunningInstance(Guid instanceId)
		{
			return this.Manager.FetchRunningInstance(instanceId);
		}

		// Token: 0x06016FFF RID: 94207 RVA: 0x008C5F4C File Offset: 0x008C414C
		public virtual bool SaveInstanceData(Guid instanceId, Stream instanceStream, Stream activityDetails, DateTime wakeupTime, bool bWorkflowCompleted, bool bWorkflowSuspended, bool bWorkflowFaulting, bool bWorkflowTerminated, bool bWorkflowCanceled, bool unlockInstance)
		{
			return this.Manager.SaveInstanceData(instanceId, instanceStream, activityDetails, wakeupTime, bWorkflowCompleted, bWorkflowSuspended, bWorkflowFaulting, bWorkflowTerminated, bWorkflowCanceled, unlockInstance);
		}

		// Token: 0x06017000 RID: 94208 RVA: 0x008C5F75 File Offset: 0x008C4175
		public virtual byte[] LoadInstanceData(Guid instanceId, ref bool compressedData)
		{
			return this.Manager.LoadInstanceData(instanceId, ref compressedData);
		}

		// Token: 0x0400EF1C RID: 61212
		private SPWorkflowManager m_manager;

		// Token: 0x0400EF1D RID: 61213
		private SPSite m_parentSite;

		// Token: 0x0400EF1E RID: 61214
		private SPWeb m_parentWeb;

		// Token: 0x0400EF1F RID: 61215
		private string m_hostId;

		// Token: 0x0400EF20 RID: 61216
		private SPWorkflowEngine m_engine;

		// Token: 0x0400EF21 RID: 61217
		private ManualResetEvent m_zeroHydratedInstances = new ManualResetEvent(true);

		// Token: 0x0400EF22 RID: 61218
		private int m_trackingCount;

		// Token: 0x0400EF23 RID: 61219
		private Guid m_lastTrackedInstance;
	}
}
