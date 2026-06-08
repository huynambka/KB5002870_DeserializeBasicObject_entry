using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[DebuggerStepThrough]
[DesignerCategory("code")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebServiceBinding(Name = "WSRP_v1_PortletManagement_Binding_SOAP", Namespace = "urn:oasis:names:tc:wsrp:v1:bind")]
public class WSRP_v1_PortletManagement_Binding_SOAP : SoapHttpClientProtocol
{
	private SendOrPostCallback getPortletDescriptionOperationCompleted;

	private SendOrPostCallback clonePortletOperationCompleted;

	private SendOrPostCallback destroyPortletsOperationCompleted;

	private SendOrPostCallback setPortletPropertiesOperationCompleted;

	private SendOrPostCallback getPortletPropertiesOperationCompleted;

	private SendOrPostCallback getPortletPropertyDescriptionOperationCompleted;

	public event getPortletDescriptionCompletedEventHandler getPortletDescriptionCompleted;

	public event clonePortletCompletedEventHandler clonePortletCompleted;

	public event destroyPortletsCompletedEventHandler destroyPortletsCompleted;

	public event setPortletPropertiesCompletedEventHandler setPortletPropertiesCompleted;

	public event getPortletPropertiesCompletedEventHandler getPortletPropertiesCompleted;

	public event getPortletPropertyDescriptionCompletedEventHandler getPortletPropertyDescriptionCompleted;

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:getPortletDescription", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("getPortletDescriptionResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public PortletDescriptionResponse getPortletDescription([XmlElement("getPortletDescription", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] getPortletDescription getPortletDescription1)
	{
		object[] array = Invoke("getPortletDescription", new object[1] { getPortletDescription1 });
		return (PortletDescriptionResponse)array[0];
	}

	public IAsyncResult BegingetPortletDescription(getPortletDescription getPortletDescription1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("getPortletDescription", new object[1] { getPortletDescription1 }, callback, asyncState);
	}

	public PortletDescriptionResponse EndgetPortletDescription(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PortletDescriptionResponse)array[0];
	}

	public void getPortletDescriptionAsync(getPortletDescription getPortletDescription1)
	{
		getPortletDescriptionAsync(getPortletDescription1, null);
	}

	public void getPortletDescriptionAsync(getPortletDescription getPortletDescription1, object userState)
	{
		if (getPortletDescriptionOperationCompleted == null)
		{
			getPortletDescriptionOperationCompleted = OngetPortletDescriptionOperationCompleted;
		}
		InvokeAsync("getPortletDescription", new object[1] { getPortletDescription1 }, getPortletDescriptionOperationCompleted, userState);
	}

	private void OngetPortletDescriptionOperationCompleted(object arg)
	{
		if (this.getPortletDescriptionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.getPortletDescriptionCompleted(this, new getPortletDescriptionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:clonePortlet", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("clonePortletResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public PortletContext clonePortlet([XmlElement("clonePortlet", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] clonePortlet clonePortlet1)
	{
		object[] array = Invoke("clonePortlet", new object[1] { clonePortlet1 });
		return (PortletContext)array[0];
	}

	public IAsyncResult BeginclonePortlet(clonePortlet clonePortlet1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("clonePortlet", new object[1] { clonePortlet1 }, callback, asyncState);
	}

	public PortletContext EndclonePortlet(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PortletContext)array[0];
	}

	public void clonePortletAsync(clonePortlet clonePortlet1)
	{
		clonePortletAsync(clonePortlet1, null);
	}

	public void clonePortletAsync(clonePortlet clonePortlet1, object userState)
	{
		if (clonePortletOperationCompleted == null)
		{
			clonePortletOperationCompleted = OnclonePortletOperationCompleted;
		}
		InvokeAsync("clonePortlet", new object[1] { clonePortlet1 }, clonePortletOperationCompleted, userState);
	}

	private void OnclonePortletOperationCompleted(object arg)
	{
		if (this.clonePortletCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.clonePortletCompleted(this, new clonePortletCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:destroyPortlets", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("destroyPortletsResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public DestroyPortletsResponse destroyPortlets([XmlElement("destroyPortlets", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] destroyPortlets destroyPortlets1)
	{
		object[] array = Invoke("destroyPortlets", new object[1] { destroyPortlets1 });
		return (DestroyPortletsResponse)array[0];
	}

	public IAsyncResult BegindestroyPortlets(destroyPortlets destroyPortlets1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("destroyPortlets", new object[1] { destroyPortlets1 }, callback, asyncState);
	}

	public DestroyPortletsResponse EnddestroyPortlets(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (DestroyPortletsResponse)array[0];
	}

	public void destroyPortletsAsync(destroyPortlets destroyPortlets1)
	{
		destroyPortletsAsync(destroyPortlets1, null);
	}

	public void destroyPortletsAsync(destroyPortlets destroyPortlets1, object userState)
	{
		if (destroyPortletsOperationCompleted == null)
		{
			destroyPortletsOperationCompleted = OndestroyPortletsOperationCompleted;
		}
		InvokeAsync("destroyPortlets", new object[1] { destroyPortlets1 }, destroyPortletsOperationCompleted, userState);
	}

	private void OndestroyPortletsOperationCompleted(object arg)
	{
		if (this.destroyPortletsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.destroyPortletsCompleted(this, new destroyPortletsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:setPortletProperties", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("setPortletPropertiesResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public PortletContext setPortletProperties([XmlElement("setPortletProperties", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] setPortletProperties setPortletProperties1)
	{
		object[] array = Invoke("setPortletProperties", new object[1] { setPortletProperties1 });
		return (PortletContext)array[0];
	}

	public IAsyncResult BeginsetPortletProperties(setPortletProperties setPortletProperties1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("setPortletProperties", new object[1] { setPortletProperties1 }, callback, asyncState);
	}

	public PortletContext EndsetPortletProperties(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PortletContext)array[0];
	}

	public void setPortletPropertiesAsync(setPortletProperties setPortletProperties1)
	{
		setPortletPropertiesAsync(setPortletProperties1, null);
	}

	public void setPortletPropertiesAsync(setPortletProperties setPortletProperties1, object userState)
	{
		if (setPortletPropertiesOperationCompleted == null)
		{
			setPortletPropertiesOperationCompleted = OnsetPortletPropertiesOperationCompleted;
		}
		InvokeAsync("setPortletProperties", new object[1] { setPortletProperties1 }, setPortletPropertiesOperationCompleted, userState);
	}

	private void OnsetPortletPropertiesOperationCompleted(object arg)
	{
		if (this.setPortletPropertiesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.setPortletPropertiesCompleted(this, new setPortletPropertiesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:getPortletProperties", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("getPortletPropertiesResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public PropertyList getPortletProperties([XmlElement("getPortletProperties", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] getPortletProperties getPortletProperties1)
	{
		object[] array = Invoke("getPortletProperties", new object[1] { getPortletProperties1 });
		return (PropertyList)array[0];
	}

	public IAsyncResult BegingetPortletProperties(getPortletProperties getPortletProperties1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("getPortletProperties", new object[1] { getPortletProperties1 }, callback, asyncState);
	}

	public PropertyList EndgetPortletProperties(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PropertyList)array[0];
	}

	public void getPortletPropertiesAsync(getPortletProperties getPortletProperties1)
	{
		getPortletPropertiesAsync(getPortletProperties1, null);
	}

	public void getPortletPropertiesAsync(getPortletProperties getPortletProperties1, object userState)
	{
		if (getPortletPropertiesOperationCompleted == null)
		{
			getPortletPropertiesOperationCompleted = OngetPortletPropertiesOperationCompleted;
		}
		InvokeAsync("getPortletProperties", new object[1] { getPortletProperties1 }, getPortletPropertiesOperationCompleted, userState);
	}

	private void OngetPortletPropertiesOperationCompleted(object arg)
	{
		if (this.getPortletPropertiesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.getPortletPropertiesCompleted(this, new getPortletPropertiesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:getPortletPropertyDescription", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("getPortletPropertyDescriptionResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public PortletPropertyDescriptionResponse getPortletPropertyDescription([XmlElement("getPortletPropertyDescription", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] getPortletPropertyDescription getPortletPropertyDescription1)
	{
		object[] array = Invoke("getPortletPropertyDescription", new object[1] { getPortletPropertyDescription1 });
		return (PortletPropertyDescriptionResponse)array[0];
	}

	public IAsyncResult BegingetPortletPropertyDescription(getPortletPropertyDescription getPortletPropertyDescription1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("getPortletPropertyDescription", new object[1] { getPortletPropertyDescription1 }, callback, asyncState);
	}

	public PortletPropertyDescriptionResponse EndgetPortletPropertyDescription(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (PortletPropertyDescriptionResponse)array[0];
	}

	public void getPortletPropertyDescriptionAsync(getPortletPropertyDescription getPortletPropertyDescription1)
	{
		getPortletPropertyDescriptionAsync(getPortletPropertyDescription1, null);
	}

	public void getPortletPropertyDescriptionAsync(getPortletPropertyDescription getPortletPropertyDescription1, object userState)
	{
		if (getPortletPropertyDescriptionOperationCompleted == null)
		{
			getPortletPropertyDescriptionOperationCompleted = OngetPortletPropertyDescriptionOperationCompleted;
		}
		InvokeAsync("getPortletPropertyDescription", new object[1] { getPortletPropertyDescription1 }, getPortletPropertyDescriptionOperationCompleted, userState);
	}

	private void OngetPortletPropertyDescriptionOperationCompleted(object arg)
	{
		if (this.getPortletPropertyDescriptionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.getPortletPropertyDescriptionCompleted(this, new getPortletPropertyDescriptionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
