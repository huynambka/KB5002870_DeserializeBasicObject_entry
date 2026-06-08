using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002166 RID: 8550
	[ClientCallableType(ServerTypeId = "690C6ECD-195F-4ED8-B282-04DFDA883845", Name = "WopiProperties")]
	public class SPWOPIProperties
	{
		// Token: 0x1700642E RID: 25646
		// (get) Token: 0x06014E2D RID: 85549 RVA: 0x0080CB13 File Offset: 0x0080AD13
		// (set) Token: 0x06014E2E RID: 85550 RVA: 0x0080CB1B File Offset: 0x0080AD1B
		[ClientCallableProperty(SetProperty = false)]
		public string WebApplicationUrl { get; set; }

		// Token: 0x1700642F RID: 25647
		// (get) Token: 0x06014E2F RID: 85551 RVA: 0x0080CB24 File Offset: 0x0080AD24
		// (set) Token: 0x06014E30 RID: 85552 RVA: 0x0080CB2C File Offset: 0x0080AD2C
		[ClientCallableProperty(SetProperty = false)]
		public string AppIconUrl { get; set; }

		// Token: 0x17006430 RID: 25648
		// (get) Token: 0x06014E31 RID: 85553 RVA: 0x0080CB35 File Offset: 0x0080AD35
		// (set) Token: 0x06014E32 RID: 85554 RVA: 0x0080CB3D File Offset: 0x0080AD3D
		[ClientCallableProperty(SetProperty = false)]
		public string AccessToken { get; set; }

		// Token: 0x17006431 RID: 25649
		// (get) Token: 0x06014E33 RID: 85555 RVA: 0x0080CB46 File Offset: 0x0080AD46
		// (set) Token: 0x06014E34 RID: 85556 RVA: 0x0080CB4E File Offset: 0x0080AD4E
		[ClientCallableProperty(SetProperty = false)]
		public long AccessTokenTtl { get; set; }

		// Token: 0x17006432 RID: 25650
		// (get) Token: 0x06014E35 RID: 85557 RVA: 0x0080CB57 File Offset: 0x0080AD57
		// (set) Token: 0x06014E36 RID: 85558 RVA: 0x0080CB5F File Offset: 0x0080AD5F
		[ClientCallableProperty(SetProperty = false)]
		public string RedirectUrl { get; set; }

		// Token: 0x17006433 RID: 25651
		// (get) Token: 0x06014E37 RID: 85559 RVA: 0x0080CB68 File Offset: 0x0080AD68
		// (set) Token: 0x06014E38 RID: 85560 RVA: 0x0080CB70 File Offset: 0x0080AD70
		[ClientCallableProperty(SetProperty = false)]
		public string ErrorMessageToDisplay { get; set; }
	}
}
