using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002509 RID: 9481
	internal class SPWorkflowExtendedFieldException : Exception, ISerializable
	{
		// Token: 0x060173AC RID: 95148 RVA: 0x008E1AAF File Offset: 0x008DFCAF
		internal SPWorkflowExtendedFieldException()
		{
		}

		// Token: 0x060173AD RID: 95149 RVA: 0x008E1AB7 File Offset: 0x008DFCB7
		internal SPWorkflowExtendedFieldException(string message)
			: base(message)
		{
		}

		// Token: 0x060173AE RID: 95150 RVA: 0x008E1AC0 File Offset: 0x008DFCC0
		protected SPWorkflowExtendedFieldException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
