using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E0F RID: 7695
	internal class ShortDomainLinkUrlResource : IShareByLinkUrlResource
	{
		// Token: 0x17005B69 RID: 23401
		// (get) Token: 0x06012F69 RID: 77673 RVA: 0x0074C3D5 File Offset: 0x0074A5D5
		public string TenantHostName
		{
			get
			{
				return this.tenantHostName;
			}
		}

		// Token: 0x17005B6A RID: 23402
		// (get) Token: 0x06012F6A RID: 77674 RVA: 0x0074C3DD File Offset: 0x0074A5DD
		public bool IsValidUrl
		{
			get
			{
				return this.isValidUrl;
			}
		}

		// Token: 0x06012F6B RID: 77675 RVA: 0x0074C3E8 File Offset: 0x0074A5E8
		public ShortDomainLinkUrlResource(Uri url)
		{
			if (url == null)
			{
				ULS.SendTraceTag(20789184U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkUrlResource.ShortDomainLinkUrlResource(): url is null.");
				throw new ArgumentNullException("url");
			}
			if (!url.IsAbsoluteUri)
			{
				ULS.SendTraceTag(20789185U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkUrlResource.ShortDomainLinkUrlResource(): url.IsAbsoluteUri is false.");
				throw new FormatException("url");
			}
			this.url = url;
			this.isValidUrl = this.ValidateUrl();
		}

		// Token: 0x06012F6C RID: 77676 RVA: 0x0074C464 File Offset: 0x0074A664
		private bool ValidateUrl()
		{
			if (this.url.Segments.Length < 5)
			{
				ULS.SendTraceTag(20789186U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortDomainLinkUrlResource.ValidateUrl(): Short domain link url should have 5 segments at least. Ex: https://onedrive-tst.com/x/z!s/contoso.sharepoint.com/EvOdArfANUWKBCGYBiPpt1s2taAUGopHjkS4ALpY29c");
				return false;
			}
			ShortDomainLinkType shortDomainLinkType = ShortDomainLinkConverter.GetShortDomainLinkType(this.url);
			if (shortDomainLinkType == ShortDomainLinkType.Unknown)
			{
				ULS.SendTraceTag(20789187U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "ShortDomainLinkUrlResource.ValidateUrl(): Unknown short domain link type. URL: {0}.", new object[] { this.url }));
				return false;
			}
			if (shortDomainLinkType == ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl || shortDomainLinkType == ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl || shortDomainLinkType == ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2 || shortDomainLinkType == ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2)
			{
				this.tenantHostName = PatternCompression.DecompressHostName(this.url.Segments[2] + this.url.Segments[3]);
			}
			else
			{
				this.tenantHostName = this.url.Segments[3].TrimEnd(new char[] { '/' });
			}
			return true;
		}

		// Token: 0x06012F6D RID: 77677 RVA: 0x0074C53D File Offset: 0x0074A73D
		public Uri ConvertToSharingLink()
		{
			if (!this.isValidUrl)
			{
				ULS.SendTraceTag(20789188U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkUrlResource.ConvertToSharingLink(): Cannot convert invalid url to sharing link.");
				throw new InvalidOperationException(this.url.OriginalString);
			}
			return ShortDomainLinkConverter.ToSharingLink(this.url);
		}

		// Token: 0x06012F6E RID: 77678 RVA: 0x0074C579 File Offset: 0x0074A779
		public static string GetHostName(string shortDomainLinkTypeAndArg)
		{
			return PatternCompression.DecompressHostName(shortDomainLinkTypeAndArg);
		}

		// Token: 0x0400C6CB RID: 50891
		private Uri url;

		// Token: 0x0400C6CC RID: 50892
		private string tenantHostName;

		// Token: 0x0400C6CD RID: 50893
		private bool isValidUrl;
	}
}
