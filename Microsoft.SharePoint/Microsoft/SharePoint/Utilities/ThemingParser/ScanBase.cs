using System;

namespace Microsoft.SharePoint.Utilities.ThemingParser
{
	// Token: 0x02002CAD RID: 11437
	internal abstract class ScanBase
	{
		// Token: 0x0601BBF1 RID: 113649
		public abstract int yylex();

		// Token: 0x170090C8 RID: 37064
		// (get) Token: 0x0601BBF2 RID: 113650
		// (set) Token: 0x0601BBF3 RID: 113651
		protected abstract int CurrentSc { get; set; }

		// Token: 0x170090C9 RID: 37065
		// (get) Token: 0x0601BBF4 RID: 113652 RVA: 0x0096EAB9 File Offset: 0x0096CCB9
		// (set) Token: 0x0601BBF5 RID: 113653 RVA: 0x0096EAC1 File Offset: 0x0096CCC1
		public virtual int EolState
		{
			get
			{
				return this.CurrentSc;
			}
			set
			{
				this.CurrentSc = value;
			}
		}
	}
}
