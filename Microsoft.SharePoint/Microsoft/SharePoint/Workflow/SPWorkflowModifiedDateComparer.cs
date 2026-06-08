using System;
using System.Collections;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024F3 RID: 9459
	internal class SPWorkflowModifiedDateComparer : IComparer
	{
		// Token: 0x060172BF RID: 94911 RVA: 0x008D7E54 File Offset: 0x008D6054
		public SPWorkflowModifiedDateComparer(bool fAscending)
		{
			this.m_fAscending = fAscending;
		}

		// Token: 0x060172C0 RID: 94912 RVA: 0x008D7E64 File Offset: 0x008D6064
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
			if (spworkflow.Modified < spworkflow2.Modified)
			{
				if (!this.m_fAscending)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				if (spworkflow.Modified == spworkflow2.Modified)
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

		// Token: 0x0400F013 RID: 61459
		private bool m_fAscending;
	}
}
