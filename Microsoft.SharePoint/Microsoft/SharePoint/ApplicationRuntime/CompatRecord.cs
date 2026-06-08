using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F9A RID: 3994
	internal abstract class CompatRecord
	{
		// Token: 0x17003197 RID: 12695
		// (get) Token: 0x0600A2C5 RID: 41669
		internal abstract int StartPos { get; }

		// Token: 0x17003198 RID: 12696
		// (get) Token: 0x0600A2C6 RID: 41670
		internal abstract int Length { get; }

		// Token: 0x0600A2C7 RID: 41671
		internal abstract string GetText(CompatibilityParser compatParser);

		// Token: 0x17003199 RID: 12697
		// (get) Token: 0x0600A2C8 RID: 41672
		internal abstract string OriginalMarkup { get; }

		// Token: 0x0600A2C9 RID: 41673
		internal abstract bool WriteRecord(CompatibilityParser compatParser);

		// Token: 0x0600A2CA RID: 41674 RVA: 0x0041DED5 File Offset: 0x0041C0D5
		internal void SetOutputInformation(int outputLineNumber, int outputLinePosition)
		{
			this._lineNumber = outputLineNumber;
			this._linePosition = outputLinePosition;
		}

		// Token: 0x1700319A RID: 12698
		// (get) Token: 0x0600A2CB RID: 41675 RVA: 0x0041DEE5 File Offset: 0x0041C0E5
		internal int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x1700319B RID: 12699
		// (get) Token: 0x0600A2CC RID: 41676 RVA: 0x0041DEED File Offset: 0x0041C0ED
		internal int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x04005D9E RID: 23966
		private int _lineNumber;

		// Token: 0x04005D9F RID: 23967
		private int _linePosition;
	}
}
