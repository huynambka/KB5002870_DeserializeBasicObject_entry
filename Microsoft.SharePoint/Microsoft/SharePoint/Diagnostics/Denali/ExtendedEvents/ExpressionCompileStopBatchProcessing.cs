using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002907 RID: 10503
	internal sealed class ExpressionCompileStopBatchProcessing : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AAA RID: 31402
		// (get) Token: 0x0601902E RID: 102446 RVA: 0x0092F77C File Offset: 0x0092D97C
		public override string EventName
		{
			get
			{
				return "sqlserver.expression_compile_stop_batch_processing";
			}
		}

		// Token: 0x0601902F RID: 102447 RVA: 0x0092F783 File Offset: 0x0092D983
		public override void SetData(int id, string value)
		{
		}
	}
}
