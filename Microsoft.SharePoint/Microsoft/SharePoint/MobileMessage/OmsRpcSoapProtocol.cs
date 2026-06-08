using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001581 RID: 5505
	[WebServiceBinding(Name = "RpcServiceSoap", Namespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS")]
	[DesignerCategory("code")]
	[GeneratedCode("wsdl", "3.5.21022.8")]
	internal class OmsRpcSoapProtocol : SoapHttpClientProtocol
	{
		// Token: 0x14000031 RID: 49
		// (add) Token: 0x0600E131 RID: 57649 RVA: 0x0058CC84 File Offset: 0x0058AE84
		// (remove) Token: 0x0600E132 RID: 57650 RVA: 0x0058CCBC File Offset: 0x0058AEBC
		public event GetServiceInfoCompletedEventHandler GetServiceInfoCompleted;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x0600E133 RID: 57651 RVA: 0x0058CCF4 File Offset: 0x0058AEF4
		// (remove) Token: 0x0600E134 RID: 57652 RVA: 0x0058CD2C File Offset: 0x0058AF2C
		public event GetUserInfoCompletedEventHandler GetUserInfoCompleted;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x0600E135 RID: 57653 RVA: 0x0058CD64 File Offset: 0x0058AF64
		// (remove) Token: 0x0600E136 RID: 57654 RVA: 0x0058CD9C File Offset: 0x0058AF9C
		public event DeliverXmsCompletedEventHandler DeliverXmsCompleted;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x0600E137 RID: 57655 RVA: 0x0058CDD4 File Offset: 0x0058AFD4
		// (remove) Token: 0x0600E138 RID: 57656 RVA: 0x0058CE0C File Offset: 0x0058B00C
		public event DeliverXmsBatchCompletedEventHandler DeliverXmsBatchCompleted;

		// Token: 0x0600E13A RID: 57658 RVA: 0x0058CE4C File Offset: 0x0058B04C
		[SoapRpcMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/GetServiceInfo", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal)]
		public string GetServiceInfo()
		{
			object[] array = base.Invoke("GetServiceInfo", new object[0]);
			return (string)array[0];
		}

		// Token: 0x0600E13B RID: 57659 RVA: 0x0058CE73 File Offset: 0x0058B073
		public IAsyncResult BeginGetServiceInfo(AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetServiceInfo", new object[0], callback, asyncState);
		}

		// Token: 0x0600E13C RID: 57660 RVA: 0x0058CE88 File Offset: 0x0058B088
		public string EndGetServiceInfo(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E13D RID: 57661 RVA: 0x0058CEA5 File Offset: 0x0058B0A5
		public void GetServiceInfoAsync()
		{
			this.GetServiceInfoAsync(null);
		}

		// Token: 0x0600E13E RID: 57662 RVA: 0x0058CEAE File Offset: 0x0058B0AE
		public void GetServiceInfoAsync(object userState)
		{
			if (this.GetServiceInfoOperationCompleted == null)
			{
				this.GetServiceInfoOperationCompleted = new SendOrPostCallback(this.OnGetServiceInfoOperationCompleted);
			}
			base.InvokeAsync("GetServiceInfo", new object[0], this.GetServiceInfoOperationCompleted, userState);
		}

		// Token: 0x0600E13F RID: 57663 RVA: 0x0058CEE4 File Offset: 0x0058B0E4
		private void OnGetServiceInfoOperationCompleted(object arg)
		{
			if (this.GetServiceInfoCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.GetServiceInfoCompleted(this, new GetServiceInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E140 RID: 57664 RVA: 0x0058CF2C File Offset: 0x0058B12C
		[SoapRpcMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/GetUserInfo", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal)]
		public string GetUserInfo(string xmsUser)
		{
			object[] array = base.Invoke("GetUserInfo", new object[] { xmsUser });
			return (string)array[0];
		}

		// Token: 0x0600E141 RID: 57665 RVA: 0x0058CF5C File Offset: 0x0058B15C
		public IAsyncResult BeginGetUserInfo(string xmsUser, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("GetUserInfo", new object[] { xmsUser }, callback, asyncState);
		}

		// Token: 0x0600E142 RID: 57666 RVA: 0x0058CF84 File Offset: 0x0058B184
		public string EndGetUserInfo(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E143 RID: 57667 RVA: 0x0058CFA1 File Offset: 0x0058B1A1
		public void GetUserInfoAsync(string xmsUser)
		{
			this.GetUserInfoAsync(xmsUser, null);
		}

		// Token: 0x0600E144 RID: 57668 RVA: 0x0058CFAC File Offset: 0x0058B1AC
		public void GetUserInfoAsync(string xmsUser, object userState)
		{
			if (this.GetUserInfoOperationCompleted == null)
			{
				this.GetUserInfoOperationCompleted = new SendOrPostCallback(this.OnGetUserInfoOperationCompleted);
			}
			base.InvokeAsync("GetUserInfo", new object[] { xmsUser }, this.GetUserInfoOperationCompleted, userState);
		}

		// Token: 0x0600E145 RID: 57669 RVA: 0x0058CFF4 File Offset: 0x0058B1F4
		private void OnGetUserInfoOperationCompleted(object arg)
		{
			if (this.GetUserInfoCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.GetUserInfoCompleted(this, new GetUserInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E146 RID: 57670 RVA: 0x0058D03C File Offset: 0x0058B23C
		[SoapRpcMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXms", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal)]
		public string DeliverXms(string xmsData)
		{
			object[] array = base.Invoke("DeliverXms", new object[] { xmsData });
			return (string)array[0];
		}

		// Token: 0x0600E147 RID: 57671 RVA: 0x0058D06C File Offset: 0x0058B26C
		public IAsyncResult BeginDeliverXms(string xmsData, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("DeliverXms", new object[] { xmsData }, callback, asyncState);
		}

		// Token: 0x0600E148 RID: 57672 RVA: 0x0058D094 File Offset: 0x0058B294
		public string EndDeliverXms(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E149 RID: 57673 RVA: 0x0058D0B1 File Offset: 0x0058B2B1
		public void DeliverXmsAsync(string xmsData)
		{
			this.DeliverXmsAsync(xmsData, null);
		}

		// Token: 0x0600E14A RID: 57674 RVA: 0x0058D0BC File Offset: 0x0058B2BC
		public void DeliverXmsAsync(string xmsData, object userState)
		{
			if (this.DeliverXmsOperationCompleted == null)
			{
				this.DeliverXmsOperationCompleted = new SendOrPostCallback(this.OnDeliverXmsOperationCompleted);
			}
			base.InvokeAsync("DeliverXms", new object[] { xmsData }, this.DeliverXmsOperationCompleted, userState);
		}

		// Token: 0x0600E14B RID: 57675 RVA: 0x0058D104 File Offset: 0x0058B304
		private void OnDeliverXmsOperationCompleted(object arg)
		{
			if (this.DeliverXmsCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.DeliverXmsCompleted(this, new DeliverXmsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E14C RID: 57676 RVA: 0x0058D14C File Offset: 0x0058B34C
		[SoapRpcMethod("http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXmsBatch", RequestNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", ResponseNamespace = "http://schemas.microsoft.com/office/Outlook/2006/OMS", Use = SoapBindingUse.Literal)]
		public string DeliverXmsBatch(string packageXml)
		{
			object[] array = base.Invoke("DeliverXmsBatch", new object[] { packageXml });
			return (string)array[0];
		}

		// Token: 0x0600E14D RID: 57677 RVA: 0x0058D17C File Offset: 0x0058B37C
		public IAsyncResult BeginDeliverXmsBatch(string packageXml, AsyncCallback callback, object asyncState)
		{
			return base.BeginInvoke("DeliverXmsBatch", new object[] { packageXml }, callback, asyncState);
		}

		// Token: 0x0600E14E RID: 57678 RVA: 0x0058D1A4 File Offset: 0x0058B3A4
		public string EndDeliverXmsBatch(IAsyncResult asyncResult)
		{
			object[] array = base.EndInvoke(asyncResult);
			return (string)array[0];
		}

		// Token: 0x0600E14F RID: 57679 RVA: 0x0058D1C1 File Offset: 0x0058B3C1
		public void DeliverXmsBatchAsync(string packageXml)
		{
			this.DeliverXmsBatchAsync(packageXml, null);
		}

		// Token: 0x0600E150 RID: 57680 RVA: 0x0058D1CC File Offset: 0x0058B3CC
		public void DeliverXmsBatchAsync(string packageXml, object userState)
		{
			if (this.DeliverXmsBatchOperationCompleted == null)
			{
				this.DeliverXmsBatchOperationCompleted = new SendOrPostCallback(this.OnDeliverXmsBatchOperationCompleted);
			}
			base.InvokeAsync("DeliverXmsBatch", new object[] { packageXml }, this.DeliverXmsBatchOperationCompleted, userState);
		}

		// Token: 0x0600E151 RID: 57681 RVA: 0x0058D214 File Offset: 0x0058B414
		private void OnDeliverXmsBatchOperationCompleted(object arg)
		{
			if (this.DeliverXmsBatchCompleted != null)
			{
				InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
				this.DeliverXmsBatchCompleted(this, new DeliverXmsBatchCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
			}
		}

		// Token: 0x0600E152 RID: 57682 RVA: 0x0058D259 File Offset: 0x0058B459
		public new void CancelAsync(object userState)
		{
			base.CancelAsync(userState);
		}

		// Token: 0x04008D83 RID: 36227
		private SendOrPostCallback GetServiceInfoOperationCompleted;

		// Token: 0x04008D84 RID: 36228
		private SendOrPostCallback GetUserInfoOperationCompleted;

		// Token: 0x04008D85 RID: 36229
		private SendOrPostCallback DeliverXmsOperationCompleted;

		// Token: 0x04008D86 RID: 36230
		private SendOrPostCallback DeliverXmsBatchOperationCompleted;
	}
}
