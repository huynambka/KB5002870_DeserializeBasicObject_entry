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
[WebServiceBinding(Name = "WSRP_v1_ServiceDescription_Binding_SOAP", Namespace = "urn:oasis:names:tc:wsrp:v1:bind")]
public class WSRP_v1_ServiceDescription_Binding_SOAP : SoapHttpClientProtocol
{
	private SendOrPostCallback getServiceDescriptionOperationCompleted;

	public event getServiceDescriptionCompletedEventHandler getServiceDescriptionCompleted;

	[SoapDocumentMethod("urn:oasis:names:tc:wsrp:v1:getServiceDescription", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("getServiceDescriptionResponse", Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
	public ServiceDescription getServiceDescription([XmlElement("getServiceDescription", Namespace = "urn:oasis:names:tc:wsrp:v1:types")] getServiceDescription getServiceDescription1)
	{
		object[] array = Invoke("getServiceDescription", new object[1] { getServiceDescription1 });
		return (ServiceDescription)array[0];
	}

	public IAsyncResult BegingetServiceDescription(getServiceDescription getServiceDescription1, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("getServiceDescription", new object[1] { getServiceDescription1 }, callback, asyncState);
	}

	public ServiceDescription EndgetServiceDescription(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (ServiceDescription)array[0];
	}

	public void getServiceDescriptionAsync(getServiceDescription getServiceDescription1)
	{
		getServiceDescriptionAsync(getServiceDescription1, null);
	}

	public void getServiceDescriptionAsync(getServiceDescription getServiceDescription1, object userState)
	{
		if (getServiceDescriptionOperationCompleted == null)
		{
			getServiceDescriptionOperationCompleted = OngetServiceDescriptionOperationCompleted;
		}
		InvokeAsync("getServiceDescription", new object[1] { getServiceDescription1 }, getServiceDescriptionOperationCompleted, userState);
	}

	private void OngetServiceDescriptionOperationCompleted(object arg)
	{
		if (this.getServiceDescriptionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.getServiceDescriptionCompleted(this, new getServiceDescriptionCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
