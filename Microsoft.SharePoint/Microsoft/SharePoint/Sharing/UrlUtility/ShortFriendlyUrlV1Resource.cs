using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E10 RID: 7696
	internal class ShortFriendlyUrlV1Resource : IShareByLinkUrlResource
	{
		// Token: 0x17005B6B RID: 23403
		// (get) Token: 0x06012F6F RID: 77679 RVA: 0x0074C581 File Offset: 0x0074A781
		public string TenantHostName
		{
			get
			{
				return this.tenantHostName;
			}
		}

		// Token: 0x17005B6C RID: 23404
		// (get) Token: 0x06012F70 RID: 77680 RVA: 0x0074C589 File Offset: 0x0074A789
		public bool IsValidUrl
		{
			get
			{
				return this.isValidUrl;
			}
		}

		// Token: 0x06012F71 RID: 77681 RVA: 0x0074C594 File Offset: 0x0074A794
		public ShortFriendlyUrlV1Resource(Uri url)
		{
			if (url == null)
			{
				ULS.SendTraceTag(23445596U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlV1Resource.ShortFriendlyUrlV1Resource(): url is null.");
				throw new ArgumentNullException("url");
			}
			if (!url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(23445597U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlV1Resource.ShortFriendlyUrlV1Resource(): url.IsAbsoluteUri is false.");
				throw new FormatException("url");
			}
			this.url = url;
			this.isValidUrl = this.ValidateUrl();
			this.tenantHostName = url.Host;
		}

		// Token: 0x06012F72 RID: 77682 RVA: 0x0074C61C File Offset: 0x0074A81C
		private bool ValidateUrl()
		{
			if (this.url.Segments.Length < 4)
			{
				ULS.SendTraceTag(23445598U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlV1Resource.ValidateUrl(): Short friendly url v1 should have 4 segments at least.");
				return false;
			}
			string[] segments = this.url.Segments;
			if (!segments[1].StartsWith(":") || segments[1].IndexOf(":", 2, StringComparison.Ordinal) == -1 || (!segments[2].Equals("r/", StringComparison.OrdinalIgnoreCase) && !ShortFriendlyUrlCompressionV1.IsCompressedUrl(this.url)))
			{
				ULS.SendTraceTag(23445599U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlV1Resource.ValidateUrl(): Invalid short friendly url v1 format.");
				return false;
			}
			return true;
		}

		// Token: 0x06012F73 RID: 77683 RVA: 0x0074C6B4 File Offset: 0x0074A8B4
		public Uri ConvertToSharingLink()
		{
			if (!this.isValidUrl)
			{
				ULS.SendTraceTag(23445600U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlV1Resource.ConvertToSharingLink(): Cannot convert invalid url to sharing link.");
				throw new InvalidOperationException(this.url.OriginalString);
			}
			return ShortFriendlyLinkV1Converter.ToSharingLink(this.url);
		}

		// Token: 0x0400C6CE RID: 50894
		private Uri url;

		// Token: 0x0400C6CF RID: 50895
		private string tenantHostName;

		// Token: 0x0400C6D0 RID: 50896
		private bool isValidUrl;
	}
}
