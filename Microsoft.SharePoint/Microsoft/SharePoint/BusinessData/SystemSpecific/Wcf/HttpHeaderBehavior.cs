using System;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037AC RID: 14252
	internal class HttpHeaderBehavior : IDisposable
	{
		// Token: 0x06020FF7 RID: 135159 RVA: 0x00B6FE88 File Offset: 0x00B6E088
		public HttpHeaderBehavior(Binding binding, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
		{
			if (binding == null)
			{
				throw new ArgumentNullException("binding");
			}
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			this.RetreiveUserNamePassword(binding, methodInstance, lobSystemInstance);
			this.addAcceptLanguageHeader = WcfSystemPropertyParser.GetBoolean(lobSystemInstance.GetProperties(), "HttpHeaderSetAcceptLanguage", false);
		}

		// Token: 0x06020FF8 RID: 135160 RVA: 0x00B6FEE8 File Offset: 0x00B6E0E8
		~HttpHeaderBehavior()
		{
			this.Dispose(false);
		}

		// Token: 0x06020FF9 RID: 135161 RVA: 0x00B6FF18 File Offset: 0x00B6E118
		public void AddHeaders(WebHeaderCollection headerCollection)
		{
			if (this.addHeaders)
			{
				this.AddHeader(headerCollection, this.httpHeaderUserName, this.username);
				this.AddHeader(headerCollection, this.httpHeaderPasswordName, this.password);
			}
			if (this.addAcceptLanguageHeader)
			{
				headerCollection.Set(HttpRequestHeader.AcceptLanguage, CultureInfo.CurrentUICulture.Name);
			}
		}

		// Token: 0x06020FFA RID: 135162 RVA: 0x00B6FF70 File Offset: 0x00B6E170
		private void RetreiveUserNamePassword(Binding binding, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
		{
			INamedPropertyDictionary properties = methodInstance.GetMethod().GetProperties();
			if (properties != null)
			{
				if (properties.ContainsKey("HttpHeaderUserName"))
				{
					this.httpHeaderUserName = properties["HttpHeaderUserName"] as string;
				}
				if (properties.ContainsKey("HttpHeaderPassword"))
				{
					this.httpHeaderPasswordName = properties["HttpHeaderPassword"] as string;
				}
			}
			if ((string.IsNullOrEmpty(this.httpHeaderUserName) && !string.IsNullOrEmpty(this.httpHeaderPasswordName)) || (!string.IsNullOrEmpty(this.httpHeaderUserName) && string.IsNullOrEmpty(this.httpHeaderPasswordName)))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfHttpHeader_cs1"), new object[] { methodInstance.Name, lobSystemInstance.Name, "HttpHeaderUserName", "HttpHeaderPassword" }));
			}
			if (string.IsNullOrEmpty(this.httpHeaderUserName) && string.IsNullOrEmpty(this.httpHeaderPasswordName))
			{
				return;
			}
			this.VerifyHttpHeaderSupported(binding);
			BdcSoapClientProtocolExtension.GetSecondarySsoApplicationCredentials(lobSystemInstance.GetProperties(), out this.username, out this.password);
			this.addHeaders = true;
		}

		// Token: 0x06020FFB RID: 135163 RVA: 0x00B70090 File Offset: 0x00B6E290
		private void AddHeader(WebHeaderCollection headerCollection, string headerName, SecureString secureHeaderValue)
		{
			string text = null;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				intPtr = Marshal.SecureStringToBSTR(secureHeaderValue);
				text = Marshal.PtrToStringBSTR(intPtr);
			}
			finally
			{
				Marshal.FreeBSTR(intPtr);
				intPtr = IntPtr.Zero;
			}
			if (text != null)
			{
				headerCollection.Add(headerName, Convert.ToBase64String(Encoding.UTF8.GetBytes(text)));
			}
		}

		// Token: 0x06020FFC RID: 135164 RVA: 0x00B700EC File Offset: 0x00B6E2EC
		private void VerifyHttpHeaderSupported(Binding binding)
		{
			if (binding is BasicHttpBinding || binding is WSHttpBindingBase)
			{
				return;
			}
			CustomBinding customBinding = binding as CustomBinding;
			if (customBinding != null)
			{
				foreach (BindingElement bindingElement in customBinding.Elements)
				{
					if (bindingElement is HttpTransportBindingElement)
					{
						return;
					}
				}
			}
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfHttpHeader_cs2"), new object[] { "HttpHeaderUserName", "HttpHeaderPassword" }));
		}

		// Token: 0x06020FFD RID: 135165 RVA: 0x00B70190 File Offset: 0x00B6E390
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020FFE RID: 135166 RVA: 0x00B701A0 File Offset: 0x00B6E3A0
		private void Dispose(bool disposing)
		{
			if (!this.disposed && disposing)
			{
				if (this.username != null)
				{
					this.username.Dispose();
					this.username = null;
				}
				if (this.password != null)
				{
					this.password.Dispose();
					this.password = null;
				}
			}
		}

		// Token: 0x0401AC11 RID: 109585
		private bool disposed;

		// Token: 0x0401AC12 RID: 109586
		private string httpHeaderUserName;

		// Token: 0x0401AC13 RID: 109587
		private string httpHeaderPasswordName;

		// Token: 0x0401AC14 RID: 109588
		private SecureString username;

		// Token: 0x0401AC15 RID: 109589
		private SecureString password;

		// Token: 0x0401AC16 RID: 109590
		private bool addHeaders;

		// Token: 0x0401AC17 RID: 109591
		private bool addAcceptLanguageHeader;
	}
}
