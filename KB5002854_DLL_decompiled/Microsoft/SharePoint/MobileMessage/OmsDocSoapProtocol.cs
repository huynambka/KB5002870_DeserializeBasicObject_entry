using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.MobileMessage;

[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
[WebServiceBinding(Name = "DocServiceSoap", Namespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS")]
internal class OmsDocSoapProtocol : SoapHttpClientProtocol
{
	private SendOrPostCallback GetServiceInfoOperationCompleted;

	private SendOrPostCallback GetUserInfoOperationCompleted;

	private SendOrPostCallback DeliverXmsOperationCompleted;

	private SendOrPostCallback DeliverXmsBatchOperationCompleted;

	public event GetServiceInfoCompletedEventHandler GetServiceInfoCompleted;

	public event GetUserInfoCompletedEventHandler GetUserInfoCompleted;

	public event DeliverXmsCompletedEventHandler DeliverXmsCompleted;

	public event DeliverXmsBatchCompletedEventHandler DeliverXmsBatchCompleted;

	[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/GetServiceInfo", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetServiceInfo()
	{
		object[] array = Invoke("GetServiceInfo", new object[0]);
		return (string)array[0];
	}

	public IAsyncResult BeginGetServiceInfo(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetServiceInfo", new object[0], callback, asyncState);
	}

	public string EndGetServiceInfo(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetServiceInfoAsync()
	{
		GetServiceInfoAsync(null);
	}

	public void GetServiceInfoAsync(object userState)
	{
		if (GetServiceInfoOperationCompleted == null)
		{
			GetServiceInfoOperationCompleted = OnGetServiceInfoOperationCompleted;
		}
		InvokeAsync("GetServiceInfo", new object[0], GetServiceInfoOperationCompleted, userState);
	}

	private void OnGetServiceInfoOperationCompleted(object arg)
	{
		if (this.GetServiceInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetServiceInfoCompleted(this, new GetServiceInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/GetUserInfo", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetUserInfo(string xmsUser)
	{
		object[] array = Invoke("GetUserInfo", new object[1] { xmsUser });
		return (string)array[0];
	}

	public IAsyncResult BeginGetUserInfo(string xmsUser, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetUserInfo", new object[1] { xmsUser }, callback, asyncState);
	}

	public string EndGetUserInfo(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void GetUserInfoAsync(string xmsUser)
	{
		GetUserInfoAsync(xmsUser, null);
	}

	public void GetUserInfoAsync(string xmsUser, object userState)
	{
		if (GetUserInfoOperationCompleted == null)
		{
			GetUserInfoOperationCompleted = OnGetUserInfoOperationCompleted;
		}
		InvokeAsync("GetUserInfo", new object[1] { xmsUser }, GetUserInfoOperationCompleted, userState);
	}

	private void OnGetUserInfoOperationCompleted(object arg)
	{
		if (this.GetUserInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.GetUserInfoCompleted(this, new GetUserInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXms", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string DeliverXms(string xmsData)
	{
		object[] array = Invoke("DeliverXms", new object[1] { xmsData });
		return (string)array[0];
	}

	public IAsyncResult BeginDeliverXms(string xmsData, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeliverXms", new object[1] { xmsData }, callback, asyncState);
	}

	public string EndDeliverXms(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void DeliverXmsAsync(string xmsData)
	{
		DeliverXmsAsync(xmsData, null);
	}

	public void DeliverXmsAsync(string xmsData, object userState)
	{
		if (DeliverXmsOperationCompleted == null)
		{
			DeliverXmsOperationCompleted = OnDeliverXmsOperationCompleted;
		}
		InvokeAsync("DeliverXms", new object[1] { xmsData }, DeliverXmsOperationCompleted, userState);
	}

	private void OnDeliverXmsOperationCompleted(object arg)
	{
		if (this.DeliverXmsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.DeliverXmsCompleted(this, new DeliverXmsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXmsBatch", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string DeliverXmsBatch(string packageXml)
	{
		object[] array = Invoke("DeliverXmsBatch", new object[1] { packageXml });
		return (string)array[0];
	}

	public IAsyncResult BeginDeliverXmsBatch(string packageXml, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DeliverXmsBatch", new object[1] { packageXml }, callback, asyncState);
	}

	public string EndDeliverXmsBatch(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	public void DeliverXmsBatchAsync(string packageXml)
	{
		DeliverXmsBatchAsync(packageXml, null);
	}

	public void DeliverXmsBatchAsync(string packageXml, object userState)
	{
		if (DeliverXmsBatchOperationCompleted == null)
		{
			DeliverXmsBatchOperationCompleted = OnDeliverXmsBatchOperationCompleted;
		}
		InvokeAsync("DeliverXmsBatch", new object[1] { packageXml }, DeliverXmsBatchOperationCompleted, userState);
	}

	private void OnDeliverXmsBatchOperationCompleted(object arg)
	{
		if (this.DeliverXmsBatchCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			this.DeliverXmsBatchCompleted(this, new DeliverXmsBatchCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
