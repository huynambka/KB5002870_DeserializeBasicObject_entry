using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C5 RID: 9413
	internal class SPWorkflowEngineBase : SPWorkflowEngine
	{
		// Token: 0x0601702F RID: 94255 RVA: 0x008C7934 File Offset: 0x008C5B34
		internal SPWorkflowEngineBase(string engineId)
		{
			if (engineId == null || engineId.Length == 0)
			{
				throw new ArgumentException();
			}
			this.m_engineId = engineId;
		}

		// Token: 0x17006E30 RID: 28208
		// (get) Token: 0x06017030 RID: 94256 RVA: 0x008C7954 File Offset: 0x008C5B54
		public override string Id
		{
			get
			{
				return this.m_engineId;
			}
		}

		// Token: 0x17006E31 RID: 28209
		// (get) Token: 0x06017031 RID: 94257 RVA: 0x008C795C File Offset: 0x008C5B5C
		public override bool IsGlobal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006E32 RID: 28210
		// (get) Token: 0x06017032 RID: 94258 RVA: 0x008C795F File Offset: 0x008C5B5F
		public override bool IsReentrant
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06017033 RID: 94259 RVA: 0x008C7962 File Offset: 0x008C5B62
		internal override bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06017034 RID: 94260 RVA: 0x008C7969 File Offset: 0x008C5B69
		internal override SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation assoc, SPWorkflowEvent startEvent, bool bCreateOnly)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400EF2F RID: 61231
		private string m_engineId;
	}
}
