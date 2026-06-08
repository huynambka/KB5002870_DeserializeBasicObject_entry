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
[WebServiceBinding(Name = "RouteServiceSoap", Namespace = "http://s.mappoint.net/mappoint-30/")]
[XmlInclude(typeof(FindResult[]))]
[XmlInclude(typeof(MapPointConstants))]
public class RouteServiceSoap : SoapHttpClientProtocol
{
	private CustomerInfoRouteHeader customerInfoRouteHeaderValueField;

	private UserInfoRouteHeader userInfoRouteHeaderValueField;

	private SendOrPostCallback calculateSimpleRouteOperationCompleted;

	private SendOrPostCallback calculateRouteOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

	public CustomerInfoRouteHeader CustomerInfoRouteHeaderValue
	{
		get
		{
			return customerInfoRouteHeaderValueField;
		}
		set
		{
			customerInfoRouteHeaderValueField = value;
		}
	}

	public UserInfoRouteHeader UserInfoRouteHeaderValue
	{
		get
		{
			return userInfoRouteHeaderValueField;
		}
		set
		{
			userInfoRouteHeaderValueField = value;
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

	public event CalculateSimpleRouteCompletedEventHandler CalculateSimpleRouteCompleted;

	public event CalculateRouteCompletedEventHandler CalculateRouteCompleted;

	public RouteServiceSoap()
	{
		Url = "http://routev3.mappoint.net/Route-30/RouteService.asmx";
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

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/CalculateSimpleRoute", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoRouteHeaderValue")]
	[SoapHeader("UserInfoRouteHeaderValue")]
	public Route CalculateSimpleRoute(LatLong[] latLongs, string dataSourceName, SegmentPreference preference)
	{
		object[] array = Invoke("CalculateSimpleRoute", new object[3] { latLongs, dataSourceName, preference });
		return (Route)array[0];
	}

	public void CalculateSimpleRouteAsync(LatLong[] latLongs, string dataSourceName, SegmentPreference preference)
	{
		CalculateSimpleRouteAsync(latLongs, dataSourceName, preference, null);
	}

	public void CalculateSimpleRouteAsync(LatLong[] latLongs, string dataSourceName, SegmentPreference preference, object userState)
	{
		if (calculateSimpleRouteOperationCompleted == null)
		{
			calculateSimpleRouteOperationCompleted = OnCalculateSimpleRouteOperationCompleted;
		}
		InvokeAsync("CalculateSimpleRoute", new object[3] { latLongs, dataSourceName, preference }, calculateSimpleRouteOperationCompleted, userState);
	}

	private void OnCalculateSimpleRouteOperationCompleted(object arg)
	{
		if (this.CalculateSimpleRouteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CalculateSimpleRouteCompleted(this, new CalculateSimpleRouteCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/CalculateRoute", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoRouteHeaderValue")]
	[SoapHeader("UserInfoRouteHeaderValue")]
	public Route CalculateRoute(RouteSpecification specification)
	{
		object[] array = Invoke("CalculateRoute", new object[1] { specification });
		return (Route)array[0];
	}

	public void CalculateRouteAsync(RouteSpecification specification)
	{
		CalculateRouteAsync(specification, null);
	}

	public void CalculateRouteAsync(RouteSpecification specification, object userState)
	{
		if (calculateRouteOperationCompleted == null)
		{
			calculateRouteOperationCompleted = OnCalculateRouteOperationCompleted;
		}
		InvokeAsync("CalculateRoute", new object[1] { specification }, calculateRouteOperationCompleted, userState);
	}

	private void OnCalculateRouteOperationCompleted(object arg)
	{
		if (this.CalculateRouteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CalculateRouteCompleted(this, new CalculateRouteCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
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
