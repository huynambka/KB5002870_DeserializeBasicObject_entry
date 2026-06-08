using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.OfficialFileWSProxy;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.1432")]
[WebServiceBinding(Name = "OfficialFileSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/")]
public class OfficialFileProxy : SoapHttpClientProtocol
{
	private SendOrPostCallback GetHoldsInfoOperationCompleted;

	private SendOrPostCallback GetFinalRoutingDestinationFolderUrlOperationCompleted;

	private SendOrPostCallback SubmitFileOperationCompleted;

	private SendOrPostCallback SubmitFile2OperationCompleted;

	private SendOrPostCallback GetServerInfoOperationCompleted;

	private SendOrPostCallback GetRecordRoutingCollectionOperationCompleted;

	private SendOrPostCallback GetRecordRoutingOperationCompleted;

	public event GetHoldsInfoCompletedEventHandler GetHoldsInfoCompleted;

	public event GetFinalRoutingDestinationFolderUrlCompletedEventHandler GetFinalRoutingDestinationFolderUrlCompleted;

	public event SubmitFileCompletedEventHandler SubmitFileCompleted;

	public event SubmitFile2CompletedEventHandler SubmitFile2Completed;

	public event GetServerInfoCompletedEventHandler GetServerInfoCompleted;

	public event GetRecordRoutingCollectionCompletedEventHandler GetRecordRoutingCollectionCompleted;

	public event GetRecordRoutingCompletedEventHandler GetRecordRoutingCompleted;

	public OfficialFileProxy(string url)
	{
		base.Url = url;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/GetHoldsInfo", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public HoldInfo[] GetHoldsInfo()
	{
		object[] array = Invoke("GetHoldsInfo", new object[0]);
		return (HoldInfo[])array[0];
	}

	public IAsyncResult BeginGetHoldsInfo(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetHoldsInfo", new object[0], callback, asyncState);
	}

	public HoldInfo[] EndGetHoldsInfo(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (HoldInfo[])array[0];
	}

	public void GetHoldsInfoAsync()
	{
		GetHoldsInfoAsync(null);
	}

	public void GetHoldsInfoAsync(object userState)
	{
		if (GetHoldsInfoOperationCompleted == null)
		{
			GetHoldsInfoOperationCompleted = OnGetHoldsInfoOperationCompleted;
		}
		InvokeAsync("GetHoldsInfo", new object[0], GetHoldsInfoOperationCompleted, userState);
	}

	private void OnGetHoldsInfoOperationCompleted(object arg)
	{
		if (this.GetHoldsInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetHoldsInfoCompleted(this, new GetHoldsInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/GetFinalRoutingDestinationFolderUrl", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetFinalRoutingDestinationFolderUrl([XmlArrayItem(IsNullable = false)] RecordsRepositoryProperty[] properties, string contentTypeName)
	{
		object[] array = Invoke("GetFinalRoutingDestinationFolderUrl", new object[2] { properties, contentTypeName });
		return (string)array[0];
	}

	public IAsyncResult BeginGetFinalRoutingDestinationFolderUrl(RecordsRepositoryProperty[] properties, string contentTypeName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetFinalRoutingDestinationFolderUrl", new object[2] { properties, contentTypeName }, callback, asyncState);
	}

	public string EndGetFinalRoutingDestinationFolderUrl(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetFinalRoutingDestinationFolderUrlAsync(RecordsRepositoryProperty[] properties, string contentTypeName)
	{
		GetFinalRoutingDestinationFolderUrlAsync(properties, contentTypeName, null);
	}

	public void GetFinalRoutingDestinationFolderUrlAsync(RecordsRepositoryProperty[] properties, string contentTypeName, object userState)
	{
		if (GetFinalRoutingDestinationFolderUrlOperationCompleted == null)
		{
			GetFinalRoutingDestinationFolderUrlOperationCompleted = OnGetFinalRoutingDestinationFolderUrlOperationCompleted;
		}
		InvokeAsync("GetFinalRoutingDestinationFolderUrl", new object[2] { properties, contentTypeName }, GetFinalRoutingDestinationFolderUrlOperationCompleted, userState);
	}

	private void OnGetFinalRoutingDestinationFolderUrlOperationCompleted(object arg)
	{
		if (this.GetFinalRoutingDestinationFolderUrlCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetFinalRoutingDestinationFolderUrlCompleted(this, new GetFinalRoutingDestinationFolderUrlCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/SubmitFile", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string SubmitFile([XmlElement(DataType = "base64Binary")] byte[] fileToSubmit, [XmlArrayItem(IsNullable = false)] RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName)
	{
		object[] array = Invoke("SubmitFile", new object[5] { fileToSubmit, properties, recordRouting, sourceUrl, userName });
		return (string)array[0];
	}

	public IAsyncResult BeginSubmitFile(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SubmitFile", new object[5] { fileToSubmit, properties, recordRouting, sourceUrl, userName }, callback, asyncState);
	}

	public string EndSubmitFile(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void SubmitFileAsync(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName)
	{
		SubmitFileAsync(fileToSubmit, properties, recordRouting, sourceUrl, userName, null);
	}

	public void SubmitFileAsync(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, object userState)
	{
		if (SubmitFileOperationCompleted == null)
		{
			SubmitFileOperationCompleted = OnSubmitFileOperationCompleted;
		}
		InvokeAsync("SubmitFile", new object[5] { fileToSubmit, properties, recordRouting, sourceUrl, userName }, SubmitFileOperationCompleted, userState);
	}

	private void OnSubmitFileOperationCompleted(object arg)
	{
		if (this.SubmitFileCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SubmitFileCompleted(this, new SubmitFileCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/SubmitFile2", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string SubmitFile2([XmlElement(DataType = "base64Binary")] byte[] fileToSubmit, [XmlArrayItem(IsNullable = false)] RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, string submitAction)
	{
		object[] array = Invoke("SubmitFile2", new object[6] { fileToSubmit, properties, recordRouting, sourceUrl, userName, submitAction });
		return (string)array[0];
	}

	public IAsyncResult BeginSubmitFile2(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, string submitAction, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SubmitFile2", new object[6] { fileToSubmit, properties, recordRouting, sourceUrl, userName, submitAction }, callback, asyncState);
	}

	public string EndSubmitFile2(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void SubmitFile2Async(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, string submitAction)
	{
		SubmitFile2Async(fileToSubmit, properties, recordRouting, sourceUrl, userName, submitAction, null);
	}

	public void SubmitFile2Async(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, string submitAction, object userState)
	{
		if (SubmitFile2OperationCompleted == null)
		{
			SubmitFile2OperationCompleted = OnSubmitFile2OperationCompleted;
		}
		InvokeAsync("SubmitFile2", new object[6] { fileToSubmit, properties, recordRouting, sourceUrl, userName, submitAction }, SubmitFile2OperationCompleted, userState);
	}

	private void OnSubmitFile2OperationCompleted(object arg)
	{
		if (this.SubmitFile2Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.SubmitFile2Completed(this, new SubmitFile2CompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/GetServerInfo", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetServerInfo()
	{
		object[] array = Invoke("GetServerInfo", new object[0]);
		return (string)array[0];
	}

	public IAsyncResult BeginGetServerInfo(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetServerInfo", new object[0], callback, asyncState);
	}

	public string EndGetServerInfo(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetServerInfoAsync()
	{
		GetServerInfoAsync(null);
	}

	public void GetServerInfoAsync(object userState)
	{
		if (GetServerInfoOperationCompleted == null)
		{
			GetServerInfoOperationCompleted = OnGetServerInfoOperationCompleted;
		}
		InvokeAsync("GetServerInfo", new object[0], GetServerInfoOperationCompleted, userState);
	}

	private void OnGetServerInfoOperationCompleted(object arg)
	{
		if (this.GetServerInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetServerInfoCompleted(this, new GetServerInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/GetRecordRoutingCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetRecordRoutingCollection()
	{
		object[] array = Invoke("GetRecordRoutingCollection", new object[0]);
		return (string)array[0];
	}

	public IAsyncResult BeginGetRecordRoutingCollection(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetRecordRoutingCollection", new object[0], callback, asyncState);
	}

	public string EndGetRecordRoutingCollection(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetRecordRoutingCollectionAsync()
	{
		GetRecordRoutingCollectionAsync(null);
	}

	public void GetRecordRoutingCollectionAsync(object userState)
	{
		if (GetRecordRoutingCollectionOperationCompleted == null)
		{
			GetRecordRoutingCollectionOperationCompleted = OnGetRecordRoutingCollectionOperationCompleted;
		}
		InvokeAsync("GetRecordRoutingCollection", new object[0], GetRecordRoutingCollectionOperationCompleted, userState);
	}

	private void OnGetRecordRoutingCollectionOperationCompleted(object arg)
	{
		if (this.GetRecordRoutingCollectionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetRecordRoutingCollectionCompleted(this, new GetRecordRoutingCollectionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/GetRecordRouting", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetRecordRouting(string recordRouting)
	{
		object[] array = Invoke("GetRecordRouting", new object[1] { recordRouting });
		return (string)array[0];
	}

	public IAsyncResult BeginGetRecordRouting(string recordRouting, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetRecordRouting", new object[1] { recordRouting }, callback, asyncState);
	}

	public string EndGetRecordRouting(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetRecordRoutingAsync(string recordRouting)
	{
		GetRecordRoutingAsync(recordRouting, null);
	}

	public void GetRecordRoutingAsync(string recordRouting, object userState)
	{
		if (GetRecordRoutingOperationCompleted == null)
		{
			GetRecordRoutingOperationCompleted = OnGetRecordRoutingOperationCompleted;
		}
		InvokeAsync("GetRecordRouting", new object[1] { recordRouting }, GetRecordRoutingOperationCompleted, userState);
	}

	private void OnGetRecordRoutingOperationCompleted(object arg)
	{
		if (this.GetRecordRoutingCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetRecordRoutingCompleted(this, new GetRecordRoutingCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
