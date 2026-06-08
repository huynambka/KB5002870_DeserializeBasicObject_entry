using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Packaging;

[ClientCallableType(ServerTypeId = "393DBB05-A6C5-4159-83A7-DD70055AD640", Name = "AppDetails")]
internal sealed class SPAppDetails
{
	[ClientCallableProperty(SetProperty = false)]
	internal string EulaUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string Publisher { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string ShortDescription { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string SupportUrl { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string PrivacyUrl { get; private set; }

	internal SPAppDetails(SPAppMetadataDetail appDetails)
	{
		if (appDetails.BasicDetails != null)
		{
			Publisher = appDetails.BasicDetails.Publisher;
			ShortDescription = appDetails.BasicDetails.ShortDescription;
		}
		SupportUrl = GetScrubbedUrl(appDetails.SupportUrl);
		EulaUrl = GetScrubbedUrl(appDetails.eulaUrl);
		PrivacyUrl = GetScrubbedUrl(appDetails.PrivacyUrl);
	}

	private string GetScrubbedUrl(string url)
	{
		if (!string.IsNullOrEmpty(url) && (url.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https:", StringComparison.OrdinalIgnoreCase)))
		{
			return url;
		}
		return null;
	}
}
