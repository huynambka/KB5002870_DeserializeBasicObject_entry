using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200345D RID: 13405
	internal class CheckedOutFileInfo
	{
		// Token: 0x1700A13A RID: 41274
		// (get) Token: 0x0601F451 RID: 128081 RVA: 0x00AC0B21 File Offset: 0x00ABED21
		// (set) Token: 0x0601F452 RID: 128082 RVA: 0x00AC0B29 File Offset: 0x00ABED29
		public CheckedOutState CheckedOutState { get; set; }

		// Token: 0x1700A13B RID: 41275
		// (get) Token: 0x0601F453 RID: 128083 RVA: 0x00AC0B32 File Offset: 0x00ABED32
		// (set) Token: 0x0601F454 RID: 128084 RVA: 0x00AC0B3A File Offset: 0x00ABED3A
		public string CheckedOutByUser { get; set; }
	}
}
