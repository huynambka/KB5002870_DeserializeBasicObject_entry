using System;

namespace Microsoft.SharePoint.Utilities.ThemingParser
{
	// Token: 0x02002CAF RID: 11439
	internal abstract class ScanBuff
	{
		// Token: 0x170090CA RID: 37066
		// (get) Token: 0x0601BBF9 RID: 113657
		// (set) Token: 0x0601BBFA RID: 113658
		public abstract int Pos { get; set; }

		// Token: 0x0601BBFB RID: 113659
		public abstract int Read();

		// Token: 0x0601BBFC RID: 113660
		public abstract int Peek();

		// Token: 0x170090CB RID: 37067
		// (get) Token: 0x0601BBFD RID: 113661
		public abstract int ReadPos { get; }

		// Token: 0x0601BBFE RID: 113662
		public abstract string GetString(int b, int e);

		// Token: 0x040173F8 RID: 95224
		public const int EOF = -1;
	}
}
