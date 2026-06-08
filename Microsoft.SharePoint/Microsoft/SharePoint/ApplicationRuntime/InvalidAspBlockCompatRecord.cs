using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA9 RID: 4009
	internal class InvalidAspBlockCompatRecord : CompatRecord
	{
		// Token: 0x0600A308 RID: 41736 RVA: 0x0041E3A2 File Offset: 0x0041C5A2
		internal InvalidAspBlockCompatRecord(int startPos)
		{
			this._startPos = startPos;
		}

		// Token: 0x170031AB RID: 12715
		// (get) Token: 0x0600A309 RID: 41737 RVA: 0x0041E3B1 File Offset: 0x0041C5B1
		internal override int StartPos
		{
			get
			{
				return this._startPos;
			}
		}

		// Token: 0x170031AC RID: 12716
		// (get) Token: 0x0600A30A RID: 41738 RVA: 0x0041E3B9 File Offset: 0x0041C5B9
		internal override int Length
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600A30B RID: 41739 RVA: 0x0041E3BC File Offset: 0x0041C5BC
		internal override string GetText(CompatibilityParser compatParser)
		{
			return "&lt;";
		}

		// Token: 0x170031AD RID: 12717
		// (get) Token: 0x0600A30C RID: 41740 RVA: 0x0041E3C3 File Offset: 0x0041C5C3
		internal override string OriginalMarkup
		{
			get
			{
				return "<";
			}
		}

		// Token: 0x0600A30D RID: 41741 RVA: 0x0041E3CA File Offset: 0x0041C5CA
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return !compatParser._ghostedPage;
		}

		// Token: 0x04005DAE RID: 23982
		private const string _ltEntity = "&lt;";

		// Token: 0x04005DAF RID: 23983
		private int _startPos;
	}
}
