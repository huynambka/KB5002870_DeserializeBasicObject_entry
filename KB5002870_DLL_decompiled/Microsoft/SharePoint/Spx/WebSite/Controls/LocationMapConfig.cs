using System.Globalization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public sealed class LocationMapConfig
{
	private static string bingMapKey = WebConfigManager.GetConfigData("BingMapKey");

	private static string mapSource = WebConfigManager.GetConfigData("MapSource");

	private static string mapSite = WebConfigManager.GetConfigData("MapSite");

	private static string defaultMapSite = "bing.com/maps";

	private static string bingMapsUrl = WebConfigManager.GetConfigData("BingMapsUrl");

	private static string bingMapsPushpin = WebConfigManager.GetConfigData("BingMapsPushpin");

	private static string bingMapsGeoCode = WebConfigManager.GetConfigData("BingMapsGeoCode");

	private static bool countryspecific = WebConfigManager.GetConfigData("CountrySpecific").ToUpper(CultureInfo.InvariantCulture) != "FALSE";

	public static string BingMapKey => bingMapKey;

	public static string MapSource => mapSource;

	public static string MapSite
	{
		get
		{
			string text;
			if ((text = MapSource) != null && text == "BingMaps")
			{
				if (mapSite == null)
				{
					return defaultMapSite;
				}
				return mapSite;
			}
			return defaultMapSite;
		}
	}

	public static string BingMapsUrl => bingMapsUrl;

	public static string BingMapsPushpin => bingMapsPushpin;

	public static string BingMapsGeoCode
	{
		get
		{
			if (bingMapsGeoCode != null)
			{
				return bingMapsGeoCode;
			}
			return "http://{0}/REST/v1/Locations/{2}?o=xml&amp;key={1}";
		}
	}

	public static bool CountrySpecific
	{
		get
		{
			string text;
			if ((text = MapSource) != null && text == "BingMaps")
			{
				if (!countryspecific)
				{
					return countryspecific;
				}
				return true;
			}
			return true;
		}
	}

	private LocationMapConfig()
	{
	}
}
