using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D85 RID: 7557
	[ClientCallableType(ServerTypeId = "393DBB05-A6C5-4159-83A7-DD70055AD640", Name = "AppDetails")]
	internal sealed class SPAppDetails
	{
		// Token: 0x06012A7F RID: 76415 RVA: 0x007255F8 File Offset: 0x007237F8
		internal SPAppDetails(SPAppMetadataDetail appDetails)
		{
			if (appDetails.BasicDetails != null)
			{
				this.Publisher = appDetails.BasicDetails.Publisher;
				this.ShortDescription = appDetails.BasicDetails.ShortDescription;
			}
			this.SupportUrl = this.GetScrubbedUrl(appDetails.SupportUrl);
			this.EulaUrl = this.GetScrubbedUrl(appDetails.eulaUrl);
			this.PrivacyUrl = this.GetScrubbedUrl(appDetails.PrivacyUrl);
		}

		// Token: 0x17005A74 RID: 23156
		// (get) Token: 0x06012A80 RID: 76416 RVA: 0x0072566B File Offset: 0x0072386B
		// (set) Token: 0x06012A81 RID: 76417 RVA: 0x00725673 File Offset: 0x00723873
		[ClientCallableProperty(SetProperty = false)]
		internal string EulaUrl { get; private set; }

		// Token: 0x17005A75 RID: 23157
		// (get) Token: 0x06012A82 RID: 76418 RVA: 0x0072567C File Offset: 0x0072387C
		// (set) Token: 0x06012A83 RID: 76419 RVA: 0x00725684 File Offset: 0x00723884
		[ClientCallableProperty(SetProperty = false)]
		internal string Publisher { get; private set; }

		// Token: 0x17005A76 RID: 23158
		// (get) Token: 0x06012A84 RID: 76420 RVA: 0x0072568D File Offset: 0x0072388D
		// (set) Token: 0x06012A85 RID: 76421 RVA: 0x00725695 File Offset: 0x00723895
		[ClientCallableProperty(SetProperty = false)]
		internal string ShortDescription { get; private set; }

		// Token: 0x17005A77 RID: 23159
		// (get) Token: 0x06012A86 RID: 76422 RVA: 0x0072569E File Offset: 0x0072389E
		// (set) Token: 0x06012A87 RID: 76423 RVA: 0x007256A6 File Offset: 0x007238A6
		[ClientCallableProperty(SetProperty = false)]
		internal string SupportUrl { get; private set; }

		// Token: 0x17005A78 RID: 23160
		// (get) Token: 0x06012A88 RID: 76424 RVA: 0x007256AF File Offset: 0x007238AF
		// (set) Token: 0x06012A89 RID: 76425 RVA: 0x007256B7 File Offset: 0x007238B7
		[ClientCallableProperty(SetProperty = false)]
		internal string PrivacyUrl { get; private set; }

		// Token: 0x06012A8A RID: 76426 RVA: 0x007256C0 File Offset: 0x007238C0
		private string GetScrubbedUrl(string url)
		{
			if (!string.IsNullOrEmpty(url) && (url.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https:", StringComparison.OrdinalIgnoreCase)))
			{
				return url;
			}
			return null;
		}
	}
}
