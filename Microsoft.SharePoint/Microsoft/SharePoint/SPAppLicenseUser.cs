using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038B8 RID: 14520
	internal class SPAppLicenseUser
	{
		// Token: 0x06021A68 RID: 137832 RVA: 0x00BBD593 File Offset: 0x00BBB793
		public SPAppLicenseUser(string identity, string key)
		{
			this.Identity = identity;
			this.Key = key;
		}

		// Token: 0x1700A904 RID: 43268
		// (get) Token: 0x06021A69 RID: 137833 RVA: 0x00BBD5A9 File Offset: 0x00BBB7A9
		// (set) Token: 0x06021A6A RID: 137834 RVA: 0x00BBD5B1 File Offset: 0x00BBB7B1
		public string Identity { get; private set; }

		// Token: 0x1700A905 RID: 43269
		// (get) Token: 0x06021A6B RID: 137835 RVA: 0x00BBD5BA File Offset: 0x00BBB7BA
		// (set) Token: 0x06021A6C RID: 137836 RVA: 0x00BBD5C2 File Offset: 0x00BBB7C2
		public string Key { get; private set; }
	}
}
