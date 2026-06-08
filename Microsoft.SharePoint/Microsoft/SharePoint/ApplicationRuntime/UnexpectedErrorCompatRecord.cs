using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F9B RID: 3995
	internal class UnexpectedErrorCompatRecord : CompatRecord
	{
		// Token: 0x0600A2CE RID: 41678 RVA: 0x0041DEFD File Offset: 0x0041C0FD
		internal UnexpectedErrorCompatRecord(Exception exception, int startPos)
		{
			this._exception = exception;
			this._startPos = startPos;
		}

		// Token: 0x1700319C RID: 12700
		// (get) Token: 0x0600A2CF RID: 41679 RVA: 0x0041DF13 File Offset: 0x0041C113
		internal override int StartPos
		{
			get
			{
				return this._startPos;
			}
		}

		// Token: 0x1700319D RID: 12701
		// (get) Token: 0x0600A2D0 RID: 41680 RVA: 0x0041DF1B File Offset: 0x0041C11B
		internal override int Length
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600A2D1 RID: 41681 RVA: 0x0041DF1E File Offset: 0x0041C11E
		internal override string GetText(CompatibilityParser compatParser)
		{
			return string.Empty;
		}

		// Token: 0x1700319E RID: 12702
		// (get) Token: 0x0600A2D2 RID: 41682 RVA: 0x0041DF25 File Offset: 0x0041C125
		internal override string OriginalMarkup
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0600A2D3 RID: 41683 RVA: 0x0041DF2C File Offset: 0x0041C12C
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return true;
		}

		// Token: 0x04005DA0 RID: 23968
		private Exception _exception;

		// Token: 0x04005DA1 RID: 23969
		private int _startPos;
	}
}
