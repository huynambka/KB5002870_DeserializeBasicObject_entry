using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace PsPlt.SharePointList;

[DebuggerStepThrough]
[DesignerCategory("code")]
[WebServiceBinding(Name = "ListsSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
internal class Lists : SoapHttpClientProtocol
{
	public Lists()
	{
		base.Url = "http://localhost:81/_vti_bin/Lists.asmx";
	}

	public Lists(string sUrl)
	{
		base.Url = sUrl;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetListCollection()
	{
		object[] array = Invoke("GetListCollection", new object[0]);
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetListCollection(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListCollection", new object[0], callback, asyncState);
	}

	public XmlNode EndGetListCollection(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DeleteList", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteList(string listName)
	{
		Invoke("DeleteList", new object[1] { listName });
	}

	public IAsyncResult BeginDeleteList(string listName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteList", new object[1] { listName }, callback, asyncState);
	}

	public void EndDeleteList(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/UpdateList", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode UpdateList(string listName, XmlNode listProperties, XmlNode newFields, XmlNode updateFields, XmlNode deleteFields, string listVersion)
	{
		object[] array = Invoke("UpdateList", new object[6] { listName, listProperties, newFields, updateFields, deleteFields, listVersion });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginUpdateList(string listName, XmlNode listProperties, XmlNode newFields, XmlNode updateFields, XmlNode deleteFields, string listVersion, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateList", new object[6] { listName, listProperties, newFields, updateFields, deleteFields, listVersion }, callback, asyncState);
	}

	public XmlNode EndUpdateList(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/AddList", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode AddList(string listName, string description, int templateID)
	{
		object[] array = Invoke("AddList", new object[3] { listName, description, templateID });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginAddList(string listName, string description, int templateID, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("AddList", new object[3] { listName, description, templateID }, callback, asyncState);
	}

	public XmlNode EndAddList(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListAndView", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetListAndView(string listName, string viewName)
	{
		object[] array = Invoke("GetListAndView", new object[2] { listName, viewName });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetListAndView(string listName, string viewName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListAndView", new object[2] { listName, viewName }, callback, asyncState);
	}

	public XmlNode EndGetListAndView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetList", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetList(string listName)
	{
		object[] array = Invoke("GetList", new object[1] { listName });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetList(string listName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetList", new object[1] { listName }, callback, asyncState);
	}

	public XmlNode EndGetList(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DeleteAttachment", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteAttachment(string listName, string listItemID, string url)
	{
		Invoke("DeleteAttachment", new object[3] { listName, listItemID, url });
	}

	public IAsyncResult BeginDeleteAttachment(string listName, string listItemID, string url, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteAttachment", new object[3] { listName, listItemID, url }, callback, asyncState);
	}

	public void EndDeleteAttachment(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetAttachmentCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetAttachmentCollection(string listName, string listItemID)
	{
		object[] array = Invoke("GetAttachmentCollection", new object[2] { listName, listItemID });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetAttachmentCollection(string listName, string listItemID, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAttachmentCollection", new object[2] { listName, listItemID }, callback, asyncState);
	}

	public XmlNode EndGetAttachmentCollection(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/AddAttachment", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string AddAttachment(string listName, string listItemID, string fileName, [XmlElement(DataType = "base64Binary")] byte[] attachment)
	{
		object[] array = Invoke("AddAttachment", new object[4] { listName, listItemID, fileName, attachment });
		return (string)array[0];
	}

	public IAsyncResult BeginAddAttachment(string listName, string listItemID, string fileName, byte[] attachment, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("AddAttachment", new object[4] { listName, listItemID, fileName, attachment }, callback, asyncState);
	}

	public string EndAddAttachment(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/UpdateListItems", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode UpdateListItems(string listName, XmlNode updates)
	{
		object[] array = Invoke("UpdateListItems", new object[2] { listName, updates });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginUpdateListItems(string listName, XmlNode updates, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateListItems", new object[2] { listName, updates }, callback, asyncState);
	}

	public XmlNode EndUpdateListItems(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListItemChanges", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetListItemChanges(string listName, XmlNode viewFields, string since, XmlNode contains)
	{
		object[] array = Invoke("GetListItemChanges", new object[4] { listName, viewFields, since, contains });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetListItemChanges(string listName, XmlNode viewFields, string since, XmlNode contains, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListItemChanges", new object[4] { listName, viewFields, since, contains }, callback, asyncState);
	}

	public XmlNode EndGetListItemChanges(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListItems", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetListItems(string listName, string viewName, XmlNode query, XmlNode viewFields, string rowLimit, XmlNode queryOptions)
	{
		object[] array = Invoke("GetListItems", new object[6] { listName, viewName, query, viewFields, rowLimit, queryOptions });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetListItems(string listName, string viewName, XmlNode query, XmlNode viewFields, string rowLimit, XmlNode queryOptions, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListItems", new object[6] { listName, viewName, query, viewFields, rowLimit, queryOptions }, callback, asyncState);
	}

	public XmlNode EndGetListItems(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}
}
