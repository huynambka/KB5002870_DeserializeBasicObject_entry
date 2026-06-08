using System;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific;

internal class StsInformation
{
	private Uri issuerMetadataAddressUrl;

	private AuthenticationScheme scheme;

	private bool canceled;

	private bool timedout;

	private string cookie;

	public Uri IssuerMetadataAddressUrl
	{
		get
		{
			return issuerMetadataAddressUrl;
		}
		set
		{
			issuerMetadataAddressUrl = value;
		}
	}

	public AuthenticationScheme AuthenticationScheme
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return scheme;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			scheme = value;
		}
	}

	public string Cookie
	{
		get
		{
			return cookie;
		}
		set
		{
			cookie = value;
		}
	}

	public bool Canceled
	{
		get
		{
			return canceled;
		}
		set
		{
			canceled = value;
		}
	}

	public bool Timedout
	{
		get
		{
			return timedout;
		}
		set
		{
			timedout = value;
		}
	}

	public StsInformation(Uri issuerMetaUrl)
	{
		if (issuerMetaUrl == null)
		{
			throw new ArgumentNullException("issuerMetaUrl");
		}
		issuerMetadataAddressUrl = issuerMetaUrl;
	}
}
