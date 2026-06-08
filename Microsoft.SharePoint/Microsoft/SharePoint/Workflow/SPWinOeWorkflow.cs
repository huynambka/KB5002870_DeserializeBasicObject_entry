using System;
using System.Reflection;
using System.Threading;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C0 RID: 9408
	internal class SPWinOeWorkflow : SPWorkflowInstanceBase
	{
		// Token: 0x06016FDB RID: 94171 RVA: 0x008C5C3C File Offset: 0x008C3E3C
		public SPWinOeWorkflow(Type scheduleType, Assembly assembly, SPWorkflowHostService host, SPWorkflowEngine engine, SPWorkflow workflow)
			: base(host, engine, workflow)
		{
			this.m_winOeHost = host as SPWinOeHostServices;
			this.m_WinOeEngine = engine as SPWinOeEngine;
			if (this.m_winOeHost == null || this.m_WinOeEngine == null)
			{
				throw new ArgumentNullException("host");
			}
			this.m_scheduleType = scheduleType;
			this.m_workflow = workflow;
			this.m_assembly = assembly;
			this.m_hasLock = false;
			this.m_threadId = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x17006E11 RID: 28177
		// (get) Token: 0x06016FDC RID: 94172 RVA: 0x008C5CB5 File Offset: 0x008C3EB5
		public Type ScheduleType
		{
			get
			{
				return this.m_scheduleType;
			}
		}

		// Token: 0x17006E12 RID: 28178
		// (get) Token: 0x06016FDD RID: 94173 RVA: 0x008C5CBD File Offset: 0x008C3EBD
		public SPPendingWorkBatch PendingWorkBatch
		{
			get
			{
				if (this.m_pendingWorkBatch == null)
				{
					this.m_pendingWorkBatch = new SPPendingWorkBatch(this, this.m_workflow.ParentWeb.Site);
				}
				return this.m_pendingWorkBatch;
			}
		}

		// Token: 0x17006E13 RID: 28179
		// (get) Token: 0x06016FDE RID: 94174 RVA: 0x008C5CE9 File Offset: 0x008C3EE9
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_workflow.ParentWeb;
			}
		}

		// Token: 0x06016FDF RID: 94175 RVA: 0x008C5CF8 File Offset: 0x008C3EF8
		public override void Dispose()
		{
			try
			{
				this.EndProcessing();
			}
			finally
			{
				base.Dispose();
			}
		}

		// Token: 0x06016FE0 RID: 94176 RVA: 0x008C5D24 File Offset: 0x008C3F24
		public bool BeginProcessing()
		{
			if (this.m_winOeHost != null)
			{
				this.m_hasLock = null != this.m_winOeHost.AcquireInstanceLock(this);
			}
			return this.m_hasLock;
		}

		// Token: 0x06016FE1 RID: 94177 RVA: 0x008C5D4C File Offset: 0x008C3F4C
		public void EndProcessing()
		{
			bool hasLock = this.m_hasLock;
			this.m_hasLock = false;
			if (this.m_winOeHost != null && hasLock)
			{
				this.m_winOeHost.ReleaseInstanceLock(this);
			}
		}

		// Token: 0x17006E14 RID: 28180
		// (get) Token: 0x06016FE2 RID: 94178 RVA: 0x008C5D7E File Offset: 0x008C3F7E
		public int ThreadId
		{
			get
			{
				return this.m_threadId;
			}
		}

		// Token: 0x0400EF14 RID: 61204
		private Type m_scheduleType;

		// Token: 0x0400EF15 RID: 61205
		private SPWinOeHostServices m_winOeHost;

		// Token: 0x0400EF16 RID: 61206
		private SPWinOeEngine m_WinOeEngine;

		// Token: 0x0400EF17 RID: 61207
		private SPWorkflow m_workflow;

		// Token: 0x0400EF18 RID: 61208
		private Assembly m_assembly;

		// Token: 0x0400EF19 RID: 61209
		private SPPendingWorkBatch m_pendingWorkBatch;

		// Token: 0x0400EF1A RID: 61210
		private bool m_hasLock;

		// Token: 0x0400EF1B RID: 61211
		private int m_threadId;
	}
}
