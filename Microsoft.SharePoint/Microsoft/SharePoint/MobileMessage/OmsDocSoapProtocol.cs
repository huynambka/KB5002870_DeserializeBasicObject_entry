using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200157F RID: 5503
	[WebServiceBinding(Name = "DocServiceSoap", Namespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS")]
	[GeneratedCode("wsdl", "3.5.21022.8")]
	[DesignerCategory("code")]
	internal class OmsDocSoapProtocol : SoapHttpClientProtocol
	{
		// Token: 0x1400002D RID: 45
		// (add) Token: 0x0600E102 RID: 57602 RVA: 0x0058C340 File Offset: 0x0058A540
		// (remove) Token: 0x0600E103 RID: 57603 RVA: 0x0058C378 File Offset: 0x0058A578
		public event GetServiceInfoCompletedEventHandler GetServiceInfoCompleted;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x0600E104 RID: 57604 RVA: 0x0058C3B0 File Offset: 0x0058A5B0
		// (remove) Token: 0x0600E105 RID: 57605 RVA: 0x0058C3E8 File Offset: 0x0058A5E8
		public event GetUserInfoCompletedEventHandler GetUserInfoCompleted;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x0600E106 RID: 57606 RVA: 0x0058C420 File Offset: 0x0058A620
		// (remove) Token: 0x0600E107 RID: 57607 RVA: 0x0058C458 File Offset: 0x0058A658
		public event DeliverXmsCompletedEventHandler DeliverXmsCompleted;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x0600E108 RID: 57608 RVA: 0x0058C490 File Offset: 0x0058A690
		// (remove) Token: 0x0600E109 RID: 57609 RVA: 0x0058C4C8 File Offset: 0x0058A6C8
		public event DeliverXmsBatchCompletedEventHandler DeliverXmsBatchCompleted;

		// Token: 0x0600E10B RID: 57611 RVA: 0x0058C508 File Offset: 0x0058A708
		[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/GetServiceInfo", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetServiceInfo()
		{
			object[] array = base.Invoke("GetServiceInfo", new object[0]);
			return (string)array[0];
		}

		// Token: 0x0600E10C RID: 57612 RVA: 0x0058C52F File Offset: 0x0058A72F
		public IAsyncResult BeginGetServiceInfo(AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetServiceInfo", new object[0], callback, asyncState);
		}

		// Token: 0x0600E10D RID: 57613 RVA: 0x0058C544 File Offset: 0x0058A744
		public string EndGetServiceInfo(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E10E RID: 57614 RVA: 0x0058C561 File Offset: 0x0058A761
		public void GetServiceInfoAsync()
		{
			this.GetServiceInfoAsync(null);
		}

		// Token: 0x0600E10F RID: 57615 RVA: 0x0058C56A File Offset: 0x0058A76A
		public void GetServiceInfoAsync(object userState)
		{
			if (this.GetServiceInfoOperationCompleted == null)
			{
				this.GetServiceInfoOperationCompleted = new SendOrPostCallback(this.OnGetServiceInfoOperationCompleted);
			}
			base.InvokeAsync("GetServiceInfo", new object[0], this.GetServiceInfoOperationCompleted, userState);
		}

		// Token: 0x0600E110 RID: 57616 RVA: 0x0058C5A0 File Offset: 0x0058A7A0
		private void OnGetServiceInfoOperationCompleted(object arg)
		{
			if (this.GetServiceInfoCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.GetServiceInfoCompleted(this, new GetServiceInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E111 RID: 57617 RVA: 0x0058C5E8 File Offset: 0x0058A7E8
		[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/GetUserInfo", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string GetUserInfo(string xmsUser)
		{
			object[] array = base.Invoke("GetUserInfo", new object[] { xmsUser });
			return (string)array[0];
		}

		// Token: 0x0600E112 RID: 57618 RVA: 0x0058C618 File Offset: 0x0058A818
		public IAsyncResult BeginGetUserInfo(string xmsUser, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetUserInfo", new object[] { xmsUser }, callback, asyncState);
		}

		// Token: 0x0600E113 RID: 57619 RVA: 0x0058C640 File Offset: 0x0058A840
		public string EndGetUserInfo(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E114 RID: 57620 RVA: 0x0058C65D File Offset: 0x0058A85D
		public void GetUserInfoAsync(string xmsUser)
		{
			this.GetUserInfoAsync(xmsUser, null);
		}

		// Token: 0x0600E115 RID: 57621 RVA: 0x0058C668 File Offset: 0x0058A868
		public void GetUserInfoAsync(string xmsUser, object userState)
		{
			if (this.GetUserInfoOperationCompleted == null)
			{
				this.GetUserInfoOperationCompleted = new SendOrPostCallback(this.OnGetUserInfoOperationCompleted);
			}
			base.InvokeAsync("GetUserInfo", new object[] { xmsUser }, this.GetUserInfoOperationCompleted, userState);
		}

		// Token: 0x0600E116 RID: 57622 RVA: 0x0058C6B0 File Offset: 0x0058A8B0
		private void OnGetUserInfoOperationCompleted(object arg)
		{
			if (this.GetUserInfoCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.GetUserInfoCompleted(this, new GetUserInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E117 RID: 57623 RVA: 0x0058C6F8 File Offset: 0x0058A8F8
		[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXms", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string DeliverXms(string xmsData)
		{
			object[] array = base.Invoke("DeliverXms", new object[] { xmsData });
			return (string)array[0];
		}

		// Token: 0x0600E118 RID: 57624 RVA: 0x0058C728 File Offset: 0x0058A928
		public IAsyncResult BeginDeliverXms(string xmsData, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("DeliverXms", new object[] { xmsData }, callback, asyncState);
		}

		// Token: 0x0600E119 RID: 57625 RVA: 0x0058C750 File Offset: 0x0058A950
		public string EndDeliverXms(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E11A RID: 57626 RVA: 0x0058C76D File Offset: 0x0058A96D
		public void DeliverXmsAsync(string xmsData)
		{
			this.DeliverXmsAsync(xmsData, null);
		}

		// Token: 0x0600E11B RID: 57627 RVA: 0x0058C778 File Offset: 0x0058A978
		public void DeliverXmsAsync(string xmsData, object userState)
		{
			if (this.DeliverXmsOperationCompleted == null)
			{
				this.DeliverXmsOperationCompleted = new SendOrPostCallback(this.OnDeliverXmsOperationCompleted);
			}
			base.InvokeAsync("DeliverXms", new object[] { xmsData }, this.DeliverXmsOperationCompleted, userState);
		}

		// Token: 0x0600E11C RID: 57628 RVA: 0x0058C7C0 File Offset: 0x0058A9C0
		private void OnDeliverXmsOperationCompleted(object arg)
		{
			if (this.DeliverXmsCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.DeliverXmsCompleted(this, new DeliverXmsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E11D RID: 57629 RVA: 0x0058C808 File Offset: 0x0058AA08
		[SoapDocumentMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXmsBatch", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
		public string DeliverXmsBatch(string packageXml)
		{
			object[] array = base.Invoke("DeliverXmsBatch", new object[] { packageXml });
			return (string)array[0];
		}

		// Token: 0x0600E11E RID: 57630 RVA: 0x0058C838 File Offset: 0x0058AA38
		public IAsyncResult BeginDeliverXmsBatch(string packageXml, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("DeliverXmsBatch", new object[] { packageXml }, callback, asyncState);
		}

		// Token: 0x0600E11F RID: 57631 RVA: 0x0058C860 File Offset: 0x0058AA60
		public string EndDeliverXmsBatch(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E120 RID: 57632 RVA: 0x0058C87D File Offset: 0x0058AA7D
		public void DeliverXmsBatchAsync(string packageXml)
		{
			this.DeliverXmsBatchAsync(packageXml, null);
		}

		// Token: 0x0600E121 RID: 57633 RVA: 0x0058C888 File Offset: 0x0058AA88
		public void DeliverXmsBatchAsync(string packageXml, object userState)
		{
			if (this.DeliverXmsBatchOperationCompleted == null)
			{
				this.DeliverXmsBatchOperationCompleted = new SendOrPostCallback(this.OnDeliverXmsBatchOperationCompleted);
			}
			base.InvokeAsync("DeliverXmsBatch", new object[] { packageXml }, this.DeliverXmsBatchOperationCompleted, userState);
		}

		// Token: 0x0600E122 RID: 57634 RVA: 0x0058C8D0 File Offset: 0x0058AAD0
		private void OnDeliverXmsBatchOperationCompleted(object arg)
		{
			if (this.DeliverXmsBatchCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.DeliverXmsBatchCompleted(this, new DeliverXmsBatchCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E123 RID: 57635 RVA: 0x0058C915 File Offset: 0x0058AB15
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x04008D79 RID: 36217
		private SendOrPostCallback GetServiceInfoOperationCompleted;

		// Token: 0x04008D7A RID: 36218
		private SendOrPostCallback GetUserInfoOperationCompleted;

		// Token: 0x04008D7B RID: 36219
		private SendOrPostCallback DeliverXmsOperationCompleted;

		// Token: 0x04008D7C RID: 36220
		private SendOrPostCallback DeliverXmsBatchOperationCompleted;
	}
}
