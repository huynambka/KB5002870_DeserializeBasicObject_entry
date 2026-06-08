using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal class ShortFriendlyUrlV1Resource : IShareByLinkUrlResource
{
	private Uri url;

	private string tenantHostName;

	private bool isValidUrl;

	public string TenantHostName => tenantHostName;

	public bool IsValidUrl => isValidUrl;

	public ShortFriendlyUrlV1Resource(Uri url)
	{
		if (url == null)
		{
			ULS.SendTraceTag(23445596u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlV1Resource.ShortFriendlyUrlV1Resource(): url is null.");
			throw new ArgumentNullException("url");
		}
		if (!url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(23445597u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlV1Resource.ShortFriendlyUrlV1Resource(): url.IsAbsoluteUri is false.");
			throw new FormatException("url");
		}
		this.url = url;
		isValidUrl = ValidateUrl();
		tenantHostName = url.Host;
	}

	private bool ValidateUrl()
	{
		if (url.Segments.Length < 4)
		{
			ULS.SendTraceTag(23445598u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlV1Resource.ValidateUrl(): Short friendly url v1 should have 4 segments at least.");
			return false;
		}
		string[] segments = url.Segments;
		if (!segments[1].StartsWith(":") || segments[1].IndexOf(":", 2, StringComparison.Ordinal) == -1 || (!segments[2].Equals("r/", StringComparison.OrdinalIgnoreCase) && !ShortFriendlyUrlCompressionV1.IsCompressedUrl(url)))
		{
			ULS.SendTraceTag(23445599u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortFriendlyUrlV1Resource.ValidateUrl(): Invalid short friendly url v1 format.");
			return false;
		}
		return true;
	}

	public Uri ConvertToSharingLink()
	{
		if (!isValidUrl)
		{
			ULS.SendTraceTag(23445600u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortFriendlyUrlV1Resource.ConvertToSharingLink(): Cannot convert invalid url to sharing link.");
			throw new InvalidOperationException(url.OriginalString);
		}
		return ShortFriendlyLinkV1Converter.ToSharingLink(url);
	}
}
