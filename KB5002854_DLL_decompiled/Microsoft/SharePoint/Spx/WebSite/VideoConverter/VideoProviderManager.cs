using System;
using Microsoft.SharePoint.Spx.WebSite.Controls;

namespace Microsoft.SharePoint.Spx.WebSite.VideoConverter;

public static class VideoProviderManager
{
	public const string WIDTH = "{width}";

	public const string HEIGHT = "{height}";

	public static string SoapboxAppId
	{
		get
		{
			VideoProvider[] videoProviders = VideoProviderHelper.VideoProviders;
			VideoProvider[] array = videoProviders;
			foreach (VideoProvider videoProvider in array)
			{
				if (videoProvider.IsSoapbox)
				{
					return videoProvider.AppId;
				}
			}
			return string.Empty;
		}
	}

	public static VideoProvider FindProviderFromUrl(string urlInput)
	{
		VideoProvider[] videoProviders = VideoProviderHelper.VideoProviders;
		VideoProvider[] array = videoProviders;
		foreach (VideoProvider videoProvider in array)
		{
			if (videoProvider.MatchesUrl(urlInput))
			{
				return videoProvider;
			}
		}
		return null;
	}

	public static VideoProvider FindProviderFromProviderId(string id)
	{
		if (id == null)
		{
			return null;
		}
		VideoProvider[] videoProviders = VideoProviderHelper.VideoProviders;
		VideoProvider[] array = videoProviders;
		foreach (VideoProvider videoProvider in array)
		{
			if (id.Equals(videoProvider.ServiceId, StringComparison.OrdinalIgnoreCase))
			{
				return videoProvider;
			}
		}
		return null;
	}

	public static Video FindVideo(string input)
	{
		VideoProvider videoProvider = FindProviderFromUrl(input);
		if (videoProvider != null)
		{
			if (videoProvider.UrlConvertError)
			{
				throw new WebSiteException();
			}
			return videoProvider.VideoFromUrl(input);
		}
		return null;
	}

	public static Video CreateSoapboxVideoFromId(string id)
	{
		VideoProvider[] videoProviders = VideoProviderHelper.VideoProviders;
		VideoProvider[] array = videoProviders;
		foreach (VideoProvider videoProvider in array)
		{
			if (videoProvider.IsSoapbox)
			{
				return videoProvider.VideoFromId(id);
			}
		}
		return null;
	}
}
