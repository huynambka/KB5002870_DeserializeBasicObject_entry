using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal class ShortDomainLinkUrlResource : IShareByLinkUrlResource
{
	private Uri url;

	private string tenantHostName;

	private bool isValidUrl;

	public string TenantHostName => tenantHostName;

	public bool IsValidUrl => isValidUrl;

	public ShortDomainLinkUrlResource(Uri url)
	{
		if (url == null)
		{
			ULS.SendTraceTag(20789184u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkUrlResource.ShortDomainLinkUrlResource(): url is null.");
			throw new ArgumentNullException("url");
		}
		if (!url.IsAbsoluteUri)
		{
			ULS.SendTraceTag(20789185u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkUrlResource.ShortDomainLinkUrlResource(): url.IsAbsoluteUri is false.");
			throw new FormatException("url");
		}
		this.url = url;
		isValidUrl = ValidateUrl();
	}

	private bool ValidateUrl()
	{
		if (url.Segments.Length < 5)
		{
			ULS.SendTraceTag(20789186u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShortDomainLinkUrlResource.ValidateUrl(): Short domain link url should have 5 segments at least. Ex: https://onedrive-tst.com/x/z!s/contoso.sharepoint.com/EvOdArfANUWKBCGYBiPpt1s2taAUGopHjkS4ALpY29c");
			return false;
		}
		switch (ShortDomainLinkConverter.GetShortDomainLinkType(url))
		{
		case ShortDomainLinkType.Unknown:
			ULS.SendTraceTag(20789187u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "ShortDomainLinkUrlResource.ValidateUrl(): Unknown short domain link type. URL: {0}.", new object[1] { url }));
			return false;
		case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl:
		case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl:
		case ShortDomainLinkType.DirectLinkInCompressedShortDomainUrl2:
		case ShortDomainLinkType.SharingLinkInCompressedShortDomainUrl2:
			tenantHostName = PatternCompression.DecompressHostName(url.Segments[2] + url.Segments[3]);
			break;
		default:
			tenantHostName = url.Segments[3].TrimEnd('/');
			break;
		}
		return true;
	}

	public Uri ConvertToSharingLink()
	{
		if (!isValidUrl)
		{
			ULS.SendTraceTag(20789188u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShortDomainLinkUrlResource.ConvertToSharingLink(): Cannot convert invalid url to sharing link.");
			throw new InvalidOperationException(url.OriginalString);
		}
		return ShortDomainLinkConverter.ToSharingLink(url);
	}

	public static string GetHostName(string shortDomainLinkTypeAndArg)
	{
		return PatternCompression.DecompressHostName(shortDomainLinkTypeAndArg);
	}
}
