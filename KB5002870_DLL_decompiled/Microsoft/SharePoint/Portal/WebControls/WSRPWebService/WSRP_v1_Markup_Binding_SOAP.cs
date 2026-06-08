using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[DebuggerStepThrough]
[DesignerCategory("code")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebServiceBinding(Name = "WSRP_v1_Markup_Binding_SOAP", Namespace = "urn:oasis:names:tc:wsrp:v1:bind")]
public class WSRP_v1_Markup_Binding_SOAP : SoapHttpClientProtocol
{
	private SendOrPostCallback getMarkupOperationCompleted;

	private SendOrPostCallback performBlockingInteractionOperationCompleted;

	private SendOrPostCallback releaseSessionsOperationCompleted;

	private SendOrPostCallback initCookieOperationCompleted;

	public event getMarkupCompletedEventHandler getMarkupCompleted;

	public event performBlockingInteractionCompletedEventHandler performBlockingInteractionCompleted;

	public event releaseSessionsCompletedEventHandler releaseSessionsCompleted;

	public event initCookieCompletedEventHandler initCookieCompleted;

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:getMarkup", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("getMarkupResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public MarkupResponse getMarkup([XmlElement("getMarkup", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] getMarkup getMarkup1)
	{
		object[] array = Invoke("getMarkup", new object[1] { getMarkup1 });
		return (MarkupResponse)array[0];
	}

	public IAsyncResult BegingetMarkup(getMarkup getMarkup1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("getMarkup", new object[1] { getMarkup1 }, callback, asyncState);
	}

	public MarkupResponse EndgetMarkup(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (MarkupResponse)array[0];
	}

	public void getMarkupAsync(getMarkup getMarkup1)
	{
		getMarkupAsync(getMarkup1, null);
	}

	public void getMarkupAsync(getMarkup getMarkup1, object userState)
	{
		if (getMarkupOperationCompleted == null)
		{
			getMarkupOperationCompleted = OngetMarkupOperationCompleted;
		}
		InvokeAsync("getMarkup", new object[1] { getMarkup1 }, getMarkupOperationCompleted, userState);
	}

	private void OngetMarkupOperationCompleted(object arg)
	{
		if (this.getMarkupCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.getMarkupCompleted(this, new getMarkupCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:performBlockingInteraction", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("performBlockingInteractionResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public BlockingInteractionResponse performBlockingInteraction([XmlElement("performBlockingInteraction", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] performBlockingInteraction performBlockingInteraction1)
	{
		object[] array = Invoke("performBlockingInteraction", new object[1] { performBlockingInteraction1 });
		return (BlockingInteractionResponse)array[0];
	}

	public IAsyncResult BeginperformBlockingInteraction(performBlockingInteraction performBlockingInteraction1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("performBlockingInteraction", new object[1] { performBlockingInteraction1 }, callback, asyncState);
	}

	public BlockingInteractionResponse EndperformBlockingInteraction(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (BlockingInteractionResponse)array[0];
	}

	public void performBlockingInteractionAsync(performBlockingInteraction performBlockingInteraction1)
	{
		performBlockingInteractionAsync(performBlockingInteraction1, null);
	}

	public void performBlockingInteractionAsync(performBlockingInteraction performBlockingInteraction1, object userState)
	{
		if (performBlockingInteractionOperationCompleted == null)
		{
			performBlockingInteractionOperationCompleted = OnperformBlockingInteractionOperationCompleted;
		}
		InvokeAsync("performBlockingInteraction", new object[1] { performBlockingInteraction1 }, performBlockingInteractionOperationCompleted, userState);
	}

	private void OnperformBlockingInteractionOperationCompleted(object arg)
	{
		if (this.performBlockingInteractionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.performBlockingInteractionCompleted(this, new performBlockingInteractionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:releaseSessions", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlArray("releaseSessionsResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	[return: XmlArrayItem("extensions", IsNullable = false)]
	public XmlElement[] releaseSessions([XmlElement("releaseSessions", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] releaseSessions releaseSessions1)
	{
		object[] array = Invoke("releaseSessions", new object[1] { releaseSessions1 });
		return (XmlElement[])array[0];
	}

	public IAsyncResult BeginreleaseSessions(releaseSessions releaseSessions1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("releaseSessions", new object[1] { releaseSessions1 }, callback, asyncState);
	}

	public XmlElement[] EndreleaseSessions(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlElement[])array[0];
	}

	public void releaseSessionsAsync(releaseSessions releaseSessions1)
	{
		releaseSessionsAsync(releaseSessions1, null);
	}

	public void releaseSessionsAsync(releaseSessions releaseSessions1, object userState)
	{
		if (releaseSessionsOperationCompleted == null)
		{
			releaseSessionsOperationCompleted = OnreleaseSessionsOperationCompleted;
		}
		InvokeAsync("releaseSessions", new object[1] { releaseSessions1 }, releaseSessionsOperationCompleted, userState);
	}

	private void OnreleaseSessionsOperationCompleted(object arg)
	{
		if (this.releaseSessionsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.releaseSessionsCompleted(this, new releaseSessionsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:initCookie", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlArray("initCookieResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	[return: XmlArrayItem("extensions", IsNullable = false)]
	public XmlElement[] initCookie([XmlElement("initCookie", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] initCookie initCookie1)
	{
		object[] array = Invoke("initCookie", new object[1] { initCookie1 });
		return (XmlElement[])array[0];
	}

	public IAsyncResult BegininitCookie(initCookie initCookie1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("initCookie", new object[1] { initCookie1 }, callback, asyncState);
	}

	public XmlElement[] EndinitCookie(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (XmlElement[])array[0];
	}

	public void initCookieAsync(initCookie initCookie1)
	{
		initCookieAsync(initCookie1, null);
	}

	public void initCookieAsync(initCookie initCookie1, object userState)
	{
		if (initCookieOperationCompleted == null)
		{
			initCookieOperationCompleted = OninitCookieOperationCompleted;
		}
		InvokeAsync("initCookie", new object[1] { initCookie1 }, initCookieOperationCompleted, userState);
	}

	private void OninitCookieOperationCompleted(object arg)
	{
		if (this.initCookieCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.initCookieCompleted(this, new initCookieCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
