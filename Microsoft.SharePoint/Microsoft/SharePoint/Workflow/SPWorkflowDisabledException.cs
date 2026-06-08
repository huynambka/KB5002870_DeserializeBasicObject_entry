using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002508 RID: 9480
	[Serializable]
	internal class SPWorkflowDisabledException : Exception
	{
		// Token: 0x060173AA RID: 95146 RVA: 0x008E1A9D File Offset: 0x008DFC9D
		internal SPWorkflowDisabledException()
		{
		}

		// Token: 0x060173AB RID: 95147 RVA: 0x008E1AA5 File Offset: 0x008DFCA5
		protected SPWorkflowDisabledException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
