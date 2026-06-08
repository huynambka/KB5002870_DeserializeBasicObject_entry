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
[WebServiceBinding(Name = "RenderServiceSoap", Namespace = "http://s.mappoint.net/mappoint-30/")]
[XmlInclude(typeof(FindResult[]))]
[XmlInclude(typeof(MapPointConstants))]
public class RenderServiceSoap : SoapHttpClientProtocol
{
	private CustomerInfoRenderHeader customerInfoRenderHeaderValueField;

	private UserInfoRenderHeader userInfoRenderHeaderValueField;

	private SendOrPostCallback getMapOperationCompleted;

	private SendOrPostCallback convertToPointOperationCompleted;

	private SendOrPostCallback convertToLatLongOperationCompleted;

	private SendOrPostCallback getBestMapViewOperationCompleted;

	private SendOrPostCallback getLineDriveMapOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

	public CustomerInfoRenderHeader CustomerInfoRenderHeaderValue
	{
		get
		{
			return customerInfoRenderHeaderValueField;
		}
		set
		{
			customerInfoRenderHeaderValueField = value;
		}
	}

	public UserInfoRenderHeader UserInfoRenderHeaderValue
	{
		get
		{
			return userInfoRenderHeaderValueField;
		}
		set
		{
			userInfoRenderHeaderValueField = value;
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

	public event GetMapCompletedEventHandler GetMapCompleted;

	public event ConvertToPointCompletedEventHandler ConvertToPointCompleted;

	public event ConvertToLatLongCompletedEventHandler ConvertToLatLongCompleted;

	public event GetBestMapViewCompletedEventHandler GetBestMapViewCompleted;

	public event GetLineDriveMapCompletedEventHandler GetLineDriveMapCompleted;

	public RenderServiceSoap()
	{
		Url = "http://renderv3.mappoint.net/Render-30/RenderService.asmx";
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

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetMap", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoRenderHeaderValue")]
	[SoapHeader("UserInfoRenderHeaderValue")]
	public MapImage[] GetMap(MapSpecification specification)
	{
		object[] array = Invoke("GetMap", new object[1] { specification });
		return (MapImage[])array[0];
	}

	public void GetMapAsync(MapSpecification specification)
	{
		GetMapAsync(specification, null);
	}

	public void GetMapAsync(MapSpecification specification, object userState)
	{
		if (getMapOperationCompleted == null)
		{
			getMapOperationCompleted = OnGetMapOperationCompleted;
		}
		InvokeAsync("GetMap", new object[1] { specification }, getMapOperationCompleted, userState);
	}

	private void OnGetMapOperationCompleted(object arg)
	{
		if (this.GetMapCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetMapCompleted(this, new GetMapCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/ConvertToPoint", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoRenderHeaderValue")]
	[SoapHeader("UserInfoRenderHeaderValue")]
	public PixelCoord[] ConvertToPoint(LatLong[] latLong, MapView view, int width, int height)
	{
		object[] array = Invoke("ConvertToPoint", new object[4] { latLong, view, width, height });
		return (PixelCoord[])array[0];
	}

	public void ConvertToPointAsync(LatLong[] latLong, MapView view, int width, int height)
	{
		ConvertToPointAsync(latLong, view, width, height, null);
	}

	public void ConvertToPointAsync(LatLong[] latLong, MapView view, int width, int height, object userState)
	{
		if (convertToPointOperationCompleted == null)
		{
			convertToPointOperationCompleted = OnConvertToPointOperationCompleted;
		}
		InvokeAsync("ConvertToPoint", new object[4] { latLong, view, width, height }, convertToPointOperationCompleted, userState);
	}

	private void OnConvertToPointOperationCompleted(object arg)
	{
		if (this.ConvertToPointCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ConvertToPointCompleted(this, new ConvertToPointCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/ConvertToLatLong", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoRenderHeaderValue")]
	[SoapHeader("UserInfoRenderHeaderValue")]
	public LatLong[] ConvertToLatLong(PixelCoord[] pixels, MapView view, int width, int height)
	{
		object[] array = Invoke("ConvertToLatLong", new object[4] { pixels, view, width, height });
		return (LatLong[])array[0];
	}

	public void ConvertToLatLongAsync(PixelCoord[] pixels, MapView view, int width, int height)
	{
		ConvertToLatLongAsync(pixels, view, width, height, null);
	}

	public void ConvertToLatLongAsync(PixelCoord[] pixels, MapView view, int width, int height, object userState)
	{
		if (convertToLatLongOperationCompleted == null)
		{
			convertToLatLongOperationCompleted = OnConvertToLatLongOperationCompleted;
		}
		InvokeAsync("ConvertToLatLong", new object[4] { pixels, view, width, height }, convertToLatLongOperationCompleted, userState);
	}

	private void OnConvertToLatLongOperationCompleted(object arg)
	{
		if (this.ConvertToLatLongCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ConvertToLatLongCompleted(this, new ConvertToLatLongCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetBestMapView", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoRenderHeaderValue")]
	[SoapHeader("UserInfoRenderHeaderValue")]
	public MapViewRepresentations GetBestMapView(Location[] locations, string dataSourceName)
	{
		object[] array = Invoke("GetBestMapView", new object[2] { locations, dataSourceName });
		return (MapViewRepresentations)array[0];
	}

	public void GetBestMapViewAsync(Location[] locations, string dataSourceName)
	{
		GetBestMapViewAsync(locations, dataSourceName, null);
	}

	public void GetBestMapViewAsync(Location[] locations, string dataSourceName, object userState)
	{
		if (getBestMapViewOperationCompleted == null)
		{
			getBestMapViewOperationCompleted = OnGetBestMapViewOperationCompleted;
		}
		InvokeAsync("GetBestMapView", new object[2] { locations, dataSourceName }, getBestMapViewOperationCompleted, userState);
	}

	private void OnGetBestMapViewOperationCompleted(object arg)
	{
		if (this.GetBestMapViewCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetBestMapViewCompleted(this, new GetBestMapViewCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetLineDriveMap", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoRenderHeaderValue")]
	[SoapHeader("UserInfoRenderHeaderValue")]
	public LineDriveMapImage[] GetLineDriveMap(LineDriveMapSpecification specification)
	{
		object[] array = Invoke("GetLineDriveMap", new object[1] { specification });
		return (LineDriveMapImage[])array[0];
	}

	public void GetLineDriveMapAsync(LineDriveMapSpecification specification)
	{
		GetLineDriveMapAsync(specification, null);
	}

	public void GetLineDriveMapAsync(LineDriveMapSpecification specification, object userState)
	{
		if (getLineDriveMapOperationCompleted == null)
		{
			getLineDriveMapOperationCompleted = OnGetLineDriveMapOperationCompleted;
		}
		InvokeAsync("GetLineDriveMap", new object[1] { specification }, getLineDriveMapOperationCompleted, userState);
	}

	private void OnGetLineDriveMapOperationCompleted(object arg)
	{
		if (this.GetLineDriveMapCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetLineDriveMapCompleted(this, new GetLineDriveMapCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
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
