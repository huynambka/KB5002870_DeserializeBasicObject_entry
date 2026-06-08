using System;
using System.Collections;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024F2 RID: 9458
	internal class SPWorkflowCreatedDateComparer : IComparer
	{
		// Token: 0x060172BD RID: 94909 RVA: 0x008D7DD6 File Offset: 0x008D5FD6
		public SPWorkflowCreatedDateComparer(bool fAscending)
		{
			this.m_fAscending = fAscending;
		}

		// Token: 0x060172BE RID: 94910 RVA: 0x008D7DE8 File Offset: 0x008D5FE8
		int IComparer.Compare(object o1, object o2)
		{
			SPWorkflow spworkflow = (SPWorkflow)o1;
			SPWorkflow spworkflow2 = (SPWorkflow)o2;
			if (spworkflow == null && spworkflow2 == null)
			{
				return 0;
			}
			if (spworkflow == null)
			{
				return -1;
			}
			if (spworkflow2 == null)
			{
				return 1;
			}
			if (spworkflow.Created < spworkflow2.Created)
			{
				if (!this.m_fAscending)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				if (spworkflow.Created == spworkflow2.Created)
				{
					return 0;
				}
				if (!this.m_fAscending)
				{
					return -1;
				}
				return 1;
			}
		}

		// Token: 0x0400F012 RID: 61458
		private bool m_fAscending;
	}
}
