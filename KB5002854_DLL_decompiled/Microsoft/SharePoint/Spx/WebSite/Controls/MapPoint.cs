using System;
using System.Collections;
using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public static class MapPoint
{
	private static string classId = "LocationControl:MapPoint";

	private static System.Globalization.CultureInfo xmlNumericCI = new System.Globalization.CultureInfo("en-US");

	public static FindResults FindAddress(string cultureName, FindAddressSpecification findAddressSpec)
	{
		FindServiceSoap findServiceSoap = new FindServiceSoap();
		findServiceSoap.Proxy = Proxy.GetWebProxy();
		NetworkCredential mapPointCredentials = GetMapPointCredentials();
		findServiceSoap.Credentials = mapPointCredentials;
		findServiceSoap.PreAuthenticate = true;
		UserInfoFindHeader userInfoFindHeader = new UserInfoFindHeader();
		userInfoFindHeader.DefaultDistanceUnit = DistanceUnit.Kilometer;
		userInfoFindHeader.Culture = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.CultureInfo();
		userInfoFindHeader.Culture.Name = cultureName;
		findServiceSoap.UserInfoFindHeaderValue = userInfoFindHeader;
		return findServiceSoap.FindAddress(findAddressSpec);
	}

	public static MapImage[] GetMap(string cultureName, MapSpecification mapSpec)
	{
		RenderServiceSoap renderServiceSoap = new RenderServiceSoap();
		renderServiceSoap.Proxy = Proxy.GetWebProxy();
		NetworkCredential mapPointCredentials = GetMapPointCredentials();
		renderServiceSoap.Credentials = mapPointCredentials;
		renderServiceSoap.PreAuthenticate = true;
		UserInfoRenderHeader userInfoRenderHeader = new UserInfoRenderHeader();
		userInfoRenderHeader.DefaultDistanceUnit = DistanceUnit.Kilometer;
		userInfoRenderHeader.Culture = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.CultureInfo();
		userInfoRenderHeader.Culture.Name = cultureName;
		renderServiceSoap.UserInfoRenderHeaderValue = userInfoRenderHeader;
		return renderServiceSoap.GetMap(mapSpec);
	}

	public static string GetCountryDataSource(string cultureName, string country)
	{
		if (string.IsNullOrEmpty(country))
		{
			return "MapPoint.NA";
		}
		try
		{
			CommonServiceSoap commonServiceSoap = new CommonServiceSoap();
			commonServiceSoap.Proxy = Proxy.GetWebProxy();
			NetworkCredential mapPointCredentials = GetMapPointCredentials();
			commonServiceSoap.Credentials = mapPointCredentials;
			commonServiceSoap.PreAuthenticate = true;
			UserInfoHeader userInfoHeader = new UserInfoHeader();
			userInfoHeader.Culture = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.CultureInfo();
			userInfoHeader.Culture.Name = cultureName;
			commonServiceSoap.UserInfoHeaderValue = userInfoHeader;
			DataSource[] dataSourceInfo = commonServiceSoap.GetDataSourceInfo(null);
			for (int i = 0; i < dataSourceInfo.Length; i++)
			{
				if ((dataSourceInfo[i].Capability & DataSourceCapability.CanFindAddress) != DataSourceCapability.CanFindAddress || (dataSourceInfo[i].Capability & DataSourceCapability.CanDrawMaps) != DataSourceCapability.CanDrawMaps || (dataSourceInfo[i].Capability & DataSourceCapability.CanRoute) != DataSourceCapability.CanRoute)
				{
					continue;
				}
				int[] entityExtent = dataSourceInfo[i].EntityExtent;
				CountryRegionInfo[] countryRegionInfo = commonServiceSoap.GetCountryRegionInfo(entityExtent);
				for (int j = 0; j < countryRegionInfo.Length; j++)
				{
					if (country.Equals(countryRegionInfo[j].FriendlyName, StringComparison.OrdinalIgnoreCase) || country.Equals(countryRegionInfo[j].OfficialName, StringComparison.OrdinalIgnoreCase) || country.Equals(countryRegionInfo[j].Iso2, StringComparison.OrdinalIgnoreCase) || country.Equals(countryRegionInfo[j].Iso3, StringComparison.OrdinalIgnoreCase))
					{
						return dataSourceInfo[i].Name;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606885u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "GetCountryDataSource", "Getting Coutnry Data Source Failed. Exception: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return "MapPoint.NA";
	}

	public static ArrayList GetCountries(string cultureName)
	{
		ArrayList arrayList = new ArrayList();
		try
		{
			CommonServiceSoap commonServiceSoap = new CommonServiceSoap();
			commonServiceSoap.Proxy = Proxy.GetWebProxy();
			NetworkCredential mapPointCredentials = GetMapPointCredentials();
			commonServiceSoap.Credentials = mapPointCredentials;
			commonServiceSoap.PreAuthenticate = true;
			UserInfoHeader userInfoHeader = new UserInfoHeader();
			userInfoHeader.Culture = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.CultureInfo();
			userInfoHeader.Culture.Name = cultureName;
			commonServiceSoap.UserInfoHeaderValue = userInfoHeader;
			DataSource[] dataSourceInfo = commonServiceSoap.GetDataSourceInfo(null);
			for (int i = 0; i < dataSourceInfo.Length; i++)
			{
				if ((dataSourceInfo[i].Capability & DataSourceCapability.CanFindAddress) == DataSourceCapability.CanFindAddress && (dataSourceInfo[i].Capability & DataSourceCapability.CanDrawMaps) == DataSourceCapability.CanDrawMaps && (dataSourceInfo[i].Capability & DataSourceCapability.CanRoute) == DataSourceCapability.CanRoute)
				{
					int[] entityExtent = dataSourceInfo[i].EntityExtent;
					CountryRegionInfo[] countryRegionInfo = commonServiceSoap.GetCountryRegionInfo(entityExtent);
					for (int j = 0; j < countryRegionInfo.Length; j++)
					{
						arrayList.Add(new MapPointCountry(countryRegionInfo[j].Iso2, countryRegionInfo[j].FriendlyName, dataSourceInfo[i].Name));
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606886u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "GetCountries", "Failed to get country/region list. Exception: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return arrayList;
	}

	public static ArrayList FindLocations(string cultureName, string dataSourceName, string countryRegion, string address)
	{
		ArrayList arrayList = new ArrayList();
		if (string.IsNullOrEmpty(address))
		{
			throw new ArgumentNullException("address");
		}
		Address address2 = new Address();
		address2.CountryRegion = countryRegion;
		address2.FormattedAddress = address.Replace("\r\n", ",").Replace("\r", ",").Replace("\n", ",");
		FindOptions findOptions = new FindOptions();
		findOptions.ThresholdScore = 0.0;
		FindAddressSpecification findAddressSpecification = new FindAddressSpecification();
		findAddressSpecification.InputAddress = address2;
		findAddressSpecification.Options = findOptions;
		findAddressSpecification.DataSourceName = dataSourceName;
		FindResults findResults = null;
		try
		{
			findResults = FindAddress(cultureName, findAddressSpecification);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606887u, ULSCat.msoulscat_spx_website, ULSTraceLevel.VerboseEx, SPXDiagnosticCategory.GetLogFormatString(classId, "FindLocations", "Failed to find location. Exception: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		if (findResults != null && findResults.Results != null)
		{
			for (int i = 0; i < findResults.Results.Length; i++)
			{
				ViewByBoundingRectangle byBoundingRectangle = findResults.Results[i].FoundLocation.BestMapView.ByBoundingRectangle;
				MapPointLocation value = new MapPointLocation(findResults.Results[i].Score, findResults.Results[i].FoundLocation.Address.FormattedAddress, findResults.Results[i].FoundLocation.Address.AddressLine, findResults.Results[i].FoundLocation.Address.PrimaryCity, findResults.Results[i].FoundLocation.Address.SecondaryCity, findResults.Results[i].FoundLocation.Address.Subdivision, findResults.Results[i].FoundLocation.Address.PostalCode, findResults.Results[i].FoundLocation.Address.CountryRegion, findResults.Results[i].FoundLocation.LatLong.Latitude, findResults.Results[i].FoundLocation.LatLong.Longitude, byBoundingRectangle.BoundingRectangle.Northeast.Latitude, byBoundingRectangle.BoundingRectangle.Northeast.Longitude, byBoundingRectangle.BoundingRectangle.Southwest.Latitude, byBoundingRectangle.BoundingRectangle.Southwest.Longitude);
				arrayList.Add(value);
			}
		}
		return arrayList;
	}

	public static string FindLocationsXml(string cultureName, string dataSourceName, string countryRegion, string address)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (LocationMapConfig.MapSource == "BingMaps")
		{
			return BingMaps.FindLocationsXml(cultureName, dataSourceName, countryRegion, address);
		}
		ArrayList arrayList = FindLocations(cultureName, dataSourceName, countryRegion, address);
		stringBuilder.Append("<locations>");
		foreach (MapPointLocation item in arrayList)
		{
			stringBuilder.Append("<location");
			stringBuilder.Append(" Score=\"");
			stringBuilder.Append(item.Score.ToString(xmlNumericCI));
			stringBuilder.Append("\"");
			stringBuilder.Append(" FormattedAddress=\"");
			stringBuilder.Append(AntiXss.HtmlEncode(item.FormattedAddress));
			stringBuilder.Append("\"");
			stringBuilder.Append(" AddressLine=\"");
			stringBuilder.Append(AntiXss.HtmlEncode(item.AddressLine));
			stringBuilder.Append("\"");
			stringBuilder.Append(" PrimaryCity=\"");
			stringBuilder.Append(AntiXss.HtmlEncode(item.PrimaryCity));
			stringBuilder.Append("\"");
			stringBuilder.Append(" SecondaryCity=\"");
			stringBuilder.Append(AntiXss.HtmlEncode(item.SecondaryCity));
			stringBuilder.Append("\"");
			stringBuilder.Append(" Subdivision=\"");
			stringBuilder.Append(AntiXss.HtmlEncode(item.Subdivision));
			stringBuilder.Append("\"");
			stringBuilder.Append(" PostalCode=\"");
			stringBuilder.Append(AntiXss.HtmlEncode(item.PostalCode));
			stringBuilder.Append("\"");
			stringBuilder.Append(" CountryRegion=\"");
			stringBuilder.Append(AntiXss.HtmlEncode(item.CountryRegion));
			stringBuilder.Append("\"");
			stringBuilder.Append(" Latitude=\"");
			stringBuilder.Append(item.Latitude.ToString(xmlNumericCI));
			stringBuilder.Append("\"");
			stringBuilder.Append(" Longitude=\"");
			stringBuilder.Append(item.Longitude.ToString(xmlNumericCI));
			stringBuilder.Append("\"");
			stringBuilder.Append(" NorthLatitude=\"");
			stringBuilder.Append(item.NorthLatitude.ToString(xmlNumericCI));
			stringBuilder.Append("\"");
			stringBuilder.Append(" EastLongitude=\"");
			stringBuilder.Append(item.EastLongitude.ToString(xmlNumericCI));
			stringBuilder.Append("\"");
			stringBuilder.Append(" SouthLatitude=\"");
			stringBuilder.Append(item.SouthLatitude.ToString(xmlNumericCI));
			stringBuilder.Append("\"");
			stringBuilder.Append(" WestLongitude=\"");
			stringBuilder.Append(item.WestLongitude.ToString(xmlNumericCI));
			stringBuilder.Append("\"");
			stringBuilder.Append("/>");
		}
		stringBuilder.Append("</locations>");
		return stringBuilder.ToString();
	}

	public static string GetIso2CountryCode(string countryName, string cultureName)
	{
		try
		{
			CommonServiceSoap commonServiceSoap = new CommonServiceSoap();
			commonServiceSoap.Proxy = Proxy.GetWebProxy();
			NetworkCredential mapPointCredentials = GetMapPointCredentials();
			commonServiceSoap.Credentials = mapPointCredentials;
			commonServiceSoap.PreAuthenticate = true;
			UserInfoHeader userInfoHeader = new UserInfoHeader();
			userInfoHeader.Culture = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.CultureInfo();
			userInfoHeader.Culture.Name = cultureName;
			commonServiceSoap.UserInfoHeaderValue = userInfoHeader;
			CountryRegionInfo[] countryRegionInfo = commonServiceSoap.GetCountryRegionInfo(null);
			foreach (CountryRegionInfo countryRegionInfo2 in countryRegionInfo)
			{
				if (countryRegionInfo2.FriendlyName.Equals(countryName, StringComparison.OrdinalIgnoreCase) || countryRegionInfo2.Iso2.Equals(countryName, StringComparison.OrdinalIgnoreCase) || countryRegionInfo2.Iso3.Equals(countryName, StringComparison.OrdinalIgnoreCase) || countryRegionInfo2.OfficialName.Equals(countryName, StringComparison.OrdinalIgnoreCase))
				{
					return countryRegionInfo2.Iso2;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606888u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "GetIso2CountryCode", "Failed to get ISO2 Country Code. Exception: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return null;
	}

	private static NetworkCredential GetMapPointCredentials()
	{
		string configData = WebConfigManager.GetConfigData("MapPoint_UserName", "113001");
		string configData2 = WebConfigManager.GetConfigData("MapPoint_Password", "ZA3dk9_r");
		return new NetworkCredential(configData, configData2);
	}
}
