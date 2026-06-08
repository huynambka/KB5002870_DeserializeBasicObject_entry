using System;
using System.IO;
using System.Threading;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024BE RID: 9406
	internal abstract class SPWorkflowInstance : IDisposable
	{
		// Token: 0x17006DEF RID: 28143
		// (get) Token: 0x06016FA2 RID: 94114
		public abstract Guid InstanceId { get; }

		// Token: 0x17006DF0 RID: 28144
		// (get) Token: 0x06016FA3 RID: 94115
		public abstract Guid TaskListId { get; }

		// Token: 0x17006DF1 RID: 28145
		// (get) Token: 0x06016FA4 RID: 94116
		public abstract Guid HistoryListId { get; }

		// Token: 0x17006DF2 RID: 28146
		// (get) Token: 0x06016FA5 RID: 94117
		public abstract SPList TaskList { get; }

		// Token: 0x17006DF3 RID: 28147
		// (get) Token: 0x06016FA6 RID: 94118
		public abstract SPList HistoryList { get; }

		// Token: 0x06016FA7 RID: 94119 RVA: 0x008C575C File Offset: 0x008C395C
		internal Type GetEventDispatchType(SPWorkflowEvent workflowEvent)
		{
			return base.GetType();
		}

		// Token: 0x06016FA8 RID: 94120 RVA: 0x008C5764 File Offset: 0x008C3964
		internal string GetEventMethodName(SPWorkflowEvent workflowEvent)
		{
			return workflowEvent.EventName;
		}

		// Token: 0x17006DF4 RID: 28148
		// (get) Token: 0x06016FA9 RID: 94121
		public abstract SPWorkflowState State { get; }

		// Token: 0x17006DF5 RID: 28149
		// (get) Token: 0x06016FAA RID: 94122
		public abstract SPWorkflowEngine WorkflowEngine { get; }

		// Token: 0x17006DF6 RID: 28150
		// (get) Token: 0x06016FAB RID: 94123
		public abstract SPWorkflowHostService WorkflowHostServices { get; }

		// Token: 0x06016FAC RID: 94124
		public abstract bool WaitUntilInstanceIdle(TimeSpan timeOut);

		// Token: 0x06016FAD RID: 94125
		public abstract bool ProcessMoreEvents();

		// Token: 0x06016FAE RID: 94126
		public abstract void DoneProcessingEvents();

		// Token: 0x06016FAF RID: 94127
		public abstract void TerminateProcessing();

		// Token: 0x06016FB0 RID: 94128
		public abstract void Hydrate();

		// Token: 0x06016FB1 RID: 94129
		public abstract ManualResetEvent Dehydrate();

		// Token: 0x06016FB2 RID: 94130
		public abstract bool IsHydrated();

		// Token: 0x17006DF7 RID: 28151
		// (get) Token: 0x06016FB3 RID: 94131 RVA: 0x008C576C File Offset: 0x008C396C
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06016FB4 RID: 94132 RVA: 0x008C576F File Offset: 0x008C396F
		public virtual Stream Serialize()
		{
			return null;
		}

		// Token: 0x06016FB5 RID: 94133 RVA: 0x008C5772 File Offset: 0x008C3972
		public virtual void Deserialize(Stream stream)
		{
		}

		// Token: 0x06016FB6 RID: 94134 RVA: 0x008C5774 File Offset: 0x008C3974
		public virtual void Dispose()
		{
			if (!this.m_disposed)
			{
				this.m_disposed = true;
			}
		}

		// Token: 0x0400EF0C RID: 61196
		private bool m_disposed;
	}
}
