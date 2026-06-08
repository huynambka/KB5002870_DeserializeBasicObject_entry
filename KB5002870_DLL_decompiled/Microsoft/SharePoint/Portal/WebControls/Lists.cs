using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebServiceBinding(Name = "ListsSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class Lists : SoapHttpClientProtocol
{
	public Lists()
	{
		base.Url = "http://localhost/_vti_bin/Lists.asmx";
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

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListItemChangesSinceToken", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetListItemChangesSinceToken(string listName, XmlNode viewFields, string changeToken, XmlNode contains)
	{
		object[] array = Invoke("GetListItemChangesSinceToken", new object[4] { listName, viewFields, changeToken, contains });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetListItemChangesSinceToken(string listName, XmlNode viewFields, string changeToken, XmlNode contains, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListItemChangesSinceToken", new object[4] { listName, viewFields, changeToken, contains }, callback, asyncState);
	}

	public XmlNode EndGetListItemChangesSinceToken(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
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

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/CheckOutFile", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool CheckOutFile(string pageUrl, string checkoutToLocal, string lastmodified)
	{
		object[] array = Invoke("CheckOutFile", new object[3] { pageUrl, checkoutToLocal, lastmodified });
		return (bool)array[0];
	}

	public IAsyncResult BeginCheckOutFile(string pageUrl, string checkoutToLocal, string lastmodified, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CheckOutFile", new object[3] { pageUrl, checkoutToLocal, lastmodified }, callback, asyncState);
	}

	public bool EndCheckOutFile(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (bool)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/UndoCheckOut", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool UndoCheckOut(string pageUrl)
	{
		object[] array = Invoke("UndoCheckOut", new object[1] { pageUrl });
		return (bool)array[0];
	}

	public IAsyncResult BeginUndoCheckOut(string pageUrl, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UndoCheckOut", new object[1] { pageUrl }, callback, asyncState);
	}

	public bool EndUndoCheckOut(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (bool)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/CheckInFile", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool CheckInFile(string pageUrl, string comment, string CheckinType)
	{
		object[] array = Invoke("CheckInFile", new object[3] { pageUrl, comment, CheckinType });
		return (bool)array[0];
	}

	public IAsyncResult BeginCheckInFile(string pageUrl, string comment, string CheckinType, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CheckInFile", new object[3] { pageUrl, comment, CheckinType }, callback, asyncState);
	}

	public bool EndCheckInFile(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (bool)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListContentTypes", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetListContentTypes(string listName, string contentTypeId)
	{
		object[] array = Invoke("GetListContentTypes", new object[2] { listName, contentTypeId });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetListContentTypes(string listName, string contentTypeId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListContentTypes", new object[2] { listName, contentTypeId }, callback, asyncState);
	}

	public XmlNode EndGetListContentTypes(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetListContentType", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetListContentType(string listName, string contentTypeId)
	{
		object[] array = Invoke("GetListContentType", new object[2] { listName, contentTypeId });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetListContentType(string listName, string contentTypeId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetListContentType", new object[2] { listName, contentTypeId }, callback, asyncState);
	}

	public XmlNode EndGetListContentType(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/CreateContentType", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string CreateContentType(string listName, string displayName, string parentType, XmlNode Fields, XmlNode contentTypeProperties)
	{
		object[] array = Invoke("CreateContentType", new object[5] { listName, displayName, parentType, Fields, contentTypeProperties });
		return (string)array[0];
	}

	public IAsyncResult BeginCreateContentType(string listName, string displayName, string parentType, XmlNode Fields, XmlNode contentTypeProperties, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("CreateContentType", new object[5] { listName, displayName, parentType, Fields, contentTypeProperties }, callback, asyncState);
	}

	public string EndCreateContentType(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/UpdateContentType", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode UpdateContentType(string listname, string contentTypeID, XmlNode contentTypeProperties, XmlNode newFields, XmlNode updateFields, XmlNode deleteFields)
	{
		object[] array = Invoke("UpdateContentType", new object[6] { listname, contentTypeID, contentTypeProperties, newFields, updateFields, deleteFields });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginUpdateContentType(string listname, string contentTypeID, XmlNode contentTypeProperties, XmlNode newFields, XmlNode updateFields, XmlNode deleteFields, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateContentType", new object[6] { listname, contentTypeID, contentTypeProperties, newFields, updateFields, deleteFields }, callback, asyncState);
	}

	public XmlNode EndUpdateContentType(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DeleteContentType", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode DeleteContentType(string listname, string contentTypeID)
	{
		object[] array = Invoke("DeleteContentType", new object[2] { listname, contentTypeID });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginDeleteContentType(string listname, string contentTypeID, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteContentType", new object[2] { listname, contentTypeID }, callback, asyncState);
	}

	public XmlNode EndDeleteContentType(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/UpdateContentTypeXmlDocument", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode UpdateContentTypeXmlDocument(string listName, string contentTypeId, XmlNode newDocument)
	{
		object[] array = Invoke("UpdateContentTypeXmlDocument", new object[3] { listName, contentTypeId, newDocument });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginUpdateContentTypeXmlDocument(string listName, string contentTypeId, XmlNode newDocument, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateContentTypeXmlDocument", new object[3] { listName, contentTypeId, newDocument }, callback, asyncState);
	}

	public XmlNode EndUpdateContentTypeXmlDocument(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DeleteContentTypeXmlDocument", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode DeleteContentTypeXmlDocument(string listName, string contentTypeId, string documentUri)
	{
		object[] array = Invoke("DeleteContentTypeXmlDocument", new object[3] { listName, contentTypeId, documentUri });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginDeleteContentTypeXmlDocument(string listName, string contentTypeId, string documentUri, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteContentTypeXmlDocument", new object[3] { listName, contentTypeId, documentUri }, callback, asyncState);
	}

	public XmlNode EndDeleteContentTypeXmlDocument(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/ApplyContentTypeToList", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode ApplyContentTypeTemplateToList(string webUrl, string contentTypeID, string listName)
	{
		object[] array = Invoke("ApplyContentTypeToList", new object[3] { webUrl, contentTypeID, listName });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginApplyContentTypeTemplateToList(string webUrl, string contentTypeID, string listName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("ApplyContentTypeToList", new object[3] { webUrl, contentTypeID, listName }, callback, asyncState);
	}

	public XmlNode EndApplyContentTypeTemplateToList(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
