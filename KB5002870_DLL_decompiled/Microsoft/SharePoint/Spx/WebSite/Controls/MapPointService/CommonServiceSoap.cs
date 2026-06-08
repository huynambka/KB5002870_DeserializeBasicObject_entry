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
[WebServiceBinding(Name = "CommonServiceSoap", Namespace = "http://s.mappoint.net/mappoint-30/")]
[XmlInclude(typeof(FindResult[]))]
[XmlInclude(typeof(MapPointConstants))]
public class CommonServiceSoap : SoapHttpClientProtocol
{
	private CustomerInfoHeader customerInfoHeaderValueField;

	private UserInfoHeader userInfoHeaderValueField;

	private SendOrPostCallback getVersionInfoOperationCompleted;

	private SendOrPostCallback getCountryRegionInfoOperationCompleted;

	private SendOrPostCallback getEntityTypesOperationCompleted;

	private SendOrPostCallback getDataSourceInfoOperationCompleted;

	private SendOrPostCallback getGreatCircleDistancesOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

	public CustomerInfoHeader CustomerInfoHeaderValue
	{
		get
		{
			return customerInfoHeaderValueField;
		}
		set
		{
			customerInfoHeaderValueField = value;
		}
	}

	public UserInfoHeader UserInfoHeaderValue
	{
		get
		{
			return userInfoHeaderValueField;
		}
		set
		{
			userInfoHeaderValueField = value;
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

	public event GetVersionInfoCompletedEventHandler GetVersionInfoCompleted;

	public event GetCountryRegionInfoCompletedEventHandler GetCountryRegionInfoCompleted;

	public event GetEntityTypesCompletedEventHandler GetEntityTypesCompleted;

	public event GetDataSourceInfoCompletedEventHandler GetDataSourceInfoCompleted;

	public event GetGreatCircleDistancesCompletedEventHandler GetGreatCircleDistancesCompleted;

	public CommonServiceSoap()
	{
		Url = WebConfigManager.GetConfigData("MapServiceUrl");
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

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetVersionInfo", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoHeaderValue")]
	[SoapHeader("UserInfoHeaderValue")]
	public VersionInfo[] GetVersionInfo()
	{
		object[] array = Invoke("GetVersionInfo", new object[0]);
		return (VersionInfo[])array[0];
	}

	public void GetVersionInfoAsync()
	{
		GetVersionInfoAsync(null);
	}

	public void GetVersionInfoAsync(object userState)
	{
		if (getVersionInfoOperationCompleted == null)
		{
			getVersionInfoOperationCompleted = OnGetVersionInfoOperationCompleted;
		}
		InvokeAsync("GetVersionInfo", new object[0], getVersionInfoOperationCompleted, userState);
	}

	private void OnGetVersionInfoOperationCompleted(object arg)
	{
		if (this.GetVersionInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetVersionInfoCompleted(this, new GetVersionInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetCountryRegionInfo", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoHeaderValue")]
	[SoapHeader("UserInfoHeaderValue")]
	public CountryRegionInfo[] GetCountryRegionInfo(int[] entityIDs)
	{
		object[] array = Invoke("GetCountryRegionInfo", new object[1] { entityIDs });
		return (CountryRegionInfo[])array[0];
	}

	public void GetCountryRegionInfoAsync(int[] entityIDs)
	{
		GetCountryRegionInfoAsync(entityIDs, null);
	}

	public void GetCountryRegionInfoAsync(int[] entityIDs, object userState)
	{
		if (getCountryRegionInfoOperationCompleted == null)
		{
			getCountryRegionInfoOperationCompleted = OnGetCountryRegionInfoOperationCompleted;
		}
		InvokeAsync("GetCountryRegionInfo", new object[1] { entityIDs }, getCountryRegionInfoOperationCompleted, userState);
	}

	private void OnGetCountryRegionInfoOperationCompleted(object arg)
	{
		if (this.GetCountryRegionInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetCountryRegionInfoCompleted(this, new GetCountryRegionInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetEntityTypes", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoHeaderValue")]
	[SoapHeader("UserInfoHeaderValue")]
	public EntityType[] GetEntityTypes(string dataSourceName)
	{
		object[] array = Invoke("GetEntityTypes", new object[1] { dataSourceName });
		return (EntityType[])array[0];
	}

	public void GetEntityTypesAsync(string dataSourceName)
	{
		GetEntityTypesAsync(dataSourceName, null);
	}

	public void GetEntityTypesAsync(string dataSourceName, object userState)
	{
		if (getEntityTypesOperationCompleted == null)
		{
			getEntityTypesOperationCompleted = OnGetEntityTypesOperationCompleted;
		}
		InvokeAsync("GetEntityTypes", new object[1] { dataSourceName }, getEntityTypesOperationCompleted, userState);
	}

	private void OnGetEntityTypesOperationCompleted(object arg)
	{
		if (this.GetEntityTypesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetEntityTypesCompleted(this, new GetEntityTypesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetDataSourceInfo", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoHeaderValue")]
	[SoapHeader("UserInfoHeaderValue")]
	public DataSource[] GetDataSourceInfo(string[] dataSourceNames)
	{
		object[] array = Invoke("GetDataSourceInfo", new object[1] { dataSourceNames });
		return (DataSource[])array[0];
	}

	public void GetDataSourceInfoAsync(string[] dataSourceNames)
	{
		GetDataSourceInfoAsync(dataSourceNames, null);
	}

	public void GetDataSourceInfoAsync(string[] dataSourceNames, object userState)
	{
		if (getDataSourceInfoOperationCompleted == null)
		{
			getDataSourceInfoOperationCompleted = OnGetDataSourceInfoOperationCompleted;
		}
		InvokeAsync("GetDataSourceInfo", new object[1] { dataSourceNames }, getDataSourceInfoOperationCompleted, userState);
	}

	private void OnGetDataSourceInfoOperationCompleted(object arg)
	{
		if (this.GetDataSourceInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetDataSourceInfoCompleted(this, new GetDataSourceInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://s.mappoint.net/mappoint-30/GetGreatCircleDistances", RequestNamespace = "http://s.mappoint.net/mappoint-30/", ResponseNamespace = "http://s.mappoint.net/mappoint-30/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[SoapHeader("CustomerInfoHeaderValue")]
	[SoapHeader("UserInfoHeaderValue")]
	public double[] GetGreatCircleDistances(LatLong[] latLongs)
	{
		object[] array = Invoke("GetGreatCircleDistances", new object[1] { latLongs });
		return (double[])array[0];
	}

	public void GetGreatCircleDistancesAsync(LatLong[] latLongs)
	{
		GetGreatCircleDistancesAsync(latLongs, null);
	}

	public void GetGreatCircleDistancesAsync(LatLong[] latLongs, object userState)
	{
		if (getGreatCircleDistancesOperationCompleted == null)
		{
			getGreatCircleDistancesOperationCompleted = OnGetGreatCircleDistancesOperationCompleted;
		}
		InvokeAsync("GetGreatCircleDistances", new object[1] { latLongs }, getGreatCircleDistancesOperationCompleted, userState);
	}

	private void OnGetGreatCircleDistancesOperationCompleted(object arg)
	{
		if (this.GetGreatCircleDistancesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetGreatCircleDistancesCompleted(this, new GetGreatCircleDistancesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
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
