using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.UsageReporting;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "4.0.30319.34209")]
[WebServiceBinding]
public class PowerPivotUsageReportingService : SoapHttpClientProtocol
{
	private bool useS2SAuth;

	private ICredentials authCredentials;

	private SendOrPostCallback ConnectOperationCompleted;

	private SendOrPostCallback IsAvailableOperationCompleted;

	private SendOrPostCallback LoadOperationCompleted;

	private SendOrPostCallback MachineHealthCalculatedOperationCompleted;

	private SendOrPostCallback RequestCompleteOperationCompleted;

	private SendOrPostCallback UnloadOperationCompleted;

	private SendOrPostCallback UnloadAbandonedOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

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

	public event ConnectCompletedEventHandler ConnectCompleted;

	public event IsAvailableCompletedEventHandler IsAvailableCompleted;

	public event LoadCompletedEventHandler LoadCompleted;

	public event MachineHealthCalculatedCompletedEventHandler MachineHealthCalculatedCompleted;

	public event RequestCompleteCompletedEventHandler RequestCompleteCompleted;

	public event UnloadCompletedEventHandler UnloadCompleted;

	public event UnloadAbandonedCompletedEventHandler UnloadAbandonedCompleted;

	public PowerPivotUsageReportingService(ICredentials credentials)
		: this()
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::PowerPivotUsageReportingService Ctor");
		authCredentials = credentials;
		useS2SAuth = true;
	}

	protected override WebRequest GetWebRequest(Uri uri)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)base.GetWebRequest(uri);
		if (useS2SAuth)
		{
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.AllowAutoRedirect = true;
			httpWebRequest.Method = "POST";
			httpWebRequest.Headers.Add("Authorization", "Bearer");
			httpWebRequest.Credentials = authCredentials;
		}
		return httpWebRequest;
	}

	public PowerPivotUsageReportingService()
	{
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

	[SoapDocumentMethod("http://tempuri.org/IPowerPivotUsageReportingService/Connect", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string Connect(string modelHandle, [XmlElement(IsNullable = true)] string username)
	{
		object[] array = Invoke("Connect", new object[2] { modelHandle, username });
		return (string)array[0];
	}

	public void ConnectAsync(string modelHandle, string username)
	{
		ConnectAsync(modelHandle, username, null);
	}

	public void ConnectAsync(string modelHandle, string username, object userState)
	{
		if (ConnectOperationCompleted == null)
		{
			ConnectOperationCompleted = OnConnectOperationCompleted;
		}
		InvokeAsync("Connect", new object[2] { modelHandle, username }, ConnectOperationCompleted, userState);
	}

	private void OnConnectOperationCompleted(object arg)
	{
		if (this.ConnectCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ConnectCompleted(this, new ConnectCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IPowerPivotUsageReportingService/IsAvailable", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void IsAvailable(out bool IsAvailableResult, [XmlIgnore] out bool IsAvailableResultSpecified)
	{
		object[] array = Invoke("IsAvailable", new object[0]);
		IsAvailableResult = (bool)array[0];
		IsAvailableResultSpecified = (bool)array[1];
	}

	public void IsAvailableAsync()
	{
		IsAvailableAsync(null);
	}

	public void IsAvailableAsync(object userState)
	{
		if (IsAvailableOperationCompleted == null)
		{
			IsAvailableOperationCompleted = OnIsAvailableOperationCompleted;
		}
		InvokeAsync("IsAvailable", new object[0], IsAvailableOperationCompleted, userState);
	}

	private void OnIsAvailableOperationCompleted(object arg)
	{
		if (this.IsAvailableCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.IsAvailableCompleted(this, new IsAvailableCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IPowerPivotUsageReportingService/Load", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string Load([XmlElement(IsNullable = true)] string serverName, [XmlElement(IsNullable = true)] string databaseName, [XmlElement(IsNullable = true)] string imageUrl, [XmlElement(IsNullable = true)] string imageID, int fileVersion, [XmlIgnore] bool fileVersionSpecified, [XmlElement(IsNullable = true)] string userName, int imageSize, [XmlIgnore] bool imageSizeSpecified, int dbSize, [XmlIgnore] bool dbSizeSpecified, int healthScore, [XmlIgnore] bool healthScoreSpecified, int elapsedTime, [XmlIgnore] bool elapsedTimeSpecified)
	{
		object[] array = Invoke("Load", new object[15]
		{
			serverName, databaseName, imageUrl, imageID, fileVersion, fileVersionSpecified, userName, imageSize, imageSizeSpecified, dbSize,
			dbSizeSpecified, healthScore, healthScoreSpecified, elapsedTime, elapsedTimeSpecified
		});
		return (string)array[0];
	}

	public void LoadAsync(string serverName, string databaseName, string imageUrl, string imageID, int fileVersion, bool fileVersionSpecified, string userName, int imageSize, bool imageSizeSpecified, int dbSize, bool dbSizeSpecified, int healthScore, bool healthScoreSpecified, int elapsedTime, bool elapsedTimeSpecified)
	{
		LoadAsync(serverName, databaseName, imageUrl, imageID, fileVersion, fileVersionSpecified, userName, imageSize, imageSizeSpecified, dbSize, dbSizeSpecified, healthScore, healthScoreSpecified, elapsedTime, elapsedTimeSpecified, null);
	}

	public void LoadAsync(string serverName, string databaseName, string imageUrl, string imageID, int fileVersion, bool fileVersionSpecified, string userName, int imageSize, bool imageSizeSpecified, int dbSize, bool dbSizeSpecified, int healthScore, bool healthScoreSpecified, int elapsedTime, bool elapsedTimeSpecified, object userState)
	{
		if (LoadOperationCompleted == null)
		{
			LoadOperationCompleted = OnLoadOperationCompleted;
		}
		InvokeAsync("Load", new object[15]
		{
			serverName, databaseName, imageUrl, imageID, fileVersion, fileVersionSpecified, userName, imageSize, imageSizeSpecified, dbSize,
			dbSizeSpecified, healthScore, healthScoreSpecified, elapsedTime, elapsedTimeSpecified
		}, LoadOperationCompleted, userState);
	}

	private void OnLoadOperationCompleted(object arg)
	{
		if (this.LoadCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.LoadCompleted(this, new LoadCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IPowerPivotUsageReportingService/MachineHealthCalculated", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void MachineHealthCalculated([XmlElement(IsNullable = true)] string serverName, long highMemoryLimitKB, [XmlIgnore] bool highMemoryLimitKBSpecified, long lowMemoryLimitKB, [XmlIgnore] bool lowMemoryLimitKBSpecified, long memoryUsageKB, [XmlIgnore] bool memoryUsageKBSpecified, long shrinkableMemoryKB, [XmlIgnore] bool shrinkableMemoryKBSpecified, int percentProcessorUtilization, [XmlIgnore] bool percentProcessorUtilizationSpecified)
	{
		Invoke("MachineHealthCalculated", new object[11]
		{
			serverName, highMemoryLimitKB, highMemoryLimitKBSpecified, lowMemoryLimitKB, lowMemoryLimitKBSpecified, memoryUsageKB, memoryUsageKBSpecified, shrinkableMemoryKB, shrinkableMemoryKBSpecified, percentProcessorUtilization,
			percentProcessorUtilizationSpecified
		});
	}

	public void MachineHealthCalculatedAsync(string serverName, long highMemoryLimitKB, bool highMemoryLimitKBSpecified, long lowMemoryLimitKB, bool lowMemoryLimitKBSpecified, long memoryUsageKB, bool memoryUsageKBSpecified, long shrinkableMemoryKB, bool shrinkableMemoryKBSpecified, int percentProcessorUtilization, bool percentProcessorUtilizationSpecified)
	{
		MachineHealthCalculatedAsync(serverName, highMemoryLimitKB, highMemoryLimitKBSpecified, lowMemoryLimitKB, lowMemoryLimitKBSpecified, memoryUsageKB, memoryUsageKBSpecified, shrinkableMemoryKB, shrinkableMemoryKBSpecified, percentProcessorUtilization, percentProcessorUtilizationSpecified, null);
	}

	public void MachineHealthCalculatedAsync(string serverName, long highMemoryLimitKB, bool highMemoryLimitKBSpecified, long lowMemoryLimitKB, bool lowMemoryLimitKBSpecified, long memoryUsageKB, bool memoryUsageKBSpecified, long shrinkableMemoryKB, bool shrinkableMemoryKBSpecified, int percentProcessorUtilization, bool percentProcessorUtilizationSpecified, object userState)
	{
		if (MachineHealthCalculatedOperationCompleted == null)
		{
			MachineHealthCalculatedOperationCompleted = OnMachineHealthCalculatedOperationCompleted;
		}
		InvokeAsync("MachineHealthCalculated", new object[11]
		{
			serverName, highMemoryLimitKB, highMemoryLimitKBSpecified, lowMemoryLimitKB, lowMemoryLimitKBSpecified, memoryUsageKB, memoryUsageKBSpecified, shrinkableMemoryKB, shrinkableMemoryKBSpecified, percentProcessorUtilization,
			percentProcessorUtilizationSpecified
		}, MachineHealthCalculatedOperationCompleted, userState);
	}

	private void OnMachineHealthCalculatedOperationCompleted(object arg)
	{
		if (this.MachineHealthCalculatedCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.MachineHealthCalculatedCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IPowerPivotUsageReportingService/RequestComplete", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void RequestComplete(string connectionHandle, RequestType reqType, [XmlIgnore] bool reqTypeSpecified, int elapsedTime, [XmlIgnore] bool elapsedTimeSpecified)
	{
		Invoke("RequestComplete", new object[5] { connectionHandle, reqType, reqTypeSpecified, elapsedTime, elapsedTimeSpecified });
	}

	public void RequestCompleteAsync(string connectionHandle, RequestType reqType, bool reqTypeSpecified, int elapsedTime, bool elapsedTimeSpecified)
	{
		RequestCompleteAsync(connectionHandle, reqType, reqTypeSpecified, elapsedTime, elapsedTimeSpecified, null);
	}

	public void RequestCompleteAsync(string connectionHandle, RequestType reqType, bool reqTypeSpecified, int elapsedTime, bool elapsedTimeSpecified, object userState)
	{
		if (RequestCompleteOperationCompleted == null)
		{
			RequestCompleteOperationCompleted = OnRequestCompleteOperationCompleted;
		}
		InvokeAsync("RequestComplete", new object[5] { connectionHandle, reqType, reqTypeSpecified, elapsedTime, elapsedTimeSpecified }, RequestCompleteOperationCompleted, userState);
	}

	private void OnRequestCompleteOperationCompleted(object arg)
	{
		if (this.RequestCompleteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.RequestCompleteCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IPowerPivotUsageReportingService/Unload", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void Unload(string modelHandle, int elapsedTime, [XmlIgnore] bool elapsedTimeSpecified)
	{
		Invoke("Unload", new object[3] { modelHandle, elapsedTime, elapsedTimeSpecified });
	}

	public void UnloadAsync(string modelHandle, int elapsedTime, bool elapsedTimeSpecified)
	{
		UnloadAsync(modelHandle, elapsedTime, elapsedTimeSpecified, null);
	}

	public void UnloadAsync(string modelHandle, int elapsedTime, bool elapsedTimeSpecified, object userState)
	{
		if (UnloadOperationCompleted == null)
		{
			UnloadOperationCompleted = OnUnloadOperationCompleted;
		}
		InvokeAsync("Unload", new object[3] { modelHandle, elapsedTime, elapsedTimeSpecified }, UnloadOperationCompleted, userState);
	}

	private void OnUnloadOperationCompleted(object arg)
	{
		if (this.UnloadCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.UnloadCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IPowerPivotUsageReportingService/UnloadAbandoned", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void UnloadAbandoned([XmlElement(IsNullable = true)] string serverName, [XmlElement(IsNullable = true)] string databaseName, [XmlElement(IsNullable = true)] string imageUrl, int elapsedTime, [XmlIgnore] bool elapsedTimeSpecified)
	{
		Invoke("UnloadAbandoned", new object[5] { serverName, databaseName, imageUrl, elapsedTime, elapsedTimeSpecified });
	}

	public void UnloadAbandonedAsync(string serverName, string databaseName, string imageUrl, int elapsedTime, bool elapsedTimeSpecified)
	{
		UnloadAbandonedAsync(serverName, databaseName, imageUrl, elapsedTime, elapsedTimeSpecified, null);
	}

	public void UnloadAbandonedAsync(string serverName, string databaseName, string imageUrl, int elapsedTime, bool elapsedTimeSpecified, object userState)
	{
		if (UnloadAbandonedOperationCompleted == null)
		{
			UnloadAbandonedOperationCompleted = OnUnloadAbandonedOperationCompleted;
		}
		InvokeAsync("UnloadAbandoned", new object[5] { serverName, databaseName, imageUrl, elapsedTime, elapsedTimeSpecified }, UnloadAbandonedOperationCompleted, userState);
	}

	private void OnUnloadAbandonedOperationCompleted(object arg)
	{
		if (this.UnloadAbandonedCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.UnloadAbandonedCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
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
