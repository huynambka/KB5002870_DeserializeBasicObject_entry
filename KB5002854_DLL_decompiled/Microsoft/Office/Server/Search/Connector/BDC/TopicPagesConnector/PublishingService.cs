using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
[WebServiceBinding(Name = "PublishingServiceSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class PublishingService : SoapHttpClientProtocol
{
	private SendOrPostCallback WaitOperationCompleted;

	private SendOrPostCallback GetObjectStatusOperationCompleted;

	private SendOrPostCallback GetObjectStatusCollectionOperationCompleted;

	private SendOrPostCallback GetObjectStatusCollectionWithExclusionsOperationCompleted;

	private SendOrPostCallback ExportObjectsOperationCompleted;

	private SendOrPostCallback ImportObjectsOperationCompleted;

	private SendOrPostCallback CreatePageLayoutOperationCompleted;

	private SendOrPostCallback DisconnectPageLayoutOperationCompleted;

	private SendOrPostCallback ReconnectPageLayoutOperationCompleted;

	private SendOrPostCallback GetAllContentSlicesOperationCompleted;

	private SendOrPostCallback GetFriendlyUrlBasedWebsOperationCompleted;

	private SendOrPostCallback GetChangedFriendlyUrlBasedWebsOperationCompleted;

	private SendOrPostCallback GetAllFriendlyUrlsOperationCompleted;

	private SendOrPostCallback GetChangedFriendlyUrlsOperationCompleted;

	private SendOrPostCallback GetFriendlyUrlOperationCompleted;

	public event WaitCompletedEventHandler WaitCompleted;

	public event GetObjectStatusCompletedEventHandler GetObjectStatusCompleted;

	public event GetObjectStatusCollectionCompletedEventHandler GetObjectStatusCollectionCompleted;

	public event GetObjectStatusCollectionWithExclusionsCompletedEventHandler GetObjectStatusCollectionWithExclusionsCompleted;

	public event ExportObjectsCompletedEventHandler ExportObjectsCompleted;

	public event ImportObjectsCompletedEventHandler ImportObjectsCompleted;

	public event CreatePageLayoutCompletedEventHandler CreatePageLayoutCompleted;

	public event DisconnectPageLayoutCompletedEventHandler DisconnectPageLayoutCompleted;

	public event ReconnectPageLayoutCompletedEventHandler ReconnectPageLayoutCompleted;

	public event GetAllContentSlicesCompletedEventHandler GetAllContentSlicesCompleted;

	public event GetFriendlyUrlBasedWebsCompletedEventHandler GetFriendlyUrlBasedWebsCompleted;

	public event GetChangedFriendlyUrlBasedWebsCompletedEventHandler GetChangedFriendlyUrlBasedWebsCompleted;

	public event GetAllFriendlyUrlsCompletedEventHandler GetAllFriendlyUrlsCompleted;

	public event GetChangedFriendlyUrlsCompletedEventHandler GetChangedFriendlyUrlsCompleted;

	public event GetFriendlyUrlCompletedEventHandler GetFriendlyUrlCompleted;

	public PublishingService(string url)
	{
		string text = "_vti_bin/publishingservice.asmx";
		base.Url = url + text;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/Wait", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void Wait(int millisecondsToWait)
	{
		Invoke("Wait", new object[1] { millisecondsToWait });
	}

	public IAsyncResult BeginWait(int millisecondsToWait, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Wait", new object[1] { millisecondsToWait }, callback, asyncState);
	}

	public void EndWait(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	public void WaitAsync(int millisecondsToWait)
	{
		WaitAsync(millisecondsToWait, null);
	}

	public void WaitAsync(int millisecondsToWait, object userState)
	{
		if (WaitOperationCompleted == null)
		{
			WaitOperationCompleted = OnWaitOperationCompleted;
		}
		InvokeAsync("Wait", new object[1] { millisecondsToWait }, WaitOperationCompleted, userState);
	}

	private void OnWaitOperationCompleted(object arg)
	{
		if (this.WaitCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.WaitCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetObjectStatus", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public PublishingObjectStatus GetObjectStatus(string objectUrl)
	{
		object[] array = Invoke("GetObjectStatus", new object[1] { objectUrl });
		return (PublishingObjectStatus)array[0];
	}

	public IAsyncResult BeginGetObjectStatus(string objectUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetObjectStatus", new object[1] { objectUrl }, callback, asyncState);
	}

	public PublishingObjectStatus EndGetObjectStatus(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PublishingObjectStatus)array[0];
	}

	public void GetObjectStatusAsync(string objectUrl)
	{
		GetObjectStatusAsync(objectUrl, null);
	}

	public void GetObjectStatusAsync(string objectUrl, object userState)
	{
		if (GetObjectStatusOperationCompleted == null)
		{
			GetObjectStatusOperationCompleted = OnGetObjectStatusOperationCompleted;
		}
		InvokeAsync("GetObjectStatus", new object[1] { objectUrl }, GetObjectStatusOperationCompleted, userState);
	}

	private void OnGetObjectStatusOperationCompleted(object arg)
	{
		if (this.GetObjectStatusCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetObjectStatusCompleted(this, new GetObjectStatusCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetObjectStatusCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public PublishingObjectStatus[] GetObjectStatusCollection(string[] objectUrls)
	{
		object[] array = Invoke("GetObjectStatusCollection", new object[1] { objectUrls });
		return (PublishingObjectStatus[])array[0];
	}

	public IAsyncResult BeginGetObjectStatusCollection(string[] objectUrls, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetObjectStatusCollection", new object[1] { objectUrls }, callback, asyncState);
	}

	public PublishingObjectStatus[] EndGetObjectStatusCollection(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PublishingObjectStatus[])array[0];
	}

	public void GetObjectStatusCollectionAsync(string[] objectUrls)
	{
		GetObjectStatusCollectionAsync(objectUrls, null);
	}

	public void GetObjectStatusCollectionAsync(string[] objectUrls, object userState)
	{
		if (GetObjectStatusCollectionOperationCompleted == null)
		{
			GetObjectStatusCollectionOperationCompleted = OnGetObjectStatusCollectionOperationCompleted;
		}
		InvokeAsync("GetObjectStatusCollection", new object[1] { objectUrls }, GetObjectStatusCollectionOperationCompleted, userState);
	}

	private void OnGetObjectStatusCollectionOperationCompleted(object arg)
	{
		if (this.GetObjectStatusCollectionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetObjectStatusCollectionCompleted(this, new GetObjectStatusCollectionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetObjectStatusCollectionWithExclusions", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public PublishingObjectStatus[] GetObjectStatusCollectionWithExclusions(string[] objectUrls, string thisPageUrl)
	{
		object[] array = Invoke("GetObjectStatusCollectionWithExclusions", new object[2] { objectUrls, thisPageUrl });
		return (PublishingObjectStatus[])array[0];
	}

	public IAsyncResult BeginGetObjectStatusCollectionWithExclusions(string[] objectUrls, string thisPageUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetObjectStatusCollectionWithExclusions", new object[2] { objectUrls, thisPageUrl }, callback, asyncState);
	}

	public PublishingObjectStatus[] EndGetObjectStatusCollectionWithExclusions(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PublishingObjectStatus[])array[0];
	}

	public void GetObjectStatusCollectionWithExclusionsAsync(string[] objectUrls, string thisPageUrl)
	{
		GetObjectStatusCollectionWithExclusionsAsync(objectUrls, thisPageUrl, null);
	}

	public void GetObjectStatusCollectionWithExclusionsAsync(string[] objectUrls, string thisPageUrl, object userState)
	{
		if (GetObjectStatusCollectionWithExclusionsOperationCompleted == null)
		{
			GetObjectStatusCollectionWithExclusionsOperationCompleted = OnGetObjectStatusCollectionWithExclusionsOperationCompleted;
		}
		InvokeAsync("GetObjectStatusCollectionWithExclusions", new object[2] { objectUrls, thisPageUrl }, GetObjectStatusCollectionWithExclusionsOperationCompleted, userState);
	}

	private void OnGetObjectStatusCollectionWithExclusionsOperationCompleted(object arg)
	{
		if (this.GetObjectStatusCollectionWithExclusionsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetObjectStatusCollectionWithExclusionsCompleted(this, new GetObjectStatusCollectionWithExclusionsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/ExportObjects", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(DataType = "base64Binary")]
	public byte[] ExportObjects(string webUrl)
	{
		object[] array = Invoke("ExportObjects", new object[1] { webUrl });
		return (byte[])array[0];
	}

	public IAsyncResult BeginExportObjects(string webUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ExportObjects", new object[1] { webUrl }, callback, asyncState);
	}

	public byte[] EndExportObjects(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (byte[])array[0];
	}

	public void ExportObjectsAsync(string webUrl)
	{
		ExportObjectsAsync(webUrl, null);
	}

	public void ExportObjectsAsync(string webUrl, object userState)
	{
		if (ExportObjectsOperationCompleted == null)
		{
			ExportObjectsOperationCompleted = OnExportObjectsOperationCompleted;
		}
		InvokeAsync("ExportObjects", new object[1] { webUrl }, ExportObjectsOperationCompleted, userState);
	}

	private void OnExportObjectsOperationCompleted(object arg)
	{
		if (this.ExportObjectsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ExportObjectsCompleted(this, new ExportObjectsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/ImportObjects", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool ImportObjects(string siteUrl, [XmlElement(DataType = "base64Binary")] byte[] fileContent)
	{
		object[] array = Invoke("ImportObjects", new object[2] { siteUrl, fileContent });
		return (bool)array[0];
	}

	public IAsyncResult BeginImportObjects(string siteUrl, byte[] fileContent, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ImportObjects", new object[2] { siteUrl, fileContent }, callback, asyncState);
	}

	public bool EndImportObjects(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (bool)array[0];
	}

	public void ImportObjectsAsync(string siteUrl, byte[] fileContent)
	{
		ImportObjectsAsync(siteUrl, fileContent, null);
	}

	public void ImportObjectsAsync(string siteUrl, byte[] fileContent, object userState)
	{
		if (ImportObjectsOperationCompleted == null)
		{
			ImportObjectsOperationCompleted = OnImportObjectsOperationCompleted;
		}
		InvokeAsync("ImportObjects", new object[2] { siteUrl, fileContent }, ImportObjectsOperationCompleted, userState);
	}

	private void OnImportObjectsOperationCompleted(object arg)
	{
		if (this.ImportObjectsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ImportObjectsCompleted(this, new ImportObjectsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/CreatePageLayout", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string CreatePageLayout(string pageLayoutName, string associatedContentTypeId, string title, string description, string siteUrl)
	{
		object[] array = Invoke("CreatePageLayout", new object[5] { pageLayoutName, associatedContentTypeId, title, description, siteUrl });
		return (string)array[0];
	}

	public IAsyncResult BeginCreatePageLayout(string pageLayoutName, string associatedContentTypeId, string title, string description, string siteUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreatePageLayout", new object[5] { pageLayoutName, associatedContentTypeId, title, description, siteUrl }, callback, asyncState);
	}

	public string EndCreatePageLayout(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void CreatePageLayoutAsync(string pageLayoutName, string associatedContentTypeId, string title, string description, string siteUrl)
	{
		CreatePageLayoutAsync(pageLayoutName, associatedContentTypeId, title, description, siteUrl, null);
	}

	public void CreatePageLayoutAsync(string pageLayoutName, string associatedContentTypeId, string title, string description, string siteUrl, object userState)
	{
		if (CreatePageLayoutOperationCompleted == null)
		{
			CreatePageLayoutOperationCompleted = OnCreatePageLayoutOperationCompleted;
		}
		InvokeAsync("CreatePageLayout", new object[5] { pageLayoutName, associatedContentTypeId, title, description, siteUrl }, CreatePageLayoutOperationCompleted, userState);
	}

	private void OnCreatePageLayoutOperationCompleted(object arg)
	{
		if (this.CreatePageLayoutCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CreatePageLayoutCompleted(this, new CreatePageLayoutCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DisconnectPageLayout", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DisconnectPageLayout(string pageUrl)
	{
		Invoke("DisconnectPageLayout", new object[1] { pageUrl });
	}

	public IAsyncResult BeginDisconnectPageLayout(string pageUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DisconnectPageLayout", new object[1] { pageUrl }, callback, asyncState);
	}

	public void EndDisconnectPageLayout(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	public void DisconnectPageLayoutAsync(string pageUrl)
	{
		DisconnectPageLayoutAsync(pageUrl, null);
	}

	public void DisconnectPageLayoutAsync(string pageUrl, object userState)
	{
		if (DisconnectPageLayoutOperationCompleted == null)
		{
			DisconnectPageLayoutOperationCompleted = OnDisconnectPageLayoutOperationCompleted;
		}
		InvokeAsync("DisconnectPageLayout", new object[1] { pageUrl }, DisconnectPageLayoutOperationCompleted, userState);
	}

	private void OnDisconnectPageLayoutOperationCompleted(object arg)
	{
		if (this.DisconnectPageLayoutCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.DisconnectPageLayoutCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/ReconnectPageLayout", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string ReconnectPageLayout(string pageUrl)
	{
		object[] array = Invoke("ReconnectPageLayout", new object[1] { pageUrl });
		return (string)array[0];
	}

	public IAsyncResult BeginReconnectPageLayout(string pageUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ReconnectPageLayout", new object[1] { pageUrl }, callback, asyncState);
	}

	public string EndReconnectPageLayout(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void ReconnectPageLayoutAsync(string pageUrl)
	{
		ReconnectPageLayoutAsync(pageUrl, null);
	}

	public void ReconnectPageLayoutAsync(string pageUrl, object userState)
	{
		if (ReconnectPageLayoutOperationCompleted == null)
		{
			ReconnectPageLayoutOperationCompleted = OnReconnectPageLayoutOperationCompleted;
		}
		InvokeAsync("ReconnectPageLayout", new object[1] { pageUrl }, ReconnectPageLayoutOperationCompleted, userState);
	}

	private void OnReconnectPageLayoutOperationCompleted(object arg)
	{
		if (this.ReconnectPageLayoutCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.ReconnectPageLayoutCompleted(this, new ReconnectPageLayoutCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetAllContentSlices", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public ContentSlice[] GetAllContentSlices()
	{
		object[] array = Invoke("GetAllContentSlices", new object[0]);
		return (ContentSlice[])array[0];
	}

	public IAsyncResult BeginGetAllContentSlices(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAllContentSlices", new object[0], callback, asyncState);
	}

	public ContentSlice[] EndGetAllContentSlices(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ContentSlice[])array[0];
	}

	public void GetAllContentSlicesAsync()
	{
		GetAllContentSlicesAsync(null);
	}

	public void GetAllContentSlicesAsync(object userState)
	{
		if (GetAllContentSlicesOperationCompleted == null)
		{
			GetAllContentSlicesOperationCompleted = OnGetAllContentSlicesOperationCompleted;
		}
		InvokeAsync("GetAllContentSlices", new object[0], GetAllContentSlicesOperationCompleted, userState);
	}

	private void OnGetAllContentSlicesOperationCompleted(object arg)
	{
		if (this.GetAllContentSlicesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetAllContentSlicesCompleted(this, new GetAllContentSlicesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetFriendlyUrlBasedWebs", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public FriendlyUrlBasedWeb[] GetFriendlyUrlBasedWebs(Guid contentPartitionId, ref string pagingToken)
	{
		object[] array = Invoke("GetFriendlyUrlBasedWebs", new object[2] { contentPartitionId, pagingToken });
		pagingToken = (string)array[1];
		return (FriendlyUrlBasedWeb[])array[0];
	}

	public IAsyncResult BeginGetFriendlyUrlBasedWebs(Guid contentPartitionId, string pagingToken, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetFriendlyUrlBasedWebs", new object[2] { contentPartitionId, pagingToken }, callback, asyncState);
	}

	public FriendlyUrlBasedWeb[] EndGetFriendlyUrlBasedWebs(IAsyncResult asyncResult, out string pagingToken)
	{
		object[] array = EndInvoke(asyncResult);
		pagingToken = (string)array[1];
		return (FriendlyUrlBasedWeb[])array[0];
	}

	public void GetFriendlyUrlBasedWebsAsync(Guid contentPartitionId, string pagingToken)
	{
		GetFriendlyUrlBasedWebsAsync(contentPartitionId, pagingToken, null);
	}

	public void GetFriendlyUrlBasedWebsAsync(Guid contentPartitionId, string pagingToken, object userState)
	{
		if (GetFriendlyUrlBasedWebsOperationCompleted == null)
		{
			GetFriendlyUrlBasedWebsOperationCompleted = OnGetFriendlyUrlBasedWebsOperationCompleted;
		}
		InvokeAsync("GetFriendlyUrlBasedWebs", new object[2] { contentPartitionId, pagingToken }, GetFriendlyUrlBasedWebsOperationCompleted, userState);
	}

	private void OnGetFriendlyUrlBasedWebsOperationCompleted(object arg)
	{
		if (this.GetFriendlyUrlBasedWebsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetFriendlyUrlBasedWebsCompleted(this, new GetFriendlyUrlBasedWebsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetChangedFriendlyUrlBasedWebs", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public FriendlyUrlBasedWeb[] GetChangedFriendlyUrlBasedWebs(Guid contentPartitionId, string changeToken, ref string pagingToken)
	{
		object[] array = Invoke("GetChangedFriendlyUrlBasedWebs", new object[3] { contentPartitionId, changeToken, pagingToken });
		pagingToken = (string)array[1];
		return (FriendlyUrlBasedWeb[])array[0];
	}

	public IAsyncResult BeginGetChangedFriendlyUrlBasedWebs(Guid contentPartitionId, string changeToken, string pagingToken, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetChangedFriendlyUrlBasedWebs", new object[3] { contentPartitionId, changeToken, pagingToken }, callback, asyncState);
	}

	public FriendlyUrlBasedWeb[] EndGetChangedFriendlyUrlBasedWebs(IAsyncResult asyncResult, out string pagingToken)
	{
		object[] array = EndInvoke(asyncResult);
		pagingToken = (string)array[1];
		return (FriendlyUrlBasedWeb[])array[0];
	}

	public void GetChangedFriendlyUrlBasedWebsAsync(Guid contentPartitionId, string changeToken, string pagingToken)
	{
		GetChangedFriendlyUrlBasedWebsAsync(contentPartitionId, changeToken, pagingToken, null);
	}

	public void GetChangedFriendlyUrlBasedWebsAsync(Guid contentPartitionId, string changeToken, string pagingToken, object userState)
	{
		if (GetChangedFriendlyUrlBasedWebsOperationCompleted == null)
		{
			GetChangedFriendlyUrlBasedWebsOperationCompleted = OnGetChangedFriendlyUrlBasedWebsOperationCompleted;
		}
		InvokeAsync("GetChangedFriendlyUrlBasedWebs", new object[3] { contentPartitionId, changeToken, pagingToken }, GetChangedFriendlyUrlBasedWebsOperationCompleted, userState);
	}

	private void OnGetChangedFriendlyUrlBasedWebsOperationCompleted(object arg)
	{
		if (this.GetChangedFriendlyUrlBasedWebsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetChangedFriendlyUrlBasedWebsCompleted(this, new GetChangedFriendlyUrlBasedWebsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetAllFriendlyUrls", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public FriendlyUrl[] GetAllFriendlyUrls(Guid siteId, Guid webId, ref string pagingToken)
	{
		object[] array = Invoke("GetAllFriendlyUrls", new object[3] { siteId, webId, pagingToken });
		pagingToken = (string)array[1];
		return (FriendlyUrl[])array[0];
	}

	public IAsyncResult BeginGetAllFriendlyUrls(Guid siteId, Guid webId, string pagingToken, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAllFriendlyUrls", new object[3] { siteId, webId, pagingToken }, callback, asyncState);
	}

	public FriendlyUrl[] EndGetAllFriendlyUrls(IAsyncResult asyncResult, out string pagingToken)
	{
		object[] array = EndInvoke(asyncResult);
		pagingToken = (string)array[1];
		return (FriendlyUrl[])array[0];
	}

	public void GetAllFriendlyUrlsAsync(Guid siteId, Guid webId, string pagingToken)
	{
		GetAllFriendlyUrlsAsync(siteId, webId, pagingToken, null);
	}

	public void GetAllFriendlyUrlsAsync(Guid siteId, Guid webId, string pagingToken, object userState)
	{
		if (GetAllFriendlyUrlsOperationCompleted == null)
		{
			GetAllFriendlyUrlsOperationCompleted = OnGetAllFriendlyUrlsOperationCompleted;
		}
		InvokeAsync("GetAllFriendlyUrls", new object[3] { siteId, webId, pagingToken }, GetAllFriendlyUrlsOperationCompleted, userState);
	}

	private void OnGetAllFriendlyUrlsOperationCompleted(object arg)
	{
		if (this.GetAllFriendlyUrlsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetAllFriendlyUrlsCompleted(this, new GetAllFriendlyUrlsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetChangedFriendlyUrls", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public FriendlyUrl[] GetChangedFriendlyUrls(Guid siteId, Guid webId, ref string pagingToken)
	{
		object[] array = Invoke("GetChangedFriendlyUrls", new object[3] { siteId, webId, pagingToken });
		pagingToken = (string)array[1];
		return (FriendlyUrl[])array[0];
	}

	public IAsyncResult BeginGetChangedFriendlyUrls(Guid siteId, Guid webId, string pagingToken, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetChangedFriendlyUrls", new object[3] { siteId, webId, pagingToken }, callback, asyncState);
	}

	public FriendlyUrl[] EndGetChangedFriendlyUrls(IAsyncResult asyncResult, out string pagingToken)
	{
		object[] array = EndInvoke(asyncResult);
		pagingToken = (string)array[1];
		return (FriendlyUrl[])array[0];
	}

	public void GetChangedFriendlyUrlsAsync(Guid siteId, Guid webId, string pagingToken)
	{
		GetChangedFriendlyUrlsAsync(siteId, webId, pagingToken, null);
	}

	public void GetChangedFriendlyUrlsAsync(Guid siteId, Guid webId, string pagingToken, object userState)
	{
		if (GetChangedFriendlyUrlsOperationCompleted == null)
		{
			GetChangedFriendlyUrlsOperationCompleted = OnGetChangedFriendlyUrlsOperationCompleted;
		}
		InvokeAsync("GetChangedFriendlyUrls", new object[3] { siteId, webId, pagingToken }, GetChangedFriendlyUrlsOperationCompleted, userState);
	}

	private void OnGetChangedFriendlyUrlsOperationCompleted(object arg)
	{
		if (this.GetChangedFriendlyUrlsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetChangedFriendlyUrlsCompleted(this, new GetChangedFriendlyUrlsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetFriendlyUrl", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public FriendlyUrl GetFriendlyUrl(string url)
	{
		object[] array = Invoke("GetFriendlyUrl", new object[1] { url });
		return (FriendlyUrl)array[0];
	}

	public IAsyncResult BeginGetFriendlyUrl(string url, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetFriendlyUrl", new object[1] { url }, callback, asyncState);
	}

	public FriendlyUrl EndGetFriendlyUrl(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (FriendlyUrl)array[0];
	}

	public void GetFriendlyUrlAsync(string url)
	{
		GetFriendlyUrlAsync(url, null);
	}

	public void GetFriendlyUrlAsync(string url, object userState)
	{
		if (GetFriendlyUrlOperationCompleted == null)
		{
			GetFriendlyUrlOperationCompleted = OnGetFriendlyUrlOperationCompleted;
		}
		InvokeAsync("GetFriendlyUrl", new object[1] { url }, GetFriendlyUrlOperationCompleted, userState);
	}

	private void OnGetFriendlyUrlOperationCompleted(object arg)
	{
		if (this.GetFriendlyUrlCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetFriendlyUrlCompleted(this, new GetFriendlyUrlCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
