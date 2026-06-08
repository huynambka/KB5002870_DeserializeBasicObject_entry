using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A3 RID: 12451
	internal interface ISPTreeGraft
	{
		// Token: 0x17009AE0 RID: 39648
		// (get) Token: 0x0601E234 RID: 123444
		bool CanGraft { get; }

		// Token: 0x17009AE1 RID: 39649
		// (get) Token: 0x0601E235 RID: 123445
		int Count { get; }

		// Token: 0x0601E236 RID: 123446
		void Graft();
	}
}
