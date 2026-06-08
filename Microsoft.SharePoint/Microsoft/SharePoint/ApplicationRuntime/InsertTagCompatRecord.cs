using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FA1 RID: 4001
	internal abstract class InsertTagCompatRecord : CompatRecord
	{
		// Token: 0x0600A2EC RID: 41708 RVA: 0x0041E16F File Offset: 0x0041C36F
		internal InsertTagCompatRecord(int startPos, bool isDirective)
		{
			this._startPos = startPos;
			this._isDirective = isDirective;
		}

		// Token: 0x170031A6 RID: 12710
		// (get) Token: 0x0600A2ED RID: 41709 RVA: 0x0041E185 File Offset: 0x0041C385
		internal override int StartPos
		{
			get
			{
				return this._startPos;
			}
		}

		// Token: 0x170031A7 RID: 12711
		// (get) Token: 0x0600A2EE RID: 41710 RVA: 0x0041E18D File Offset: 0x0041C38D
		internal override int Length
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600A2EF RID: 41711 RVA: 0x0041E190 File Offset: 0x0041C390
		internal override bool WriteRecord(CompatibilityParser compatParser)
		{
			return !compatParser._ghostedPage;
		}

		// Token: 0x170031A8 RID: 12712
		// (get) Token: 0x0600A2F0 RID: 41712 RVA: 0x0041E19B File Offset: 0x0041C39B
		internal override string OriginalMarkup
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x04005DA9 RID: 23977
		private int _startPos;

		// Token: 0x04005DAA RID: 23978
		private bool _isDirective;
	}
}
