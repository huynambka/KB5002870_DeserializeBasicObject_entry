using System;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific
{
	// Token: 0x02003759 RID: 14169
	internal class StsInformation
	{
		// Token: 0x06020D14 RID: 134420 RVA: 0x00B5DBC4 File Offset: 0x00B5BDC4
		public StsInformation(Uri issuerMetaUrl)
		{
			if (issuerMetaUrl == null)
			{
				throw new ArgumentNullException("issuerMetaUrl");
			}
			this.issuerMetadataAddressUrl = issuerMetaUrl;
		}

		// Token: 0x1700A70F RID: 42767
		// (get) Token: 0x06020D15 RID: 134421 RVA: 0x00B5DBE7 File Offset: 0x00B5BDE7
		// (set) Token: 0x06020D16 RID: 134422 RVA: 0x00B5DBEF File Offset: 0x00B5BDEF
		public Uri IssuerMetadataAddressUrl
		{
			get
			{
				return this.issuerMetadataAddressUrl;
			}
			set
			{
				this.issuerMetadataAddressUrl = value;
			}
		}

		// Token: 0x1700A710 RID: 42768
		// (get) Token: 0x06020D17 RID: 134423 RVA: 0x00B5DBF8 File Offset: 0x00B5BDF8
		// (set) Token: 0x06020D18 RID: 134424 RVA: 0x00B5DC00 File Offset: 0x00B5BE00
		public AuthenticationScheme AuthenticationScheme
		{
			get
			{
				return this.scheme;
			}
			set
			{
				this.scheme = value;
			}
		}

		// Token: 0x1700A711 RID: 42769
		// (get) Token: 0x06020D19 RID: 134425 RVA: 0x00B5DC09 File Offset: 0x00B5BE09
		// (set) Token: 0x06020D1A RID: 134426 RVA: 0x00B5DC11 File Offset: 0x00B5BE11
		public string Cookie
		{
			get
			{
				return this.cookie;
			}
			set
			{
				this.cookie = value;
			}
		}

		// Token: 0x1700A712 RID: 42770
		// (get) Token: 0x06020D1B RID: 134427 RVA: 0x00B5DC1A File Offset: 0x00B5BE1A
		// (set) Token: 0x06020D1C RID: 134428 RVA: 0x00B5DC22 File Offset: 0x00B5BE22
		public bool Canceled
		{
			get
			{
				return this.canceled;
			}
			set
			{
				this.canceled = value;
			}
		}

		// Token: 0x1700A713 RID: 42771
		// (get) Token: 0x06020D1D RID: 134429 RVA: 0x00B5DC2B File Offset: 0x00B5BE2B
		// (set) Token: 0x06020D1E RID: 134430 RVA: 0x00B5DC33 File Offset: 0x00B5BE33
		public bool Timedout
		{
			get
			{
				return this.timedout;
			}
			set
			{
				this.timedout = value;
			}
		}

		// Token: 0x0401AAD8 RID: 109272
		private Uri issuerMetadataAddressUrl;

		// Token: 0x0401AAD9 RID: 109273
		private AuthenticationScheme scheme;

		// Token: 0x0401AADA RID: 109274
		private bool canceled;

		// Token: 0x0401AADB RID: 109275
		private bool timedout;

		// Token: 0x0401AADC RID: 109276
		private string cookie;
	}
}
