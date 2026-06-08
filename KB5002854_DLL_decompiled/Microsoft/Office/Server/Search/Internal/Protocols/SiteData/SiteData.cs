using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
[WebServiceBinding(Name = "SiteDataSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class SiteData : SoapHttpClientProtocol
{
	private SendOrPostCallback GetSiteAndWebOperationCompleted;

	private SendOrPostCallback GetSiteOperationCompleted;

	private SendOrPostCallback GetWebOperationCompleted;

	private SendOrPostCallback GetListOperationCompleted;

	private SendOrPostCallback GetListItemsOperationCompleted;

	private SendOrPostCallback EnumerateFolderOperationCompleted;

	private SendOrPostCallback GetAttachmentsOperationCompleted;

	private SendOrPostCallback GetURLSegmentsOperationCompleted;

	private SendOrPostCallback GetListCollectionOperationCompleted;

	private SendOrPostCallback GetContentOperationCompleted;

	private SendOrPostCallback GetContentExOperationCompleted;

	private SendOrPostCallback GetSiteUrlOperationCompleted;

	private SendOrPostCallback GetChangesOperationCompleted;

	private SendOrPostCallback GetChangesExOperationCompleted;

	public event GetSiteAndWebCompletedEventHandler GetSiteAndWebCompleted;

	public event GetSiteCompletedEventHandler GetSiteCompleted;

	public event GetWebCompletedEventHandler GetWebCompleted;

	public event GetListCompletedEventHandler GetListCompleted;

	public event GetListItemsCompletedEventHandler GetListItemsCompleted;

	public event EnumerateFolderCompletedEventHandler EnumerateFolderCompleted;

	public event GetAttachmentsCompletedEventHandler GetAttachmentsCompleted;

	public event GetURLSegmentsCompletedEventHandler GetURLSegmentsCompleted;

	public event GetListCollectionCompletedEventHandler GetListCollectionCompleted;

	public event GetContentCompletedEventHandler GetContentCompleted;

	public event GetContentExCompletedEventHandler GetContentExCompleted;

	public event GetSiteUrlCompletedEventHandler GetSiteUrlCompleted;

	public event GetChangesCompletedEventHandler GetChangesCompleted;

	public event GetChangesExCompletedEventHandler GetChangesExCompleted;

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetSiteAndWeb", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetSiteAndWeb(string strUrl, out string strSite, out string strWeb)
	{
		object[] array = Invoke("GetSiteAndWeb", new object[1] { strUrl });
		strSite = (string)array[1];
		strWeb = (string)array[2];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetSiteAndWeb(string strUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetSiteAndWeb", new object[1] { strUrl }, callback, asyncState);
	}

	public uint EndGetSiteAndWeb(IAsyncResult asyncResult, out string strSite, out string strWeb)
	{
		object[] array = EndInvoke(asyncResult);
		strSite = (string)array[1];
		strWeb = (string)array[2];
		return (uint)array[0];
	}

	public void GetSiteAndWebAsync(string strUrl)
	{
		GetSiteAndWebAsync(strUrl, null);
	}

	public void GetSiteAndWebAsync(string strUrl, object userState)
	{
		if (GetSiteAndWebOperationCompleted == null)
		{
			GetSiteAndWebOperationCompleted = OnGetSiteAndWebOperationCompleted;
		}
		InvokeAsync("GetSiteAndWeb", new object[1] { strUrl }, GetSiteAndWebOperationCompleted, userState);
	}

	private void OnGetSiteAndWebOperationCompleted(object arg)
	{
		if (this.GetSiteAndWebCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetSiteAndWebCompleted(this, new GetSiteAndWebCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetSite", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetSite(out _sSiteMetadata sSiteMetadata, [XmlArrayItem(IsNullable = false)] out _sWebWithTime[] vWebs, out string strUsers, out string strGroups, out string[] vGroups)
	{
		object[] array = Invoke("GetSite", new object[0]);
		sSiteMetadata = (_sSiteMetadata)array[1];
		vWebs = (_sWebWithTime[])array[2];
		strUsers = (string)array[3];
		strGroups = (string)array[4];
		vGroups = (string[])array[5];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetSite(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetSite", new object[0], callback, asyncState);
	}

	public uint EndGetSite(IAsyncResult asyncResult, out _sSiteMetadata sSiteMetadata, out _sWebWithTime[] vWebs, out string strUsers, out string strGroups, out string[] vGroups)
	{
		object[] array = EndInvoke(asyncResult);
		sSiteMetadata = (_sSiteMetadata)array[1];
		vWebs = (_sWebWithTime[])array[2];
		strUsers = (string)array[3];
		strGroups = (string)array[4];
		vGroups = (string[])array[5];
		return (uint)array[0];
	}

	public void GetSiteAsync()
	{
		GetSiteAsync(null);
	}

	public void GetSiteAsync(object userState)
	{
		if (GetSiteOperationCompleted == null)
		{
			GetSiteOperationCompleted = OnGetSiteOperationCompleted;
		}
		InvokeAsync("GetSite", new object[0], GetSiteOperationCompleted, userState);
	}

	private void OnGetSiteOperationCompleted(object arg)
	{
		if (this.GetSiteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetSiteCompleted(this, new GetSiteCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetWeb", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetWeb(out _sWebMetadata sWebMetadata, [XmlArrayItem(IsNullable = false)] out _sWebWithTime[] vWebs, [XmlArrayItem(IsNullable = false)] out _sListWithTime[] vLists, [XmlArrayItem(IsNullable = false)] out _sFPUrl[] vFPUrls, out string strRoles, out string[] vRolesUsers, out string[] vRolesGroups)
	{
		object[] array = Invoke("GetWeb", new object[0]);
		sWebMetadata = (_sWebMetadata)array[1];
		vWebs = (_sWebWithTime[])array[2];
		vLists = (_sListWithTime[])array[3];
		vFPUrls = (_sFPUrl[])array[4];
		strRoles = (string)array[5];
		vRolesUsers = (string[])array[6];
		vRolesGroups = (string[])array[7];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetWeb(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetWeb", new object[0], callback, asyncState);
	}

	public uint EndGetWeb(IAsyncResult asyncResult, out _sWebMetadata sWebMetadata, out _sWebWithTime[] vWebs, out _sListWithTime[] vLists, out _sFPUrl[] vFPUrls, out string strRoles, out string[] vRolesUsers, out string[] vRolesGroups)
	{
		object[] array = EndInvoke(asyncResult);
		sWebMetadata = (_sWebMetadata)array[1];
		vWebs = (_sWebWithTime[])array[2];
		vLists = (_sListWithTime[])array[3];
		vFPUrls = (_sFPUrl[])array[4];
		strRoles = (string)array[5];
		vRolesUsers = (string[])array[6];
		vRolesGroups = (string[])array[7];
		return (uint)array[0];
	}

	public void GetWebAsync()
	{
		GetWebAsync(null);
	}

	public void GetWebAsync(object userState)
	{
		if (GetWebOperationCompleted == null)
		{
			GetWebOperationCompleted = OnGetWebOperationCompleted;
		}
		InvokeAsync("GetWeb", new object[0], GetWebOperationCompleted, userState);
	}

	private void OnGetWebOperationCompleted(object arg)
	{
		if (this.GetWebCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetWebCompleted(this, new GetWebCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetList", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetList(string strListName, out _sListMetadata sListMetadata, [XmlArrayItem(IsNullable = false)] out _sProperty[] vProperties)
	{
		object[] array = Invoke("GetList", new object[1] { strListName });
		sListMetadata = (_sListMetadata)array[1];
		vProperties = (_sProperty[])array[2];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetList(string strListName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetList", new object[1] { strListName }, callback, asyncState);
	}

	public uint EndGetList(IAsyncResult asyncResult, out _sListMetadata sListMetadata, out _sProperty[] vProperties)
	{
		object[] array = EndInvoke(asyncResult);
		sListMetadata = (_sListMetadata)array[1];
		vProperties = (_sProperty[])array[2];
		return (uint)array[0];
	}

	public void GetListAsync(string strListName)
	{
		GetListAsync(strListName, null);
	}

	public void GetListAsync(string strListName, object userState)
	{
		if (GetListOperationCompleted == null)
		{
			GetListOperationCompleted = OnGetListOperationCompleted;
		}
		InvokeAsync("GetList", new object[1] { strListName }, GetListOperationCompleted, userState);
	}

	private void OnGetListOperationCompleted(object arg)
	{
		if (this.GetListCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetListCompleted(this, new GetListCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListItems", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetListItems(string strListName, string strQuery, string strViewFields, uint uRowLimit)
	{
		object[] array = Invoke("GetListItems", new object[4] { strListName, strQuery, strViewFields, uRowLimit });
		return (string)array[0];
	}

	public IAsyncResult BeginGetListItems(string strListName, string strQuery, string strViewFields, uint uRowLimit, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListItems", new object[4] { strListName, strQuery, strViewFields, uRowLimit }, callback, asyncState);
	}

	public string EndGetListItems(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetListItemsAsync(string strListName, string strQuery, string strViewFields, uint uRowLimit)
	{
		GetListItemsAsync(strListName, strQuery, strViewFields, uRowLimit, null);
	}

	public void GetListItemsAsync(string strListName, string strQuery, string strViewFields, uint uRowLimit, object userState)
	{
		if (GetListItemsOperationCompleted == null)
		{
			GetListItemsOperationCompleted = OnGetListItemsOperationCompleted;
		}
		InvokeAsync("GetListItems", new object[4] { strListName, strQuery, strViewFields, uRowLimit }, GetListItemsOperationCompleted, userState);
	}

	private void OnGetListItemsOperationCompleted(object arg)
	{
		if (this.GetListItemsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetListItemsCompleted(this, new GetListItemsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/EnumerateFolder", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint EnumerateFolder(string strFolderUrl, [XmlArrayItem(IsNullable = false)] out _sFPUrl[] vUrls)
	{
		object[] array = Invoke("EnumerateFolder", new object[1] { strFolderUrl });
		vUrls = (_sFPUrl[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginEnumerateFolder(string strFolderUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("EnumerateFolder", new object[1] { strFolderUrl }, callback, asyncState);
	}

	public uint EndEnumerateFolder(IAsyncResult asyncResult, out _sFPUrl[] vUrls)
	{
		object[] array = EndInvoke(asyncResult);
		vUrls = (_sFPUrl[])array[1];
		return (uint)array[0];
	}

	public void EnumerateFolderAsync(string strFolderUrl)
	{
		EnumerateFolderAsync(strFolderUrl, null);
	}

	public void EnumerateFolderAsync(string strFolderUrl, object userState)
	{
		if (EnumerateFolderOperationCompleted == null)
		{
			EnumerateFolderOperationCompleted = OnEnumerateFolderOperationCompleted;
		}
		InvokeAsync("EnumerateFolder", new object[1] { strFolderUrl }, EnumerateFolderOperationCompleted, userState);
	}

	private void OnEnumerateFolderOperationCompleted(object arg)
	{
		if (this.EnumerateFolderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.EnumerateFolderCompleted(this, new EnumerateFolderCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetAttachments", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetAttachments(string strListName, string strItemId, out string[] vAttachments)
	{
		object[] array = Invoke("GetAttachments", new object[2] { strListName, strItemId });
		vAttachments = (string[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetAttachments(string strListName, string strItemId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAttachments", new object[2] { strListName, strItemId }, callback, asyncState);
	}

	public uint EndGetAttachments(IAsyncResult asyncResult, out string[] vAttachments)
	{
		object[] array = EndInvoke(asyncResult);
		vAttachments = (string[])array[1];
		return (uint)array[0];
	}

	public void GetAttachmentsAsync(string strListName, string strItemId)
	{
		GetAttachmentsAsync(strListName, strItemId, null);
	}

	public void GetAttachmentsAsync(string strListName, string strItemId, object userState)
	{
		if (GetAttachmentsOperationCompleted == null)
		{
			GetAttachmentsOperationCompleted = OnGetAttachmentsOperationCompleted;
		}
		InvokeAsync("GetAttachments", new object[2] { strListName, strItemId }, GetAttachmentsOperationCompleted, userState);
	}

	private void OnGetAttachmentsOperationCompleted(object arg)
	{
		if (this.GetAttachmentsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetAttachmentsCompleted(this, new GetAttachmentsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetURLSegments", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool GetURLSegments(string strURL, out string strWebID, out string strBucketID, out string strListID, out string strItemID)
	{
		object[] array = Invoke("GetURLSegments", new object[1] { strURL });
		strWebID = (string)array[1];
		strBucketID = (string)array[2];
		strListID = (string)array[3];
		strItemID = (string)array[4];
		return (bool)array[0];
	}

	public IAsyncResult BeginGetURLSegments(string strURL, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetURLSegments", new object[1] { strURL }, callback, asyncState);
	}

	public bool EndGetURLSegments(IAsyncResult asyncResult, out string strWebID, out string strBucketID, out string strListID, out string strItemID)
	{
		object[] array = EndInvoke(asyncResult);
		strWebID = (string)array[1];
		strBucketID = (string)array[2];
		strListID = (string)array[3];
		strItemID = (string)array[4];
		return (bool)array[0];
	}

	public void GetURLSegmentsAsync(string strURL)
	{
		GetURLSegmentsAsync(strURL, null);
	}

	public void GetURLSegmentsAsync(string strURL, object userState)
	{
		if (GetURLSegmentsOperationCompleted == null)
		{
			GetURLSegmentsOperationCompleted = OnGetURLSegmentsOperationCompleted;
		}
		InvokeAsync("GetURLSegments", new object[1] { strURL }, GetURLSegmentsOperationCompleted, userState);
	}

	private void OnGetURLSegmentsOperationCompleted(object arg)
	{
		if (this.GetURLSegmentsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetURLSegmentsCompleted(this, new GetURLSegmentsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetListCollection([XmlArrayItem(IsNullable = false)] out _sList[] vLists)
	{
		object[] array = Invoke("GetListCollection", new object[0]);
		vLists = (_sList[])array[1];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetListCollection(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListCollection", new object[0], callback, asyncState);
	}

	public uint EndGetListCollection(IAsyncResult asyncResult, out _sList[] vLists)
	{
		object[] array = EndInvoke(asyncResult);
		vLists = (_sList[])array[1];
		return (uint)array[0];
	}

	public void GetListCollectionAsync()
	{
		GetListCollectionAsync(null);
	}

	public void GetListCollectionAsync(object userState)
	{
		if (GetListCollectionOperationCompleted == null)
		{
			GetListCollectionOperationCompleted = OnGetListCollectionOperationCompleted;
		}
		InvokeAsync("GetListCollection", new object[0], GetListCollectionOperationCompleted, userState);
	}

	private void OnGetListCollectionOperationCompleted(object arg)
	{
		if (this.GetListCollectionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetListCollectionCompleted(this, new GetListCollectionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetContent", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetContent(ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, ref string lastItemIdOnPage)
	{
		object[] array = Invoke("GetContent", new object[7] { objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, lastItemIdOnPage });
		lastItemIdOnPage = (string)array[1];
		return (string)array[0];
	}

	public IAsyncResult BeginGetContent(ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, string lastItemIdOnPage, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetContent", new object[7] { objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, lastItemIdOnPage }, callback, asyncState);
	}

	public string EndGetContent(IAsyncResult asyncResult, out string lastItemIdOnPage)
	{
		object[] array = EndInvoke(asyncResult);
		lastItemIdOnPage = (string)array[1];
		return (string)array[0];
	}

	public void GetContentAsync(ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, string lastItemIdOnPage)
	{
		GetContentAsync(objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, lastItemIdOnPage, null);
	}

	public void GetContentAsync(ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, string lastItemIdOnPage, object userState)
	{
		if (GetContentOperationCompleted == null)
		{
			GetContentOperationCompleted = OnGetContentOperationCompleted;
		}
		InvokeAsync("GetContent", new object[7] { objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, lastItemIdOnPage }, GetContentOperationCompleted, userState);
	}

	private void OnGetContentOperationCompleted(object arg)
	{
		if (this.GetContentCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetContentCompleted(this, new GetContentCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetContentEx", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetContentEx(int version, string xmlInput)
	{
		object[] array = Invoke("GetContentEx", new object[2] { version, xmlInput });
		return (string)array[0];
	}

	public IAsyncResult BeginGetContentEx(int version, string xmlInput, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetContentEx", new object[2] { version, xmlInput }, callback, asyncState);
	}

	public string EndGetContentEx(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetContentExAsync(int version, string xmlInput)
	{
		GetContentExAsync(version, xmlInput, null);
	}

	public void GetContentExAsync(int version, string xmlInput, object userState)
	{
		if (GetContentExOperationCompleted == null)
		{
			GetContentExOperationCompleted = OnGetContentExOperationCompleted;
		}
		InvokeAsync("GetContentEx", new object[2] { version, xmlInput }, GetContentExOperationCompleted, userState);
	}

	private void OnGetContentExOperationCompleted(object arg)
	{
		if (this.GetContentExCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetContentExCompleted(this, new GetContentExCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetSiteUrl", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public uint GetSiteUrl(string Url, out string siteUrl, out string siteId)
	{
		object[] array = Invoke("GetSiteUrl", new object[1] { Url });
		siteUrl = (string)array[1];
		siteId = (string)array[2];
		return (uint)array[0];
	}

	public IAsyncResult BeginGetSiteUrl(string Url, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetSiteUrl", new object[1] { Url }, callback, asyncState);
	}

	public uint EndGetSiteUrl(IAsyncResult asyncResult, out string siteUrl, out string siteId)
	{
		object[] array = EndInvoke(asyncResult);
		siteUrl = (string)array[1];
		siteId = (string)array[2];
		return (uint)array[0];
	}

	public void GetSiteUrlAsync(string Url)
	{
		GetSiteUrlAsync(Url, null);
	}

	public void GetSiteUrlAsync(string Url, object userState)
	{
		if (GetSiteUrlOperationCompleted == null)
		{
			GetSiteUrlOperationCompleted = OnGetSiteUrlOperationCompleted;
		}
		InvokeAsync("GetSiteUrl", new object[1] { Url }, GetSiteUrlOperationCompleted, userState);
	}

	private void OnGetSiteUrlOperationCompleted(object arg)
	{
		if (this.GetSiteUrlCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetSiteUrlCompleted(this, new GetSiteUrlCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetChanges", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetChanges(ObjectType objectType, string contentDatabaseId, ref string LastChangeId, ref string CurrentChangeId, int Timeout, out bool moreChanges)
	{
		object[] array = Invoke("GetChanges", new object[5] { objectType, contentDatabaseId, LastChangeId, CurrentChangeId, Timeout });
		LastChangeId = (string)array[1];
		CurrentChangeId = (string)array[2];
		moreChanges = (bool)array[3];
		return (string)array[0];
	}

	public IAsyncResult BeginGetChanges(ObjectType objectType, string contentDatabaseId, string LastChangeId, string CurrentChangeId, int Timeout, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetChanges", new object[5] { objectType, contentDatabaseId, LastChangeId, CurrentChangeId, Timeout }, callback, asyncState);
	}

	public string EndGetChanges(IAsyncResult asyncResult, out string LastChangeId, out string CurrentChangeId, out bool moreChanges)
	{
		object[] array = EndInvoke(asyncResult);
		LastChangeId = (string)array[1];
		CurrentChangeId = (string)array[2];
		moreChanges = (bool)array[3];
		return (string)array[0];
	}

	public void GetChangesAsync(ObjectType objectType, string contentDatabaseId, string LastChangeId, string CurrentChangeId, int Timeout)
	{
		GetChangesAsync(objectType, contentDatabaseId, LastChangeId, CurrentChangeId, Timeout, null);
	}

	public void GetChangesAsync(ObjectType objectType, string contentDatabaseId, string LastChangeId, string CurrentChangeId, int Timeout, object userState)
	{
		if (GetChangesOperationCompleted == null)
		{
			GetChangesOperationCompleted = OnGetChangesOperationCompleted;
		}
		InvokeAsync("GetChanges", new object[5] { objectType, contentDatabaseId, LastChangeId, CurrentChangeId, Timeout }, GetChangesOperationCompleted, userState);
	}

	private void OnGetChangesOperationCompleted(object arg)
	{
		if (this.GetChangesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetChangesCompleted(this, new GetChangesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetChangesEx", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetChangesEx(int version, string xmlInput)
	{
		object[] array = Invoke("GetChangesEx", new object[2] { version, xmlInput });
		return (string)array[0];
	}

	public IAsyncResult BeginGetChangesEx(int version, string xmlInput, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetChangesEx", new object[2] { version, xmlInput }, callback, asyncState);
	}

	public string EndGetChangesEx(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetChangesExAsync(int version, string xmlInput)
	{
		GetChangesExAsync(version, xmlInput, null);
	}

	public void GetChangesExAsync(int version, string xmlInput, object userState)
	{
		if (GetChangesExOperationCompleted == null)
		{
			GetChangesExOperationCompleted = OnGetChangesExOperationCompleted;
		}
		InvokeAsync("GetChangesEx", new object[2] { version, xmlInput }, GetChangesExOperationCompleted, userState);
	}

	private void OnGetChangesExOperationCompleted(object arg)
	{
		if (this.GetChangesExCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetChangesExCompleted(this, new GetChangesExCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
