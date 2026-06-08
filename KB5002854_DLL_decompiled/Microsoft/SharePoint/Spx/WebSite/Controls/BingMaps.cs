using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Net;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebSite.GeocodeService;
using Microsoft.SharePoint.Spx.WebSite.ImageryService;
using Microsoft.SharePoint.Spx.WebSite.SearchService;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public sealed class BingMaps
{
	private static string CLID = "LocationControl:BingMaps";

	private static CultureInfo smXMLNumericCI = new CultureInfo("en-US");

	private BingMaps()
	{
	}

	public static string RequestImage(double _Latitude, double _Longitude)
	{
		string text = "";
		try
		{
			MapUriRequest mapUriRequest = new MapUriRequest();
			mapUriRequest.Credentials = new Microsoft.SharePoint.Spx.WebSite.ImageryService.Credentials();
			mapUriRequest.Credentials.ApplicationId = LocationMapConfig.BingMapKey;
			mapUriRequest.Center = new Microsoft.SharePoint.Spx.WebSite.ImageryService.Location();
			mapUriRequest.Center.Latitude = _Latitude;
			mapUriRequest.Center.Longitude = _Longitude;
			Pushpin pushpin = new Pushpin();
			pushpin.Location = new Microsoft.SharePoint.Spx.WebSite.ImageryService.Location();
			pushpin.Location.Latitude = _Latitude;
			pushpin.Location.Longitude = _Longitude;
			Pushpin[] pushpins = new Pushpin[1] { pushpin };
			mapUriRequest.Pushpins = pushpins;
			MapUriOptions mapUriOptions = new MapUriOptions();
			mapUriOptions.Style = MapStyle.Road;
			mapUriOptions.ZoomLevel = Convert.ToInt16(16);
			mapUriOptions.ImageSize = new Microsoft.SharePoint.Spx.WebSite.ImageryService.SizeOfint();
			mapUriOptions.ImageSize.Height = 310;
			mapUriOptions.ImageSize.Width = 310;
			mapUriRequest.Options = mapUriOptions;
			ImageryServiceClient imageryServiceClient = new ImageryServiceClient("BasicHttpBinding_IImageryService");
			MapUriResponse mapUri = imageryServiceClient.GetMapUri(mapUriRequest);
			string uri = mapUri.Uri;
			text = uri;
		}
		catch (Exception ex)
		{
			text = "An exception occurred: " + ex.Message;
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "RequestImage", "Result Uri: " + text));
		return text;
	}

	public static MapUriResponse GetMap(string cultureName)
	{
		MapUriResponse result = new MapUriResponse();
		try
		{
			MapUriRequest mapUriRequest = new MapUriRequest();
			mapUriRequest.Credentials = new Microsoft.SharePoint.Spx.WebSite.ImageryService.Credentials();
			mapUriRequest.Credentials.ApplicationId = LocationMapConfig.BingMapKey;
			mapUriRequest.Center = new Microsoft.SharePoint.Spx.WebSite.ImageryService.Location();
			mapUriRequest.Culture = cultureName;
			MapUriOptions mapUriOptions = new MapUriOptions();
			mapUriOptions.Style = MapStyle.AerialWithLabels_v1;
			mapUriOptions.ZoomLevel = 10;
			mapUriOptions.ImageSize = new Microsoft.SharePoint.Spx.WebSite.ImageryService.SizeOfint();
			mapUriOptions.ImageSize.Height = 400;
			mapUriOptions.ImageSize.Width = 600;
			mapUriOptions.ImageType = ImageType.Png;
			mapUriRequest.Options = mapUriOptions;
			Pushpin[] array = new Pushpin[1]
			{
				new Pushpin()
			};
			array[0].IconStyle = "11";
			array[0].Label = "CP";
			array[0].Location = new Microsoft.SharePoint.Spx.WebSite.ImageryService.Location();
			array[0].Location.Latitude = mapUriRequest.Center.Latitude;
			array[0].Location.Longitude = mapUriRequest.Center.Longitude;
			mapUriRequest.Pushpins = array;
			ImageryServiceClient imageryServiceClient = new ImageryServiceClient("BasicHttpBinding_IImageryService");
			result = imageryServiceClient.GetMapUri(mapUriRequest);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetMap", "Failed to get Map: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return result;
	}

	public static string GetMimeType(Image i)
	{
		if (i == null)
		{
			return null;
		}
		ImageCodecInfo[] imageDecoders = ImageCodecInfo.GetImageDecoders();
		foreach (ImageCodecInfo imageCodecInfo in imageDecoders)
		{
			if (imageCodecInfo.FormatID == i.RawFormat.Guid)
			{
				return imageCodecInfo.MimeType;
			}
		}
		return "image/unknown";
	}

	public static GeocodeResponse FindAddress(string addressLine)
	{
		try
		{
			GeocodeRequest geocodeRequest = new GeocodeRequest();
			geocodeRequest.Credentials = new Microsoft.SharePoint.Spx.WebSite.GeocodeService.Credentials();
			geocodeRequest.Credentials.ApplicationId = LocationMapConfig.BingMapKey;
			geocodeRequest.Query = addressLine;
			ConfidenceFilter[] array = new ConfidenceFilter[1]
			{
				new ConfidenceFilter()
			};
			array[0].MinimumConfidence = Microsoft.SharePoint.Spx.WebSite.GeocodeService.Confidence.High;
			GeocodeOptions geocodeOptions = new GeocodeOptions();
			geocodeOptions.Filters = array;
			geocodeRequest.Options = geocodeOptions;
			GeocodeServiceClient geocodeServiceClient = new GeocodeServiceClient("BasicHttpBinding_IGeocodeService");
			return geocodeServiceClient.Geocode(geocodeRequest);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "FindAddress", "Failed FindAddress: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
			return null;
		}
	}

	public static string GetIso2CountryCode(string countryName, string cultureName)
	{
		try
		{
			CultureInfo cultureInfo = new CultureInfo(cultureName);
			RegionInfo regionInfo = new RegionInfo(cultureInfo.TwoLetterISOLanguageName);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetIso2CountryCode", regionInfo.TwoLetterISORegionName + " for " + countryName + " :; " + cultureName));
			return regionInfo.TwoLetterISORegionName;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetIso2CountryCode", "Failed to Get Iso2 CountryCode: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return null;
	}

	public static string GetCountryDataSource(string cultureName, string country)
	{
		string result = "MapPoint.NA";
		if (country != null && country.Length != 0)
		{
			try
			{
				new CultureInfo(cultureName);
				country = country.ToUpper(CultureInfo.InvariantCulture);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetCountryDataSource", "Getting Coutnry Data Source Failed: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
			}
		}
		return result;
	}

	public static ArrayList FindLocations(string address)
	{
		string text = "BingMaps:FindLocations";
		ArrayList arrayList = new ArrayList();
		SearchServiceClient searchServiceClient = new SearchServiceClient("BasicHttpBinding_ISearchService");
		SearchRequest searchRequest = new SearchRequest();
		SearchResponse searchResponse = new SearchResponse();
		searchRequest.Credentials = new Microsoft.SharePoint.Spx.WebSite.SearchService.Credentials();
		searchRequest.Credentials.ApplicationId = LocationMapConfig.BingMapKey;
		Microsoft.SharePoint.Spx.WebSite.SearchService.ExecutionOptions executionOptions = new Microsoft.SharePoint.Spx.WebSite.SearchService.ExecutionOptions();
		executionOptions.SuppressFaults = true;
		searchRequest.Query = address;
		try
		{
			searchResponse = searchServiceClient.Search(searchRequest);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, text, "Failed to find locations: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		if (searchResponse != null && searchResponse.ResultSets != null)
		{
			SearchResultSet[] resultSets = searchResponse.ResultSets;
			foreach (SearchResultSet searchResultSet in resultSets)
			{
				SearchResultBase[] results = searchResultSet.Results;
				foreach (SearchResultBase searchResultBase in results)
				{
					Microsoft.SharePoint.Spx.WebSite.SearchService.GeocodeLocation[] locations = searchResultBase.LocationData.Locations;
					foreach (Microsoft.SharePoint.Spx.WebSite.SearchService.GeocodeLocation geocodeLocation in locations)
					{
						try
						{
							GeocodeResponse geocodeResponse = MakeReverseGeocodeRequest(geocodeLocation.Latitude, geocodeLocation.Longitude);
							int num = Convert.ToInt16(geocodeResponse.Results[0].Confidence, CultureInfo.InvariantCulture);
							string formattedAddress = geocodeResponse.Results[0].Address.FormattedAddress;
							string addressLine = geocodeResponse.Results[0].Address.AddressLine;
							string district = geocodeResponse.Results[0].Address.District;
							string adminDistrict = geocodeResponse.Results[0].Address.AdminDistrict;
							string locality = geocodeResponse.Results[0].Address.Locality;
							string postalCode = geocodeResponse.Results[0].Address.PostalCode;
							string countryRegion = geocodeResponse.Results[0].Address.CountryRegion;
							double latitude = geocodeResponse.Results[0].Locations[0].Latitude;
							double longitude = geocodeResponse.Results[0].Locations[0].Longitude;
							double latitude2 = geocodeResponse.Results[0].BestView.Northeast.Latitude;
							double longitude2 = geocodeResponse.Results[0].BestView.Northeast.Longitude;
							double latitude3 = geocodeResponse.Results[0].BestView.Southwest.Latitude;
							double longitude3 = geocodeResponse.Results[0].BestView.Southwest.Longitude;
							MapPointLocation value = new MapPointLocation(num, formattedAddress, addressLine, district, adminDistrict, locality, postalCode, countryRegion, latitude, longitude, latitude2, longitude2, latitude3, longitude3);
							arrayList.Add(value);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, text, "Failed to Reverse Geo Code: {0}"), SPXDiagnosticCategory.GetExceptionString(ex2));
						}
					}
				}
			}
		}
		return arrayList;
	}

	private static GeocodeResponse MakeReverseGeocodeRequest(double latitude, double longitude)
	{
		string text = "MakeReverseGeocodeRequest";
		GeocodeResponse result = new GeocodeResponse();
		try
		{
			string applicationId = "Bing Maps Key";
			ReverseGeocodeRequest reverseGeocodeRequest = new ReverseGeocodeRequest();
			reverseGeocodeRequest.Credentials = new Microsoft.SharePoint.Spx.WebSite.GeocodeService.Credentials();
			reverseGeocodeRequest.Credentials.ApplicationId = applicationId;
			Microsoft.SharePoint.Spx.WebSite.GeocodeService.Location location = new Microsoft.SharePoint.Spx.WebSite.GeocodeService.Location();
			location.Latitude = latitude;
			location.Longitude = longitude;
			reverseGeocodeRequest.Location = location;
			GeocodeServiceClient geocodeServiceClient = new GeocodeServiceClient("BasicHttpBinding_IGeocodeService");
			result = geocodeServiceClient.ReverseGeocode(reverseGeocodeRequest);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, text, "ReverseGeocodeRequest failed: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return result;
	}

	public static ArrayList GetCountries(string cultureName)
	{
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		try
		{
			CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
			CultureInfo[] array = cultures;
			foreach (CultureInfo cultureInfo in array)
			{
				RegionInfo regionInfo = new RegionInfo(cultureInfo.LCID);
				MapPointCountry value = new MapPointCountry(regionInfo.TwoLetterISORegionName, regionInfo.DisplayName, cultureInfo.Name);
				if (!arrayList2.Contains(regionInfo.TwoLetterISORegionName))
				{
					arrayList2.Add(regionInfo.TwoLetterISORegionName);
					arrayList.Add(value);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetCountries", "BingMaps: Failed to get Countries list. {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		if (arrayList.Count == 0)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetCountries", "Result is empty, using USA as default."));
			arrayList.Add(new MapPointCountry("US", "United States", cultureName));
		}
		return arrayList;
	}

	public static string FindLocationsXml(string cultureName, string dataSourceName, string countryRegion, string address)
	{
		string text = null;
		if (address == null)
		{
			address = string.Empty;
		}
		try
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "FindLocationXML", "inputs: " + string.Format(CultureInfo.InvariantCulture, "Culture={0} :DS={1} :region={2}", new object[3] { cultureName, dataSourceName, countryRegion })));
			string text2 = (LocationMapConfig.CountrySpecific ? dataSourceName : cultureName);
			string text3 = string.Format(CultureInfo.InvariantCulture, "http://dev.virtualearth.net/REST/v1/Locations/{0}?o=xml&c=" + text2 + "&key={1}", new object[2]
			{
				address.Replace(Environment.NewLine, ","),
				LocationMapConfig.BingMapKey
			});
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "FindLocationXML", "requestURL: " + text3));
			text = BuildLocationXml(GetXmlResponse(text3));
			if (text == null)
			{
				FindLocationsXml(address);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "FindLocationXML", "FindLocationXML failed: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
			text = FindLocationsXml(address);
		}
		return text;
	}

	public static string FindLocationsXml(string address)
	{
		string text = null;
		if (address == null)
		{
			address = string.Empty;
		}
		try
		{
			string requestUrl = string.Format(CultureInfo.InvariantCulture, "http://dev.virtualearth.net/REST/v1/Locations/{0}?o=xml&key={1}", new object[2]
			{
				address.Replace(Environment.NewLine, ","),
				LocationMapConfig.BingMapKey
			});
			text = BuildLocationXml(GetXmlResponse(requestUrl));
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "FindLocationXML(no culture)", "result: " + text.ToString()));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "BingMaps.FindLocationXML.result(NoCulture)", "FindLocationXML failed: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
			text = null;
		}
		return text;
	}

	private static string BuildLocationXml(XmlDocument xmlResponse)
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlResponse.NameTable);
			xmlNamespaceManager.AddNamespace("b", "http://schemas.microsoft.com/search/local/ws/rest/v1");
			XmlNodeList xmlNodeList = xmlResponse.SelectNodes("//b:Response/b:ResourceSets/b:ResourceSet/b:Resources/b:Location", xmlNamespaceManager);
			stringBuilder.Append("<locations>");
			foreach (XmlNode item in xmlNodeList)
			{
				stringBuilder.Append("<location");
				stringBuilder.Append(" Score=\"");
				stringBuilder.Append(9.ToString(smXMLNumericCI));
				stringBuilder.Append("\"");
				stringBuilder.Append(" FormattedAddress=\"");
				stringBuilder.Append(AntiXss.HtmlEncode(item.SelectSingleNode("b:Address/b:FormattedAddress", xmlNamespaceManager).FirstChild.Value));
				stringBuilder.Append("\"");
				stringBuilder.Append(" AddressLine=\"");
				stringBuilder.Append(ValidateNodeValue(item.SelectSingleNode("b:Address/b:AddressLine", xmlNamespaceManager), " "));
				stringBuilder.Append("\"");
				stringBuilder.Append(" PrimaryCity=\"");
				stringBuilder.Append(ValidateNodeValue(item.SelectSingleNode("b:Address/b:Locality", xmlNamespaceManager), " "));
				stringBuilder.Append("\"");
				stringBuilder.Append(" SecondaryCity=\"");
				stringBuilder.Append(ValidateNodeValue(item.SelectSingleNode("b:Address/b:AdminDistrict2", xmlNamespaceManager), " "));
				stringBuilder.Append("\"");
				stringBuilder.Append(" Subdivision=\"");
				stringBuilder.Append(ValidateNodeValue(item.SelectSingleNode("b:Address/b:AdminDistrict", xmlNamespaceManager), " "));
				stringBuilder.Append("\"");
				stringBuilder.Append(" PostalCode=\"");
				stringBuilder.Append(ValidateNodeValue(item.SelectSingleNode("b:Address/b:PostalCode", xmlNamespaceManager), " "));
				stringBuilder.Append("\"");
				stringBuilder.Append(" CountryRegion=\"");
				stringBuilder.Append(ValidateNodeValue(item.SelectSingleNode("b:Address/b:CountryRegion", xmlNamespaceManager), " "));
				stringBuilder.Append("\"");
				stringBuilder.Append(" Latitude=\"");
				stringBuilder.Append(double.Parse(item.SelectSingleNode("b:Point/b:Latitude", xmlNamespaceManager).FirstChild.Value, CultureInfo.InvariantCulture).ToString(smXMLNumericCI));
				stringBuilder.Append("\"");
				stringBuilder.Append(" Longitude=\"");
				stringBuilder.Append(double.Parse(item.SelectSingleNode("b:Point/b:Longitude", xmlNamespaceManager).FirstChild.Value, CultureInfo.InvariantCulture).ToString(smXMLNumericCI));
				stringBuilder.Append("\"");
				stringBuilder.Append(" NorthLatitude=\"");
				stringBuilder.Append(double.Parse(item.SelectSingleNode("b:BoundingBox/b:NorthLatitude", xmlNamespaceManager).FirstChild.Value, CultureInfo.InvariantCulture).ToString(smXMLNumericCI));
				stringBuilder.Append("\"");
				stringBuilder.Append(" EastLongitude=\"");
				stringBuilder.Append(double.Parse(item.SelectSingleNode("b:BoundingBox/b:EastLongitude", xmlNamespaceManager).FirstChild.Value, CultureInfo.InvariantCulture).ToString(smXMLNumericCI));
				stringBuilder.Append("\"");
				stringBuilder.Append(" SouthLatitude=\"");
				stringBuilder.Append(double.Parse(item.SelectSingleNode("b:BoundingBox/b:SouthLatitude", xmlNamespaceManager).FirstChild.Value, CultureInfo.InvariantCulture).ToString(smXMLNumericCI));
				stringBuilder.Append("\"");
				stringBuilder.Append(" WestLongitude=\"");
				stringBuilder.Append(double.Parse(item.SelectSingleNode("b:BoundingBox/b:SouthLatitude", xmlNamespaceManager).FirstChild.Value, CultureInfo.InvariantCulture).ToString(smXMLNumericCI));
				stringBuilder.Append("\"");
				stringBuilder.Append("/>");
			}
			stringBuilder.Append("</locations>");
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "BuildLocationXML", "result: " + stringBuilder.ToString()));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "BingMaps.BuildLocationXML", "BuildLocationXML failed: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
			stringBuilder = null;
		}
		return stringBuilder.ToString();
	}

	public static string GetMapWrapper(double mapLat, double mapLong)
	{
		string text = "GetMapWrapper(string cultureName, double mapLat, double mapLong)";
		try
		{
			string bingMapKey = LocationMapConfig.BingMapKey;
			if (!string.IsNullOrEmpty(LocationMapConfig.BingMapsUrl) && !string.IsNullOrEmpty(LocationMapConfig.BingMapsUrl))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, LocationMapConfig.BingMapsPushpin, LocationMapConfig.BingMapsUrl, bingMapKey, mapLat, mapLong);
				ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Verbose, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetMapWrapper(no culture)", "PushPinUri" + text2));
				return text2;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, text, "GetMapWrapper(no culture) failed: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return null;
	}

	private static XmlDocument GetXmlResponse(string requestUrl)
	{
		try
		{
			HttpWebRequest httpWebRequest = WebRequest.Create(requestUrl) as HttpWebRequest;
			using HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(httpWebResponse.GetResponseStream()))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(CLID, "GetXmlResponse", "GetXmlResponse failed: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return null;
	}

	private static string ValidateNodeValue(XmlNode nodeToFind, string defultValue)
	{
		return AntiXss.HtmlEncode((nodeToFind == null) ? defultValue : nodeToFind.FirstChild.Value);
	}
}
