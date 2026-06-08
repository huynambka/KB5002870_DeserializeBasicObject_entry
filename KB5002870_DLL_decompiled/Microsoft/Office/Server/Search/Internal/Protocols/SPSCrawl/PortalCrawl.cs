using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SPSCrawl;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[WebServiceBinding(Name = "PortalCrawlSoap", Namespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/")]
public class PortalCrawl : SoapHttpClientProtocol
{
	private SendOrPostCallback GetItemOperationCompleted;

	private SendOrPostCallback GetBucketOperationCompleted;

	private SendOrPostCallback EnumerateBucketOperationCompleted;

	private SendOrPostCallback EnumerateFolderOperationCompleted;

	private SendOrPostCallback EnumerateMySiteHostsExOperationCompleted;

	private SendOrPostCallback CheckMySiteHostExistsOperationCompleted;

	private SendOrPostCallback EnumerateMySiteHostsOperationCompleted;

	private SendOrPostCallback EnumerateMySiteHostBucketsOperationCompleted;

	private SendOrPostCallback GetSiteOperationCompleted;

	public event GetItemCompletedEventHandler GetItemCompleted;

	public event GetBucketCompletedEventHandler GetBucketCompleted;

	public event EnumerateBucketCompletedEventHandler EnumerateBucketCompleted;

	public event EnumerateMySiteHostsExCompletedEventHandler EnumerateMySiteHostsExCompleted;

	public event EnumerateFolderCompletedEventHandler EnumerateFolderCompleted;

	public event EnumerateMySiteHostsCompletedEventHandler EnumerateMySiteHostsCompleted;

	public event EnumerateMySiteHostBucketsCompletedEventHandler EnumerateMySiteHostBucketsCompleted;

	public event GetSiteCompletedEventHandler GetSiteCompleted;

	public event CheckMySiteHostExistsCompletedEventHandler CheckMySiteHostExistsCompleted;

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/GetItem", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetItem(string strFolder, string strItemId, [XmlArrayItem(IsNullable = false)] out _PortalPropValue[] vPropValues)
	{
		object[] array = Invoke("GetItem", new object[2] { strFolder, strItemId });
		vPropValues = (_PortalPropValue[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetItem(string strFolder, string strItemId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetItem", new object[2] { strFolder, strItemId }, callback, asyncState);
	}

	public uint EndGetItem(IAsyncResult asyncResult, out _PortalPropValue[] vPropValues)
	{
		object[] array = EndInvoke(asyncResult);
		vPropValues = (_PortalPropValue[])array[1];
		return (uint)array[0];
	}

	public void GetItemAsync(string strFolder, string strItemId)
	{
		GetItemAsync(strFolder, strItemId, null);
	}

	public void GetItemAsync(string strFolder, string strItemId, object userState)
	{
		if (GetItemOperationCompleted == null)
		{
			GetItemOperationCompleted = OnGetItemOperationCompleted;
		}
		InvokeAsync("GetItem", new object[2] { strFolder, strItemId }, GetItemOperationCompleted, userState);
	}

	private void OnGetItemOperationCompleted(object arg)
	{
		if (this.GetItemCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetItemCompleted(this, new GetItemCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/GetBucket", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetBucket(string strFolder, string strBucketId, [XmlArrayItem(IsNullable = false)] out _PortalPropValue[] vPropValues)
	{
		object[] array = Invoke("GetBucket", new object[2] { strFolder, strBucketId });
		vPropValues = (_PortalPropValue[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetBucket(string strFolder, string strBucketId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetBucket", new object[2] { strFolder, strBucketId }, callback, asyncState);
	}

	public uint EndGetBucket(IAsyncResult asyncResult, out _PortalPropValue[] vPropValues)
	{
		object[] array = EndInvoke(asyncResult);
		vPropValues = (_PortalPropValue[])array[1];
		return (uint)array[0];
	}

	public void GetBucketAsync(string strFolder, string strBucketId)
	{
		GetBucketAsync(strFolder, strBucketId, null);
	}

	public void GetBucketAsync(string strFolder, string strBucketId, object userState)
	{
		if (GetBucketOperationCompleted == null)
		{
			GetBucketOperationCompleted = OnGetBucketOperationCompleted;
		}
		InvokeAsync("GetBucket", new object[2] { strFolder, strBucketId }, GetBucketOperationCompleted, userState);
	}

	private void OnGetBucketOperationCompleted(object arg)
	{
		if (this.GetBucketCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetBucketCompleted(this, new GetBucketCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/EnumerateBucket", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint EnumerateBucket(string strFolder, string strBucketId, string strCatalog, string strScope, [XmlArrayItem(IsNullable = false)] out _PortalItem[] vItems)
	{
		object[] array = Invoke("EnumerateBucket", new object[4] { strFolder, strBucketId, strCatalog, strScope });
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginEnumerateBucket(string strFolder, string strBucketId, string strCatalog, string strScope, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("EnumerateBucket", new object[4] { strFolder, strBucketId, strCatalog, strScope }, callback, asyncState);
	}

	public uint EndEnumerateBucket(IAsyncResult asyncResult, out _PortalItem[] vItems)
	{
		object[] array = EndInvoke(asyncResult);
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public void EnumerateBucketAsync(string strFolder, string strBucketId, string strCatalog, string strScope)
	{
		EnumerateBucketAsync(strFolder, strBucketId, strCatalog, strScope, null);
	}

	public void EnumerateBucketAsync(string strFolder, string strBucketId, string strCatalog, string strScope, object userState)
	{
		if (EnumerateBucketOperationCompleted == null)
		{
			EnumerateBucketOperationCompleted = OnEnumerateBucketOperationCompleted;
		}
		InvokeAsync("EnumerateBucket", new object[4] { strFolder, strBucketId, strCatalog, strScope }, EnumerateBucketOperationCompleted, userState);
	}

	private void OnEnumerateBucketOperationCompleted(object arg)
	{
		if (this.EnumerateBucketCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.EnumerateBucketCompleted(this, new EnumerateBucketCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/EnumerateMySiteHostsEx", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint EnumerateMySiteHostsEx(string bucketId, [XmlArrayItem(IsNullable = false)] out _PortalSite[] vSites)
	{
		object[] array = Invoke("EnumerateMySiteHostsEx", new object[1] { bucketId });
		vSites = (_PortalSite[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginEnumerateMySiteHostsEx(string bucketId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("EnumerateMySiteHostsEx", new object[1] { bucketId }, callback, asyncState);
	}

	public uint EndEnumerateMySiteHostsEx(IAsyncResult asyncResult, out _PortalSite[] vSites)
	{
		object[] array = EndInvoke(asyncResult);
		vSites = (_PortalSite[])array[1];
		return (uint)array[0];
	}

	public void EnumerateMySiteHostsExAsync(string bucketId)
	{
		EnumerateMySiteHostsExAsync(bucketId, null);
	}

	public void EnumerateMySiteHostsExAsync(string bucketId, object userState)
	{
		if (EnumerateMySiteHostsExOperationCompleted == null)
		{
			EnumerateMySiteHostsExOperationCompleted = OnEnumerateMySiteHostsExOperationCompleted;
		}
		InvokeAsync("EnumerateMySiteHostsEx", new object[1] { bucketId }, EnumerateMySiteHostsExOperationCompleted, userState);
	}

	private void OnEnumerateMySiteHostsExOperationCompleted(object arg)
	{
		if (this.EnumerateMySiteHostsExCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.EnumerateMySiteHostsExCompleted(this, new EnumerateMySiteHostsExCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/EnumerateFolder", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint EnumerateFolder(string strFolder, string strCatalog, string strScope, [XmlArrayItem(IsNullable = false)] out _PortalItem[] vItems)
	{
		object[] array = Invoke("EnumerateFolder", new object[3] { strFolder, strCatalog, strScope });
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginEnumerateFolder(string strFolder, string strCatalog, string strScope, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("EnumerateFolder", new object[3] { strFolder, strCatalog, strScope }, callback, asyncState);
	}

	public uint EndEnumerateFolder(IAsyncResult asyncResult, out _PortalItem[] vItems)
	{
		object[] array = EndInvoke(asyncResult);
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public void EnumerateFolderAsync(string strFolder, string strCatalog, string strScope)
	{
		EnumerateFolderAsync(strFolder, strCatalog, strScope, null);
	}

	public void EnumerateFolderAsync(string strFolder, string strCatalog, string strScope, object userState)
	{
		if (EnumerateFolderOperationCompleted == null)
		{
			EnumerateFolderOperationCompleted = OnEnumerateFolderOperationCompleted;
		}
		InvokeAsync("EnumerateFolder", new object[3] { strFolder, strCatalog, strScope }, EnumerateFolderOperationCompleted, userState);
	}

	private void OnEnumerateFolderOperationCompleted(object arg)
	{
		if (this.EnumerateFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.EnumerateFolderCompleted(this, new EnumerateFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/EnumerateMySiteHosts", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint EnumerateMySiteHosts(string bucketId, [XmlArrayItem(IsNullable = false)] out _PortalItem[] vItems)
	{
		object[] array = Invoke("EnumerateMySiteHosts", new object[1] { bucketId });
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginEnumerateMySiteHosts(string bucketId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("EnumerateMySiteHosts", new object[1] { bucketId }, callback, asyncState);
	}

	public uint EndEnumerateMySiteHosts(IAsyncResult asyncResult, out _PortalItem[] vItems)
	{
		object[] array = EndInvoke(asyncResult);
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public void EnumerateMySiteHostsAsync(string bucketId)
	{
		EnumerateMySiteHostsAsync(bucketId, null);
	}

	public void EnumerateMySiteHostsAsync(string bucketId, object userState)
	{
		if (EnumerateMySiteHostsOperationCompleted == null)
		{
			EnumerateMySiteHostsOperationCompleted = OnEnumerateMySiteHostsOperationCompleted;
		}
		InvokeAsync("EnumerateMySiteHosts", new object[1] { bucketId }, EnumerateMySiteHostsOperationCompleted, userState);
	}

	private void OnEnumerateMySiteHostsOperationCompleted(object arg)
	{
		if (this.EnumerateMySiteHostsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.EnumerateMySiteHostsCompleted(this, new EnumerateMySiteHostsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/EnumerateMySiteHostBuckets", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint EnumerateMySiteHostBuckets([XmlArrayItem(IsNullable = false)] out _PortalItem[] vItems)
	{
		object[] array = Invoke("EnumerateMySiteHostBuckets", new object[0]);
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginEnumerateMySiteHostBuckets(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("EnumerateMySiteHostBuckets", new object[0], callback, asyncState);
	}

	public uint EndEnumerateMySiteHostBuckets(IAsyncResult asyncResult, out _PortalItem[] vItems)
	{
		object[] array = EndInvoke(asyncResult);
		vItems = (_PortalItem[])array[1];
		return (uint)array[0];
	}

	public void EnumerateMySiteHostBucketsAsync()
	{
		EnumerateMySiteHostBucketsAsync(null);
	}

	public void EnumerateMySiteHostBucketsAsync(object userState)
	{
		if (EnumerateMySiteHostBucketsOperationCompleted == null)
		{
			EnumerateMySiteHostBucketsOperationCompleted = OnEnumerateMySiteHostBucketsOperationCompleted;
		}
		InvokeAsync("EnumerateMySiteHostBuckets", new object[0], EnumerateMySiteHostBucketsOperationCompleted, userState);
	}

	private void OnEnumerateMySiteHostBucketsOperationCompleted(object arg)
	{
		if (this.EnumerateMySiteHostBucketsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.EnumerateMySiteHostBucketsCompleted(this, new EnumerateMySiteHostBucketsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/GetSite", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetSite(ref _PortalSite sSite)
	{
		object[] array = Invoke("GetSite", new object[1] { sSite });
		sSite = (_PortalSite)array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetSite(_PortalSite sSite, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetSite", new object[1] { sSite }, callback, asyncState);
	}

	public uint EndGetSite(IAsyncResult asyncResult, out _PortalSite sSite)
	{
		object[] array = EndInvoke(asyncResult);
		sSite = (_PortalSite)array[1];
		return (uint)array[0];
	}

	public void GetSiteAsync(_PortalSite sSite)
	{
		GetSiteAsync(sSite, null);
	}

	public void GetSiteAsync(_PortalSite sSite, object userState)
	{
		if (GetSiteOperationCompleted == null)
		{
			GetSiteOperationCompleted = OnGetSiteOperationCompleted;
		}
		InvokeAsync("GetSite", new object[1] { sSite }, GetSiteOperationCompleted, userState);
	}

	private void OnGetSiteOperationCompleted(object arg)
	{
		if (this.GetSiteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetSiteCompleted(this, new GetSiteCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/CheckMySiteHostExists", RequestNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", ResponseNamespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint CheckMySiteHostExists(string partitionId, string mySiteHostUrl, out bool exists)
	{
		object[] array = Invoke("CheckMySiteHostExists", new object[2] { partitionId, mySiteHostUrl });
		exists = (bool)array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginCheckMySiteHostExists(_PortalItem sItem, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CheckMySiteHostExists", new object[1] { sItem }, callback, asyncState);
	}

	public uint EndCheckMySiteHostExists(IAsyncResult asyncResult, out bool exists)
	{
		object[] array = EndInvoke(asyncResult);
		exists = (bool)array[1];
		return (uint)array[0];
	}

	public void CheckMySiteHostExistsAsync(_PortalItem sItem)
	{
		CheckMySiteHostExistsAsync(sItem, null);
	}

	public void CheckMySiteHostExistsAsync(_PortalItem sItem, object userState)
	{
		if (CheckMySiteHostExistsOperationCompleted == null)
		{
			CheckMySiteHostExistsOperationCompleted = OnCheckMySiteHostExistsOperationCompleted;
		}
		InvokeAsync("CheckMySiteHostExists", new object[1] { sItem }, CheckMySiteHostExistsOperationCompleted, userState);
	}

	private void OnCheckMySiteHostExistsOperationCompleted(object arg)
	{
		if (this.CheckMySiteHostExistsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.CheckMySiteHostExistsCompleted(this, new CheckMySiteHostExistsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
