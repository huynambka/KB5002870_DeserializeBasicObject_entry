using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF1 RID: 7665
	internal class SPResourceTallySnapshot
	{
		// Token: 0x17005B45 RID: 23365
		// (get) Token: 0x06012ED4 RID: 77524 RVA: 0x007480D2 File Offset: 0x007462D2
		// (set) Token: 0x06012ED5 RID: 77525 RVA: 0x007480DA File Offset: 0x007462DA
		internal SPResourceTallyType TallyType { get; private set; }

		// Token: 0x17005B46 RID: 23366
		// (get) Token: 0x06012ED6 RID: 77526 RVA: 0x007480E3 File Offset: 0x007462E3
		// (set) Token: 0x06012ED7 RID: 77527 RVA: 0x007480EB File Offset: 0x007462EB
		internal SPResourceKind Kind { get; private set; }

		// Token: 0x17005B47 RID: 23367
		// (get) Token: 0x06012ED8 RID: 77528 RVA: 0x007480F4 File Offset: 0x007462F4
		// (set) Token: 0x06012ED9 RID: 77529 RVA: 0x007480FC File Offset: 0x007462FC
		internal int Limit { get; private set; }

		// Token: 0x17005B48 RID: 23368
		// (get) Token: 0x06012EDA RID: 77530 RVA: 0x00748105 File Offset: 0x00746305
		// (set) Token: 0x06012EDB RID: 77531 RVA: 0x0074810D File Offset: 0x0074630D
		internal int Value { get; private set; }

		// Token: 0x17005B49 RID: 23369
		// (get) Token: 0x06012EDC RID: 77532 RVA: 0x00748116 File Offset: 0x00746316
		// (set) Token: 0x06012EDD RID: 77533 RVA: 0x0074811E File Offset: 0x0074631E
		internal bool IsFarmWide { get; private set; }

		// Token: 0x06012EDE RID: 77534 RVA: 0x00748127 File Offset: 0x00746327
		internal SPResourceTallySnapshot(SPResourceTallyType tallyType, SPResourceKind kind, int limit, int value, bool isFarmWide)
		{
			this.TallyType = tallyType;
			this.Kind = kind;
			this.Limit = limit;
			this.Value = value;
			this.IsFarmWide = isFarmWide;
		}
	}
}
