using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal class SharingLinkUrlResource : IShareByLinkUrlResource
{
	private Uri url;

	private string tenantHostName;

	private bool isValidUrl;

	public string TenantHostName => tenantHostName;

	public bool IsValidUrl => isValidUrl;

	public SharingLinkUrlResource(Uri url)
	{
		if (url == null)
		{
			ULS.SendTraceTag(20789147u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.SharingLinkUrlResource(): url is null.");
			throw new ArgumentNullException("url");
		}
		if (!url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(20789148u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.SharingLinkUrlResource(): url.IsAbsoluteUri is false.");
			throw new FormatException("url");
		}
		this.url = url;
		isValidUrl = ValidateUrl();
		tenantHostName = url.Host;
	}

	private bool ValidateUrl()
	{
		ShortDomainLinkUrlResource shortDomainLinkUrlResource = new ShortDomainLinkUrlResource(url);
		if (shortDomainLinkUrlResource.IsValidUrl)
		{
			ULS.SendTraceTag(23445592u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): It is short domain url, not sharing link.");
			return false;
		}
		ShortFriendlyUrlV1Resource shortFriendlyUrlV1Resource = new ShortFriendlyUrlV1Resource(url);
		if (shortFriendlyUrlV1Resource.IsValidUrl)
		{
			ULS.SendTraceTag(23445593u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): It is short friendly url, not sharing link.");
			return false;
		}
		if (url.AbsolutePath.EndsWith("guestaccess.aspx", StringComparison.OrdinalIgnoreCase))
		{
			if (url.Segments.Length < 4)
			{
				ULS.SendTraceTag(20789149u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): Guest access sharing link url needs at least 4 segments.");
				return false;
			}
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Query);
			if (nameValueCollection.Get("share") == null)
			{
				ULS.SendTraceTag(20789150u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SharingLinkUrlResource.ValidateUrl(): URL query parameter should have {0} query parameter.", new object[1] { "share" }));
				return false;
			}
		}
		else if (url.PathAndQuery.Length == 1 && url.PathAndQuery.Equals("/"))
		{
			ULS.SendTraceTag(20789151u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ValidateUrl(): This url only has host without additional site information.");
			return false;
		}
		return true;
	}

	public Uri ConvertToShortDomainLink(Uri shortDomainServiceHostUrl, string hint, bool compressed = true)
	{
		if (shortDomainServiceHostUrl == null)
		{
			ULS.SendTraceTag(20789153u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortDomainLink(): shortDomainServiceHostUrl is null.");
			throw new ArgumentNullException("shortDomainServiceHostUrl");
		}
		if (string.IsNullOrEmpty(hint))
		{
			ULS.SendTraceTag(20789154u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortDomainLink(): hint is null or empty.");
			throw new ArgumentNullException("hint");
		}
		if (!isValidUrl)
		{
			ULS.SendTraceTag(20789155u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortDomainLink(): SharingLinkUrlResource.ConvertToShortDomainLink(): Invalid url to convert to short domain url.");
			throw new InvalidOperationException(url.OriginalString);
		}
		return SharingLinkConverter.ToShortDomainLink(url, shortDomainServiceHostUrl, hint, compressed);
	}

	public Uri ConvertToShortFriendlyLinkV1(string hint)
	{
		if (string.IsNullOrEmpty(hint))
		{
			ULS.SendTraceTag(23445594u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortFriendlyLinkV1(): hint is null or empty.");
			throw new ArgumentNullException("hint");
		}
		if (!isValidUrl)
		{
			ULS.SendTraceTag(23445595u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingLinkUrlResource.ConvertToShortFriendlyLinkV1(): Invalid url to convert to short friendly url.");
			throw new InvalidOperationException(url.OriginalString);
		}
		return SharingLinkConverter.ToShortFriendlyLinkV1(url, hint);
	}
}
