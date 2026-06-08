using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038AD RID: 14509
	internal interface ILicenseExpirationMonitor
	{
		// Token: 0x1700A8E6 RID: 43238
		// (get) Token: 0x060219EA RID: 137706
		SPAppLicenseType LicenseType { get; }

		// Token: 0x1700A8E7 RID: 43239
		// (get) Token: 0x060219EB RID: 137707
		bool IsLicenseExpired { get; }

		// Token: 0x1700A8E8 RID: 43240
		// (get) Token: 0x060219EC RID: 137708
		bool IsTokenExpired { get; }
	}
}
