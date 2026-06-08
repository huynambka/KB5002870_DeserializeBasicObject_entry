using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009A9 RID: 2473
	internal sealed class ScenarioV2
	{
		// Token: 0x17001CFE RID: 7422
		// (get) Token: 0x06006633 RID: 26163 RVA: 0x00303711 File Offset: 0x00301911
		// (set) Token: 0x06006634 RID: 26164 RVA: 0x00303719 File Offset: 0x00301919
		public string Name { get; set; }

		// Token: 0x17001CFF RID: 7423
		// (get) Token: 0x06006635 RID: 26165 RVA: 0x00303722 File Offset: 0x00301922
		// (set) Token: 0x06006636 RID: 26166 RVA: 0x0030372A File Offset: 0x0030192A
		public IEnumerable<string> Deps { get; set; }

		// Token: 0x17001D00 RID: 7424
		// (get) Token: 0x06006637 RID: 26167 RVA: 0x00303733 File Offset: 0x00301933
		// (set) Token: 0x06006638 RID: 26168 RVA: 0x0030373B File Offset: 0x0030193B
		public IEnumerable<string> Bundles { get; set; }

		// Token: 0x17001D01 RID: 7425
		// (get) Token: 0x06006639 RID: 26169 RVA: 0x00303744 File Offset: 0x00301944
		// (set) Token: 0x0600663A RID: 26170 RVA: 0x0030374C File Offset: 0x0030194C
		public IEnumerable<string> IncludedFlights { get; set; }

		// Token: 0x17001D02 RID: 7426
		// (get) Token: 0x0600663B RID: 26171 RVA: 0x00303755 File Offset: 0x00301955
		// (set) Token: 0x0600663C RID: 26172 RVA: 0x0030375D File Offset: 0x0030195D
		public IEnumerable<string> ExcludedFlights { get; set; }
	}
}
