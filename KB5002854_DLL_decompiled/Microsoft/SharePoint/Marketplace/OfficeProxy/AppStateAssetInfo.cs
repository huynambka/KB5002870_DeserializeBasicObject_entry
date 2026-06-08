using System;
using System.Globalization;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class AppStateAssetInfo
{
	public string Id { get; set; }

	public string Title { get; set; }

	public string ProductId { get; set; }

	public Version Version { get; set; }

	public AppState State { get; set; }

	public Version UnsafeVersion { get; set; }

	public AppStateAssetInfo()
	{
	}

	private AppStateAssetInfo(string assetId, string title, string productId, Version version, Version unsafeVersion, AppState state)
	{
		Id = assetId;
		Title = title;
		ProductId = productId;
		Version = version;
		UnsafeVersion = unsafeVersion;
		State = state;
	}

	private static AppStateAssetInfo Create(XElement element, AppState? forceState)
	{
		bool flag = true;
		string text = (string)element.Attribute(OfficeProxy.OfficeNamespace + "assetid");
		string title = (string)element.Attribute(OfficeProxy.OfficeNamespace + "title");
		string text2 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "prodid");
		Version version = null;
		Version version2 = null;
		string versionString = null;
		string versionString2 = null;
		bool flag2 = AssetInfo.TryParseVersion(element, "ver", out version, out versionString);
		bool flag3 = AssetInfo.TryParseVersion(element, "upv", out version2, out versionString2);
		string text3 = null;
		AppState state = AppState.OK;
		if (forceState.HasValue)
		{
			text3 = forceState.Value.ToString();
			state = forceState.Value;
		}
		else
		{
			text3 = (string)element.Attribute(OfficeProxy.OfficeNamespace + "state");
			if (!string.IsNullOrEmpty(text3) && int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && Enum.IsDefined(typeof(AppState), result))
			{
				state = (AppState)result;
			}
			else
			{
				flag = false;
			}
		}
		if (string.IsNullOrEmpty(text) || !flag2 || !flag3)
		{
			flag = false;
		}
		AppStateAssetInfo result2 = null;
		if (flag)
		{
			result2 = new AppStateAssetInfo(text, title, text2, version, version2, state);
		}
		else
		{
			ULS.SendTraceTag(2425675u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Encountered invalid app state information from SharePoint Store. Asset Id:{0}, Product Id:{1}, State:{2}, Version:{3}, Unsafe Version:{4}", text ?? string.Empty, text2 ?? string.Empty, text3 ?? string.Empty, versionString ?? string.Empty, versionString2 ?? string.Empty);
		}
		return result2;
	}

	internal static AppStateAssetInfo CreateWithState(XElement element, AppState forceState)
	{
		return Create(element, forceState);
	}

	internal static AppStateAssetInfo Create(XElement element)
	{
		return Create(element, null);
	}
}
