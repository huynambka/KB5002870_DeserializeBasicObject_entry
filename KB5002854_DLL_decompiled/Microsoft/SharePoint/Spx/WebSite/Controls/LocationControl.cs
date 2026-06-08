using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;
using Microsoft.SharePoint.Spx.WebSite.GeocodeService;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("FormattedAddress")]
[ToolboxData("<{0}:LocationControl runat=server />")]
public class LocationControl : FloatableControl
{
	private const string CLID = "LocationControl";

	private static System.Globalization.CultureInfo numberFormatCI = new System.Globalization.CultureInfo("en-US");

	protected string url1 = string.Empty;

	protected string url2 = string.Empty;

	protected string url3 = string.Empty;

	protected string url4 = "adr.";

	protected string url5 = string.Empty;

	private string dataSourceName;

	private string formattedAddress;

	private string addressLine;

	private string primaryCity;

	private string secondaryCity;

	private string subdivision;

	private string postalCode;

	private string countryRegion;

	private string countryRegionIso2Code;

	private string cultureName;

	private double latitude = double.NaN;

	private double longitude = double.NaN;

	private double northLatitude = double.NaN;

	private double eastLongitude = double.NaN;

	private double southLatitude = double.NaN;

	private double westLongitude = double.NaN;

	private int imgWidth = 300;

	private int imgHeight = 300;

	private bool showMap = true;

	private bool enableMapLink;

	private bool showLocationMark = true;

	private bool showMapInfo;

	private bool showAddress = true;

	private bool showDirections = true;

	private string extendedErrorMsg;

	private bool isWHEncoded;

	[Category("Location Address")]
	[DefaultValue("")]
	[Description("The complete, unparsed address. If the FormattedAddress property is passed to the FindAddress method along with the AddressLine property and at least one other Address context property, the FormattedAddress property is ignored.")]
	[Localizable(false)]
	public string FormattedAddress
	{
		get
		{
			if (formattedAddress != null && formattedAddress.Length != 0)
			{
				return formattedAddress;
			}
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder();
			if (AddressLine.Length != 0)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(AddressLine);
			}
			if (PrimaryCity.Length != 0)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(PrimaryCity);
			}
			if (Subdivision.Length != 0)
			{
				if (PrimaryCity.Length != 0)
				{
					stringBuilder.Append(", ");
				}
				else if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(Subdivision);
			}
			if (PostalCode.Length != 0)
			{
				if (Subdivision.Length != 0)
				{
					stringBuilder.Append(" ");
				}
				else if (PrimaryCity.Length != 0)
				{
					stringBuilder.Append(", ");
				}
				else if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(PostalCode);
			}
			if (CountryRegion.Length != 0)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(CountryRegion);
			}
			return stringBuilder.ToString();
		}
		set
		{
			formattedAddress = value;
		}
	}

	[Category("Location Address")]
	[DefaultValue("")]
	[Description("The street line of an address. The AddressLine property is the most precise, official line for an address relative to the postal agency servicing the area specified by the PrimaryCity, SecondaryCity, or PostalCode properties. Typical use of this element would be to enclose a street address, private bag, or any other similar official address.")]
	[Localizable(false)]
	public string AddressLine
	{
		get
		{
			if (addressLine != null)
			{
				return addressLine;
			}
			return string.Empty;
		}
		set
		{
			addressLine = value;
		}
	}

	[Category("Location Address")]
	[DefaultValue("")]
	[Description("The name of the city of an address.")]
	[Localizable(false)]
	public string PrimaryCity
	{
		get
		{
			if (primaryCity != null)
			{
				return primaryCity;
			}
			return string.Empty;
		}
		set
		{
			primaryCity = value;
		}
	}

	[Category("Location Address")]
	[DefaultValue("")]
	[Description("The name of the secondary city of an address in the United Kingdom.")]
	[Localizable(false)]
	public string SecondaryCity
	{
		get
		{
			if (secondaryCity != null)
			{
				return secondaryCity;
			}
			return string.Empty;
		}
		set
		{
			secondaryCity = value;
		}
	}

	[Category("Location Address")]
	[DefaultValue("")]
	[Description("The subdivision name within the country or region for an address. This element is also commonly treated as the first order administrative subdivision, but in some cases it is the second, third, or fourth order subdivision within a country, dependency, or region. Examples of Subdivisons include: Bundesstaat, Canton, federal district, province, region, state, and territory.")]
	[Localizable(false)]
	public string Subdivision
	{
		get
		{
			if (subdivision != null)
			{
				return subdivision;
			}
			return string.Empty;
		}
		set
		{
			subdivision = value;
		}
	}

	[Category("Location Address")]
	[DefaultValue("")]
	[Description("The post code, postal code, or ZIP Code of an address.")]
	[Localizable(false)]
	public string PostalCode
	{
		get
		{
			if (postalCode != null)
			{
				return postalCode;
			}
			return string.Empty;
		}
		set
		{
			postalCode = value;
		}
	}

	[Category("Location Address")]
	[DefaultValue("United States")]
	[Description("The country or region name of an address.  If no value is provided then the value \"United States\" is assumed.")]
	[Localizable(false)]
	public string CountryRegion
	{
		get
		{
			if (countryRegion != null && countryRegion.Length != 0)
			{
				return countryRegion;
			}
			return "United States";
		}
		set
		{
			countryRegion = value;
		}
	}

	[Category("Location Address")]
	[DefaultValue("")]
	[Description("The ISO2 country or region code of the address.  If no value is provided then the value is looked up based off of the CountryRegion and CultureName parameters.")]
	[Localizable(false)]
	public string CountryRegionIso2Code
	{
		get
		{
			if (countryRegionIso2Code == null || countryRegionIso2Code.Length == 0)
			{
				string mapSource;
				if ((mapSource = LocationMapConfig.MapSource) != null && mapSource == "BingMaps")
				{
					countryRegionIso2Code = BingMaps.GetIso2CountryCode(CountryRegion, CultureName);
				}
				else
				{
					countryRegionIso2Code = MapPoint.GetIso2CountryCode(CountryRegion, CultureName);
				}
			}
			if (countryRegionIso2Code == null)
			{
				return string.Empty;
			}
			return countryRegionIso2Code;
		}
		set
		{
			countryRegionIso2Code = value;
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("en-US")]
	[Description("A string representing the name for the culture that is used to identify the local and language in which address information is sent to the Map Service and in which results are returned.  The default value for the property is \"en-US\".")]
	[Localizable(false)]
	public string CultureName
	{
		get
		{
			if (cultureName != null && cultureName.Length != 0)
			{
				return cultureName;
			}
			return "en-US";
		}
		set
		{
			cultureName = value;
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("")]
	[Description("A string representing the name of the data source that will be used to find the address locations and render the map.  As of this writing the following data sources are supported \"MapPoint.AP\" (Asia Pacific), \"MapPoint.BR\" (Brazil), \"MapPoint.EU\" (Europe), and the default \"MapPoint.NA\" (North America).")]
	[Localizable(false)]
	public string DataSourceName
	{
		get
		{
			string mapSource;
			if ((mapSource = LocationMapConfig.MapSource) != null && mapSource == "BingMaps")
			{
				if (dataSourceName != null && dataSourceName.Length != 0)
				{
					return dataSourceName;
				}
				return BingMaps.GetCountryDataSource(CultureName, CountryRegion);
			}
			if (dataSourceName != null && dataSourceName.Length != 0)
			{
				return dataSourceName;
			}
			return MapPoint.GetCountryDataSource(CultureName, CountryRegion);
		}
		set
		{
			dataSourceName = value;
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("")]
	[Description("The latitude coordinate as a decimal degree value in World Geodetic System (WGS 84) datum of the location specified. Valid values range from -90.0 through +90.0. If a value is provided outside the specified range the value is pinned to the nearest valid value.")]
	[Localizable(false)]
	public string Latitude
	{
		get
		{
			if (!latitude.Equals(double.NaN))
			{
				return latitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			return string.Empty;
		}
		set
		{
			try
			{
				if (value == null)
				{
					latitude = double.NaN;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					latitude = double.NaN;
					return;
				}
				latitude = double.Parse(value, numberFormatCI);
				if (latitude < -90.0)
				{
					latitude = -90.0;
				}
				if (latitude > 90.0)
				{
					latitude = 90.0;
				}
			}
			catch (FormatException)
			{
				latitude = double.NaN;
			}
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("")]
	[Description("The longitude coordinate as a decimal degree value in World Geodetic System (WGS 84) datum of the location specified. Valid values range from -180.0 through +180.0. If a value is provided outside the specified range the value is pinned to the nearest valid value.")]
	[Localizable(false)]
	public string Longitude
	{
		get
		{
			if (!longitude.Equals(double.NaN))
			{
				return longitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			return string.Empty;
		}
		set
		{
			try
			{
				if (value == null)
				{
					longitude = double.NaN;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					longitude = double.NaN;
					return;
				}
				longitude = double.Parse(value, numberFormatCI);
				if (longitude < -180.0)
				{
					longitude = -180.0;
				}
				if (longitude > 180.0)
				{
					longitude = 180.0;
				}
			}
			catch (FormatException)
			{
				longitude = double.NaN;
			}
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("")]
	[Description("The latitude coordinate as a decimal degree value in World Geodetic System (WGS 84) datum of the maps Northern edge. Valid values range from -90.0 through +90.0. If a value is provided outside the specified range the value is pinned to the nearest valid value.")]
	[Localizable(false)]
	public string NorthLatitude
	{
		get
		{
			if (!northLatitude.Equals(double.NaN))
			{
				return northLatitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			return string.Empty;
		}
		set
		{
			try
			{
				if (value == null)
				{
					northLatitude = double.NaN;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					northLatitude = double.NaN;
					return;
				}
				northLatitude = double.Parse(value, numberFormatCI);
				if (northLatitude < -90.0)
				{
					northLatitude = -90.0;
				}
				if (northLatitude > 90.0)
				{
					northLatitude = 90.0;
				}
			}
			catch (FormatException)
			{
				northLatitude = double.NaN;
			}
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("")]
	[Description("The longitude coordinate as a decimal degree value in World Geodetic System (WGS 84) datum of the maps Eastern edge. Valid values range from -180.0 through +180.0. If a value is provided outside the specified range the value is pinned to the nearest valid value.")]
	[Localizable(false)]
	public string EastLongitude
	{
		get
		{
			if (!eastLongitude.Equals(double.NaN))
			{
				return eastLongitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			return string.Empty;
		}
		set
		{
			try
			{
				if (value == null)
				{
					eastLongitude = double.NaN;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					eastLongitude = double.NaN;
					return;
				}
				eastLongitude = double.Parse(value, numberFormatCI);
				if (eastLongitude < -180.0)
				{
					eastLongitude = -180.0;
				}
				if (eastLongitude > 180.0)
				{
					eastLongitude = 180.0;
				}
			}
			catch (FormatException)
			{
				eastLongitude = double.NaN;
			}
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("")]
	[Description("The latitude coordinate as a decimal degree value in World Geodetic System (WGS 84) datum of the maps Southern edge. Valid values range from -90.0 through +90.0. If a value is provided outside the specified range the value is pinned to the nearest valid value.")]
	[Localizable(false)]
	public string SouthLatitude
	{
		get
		{
			if (!southLatitude.Equals(double.NaN))
			{
				return southLatitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			return string.Empty;
		}
		set
		{
			try
			{
				if (value == null)
				{
					southLatitude = double.NaN;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					southLatitude = double.NaN;
					return;
				}
				southLatitude = double.Parse(value, numberFormatCI);
				if (southLatitude < -90.0)
				{
					southLatitude = -90.0;
				}
				if (southLatitude > 90.0)
				{
					southLatitude = 90.0;
				}
			}
			catch (FormatException)
			{
				southLatitude = double.NaN;
			}
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("")]
	[Description("The longitude coordinate as a decimal degree value in World Geodetic System (WGS 84) datum of the maps Western edge. Valid values range from -180.0 through +180.0. If a value is provided outside the specified range the value is pinned to the nearest valid value.")]
	[Localizable(false)]
	public string WestLongitude
	{
		get
		{
			if (!westLongitude.Equals(double.NaN))
			{
				return westLongitude.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			return string.Empty;
		}
		set
		{
			try
			{
				if (value == null)
				{
					westLongitude = double.NaN;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					westLongitude = double.NaN;
					return;
				}
				westLongitude = double.Parse(value, numberFormatCI);
				if (westLongitude < -180.0)
				{
					westLongitude = -180.0;
				}
				if (westLongitude > 180.0)
				{
					westLongitude = 180.0;
				}
			}
			catch (FormatException)
			{
				westLongitude = double.NaN;
			}
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("300")]
	[Description("The width of the map image in pixels. Valid range is 32 through 2,000 pixels. Default is 300 pixels. If the value is set less then the minimum value the result will be the minimum value. If the value is set greater than the maximum value the result will be the maximum value.")]
	[Localizable(false)]
	public string ImgWidth
	{
		get
		{
			return imgWidth.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}
		set
		{
			try
			{
				if (value == null)
				{
					imgWidth = 300;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					imgWidth = 300;
				}
				else
				{
					imgWidth = int.Parse(value, numberFormatCI);
				}
				if (imgWidth < 32)
				{
					imgWidth = 32;
				}
				if (imgWidth > 2000)
				{
					imgWidth = 2000;
				}
			}
			catch (FormatException)
			{
				imgWidth = 300;
			}
		}
	}

	[Category("Location Map Info")]
	[DefaultValue("300")]
	[Description("The height of the map image in pixels. Valid range is 32 through 2,000 pixels. Default is 300 pixels. If the value is set less then the minimum value the result will be the minimum value. If the value is set greater than the maximum value the result will be the maximum value.")]
	[Localizable(false)]
	public string ImgHeight
	{
		get
		{
			return imgHeight.ToString(System.Globalization.CultureInfo.InvariantCulture);
		}
		set
		{
			try
			{
				if (value == null)
				{
					imgHeight = 300;
					return;
				}
				value = value.Trim();
				if (value.Length == 0)
				{
					imgHeight = 300;
				}
				else
				{
					imgHeight = int.Parse(value, numberFormatCI);
				}
				if (imgHeight < 32)
				{
					imgHeight = 32;
				}
				if (imgHeight > 2000)
				{
					imgHeight = 2000;
				}
			}
			catch (FormatException)
			{
				imgHeight = 300;
			}
		}
	}

	[Category("Location Features")]
	[DefaultValue(false)]
	[Description("This is a Boolean attribute with valid values of \"True\" and \"False\".  If its value is \"True\" clicking on the map image will take the user to a web page with an interactive map of the location specified.")]
	[Localizable(false)]
	public bool EnableMapLink
	{
		get
		{
			return enableMapLink;
		}
		set
		{
			enableMapLink = value;
		}
	}

	[Category("Location Features")]
	[DefaultValue(true)]
	[Description("This is a Boolean attribute with valid values of \"True\" and \"False\".  If its value is \"True\" then a map of the location specified is displayed as an image in the web page.  The dimensions of the image are determined by the ImgWidth and ImgHeight parameters.  If all four of the values Latitude, Longitude, MapWidth and MapHeight are provided, then the map image created will be based off of these values instead of the address information provided. The default value of this attribute is \"True\".")]
	[Localizable(false)]
	public bool ShowMap
	{
		get
		{
			return showMap;
		}
		set
		{
			showMap = value;
		}
	}

	[Category("Location Features")]
	[DefaultValue(true)]
	[Description("This is a Boolean attribute with valid values of \"True\" and \"False\".  If its value is \"True\" a graphical indication of the location address will be displayed on the map image.")]
	[Localizable(false)]
	public bool ShowLocationMark
	{
		get
		{
			return showLocationMark;
		}
		set
		{
			showLocationMark = value;
		}
	}

	[Category("Location Features")]
	[DefaultValue(true)]
	[Description("This is a Boolean attribute with valid values of \"True\" and \"False\".  If its value is \"True\" then the address information provided by the \"Location Address\" attributes is formatted and displayed in the web page.  The default value of this control is \"True\".  The formatting is determined by the CountryRegion that is specified in the address information.")]
	[Localizable(false)]
	public bool ShowAddress
	{
		get
		{
			return showAddress;
		}
		set
		{
			showAddress = value;
		}
	}

	[Category("Location Features")]
	[DefaultValue(true)]
	[Description("This is a Boolean attribute with valid values of \"True\" and \"False\".  If its value is \"True\" then a link will be displayed in the web page, that will take the user to an MSN website which will be pre-populated with a destination address and will allow the user to enter a starting address, in order to get driving directions.  If the Latitude and Longitude are not provided and the address provided can not be found, then the \"Driving Directions\" link will not be displayed regardless of the value of this attribute.  The default value of this attribute is \"True\".")]
	[Localizable(false)]
	public bool ShowDirections
	{
		get
		{
			return showDirections;
		}
		set
		{
			showDirections = value;
		}
	}

	[Category("Location Features")]
	[DefaultValue(false)]
	[Description("This is a Boolean attribute with valid values of \"True\" and \"False\".  If its value is \"True\" then the latitude and longitude of the address specified is displayed along with the recommended map width and map height values for displaying a map of the address.  The default value of this attribute is \"False\".")]
	[Localizable(false)]
	public bool ShowMapInfo
	{
		get
		{
			return showMapInfo;
		}
		set
		{
			showMapInfo = value;
		}
	}

	[Category("Misc")]
	[DefaultValue(false)]
	[Description("This attribute is set to true if the content has been encoded.")]
	[Localizable(false)]
	public bool WHEncoded
	{
		get
		{
			return isWHEncoded;
		}
		set
		{
			isWHEncoded = value;
		}
	}

	public LocationControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.RenderEndTag();
		}
		base.RenderEndTag(writer);
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.RenderBeginTag(writer);
		if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (WHEncoded && formattedAddress != null && formattedAddress.Length != 0)
		{
			formattedAddress = HtmlUtility.WHDecodeControlAttribute(formattedAddress);
		}
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "-moz-inline-box");
			writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "text-bottom");
		}
		else
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
		}
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		bool flag = false;
		Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Location location = null;
		if (showAddress)
		{
			RenderAddress(output);
			flag = true;
		}
		if (showDirections)
		{
			if (location == null)
			{
				location = GetLocation();
			}
			if (location == null)
			{
				if (!showMap)
				{
					if (flag)
					{
						output.WriteBreak();
					}
					RenderErrorMessage(output, FloatableControl.GetString("LocationControl.FindAddressErrorMsg"));
					flag = true;
				}
			}
			else
			{
				if (flag)
				{
					output.WriteBreak();
				}
				RenderDirectionsLinkBeginTag(output, location);
				output.WriteEncodedText(FloatableControl.GetString("LocationControl.DirectionsLinkText"));
				output.RenderEndTag();
				flag = true;
			}
		}
		if (!showMap && (showAddress || showDirections))
		{
			return;
		}
		if (flag)
		{
			output.WriteBreak();
		}
		flag = true;
		if (location == null)
		{
			location = GetLocation();
		}
		if (location == null)
		{
			RenderErrorMessage(output, FloatableControl.GetString("LocationControl.FindAddressErrorMsg"));
			return;
		}
		MapView[] views = new MapView[1] { location.BestMapView.ByBoundingRectangle };
		MapOptions mapOptions = new MapOptions();
		mapOptions.ReturnType = MapReturnType.ReturnUrl;
		mapOptions.Format = new ImageFormat();
		mapOptions.Format.Height = imgHeight;
		mapOptions.Format.Width = imgWidth;
		Pushpin[] array = null;
		if (ShowLocationMark)
		{
			array = new Pushpin[1]
			{
				new Pushpin()
			};
			array[0].PinID = "pin0";
			array[0].Label = string.Empty;
			array[0].IconName = "0";
			array[0].IconDataSource = "MapPoint.Icons";
			array[0].LatLong = location.LatLong;
		}
		MapSpecification mapSpecification = new MapSpecification();
		mapSpecification.Options = mapOptions;
		mapSpecification.Views = views;
		mapSpecification.Pushpins = array;
		mapSpecification.DataSourceName = DataSourceName;
		MapImage[] array2 = null;
		try
		{
			string mapSource;
			if ((mapSource = LocationMapConfig.MapSource) != null && mapSource == "BingMaps")
			{
				array2 = new MapImage[1]
				{
					new MapImage()
				};
				array2[0].Url = BingMaps.RequestImage(location.LatLong.Latitude, location.LatLong.Longitude);
			}
			else
			{
				array2 = MapPoint.GetMap(CultureName, mapSpecification);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("LocationControl", "RenderContents", "failed to retrieve map. Exception: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
			extendedErrorMsg = ex.Message + "\r\n\r\n" + ex.StackTrace;
		}
		if (array2 == null)
		{
			RenderErrorMessage(output, FloatableControl.GetString("LocationControl.RenderErrorMsg"));
		}
		else
		{
			if (enableMapLink)
			{
				RenderMapLinkBeginTag(output, location);
				output.AddAttribute(HtmlTextWriterAttribute.Alt, FloatableControl.GetString("LocationControl.MapLink.ToolTip"));
			}
			output.AddAttribute(HtmlTextWriterAttribute.Src, array2[0].Url);
			output.AddAttribute(HtmlTextWriterAttribute.Height, ImgHeight);
			output.AddAttribute(HtmlTextWriterAttribute.Width, ImgWidth);
			output.AddAttribute(HtmlTextWriterAttribute.Alt, "");
			output.AddStyleAttribute(HtmlTextWriterStyle.Padding, "5px");
			output.RenderBeginTag(HtmlTextWriterTag.Img);
			output.RenderEndTag();
			if (enableMapLink)
			{
				output.RenderEndTag();
			}
		}
		if (showMapInfo)
		{
			output.WriteBreak();
			output.WriteEncodedText("Latitude=\"" + location.LatLong.Latitude + "\"");
			output.WriteBreak();
			output.WriteEncodedText("Longitude=\"" + location.LatLong.Longitude + "\"");
			if (array2 != null)
			{
				output.WriteBreak();
				output.WriteEncodedText("NorthLatitude=\"" + array2[0].View.ByBoundingRectangle.BoundingRectangle.Northeast.Latitude + "\"");
				output.WriteBreak();
				output.WriteEncodedText("SouthLatitude=\"" + array2[0].View.ByBoundingRectangle.BoundingRectangle.Southwest.Latitude + "\"");
				output.WriteBreak();
				output.WriteEncodedText("WestLongitude=\"" + array2[0].View.ByBoundingRectangle.BoundingRectangle.Southwest.Longitude + "\"");
				output.WriteBreak();
				output.WriteEncodedText("EastLongitude=\"" + array2[0].View.ByBoundingRectangle.BoundingRectangle.Northeast.Longitude + "\"");
			}
			else
			{
				output.WriteBreak();
				output.WriteEncodedText("NorthLatitude=\"" + location.BestMapView.ByBoundingRectangle.BoundingRectangle.Northeast.Latitude + "\"");
				output.WriteBreak();
				output.WriteEncodedText("SouthLatitude=\"" + location.BestMapView.ByBoundingRectangle.BoundingRectangle.Southwest.Latitude + "\"");
				output.WriteBreak();
				output.WriteEncodedText("WestLongitude=\"" + location.BestMapView.ByBoundingRectangle.BoundingRectangle.Southwest.Longitude + "\"");
				output.WriteBreak();
				output.WriteEncodedText("EastLongitude=\"" + location.BestMapView.ByBoundingRectangle.BoundingRectangle.Northeast.Longitude + "\"");
			}
		}
	}

	private static string GetMapPointSite(string culture)
	{
		string text = null;
		try
		{
			text = FloatableControl.GetString("LocationControl.MapPointSite." + culture);
		}
		catch (MissingManifestResourceException)
		{
		}
		if ((text == null || text.Length == 0) && culture.IndexOf('-') != -1)
		{
			try
			{
				text = FloatableControl.GetString("LocationControl.MapPointSite." + culture.Substring(0, culture.IndexOf('-')));
			}
			catch (MissingManifestResourceException)
			{
			}
		}
		if (text == null || text.Length == 0)
		{
			text = "maps.msn.com";
		}
		return text;
	}

	private static int GetMsnMapsCountryCode(string iso2CountryCode)
	{
		if (iso2CountryCode != null && iso2CountryCode.Length != 0)
		{
			string text = null;
			try
			{
				text = FloatableControl.GetString("LocationControl.MsnMapCountryCode." + iso2CountryCode);
			}
			catch (MissingManifestResourceException)
			{
			}
			if (text != null)
			{
				return int.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
			}
		}
		return 0;
	}

	private Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Location GetLocation()
	{
		Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Location location = null;
		if (!latitude.Equals(double.NaN) && !longitude.Equals(double.NaN) && !northLatitude.Equals(double.NaN) && !eastLongitude.Equals(double.NaN) && !southLatitude.Equals(double.NaN) && !westLongitude.Equals(double.NaN))
		{
			location = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Location();
			location.LatLong = new LatLong();
			location.LatLong.Latitude = latitude;
			location.LatLong.Longitude = longitude;
			location.Address = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Address();
			location.Address.FormattedAddress = formattedAddress;
			location.Address.AddressLine = AddressLine;
			location.Address.PrimaryCity = PrimaryCity;
			location.Address.SecondaryCity = SecondaryCity;
			location.Address.Subdivision = Subdivision;
			location.Address.PostalCode = PostalCode;
			location.Address.CountryRegion = CountryRegion;
			location.BestMapView = new MapViewRepresentations();
			location.BestMapView.ByBoundingRectangle = new ViewByBoundingRectangle();
			location.BestMapView.ByBoundingRectangle.BoundingRectangle = new LatLongRectangle();
			location.BestMapView.ByBoundingRectangle.BoundingRectangle.Northeast = new LatLong();
			location.BestMapView.ByBoundingRectangle.BoundingRectangle.Southwest = new LatLong();
			location.BestMapView.ByBoundingRectangle.BoundingRectangle.Northeast.Latitude = northLatitude;
			location.BestMapView.ByBoundingRectangle.BoundingRectangle.Northeast.Longitude = eastLongitude;
			location.BestMapView.ByBoundingRectangle.BoundingRectangle.Southwest.Latitude = southLatitude;
			location.BestMapView.ByBoundingRectangle.BoundingRectangle.Southwest.Longitude = westLongitude;
		}
		else
		{
			Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Address address = new Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Address();
			address.FormattedAddress = formattedAddress;
			address.AddressLine = AddressLine;
			address.PrimaryCity = PrimaryCity;
			address.SecondaryCity = SecondaryCity;
			address.Subdivision = Subdivision;
			address.PostalCode = PostalCode;
			address.CountryRegion = CountryRegion;
			FindOptions findOptions = new FindOptions();
			findOptions.ThresholdScore = 0.0;
			FindAddressSpecification findAddressSpecification = new FindAddressSpecification();
			findAddressSpecification.InputAddress = address;
			findAddressSpecification.Options = findOptions;
			findAddressSpecification.DataSourceName = DataSourceName;
			FindResults findResults = null;
			try
			{
				string mapSource;
				findResults = (((mapSource = LocationMapConfig.MapSource) == null || !(mapSource == "BingMaps")) ? MapPoint.FindAddress(CultureName, findAddressSpecification) : FindAddressWrapper(BingMaps.FindAddress(FormattedAddress)));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731606884u, ULSCat.msoulscat_spx_website, ULSTraceLevel.VerboseEx, SPXDiagnosticCategory.GetLogFormatString("LocationControl", "GetLocation", "failed to retrieve map. Exception: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
				extendedErrorMsg = ex.Message + "\r\n\r\n" + ex.StackTrace;
			}
			if (findResults != null && findResults.Results != null && findResults.Results.Length != 0)
			{
				location = findResults.Results[0].FoundLocation;
			}
		}
		return location;
	}

	private void RenderErrorMessage(HtmlTextWriter output, string message)
	{
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, ImgWidth + "px");
		output.AddStyleAttribute(HtmlTextWriterStyle.Height, ImgHeight + "px");
		output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		output.AddStyleAttribute(HtmlTextWriterStyle.BorderColor, "black");
		output.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "2px");
		output.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, "solid");
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteBreak();
		output.WriteEncodedText(message);
		if (extendedErrorMsg != null)
		{
			output.WriteLine();
			output.WriteLine("<!--");
			output.WriteLine(HttpUtility.HtmlEncode(extendedErrorMsg));
			output.WriteLine("-->");
		}
		output.RenderEndTag();
	}

	private void RenderMapLinkBeginTag(HtmlTextWriter output, Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Location location)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("http://");
		string mapSource;
		if ((mapSource = LocationMapConfig.MapSource) != null && mapSource == "BingMaps")
		{
			stringBuilder.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}/default.aspx", new object[1] { LocationMapConfig.MapSite }));
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("?v=2&style=r&lvl=16&cnty1=");
			stringBuilder2.Append(CountryRegionIso2Code);
			stringBuilder2.Append("&where1=");
			stringBuilder2.Append(FormattedAddress);
			stringBuilder2.Append("&cp=");
			stringBuilder2.Append(location.LatLong.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture));
			stringBuilder2.Append("~");
			stringBuilder2.Append(location.LatLong.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture));
			stringBuilder.Append(AntiXss.UrlEncode(stringBuilder2.ToString()));
		}
		else
		{
			stringBuilder.Append(GetMapPointSite(CultureName));
			stringBuilder.Append("/home.aspx");
			stringBuilder.Append("?strt1=");
			stringBuilder.Append(AntiXss.UrlEncode(location.Address.AddressLine));
			stringBuilder.Append("&city1=");
			stringBuilder.Append(AntiXss.UrlEncode(location.Address.PrimaryCity));
			stringBuilder.Append("&stnm1=");
			stringBuilder.Append(AntiXss.UrlEncode(location.Address.Subdivision));
			stringBuilder.Append("&zipc1=");
			stringBuilder.Append(AntiXss.UrlEncode(location.Address.PostalCode));
			stringBuilder.Append("&cnty1=");
			stringBuilder.Append(GetMsnMapsCountryCode(CountryRegionIso2Code));
		}
		output.AddAttribute(HtmlTextWriterAttribute.Target, "_blank");
		output.AddAttribute(HtmlTextWriterAttribute.Href, stringBuilder.ToString().Replace("%0d%0a", "%2c%20"));
		output.RenderBeginTag(HtmlTextWriterTag.A);
	}

	private void RenderDirectionsLinkBeginTag(HtmlTextWriter output, Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService.Location location)
	{
		string text = "bing.com/maps";
		string text2 = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1} {2} {3} {4}", AddressLine, PrimaryCity, Subdivision, PostalCode, CountryRegionIso2Code);
		string text3 = string.Format(System.Globalization.CultureInfo.InvariantCulture, "http://{0}/default.aspx?rtp={1}{2}_{3}_{4}", text, AntiXss.UrlEncode("~pos."), location.LatLong.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture), location.LatLong.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture), AntiXss.UrlEncode(text2));
		output.AddAttribute(HtmlTextWriterAttribute.Target, "_blank");
		output.AddAttribute(HtmlTextWriterAttribute.Href, text3.ToString());
		output.AddAttribute(HtmlTextWriterAttribute.Id, "HyperLinkdir");
		output.RenderBeginTag(HtmlTextWriterTag.A);
	}

	private void RenderAddress(HtmlTextWriter output)
	{
		string text = FormattedAddress;
		if (text != null && text.Length != 0)
		{
			output.Write(HttpUtility.HtmlEncode(text).Replace("\r\n", "<br />").Replace("\r", "<br />")
				.Replace("\n", "<br />"));
		}
	}

	private static string GetMsnMapsLocationCode(string dataSrcName)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(dataSrcName))
		{
			try
			{
				result = FloatableControl.GetString("LocationControl." + dataSrcName);
			}
			catch (MissingManifestResourceException)
			{
			}
		}
		return result;
	}

	private static FindResults FindAddressWrapper(GeocodeResponse fres)
	{
		int num = 0;
		FindResults findResults = new FindResults();
		if (fres == null)
		{
			return findResults;
		}
		GeocodeResult[] results = fres.Results;
		foreach (GeocodeResult geocodeResult in results)
		{
			num++;
			FindResult findResult = new FindResult();
			findResult.FoundLocation.BestMapView.ByBoundingRectangle.BoundingRectangle.Northeast.Latitude = geocodeResult.BestView.Northeast.Latitude;
			findResult.FoundLocation.BestMapView.ByBoundingRectangle.BoundingRectangle.Northeast.Longitude = geocodeResult.BestView.Northeast.Longitude;
			findResult.FoundLocation.BestMapView.ByBoundingRectangle.BoundingRectangle.Southwest.Latitude = geocodeResult.BestView.Southwest.Latitude;
			findResult.FoundLocation.BestMapView.ByBoundingRectangle.BoundingRectangle.Southwest.Longitude = geocodeResult.BestView.Southwest.Longitude;
			findResult.FoundLocation.Entity.DisplayName = geocodeResult.DisplayName;
			try
			{
				findResult.Score = Convert.ToDouble(geocodeResult.Confidence.ToString(), System.Globalization.CultureInfo.InvariantCulture);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("LocationControl", "FindAddressWrapper", "Error converting confidence to double: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
			}
			findResult.FoundLocation.Address.AddressLine = geocodeResult.Address.AddressLine;
			findResult.FoundLocation.Address.CountryRegion = geocodeResult.Address.CountryRegion;
			findResult.FoundLocation.Address.FormattedAddress = geocodeResult.Address.FormattedAddress;
			findResult.FoundLocation.Address.PostalCode = geocodeResult.Address.PostalCode;
			findResult.FoundLocation.Address.PrimaryCity = geocodeResult.Address.PostalTown;
			findResult.FoundLocation.Address.SecondaryCity = geocodeResult.Address.AdminDistrict;
			findResult.FoundLocation.Address.Subdivision = geocodeResult.Address.Locality;
			findResults.Results[num].FoundLocation.Address = findResult.FoundLocation.Address;
		}
		return findResults;
	}

	public static MapImage[] GetMapWrapper(MapSpecification mapSpec)
	{
		if (mapSpec == null)
		{
			return null;
		}
		try
		{
			string bingMapKey = LocationMapConfig.BingMapKey;
			double num = mapSpec.Pushpins[0].LatLong.Latitude;
			double num2 = mapSpec.Pushpins[0].LatLong.Longitude;
			MapImage[] array = new MapImage[1]
			{
				new MapImage()
			};
			if (!string.IsNullOrEmpty(LocationMapConfig.BingMapsUrl) && !string.IsNullOrEmpty(LocationMapConfig.BingMapsUrl))
			{
				array[0].Url = string.Format(System.Globalization.CultureInfo.InvariantCulture, LocationMapConfig.BingMapsPushpin, LocationMapConfig.BingMapsUrl, bingMapKey, num, num2);
				return array;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString("LocationControl", "GetMapWrapper", "Failed to get Map. Exception: {0}"), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		return null;
	}
}
