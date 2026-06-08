using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.42")]
[WebServiceBinding(Name = "FindServiceSoap", Namespace = "http://s.mappoint.net/mappoint-30/")]
[XmlInclude(typeof(FindResult[]))]
[XmlInclude(typeof(MapPointConstants))]
public class FindServiceSoap : SoapHttpClientProtocol
{
	private CustomerInfoFindHeader customerInfoFindHeaderValueField;

	private UserInfoFindHeader userInfoFindHeaderValueField;

	private SendOrPostCallback findOperationCompleted;

	private SendOrPostCallback findAddressOperationCompleted;

	private SendOrPostCallback parseAddressOperationCompleted;

	private SendOrPostCallback getLocationInfoOperationCompleted;

	private SendOrPostCallback findNearbyOperationCompleted;

	private SendOrPostCallback findByPropertyOperationCompleted;

	private SendOrPostCallback findByIDOperationCompleted;

	private SendOrPostCallback findNearRouteOperationCompleted;

	private SendOrPostCallback findPolygonOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

	public CustomerInfoFindHeader CustomerInfoFindHeaderValue
	{
		get
		{
			return customerInfoFindHeaderValueField;
		}
		set
		{
			customerInfoFindHeaderValueField = value;
		}
	}

	public UserInfoFindHeader UserInfoFindHeaderValue
	{
		get
		{
			return userInfoFindHeaderValueField;
		}
		set
		{
			userInfoFindHeaderValueField = value;
		}
	}

	public new string Url
	{
		get
		{
			return base.Url;
		}
		set
		{
			if (IsLocalFileSystemWebService(base.Url) && !useDefaultCredentialsSetExplicitly && !IsLocalFileSystemWebService(value))
			{
				base.UseDefaultCredentials = false;
			}
			base.Url = value;
		}
	}

	public new bool UseDefaultCredentials
	{
		get
		{
			return base.UseDefaultCredentials;
		}
		set
		{
			base.UseDefaultCredentials = value;
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	public event FindCompletedEventHandler FindCompleted;

	public event FindAddressCompletedEventHandler FindAddressCompleted;

	public event ParseAddressCompletedEventHandler ParseAddressCompleted;

	public event GetLocationInfoCompletedEventHandler GetLocationInfoCompleted;

	public event FindNearbyCompletedEventHandler FindNearbyCompleted;

	public event FindByPropertyCompletedEventHandler FindByPropertyCompleted;

	public event FindByIDCompletedEventHandler FindByIDCompleted;

	public event FindNearRouteCompletedEventHandler FindNearRouteCompleted;

	public event FindPolygonCompletedEventHandler FindPolygonCompleted;

	public FindServiceSoap()
	{
		Url = "http://findv3.mappoint.net/Find-30/FindService.asmx";
		if (IsLocalFileSystemWebService(Url))
		{
			UseDefaultCredentials = true;
			useDefaultCredentialsSetExplicitly = false;
		}
		else
		{
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/Find", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public FindResults Find(FindSpecification specification)
	{
		object[] array = Invoke("Find", new object[1] { specification });
		return (FindResults)array[0];
	}

	public void FindAsync(FindSpecification specification)
	{
		FindAsync(specification, null);
	}

	public void FindAsync(FindSpecification specification, object userState)
	{
		if (findOperationCompleted == null)
		{
			findOperationCompleted = OnFindOperationCompleted;
		}
		InvokeAsync("Find", new object[1] { specification }, findOperationCompleted, userState);
	}

	private void OnFindOperationCompleted(object arg)
	{
		if (this.FindCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindCompleted(this, new FindCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/FindAddress", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public FindResults FindAddress(FindAddressSpecification specification)
	{
		object[] array = Invoke("FindAddress", new object[1] { specification });
		return (FindResults)array[0];
	}

	public void FindAddressAsync(FindAddressSpecification specification)
	{
		FindAddressAsync(specification, null);
	}

	public void FindAddressAsync(FindAddressSpecification specification, object userState)
	{
		if (findAddressOperationCompleted == null)
		{
			findAddressOperationCompleted = OnFindAddressOperationCompleted;
		}
		InvokeAsync("FindAddress", new object[1] { specification }, findAddressOperationCompleted, userState);
	}

	private void OnFindAddressOperationCompleted(object arg)
	{
		if (this.FindAddressCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindAddressCompleted(this, new FindAddressCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/ParseAddress", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public Address ParseAddress(string inputAddress, string countryRegion)
	{
		object[] array = Invoke("ParseAddress", new object[2] { inputAddress, countryRegion });
		return (Address)array[0];
	}

	public void ParseAddressAsync(string inputAddress, string countryRegion)
	{
		ParseAddressAsync(inputAddress, countryRegion, null);
	}

	public void ParseAddressAsync(string inputAddress, string countryRegion, object userState)
	{
		if (parseAddressOperationCompleted == null)
		{
			parseAddressOperationCompleted = OnParseAddressOperationCompleted;
		}
		InvokeAsync("ParseAddress", new object[2] { inputAddress, countryRegion }, parseAddressOperationCompleted, userState);
	}

	private void OnParseAddressOperationCompleted(object arg)
	{
		if (this.ParseAddressCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ParseAddressCompleted(this, new ParseAddressCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetLocationInfo", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public Location[] GetLocationInfo(LatLong location, string dataSourceName, GetInfoOptions options)
	{
		object[] array = Invoke("GetLocationInfo", new object[3] { location, dataSourceName, options });
		return (Location[])array[0];
	}

	public void GetLocationInfoAsync(LatLong location, string dataSourceName, GetInfoOptions options)
	{
		GetLocationInfoAsync(location, dataSourceName, options, null);
	}

	public void GetLocationInfoAsync(LatLong location, string dataSourceName, GetInfoOptions options, object userState)
	{
		if (getLocationInfoOperationCompleted == null)
		{
			getLocationInfoOperationCompleted = OnGetLocationInfoOperationCompleted;
		}
		InvokeAsync("GetLocationInfo", new object[3] { location, dataSourceName, options }, getLocationInfoOperationCompleted, userState);
	}

	private void OnGetLocationInfoOperationCompleted(object arg)
	{
		if (this.GetLocationInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetLocationInfoCompleted(this, new GetLocationInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/FindNearby", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public FindResults FindNearby(FindNearbySpecification specification)
	{
		object[] array = Invoke("FindNearby", new object[1] { specification });
		return (FindResults)array[0];
	}

	public void FindNearbyAsync(FindNearbySpecification specification)
	{
		FindNearbyAsync(specification, null);
	}

	public void FindNearbyAsync(FindNearbySpecification specification, object userState)
	{
		if (findNearbyOperationCompleted == null)
		{
			findNearbyOperationCompleted = OnFindNearbyOperationCompleted;
		}
		InvokeAsync("FindNearby", new object[1] { specification }, findNearbyOperationCompleted, userState);
	}

	private void OnFindNearbyOperationCompleted(object arg)
	{
		if (this.FindNearbyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindNearbyCompleted(this, new FindNearbyCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/FindByProperty", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public FindResults FindByProperty(FindByPropertySpecification specification)
	{
		object[] array = Invoke("FindByProperty", new object[1] { specification });
		return (FindResults)array[0];
	}

	public void FindByPropertyAsync(FindByPropertySpecification specification)
	{
		FindByPropertyAsync(specification, null);
	}

	public void FindByPropertyAsync(FindByPropertySpecification specification, object userState)
	{
		if (findByPropertyOperationCompleted == null)
		{
			findByPropertyOperationCompleted = OnFindByPropertyOperationCompleted;
		}
		InvokeAsync("FindByProperty", new object[1] { specification }, findByPropertyOperationCompleted, userState);
	}

	private void OnFindByPropertyOperationCompleted(object arg)
	{
		if (this.FindByPropertyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindByPropertyCompleted(this, new FindByPropertyCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/FindByID", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public FindResults FindByID(FindByIDSpecification specification)
	{
		object[] array = Invoke("FindByID", new object[1] { specification });
		return (FindResults)array[0];
	}

	public void FindByIDAsync(FindByIDSpecification specification)
	{
		FindByIDAsync(specification, null);
	}

	public void FindByIDAsync(FindByIDSpecification specification, object userState)
	{
		if (findByIDOperationCompleted == null)
		{
			findByIDOperationCompleted = OnFindByIDOperationCompleted;
		}
		InvokeAsync("FindByID", new object[1] { specification }, findByIDOperationCompleted, userState);
	}

	private void OnFindByIDOperationCompleted(object arg)
	{
		if (this.FindByIDCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindByIDCompleted(this, new FindByIDCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/FindNearRoute", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public FindResults FindNearRoute(FindNearRouteSpecification specification)
	{
		object[] array = Invoke("FindNearRoute", new object[1] { specification });
		return (FindResults)array[0];
	}

	public void FindNearRouteAsync(FindNearRouteSpecification specification)
	{
		FindNearRouteAsync(specification, null);
	}

	public void FindNearRouteAsync(FindNearRouteSpecification specification, object userState)
	{
		if (findNearRouteOperationCompleted == null)
		{
			findNearRouteOperationCompleted = OnFindNearRouteOperationCompleted;
		}
		InvokeAsync("FindNearRoute", new object[1] { specification }, findNearRouteOperationCompleted, userState);
	}

	private void OnFindNearRouteOperationCompleted(object arg)
	{
		if (this.FindNearRouteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindNearRouteCompleted(this, new FindNearRouteCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/FindPolygon", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoFindHeaderValue")]
	[SoapHeader("UserInfoFindHeaderValue")]
	public FindResults FindPolygon(FindPolygonSpecification specification)
	{
		object[] array = Invoke("FindPolygon", new object[1] { specification });
		return (FindResults)array[0];
	}

	public void FindPolygonAsync(FindPolygonSpecification specification)
	{
		FindPolygonAsync(specification, null);
	}

	public void FindPolygonAsync(FindPolygonSpecification specification, object userState)
	{
		if (findPolygonOperationCompleted == null)
		{
			findPolygonOperationCompleted = OnFindPolygonOperationCompleted;
		}
		InvokeAsync("FindPolygon", new object[1] { specification }, findPolygonOperationCompleted, userState);
	}

	private void OnFindPolygonOperationCompleted(object arg)
	{
		if (this.FindPolygonCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.FindPolygonCompleted(this, new FindPolygonCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}

	private bool IsLocalFileSystemWebService(string url)
	{
		if (url == null || url == string.Empty)
		{
			return false;
		}
		Uri uri = new Uri(url);
		if (uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}
}
