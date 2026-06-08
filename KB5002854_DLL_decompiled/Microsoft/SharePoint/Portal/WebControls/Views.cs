using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebServiceBinding(Name = "ViewsSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class Views : SoapHttpClientProtocol
{
	public Views()
	{
		base.Url = "http://localhost/_vti_bin/views.asmx";
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetView", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetView(string listName, string viewName)
	{
		object[] array = Invoke("GetView", new object[2] { listName, viewName });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetView(string listName, string viewName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetView", new object[2] { listName, viewName }, callback, asyncState);
	}

	public XmlNode EndGetView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetViewHtml", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetViewHtml(string listName, string viewName)
	{
		object[] array = Invoke("GetViewHtml", new object[2] { listName, viewName });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetViewHtml(string listName, string viewName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetViewHtml", new object[2] { listName, viewName }, callback, asyncState);
	}

	public XmlNode EndGetViewHtml(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/DeleteView", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void DeleteView(string listName, string viewName)
	{
		Invoke("DeleteView", new object[2] { listName, viewName });
	}

	public IAsyncResult BeginDeleteView(string listName, string viewName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeleteView", new object[2] { listName, viewName }, callback, asyncState);
	}

	public void EndDeleteView(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/AddView", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode AddView(string listName, string viewName, XmlNode viewFields, XmlNode query, XmlNode rowLimit, string type, bool makeViewDefault)
	{
		object[] array = Invoke("AddView", new object[7] { listName, viewName, viewFields, query, rowLimit, type, makeViewDefault });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginAddView(string listName, string viewName, XmlNode viewFields, XmlNode query, XmlNode rowLimit, string type, bool makeViewDefault, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("AddView", new object[7] { listName, viewName, viewFields, query, rowLimit, type, makeViewDefault }, callback, asyncState);
	}

	public XmlNode EndAddView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetViewCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetViewCollection(string listName)
	{
		object[] array = Invoke("GetViewCollection", new object[1] { listName });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginGetViewCollection(string listName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetViewCollection", new object[1] { listName }, callback, asyncState);
	}

	public XmlNode EndGetViewCollection(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/UpdateView", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode UpdateView(string listName, string viewName, XmlNode viewProperties, XmlNode query, XmlNode viewFields, XmlNode aggregations, XmlNode formats, XmlNode rowLimit)
	{
		object[] array = Invoke("UpdateView", new object[8] { listName, viewName, viewProperties, query, viewFields, aggregations, formats, rowLimit });
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginUpdateView(string listName, string viewName, XmlNode viewProperties, XmlNode query, XmlNode viewFields, XmlNode aggregations, XmlNode formats, XmlNode rowLimit, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateView", new object[8] { listName, viewName, viewProperties, query, viewFields, aggregations, formats, rowLimit }, callback, asyncState);
	}

	public XmlNode EndUpdateView(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/UpdateViewHtml", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode UpdateViewHtml(string listName, string viewName, XmlNode viewProperties, XmlNode toolbar, XmlNode viewHeader, XmlNode viewBody, XmlNode viewFooter, XmlNode viewEmpty, XmlNode rowLimitExceeded, XmlNode query, XmlNode viewFields, XmlNode aggregations, XmlNode formats, XmlNode rowLimit)
	{
		object[] array = Invoke("UpdateViewHtml", new object[14]
		{
			listName, viewName, viewProperties, toolbar, viewHeader, viewBody, viewFooter, viewEmpty, rowLimitExceeded, query,
			viewFields, aggregations, formats, rowLimit
		});
		return (XmlNode)array[0];
	}

	public IAsyncResult BeginUpdateViewHtml(string listName, string viewName, XmlNode viewProperties, XmlNode toolbar, XmlNode viewHeader, XmlNode viewBody, XmlNode viewFooter, XmlNode viewEmpty, XmlNode rowLimitExceeded, XmlNode query, XmlNode viewFields, XmlNode aggregations, XmlNode formats, XmlNode rowLimit, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("UpdateViewHtml", new object[14]
		{
			listName, viewName, viewProperties, toolbar, viewHeader, viewBody, viewFooter, viewEmpty, rowLimitExceeded, query,
			viewFields, aggregations, formats, rowLimit
		}, callback, asyncState);
	}

	public XmlNode EndUpdateViewHtml(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlNode)array[0];
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
