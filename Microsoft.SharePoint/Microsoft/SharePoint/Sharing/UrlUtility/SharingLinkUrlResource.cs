using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E0E RID: 7694
	internal class SharingLinkUrlResource : IShareByLinkUrlResource
	{
		// Token: 0x17005B67 RID: 23399
		// (get) Token: 0x06012F63 RID: 77667 RVA: 0x0074C0F1 File Offset: 0x0074A2F1
		public string TenantHostName
		{
			get
			{
				return this.tenantHostName;
			}
		}

		// Token: 0x17005B68 RID: 23400
		// (get) Token: 0x06012F64 RID: 77668 RVA: 0x0074C0F9 File Offset: 0x0074A2F9
		public bool IsValidUrl
		{
			get
			{
				return this.isValidUrl;
			}
		}

		// Token: 0x06012F65 RID: 77669 RVA: 0x0074C104 File Offset: 0x0074A304
		public SharingLinkUrlResource(Uri url)
		{
			if (url == null)
			{
				ULS.SendTraceTag(20789147U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.SharingLinkUrlResource(): url is null.");
				throw new ArgumentNullException("url");
			}
			if (!url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(20789148U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.SharingLinkUrlResource(): url.IsAbsoluteUri is false.");
				throw new FormatException("url");
			}
			this.url = url;
			this.isValidUrl = this.ValidateUrl();
			this.tenantHostName = url.Host;
		}

		// Token: 0x06012F66 RID: 77670 RVA: 0x0074C18C File Offset: 0x0074A38C
		private bool ValidateUrl()
		{
			ShortDomainLinkUrlResource shortDomainLinkUrlResource = new ShortDomainLinkUrlResource(this.url);
			if (shortDomainLinkUrlResource.IsValidUrl)
			{
				ULS.SendTraceTag(23445592U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): It is short domain url, not sharing link.");
				return false;
			}
			ShortFriendlyUrlV1Resource shortFriendlyUrlV1Resource = new ShortFriendlyUrlV1Resource(this.url);
			if (shortFriendlyUrlV1Resource.IsValidUrl)
			{
				ULS.SendTraceTag(23445593U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): It is short friendly url, not sharing link.");
				return false;
			}
			if (this.url.AbsolutePath.EndsWith("guestaccess.aspx", StringComparison.OrdinalIgnoreCase))
			{
				if (this.url.Segments.Length < 4)
				{
					ULS.SendTraceTag(20789149U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): Guest access sharing link url needs at least 4 segments.");
					return false;
				}
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(this.url.Query);
				if (nameValueCollection.Get("share") == null)
				{
					ULS.SendTraceTag(20789150U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharingLinkUrlResource.ValidateUrl(): URL query parameter should have {0} query parameter.", new object[] { "share" }));
					return false;
				}
			}
			else if (this.url.PathAndQuery.Length == 1 && this.url.PathAndQuery.Equals("/"))
			{
				ULS.SendTraceTag(20789151U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): This url only has host without additional site information.");
				return false;
			}
			return true;
		}

		// Token: 0x06012F67 RID: 77671 RVA: 0x0074C2C4 File Offset: 0x0074A4C4
		public Uri ConvertToShortDomainLink(Uri shortDomainServiceHostUrl, string hint, bool compressed = true)
		{
			if (shortDomainServiceHostUrl == null)
			{
				ULS.SendTraceTag(20789153U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortDomainLink(): shortDomainServiceHostUrl is null.");
				throw new ArgumentNullException("shortDomainServiceHostUrl");
			}
			if (string.IsNullOrEmpty(hint))
			{
				ULS.SendTraceTag(20789154U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortDomainLink(): hint is null or empty.");
				throw new ArgumentNullException("hint");
			}
			if (!this.isValidUrl)
			{
				ULS.SendTraceTag(20789155U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortDomainLink(): SharingLinkUrlResource.ConvertToShortDomainLink(): Invalid url to convert to short domain url.");
				throw new InvalidOperationException(this.url.OriginalString);
			}
			return SharingLinkConverter.ToShortDomainLink(this.url, shortDomainServiceHostUrl, hint, compressed);
		}

		// Token: 0x06012F68 RID: 77672 RVA: 0x0074C364 File Offset: 0x0074A564
		public Uri ConvertToShortFriendlyLinkV1(string hint)
		{
			if (string.IsNullOrEmpty(hint))
			{
				ULS.SendTraceTag(23445594U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortFriendlyLinkV1(): hint is null or empty.");
				throw new ArgumentNullException("hint");
			}
			if (!this.isValidUrl)
			{
				ULS.SendTraceTag(23445595U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortFriendlyLinkV1(): Invalid url to convert to short friendly url.");
				throw new InvalidOperationException(this.url.OriginalString);
			}
			return SharingLinkConverter.ToShortFriendlyLinkV1(this.url, hint);
		}

		// Token: 0x0400C6C8 RID: 50888
		private Uri url;

		// Token: 0x0400C6C9 RID: 50889
		private string tenantHostName;

		// Token: 0x0400C6CA RID: 50890
		private bool isValidUrl;
	}
}
