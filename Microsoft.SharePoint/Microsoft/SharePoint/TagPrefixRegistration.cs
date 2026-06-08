using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015A4 RID: 5540
	[Serializable]
	internal sealed class TagPrefixRegistration
	{
		// Token: 0x170044F5 RID: 17653
		// (get) Token: 0x0600E1ED RID: 57837 RVA: 0x0058F300 File Offset: 0x0058D500
		// (set) Token: 0x0600E1EE RID: 57838 RVA: 0x0058F308 File Offset: 0x0058D508
		public string TagPrefix { get; set; }

		// Token: 0x170044F6 RID: 17654
		// (get) Token: 0x0600E1EF RID: 57839 RVA: 0x0058F311 File Offset: 0x0058D511
		// (set) Token: 0x0600E1F0 RID: 57840 RVA: 0x0058F319 File Offset: 0x0058D519
		public string Namespace { get; set; }

		// Token: 0x170044F7 RID: 17655
		// (get) Token: 0x0600E1F1 RID: 57841 RVA: 0x0058F322 File Offset: 0x0058D522
		// (set) Token: 0x0600E1F2 RID: 57842 RVA: 0x0058F32A File Offset: 0x0058D52A
		public string Assembly { get; set; }
	}
}
