using System;
using System.Globalization;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security.Tokens;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B5 RID: 14261
	internal class BindingConfigurator
	{
		// Token: 0x06021044 RID: 135236 RVA: 0x00B73BD7 File Offset: 0x00B71DD7
		public BindingConfigurator(Binding configBinding)
		{
			if (configBinding == null)
			{
				throw new ArgumentNullException("configBinding");
			}
			this.binding = configBinding;
		}

		// Token: 0x1700A7A6 RID: 42918
		// (get) Token: 0x06021045 RID: 135237 RVA: 0x00B73BF4 File Offset: 0x00B71DF4
		public Binding Binding
		{
			get
			{
				return this.binding;
			}
		}

		// Token: 0x06021046 RID: 135238 RVA: 0x00B73BFC File Offset: 0x00B71DFC
		public void SetMaxBindingProperties()
		{
			BindingConfigurator.SetMaxReceivedMessageSize(this.binding, 2147483646);
			WSHttpBindingBase wshttpBindingBase = this.binding as WSHttpBindingBase;
			if (wshttpBindingBase != null)
			{
				wshttpBindingBase.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
				ULS.SendTraceTag(1664645746U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for WSHttpBindingBase, MaxReceivedMessageSize: {0},  ReaderQuotas : XmlDictionaryReaderQuotas.Max", new object[] { wshttpBindingBase.MaxReceivedMessageSize });
				return;
			}
			CustomBinding customBinding = this.binding as CustomBinding;
			if (customBinding != null)
			{
				ULS.SendTraceTag(1668429925U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties called for CustomBinding");
				BindingConfigurator.SetMaxCustomBindingProperties(customBinding);
				return;
			}
			BasicHttpBinding basicHttpBinding = this.binding as BasicHttpBinding;
			if (basicHttpBinding != null)
			{
				basicHttpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
				ULS.SendTraceTag(1664645747U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for BasicHttpBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", new object[] { basicHttpBinding.MaxReceivedMessageSize, basicHttpBinding.MaxBufferSize });
				return;
			}
			WebHttpBinding webHttpBinding = this.binding as WebHttpBinding;
			if (webHttpBinding != null)
			{
				webHttpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
				ULS.SendTraceTag(1664645748U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for WebHttpBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", new object[] { webHttpBinding.MaxReceivedMessageSize, webHttpBinding.MaxBufferSize });
				return;
			}
			NetTcpBinding netTcpBinding = this.binding as NetTcpBinding;
			if (netTcpBinding != null)
			{
				netTcpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
				ULS.SendTraceTag(1664645749U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for NetTcpBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", new object[] { netTcpBinding.MaxReceivedMessageSize, netTcpBinding.MaxBufferSize });
				return;
			}
			NetNamedPipeBinding netNamedPipeBinding = this.binding as NetNamedPipeBinding;
			if (netNamedPipeBinding != null)
			{
				netNamedPipeBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
				ULS.SendTraceTag(1664645750U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for NetNamedPipeBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", new object[] { netNamedPipeBinding.MaxReceivedMessageSize, netNamedPipeBinding.MaxBufferSize });
				return;
			}
			MsmqBindingBase msmqBindingBase = this.binding as MsmqBindingBase;
			if (msmqBindingBase != null)
			{
				ULS.SendTraceTag(1664645752U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for MsmqBindingBase, MaxReceivedMessageSize: {0}", new object[] { msmqBindingBase.MaxReceivedMessageSize });
				return;
			}
			WSDualHttpBinding wsdualHttpBinding = this.binding as WSDualHttpBinding;
			if (wsdualHttpBinding != null)
			{
				wsdualHttpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
				ULS.SendTraceTag(1664645753U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for WSDualHttpBinding, MaxReceivedMessageSize: {0}, ReaderQuotas : XmlDictionaryReaderQuotas.Max", new object[] { wsdualHttpBinding.MaxReceivedMessageSize });
			}
		}

		// Token: 0x06021047 RID: 135239 RVA: 0x00B73E8C File Offset: 0x00B7208C
		public void OverrideMaxReceivedMessageSize(int overrideMax)
		{
			BindingConfigurator.SetMaxReceivedMessageSize(this.binding, overrideMax);
		}

		// Token: 0x06021048 RID: 135240 RVA: 0x00B73E9C File Offset: 0x00B7209C
		public void TestForAndFixupBasicHttpBinding(WcfAuthenticationMode authMode, TokenImpersonationLevel tokenImpersonationLevel)
		{
			BasicHttpBinding basicHttpBinding = this.binding as BasicHttpBinding;
			if (basicHttpBinding == null)
			{
				throw new InvalidOperationException();
			}
			this.SetMaxBindingProperties();
			if (basicHttpBinding.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(75714U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Basic Http Binding for {0} using Scheme {1} will be secured with default selection of {2}.", new object[]
				{
					(this.binding.Name == null) ? "<null>" : this.binding.Name,
					this.binding.Scheme,
					basicHttpBinding.Security.Mode
				}));
			}
			else
			{
				ULS.SendTraceTag(75715U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Basic Http Binding for {0} using Scheme {1} will be secured with TransportCredentialOnly.", new object[]
				{
					(this.binding.Name == null) ? "<null>" : this.binding.Name,
					this.binding.Scheme
				}));
				basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
			}
			if (authMode == WcfAuthenticationMode.WindowsCredentials || authMode == WcfAuthenticationMode.PassThrough || authMode == WcfAuthenticationMode.RevertToSelf)
			{
				basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
				if (tokenImpersonationLevel == TokenImpersonationLevel.Delegation)
				{
					basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Windows;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
					return;
				}
				basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Ntlm;
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
				return;
			}
			else
			{
				if (authMode == WcfAuthenticationMode.DigestCredentials)
				{
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Digest;
					return;
				}
				if (authMode == WcfAuthenticationMode.Credentials)
				{
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
				}
				return;
			}
		}

		// Token: 0x06021049 RID: 135241 RVA: 0x00B7405C File Offset: 0x00B7225C
		public void InitializeWebProxy(Uri proxyUri)
		{
			if (!(proxyUri != null))
			{
				ULS.SendTraceTag(1714843759U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "No proxy configuration detected");
				return;
			}
			ULS.SendTraceTag(1714843757U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Configuring proxy uri on bindings: '" + proxyUri + "'");
			if (this.binding is BasicHttpBinding)
			{
				BasicHttpBinding basicHttpBinding = (BasicHttpBinding)this.binding;
				basicHttpBinding.ProxyAddress = proxyUri;
				basicHttpBinding.UseDefaultWebProxy = false;
				return;
			}
			if (this.binding is WSHttpBindingBase)
			{
				WSHttpBindingBase wshttpBindingBase = (WSHttpBindingBase)this.binding;
				wshttpBindingBase.ProxyAddress = proxyUri;
				wshttpBindingBase.UseDefaultWebProxy = false;
				return;
			}
			if (this.binding is WebHttpBinding)
			{
				WebHttpBinding webHttpBinding = (WebHttpBinding)this.binding;
				webHttpBinding.ProxyAddress = proxyUri;
				webHttpBinding.UseDefaultWebProxy = false;
				return;
			}
			if (this.binding is WSDualHttpBinding)
			{
				WSDualHttpBinding wsdualHttpBinding = (WSDualHttpBinding)this.binding;
				wsdualHttpBinding.ProxyAddress = proxyUri;
				wsdualHttpBinding.UseDefaultWebProxy = false;
				return;
			}
			ULS.SendTraceTag(1714843758U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The LobSystemInstance Property with Name '{0}' and value '{1}' is not supported in the current WCF binding - {2}", new object[]
			{
				"WebProxyServerConfiguration",
				proxyUri,
				this.binding.Name
			});
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_InvalidBindingProperty"), new object[]
			{
				"WebProxyServerConfiguration",
				proxyUri,
				this.binding.Name
			}));
		}

		// Token: 0x0602104A RID: 135242 RVA: 0x00B741D0 File Offset: 0x00B723D0
		public void SetDefaultWebProxy()
		{
			WSHttpBindingBase wshttpBindingBase = this.binding as WSHttpBindingBase;
			if (wshttpBindingBase != null)
			{
				wshttpBindingBase.UseDefaultWebProxy = false;
				return;
			}
			CustomBinding customBinding = this.binding as CustomBinding;
			if (customBinding != null)
			{
				foreach (BindingElement bindingElement in customBinding.Elements)
				{
					HttpTransportBindingElement httpTransportBindingElement = bindingElement as HttpTransportBindingElement;
					if (httpTransportBindingElement != null)
					{
						httpTransportBindingElement.UseDefaultWebProxy = false;
					}
				}
				return;
			}
			BasicHttpBinding basicHttpBinding = this.binding as BasicHttpBinding;
			if (basicHttpBinding != null)
			{
				basicHttpBinding.UseDefaultWebProxy = false;
				return;
			}
			WebHttpBinding webHttpBinding = this.binding as WebHttpBinding;
			if (webHttpBinding != null)
			{
				webHttpBinding.UseDefaultWebProxy = false;
				return;
			}
			WSDualHttpBinding wsdualHttpBinding = this.binding as WSDualHttpBinding;
			if (wsdualHttpBinding != null)
			{
				wsdualHttpBinding.UseDefaultWebProxy = false;
			}
		}

		// Token: 0x0602104B RID: 135243 RVA: 0x00B742A0 File Offset: 0x00B724A0
		private static void SetMaxCustomBindingProperties(CustomBinding customBinding)
		{
			ULS.SendTraceTag(1668429926U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting max custom binding properties on the CustomBinding");
			BindingElementCollection elements = customBinding.Elements;
			foreach (BindingElement bindingElement in elements)
			{
				MessageEncodingBindingElement messageEncodingBindingElement = bindingElement as MessageEncodingBindingElement;
				if (messageEncodingBindingElement != null)
				{
					XmlDictionaryReaderQuotas xmlDictionaryReaderQuotas = null;
					TextMessageEncodingBindingElement textMessageEncodingBindingElement = messageEncodingBindingElement as TextMessageEncodingBindingElement;
					if (textMessageEncodingBindingElement != null)
					{
						ULS.SendTraceTag(1668429928U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses TextMessageEncodingBindingElement.");
						xmlDictionaryReaderQuotas = textMessageEncodingBindingElement.ReaderQuotas;
					}
					else
					{
						BinaryMessageEncodingBindingElement binaryMessageEncodingBindingElement = messageEncodingBindingElement as BinaryMessageEncodingBindingElement;
						if (binaryMessageEncodingBindingElement != null)
						{
							ULS.SendTraceTag(1668429929U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses BinaryMessageEncodingBindingElement.");
							xmlDictionaryReaderQuotas = binaryMessageEncodingBindingElement.ReaderQuotas;
						}
						else
						{
							MtomMessageEncodingBindingElement mtomMessageEncodingBindingElement = messageEncodingBindingElement as MtomMessageEncodingBindingElement;
							if (mtomMessageEncodingBindingElement != null)
							{
								ULS.SendTraceTag(1668429930U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses MtomMessageEncodingBindingElement.");
								xmlDictionaryReaderQuotas = mtomMessageEncodingBindingElement.ReaderQuotas;
							}
							else
							{
								WebMessageEncodingBindingElement webMessageEncodingBindingElement = messageEncodingBindingElement as WebMessageEncodingBindingElement;
								if (webMessageEncodingBindingElement != null)
								{
									ULS.SendTraceTag(1668429931U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses WebMessageEncodingBindingElement.");
									xmlDictionaryReaderQuotas = webMessageEncodingBindingElement.ReaderQuotas;
								}
							}
						}
					}
					if (xmlDictionaryReaderQuotas != null)
					{
						ULS.SendTraceTag(1668429932U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting max readerQuotas for MessageEncodingBindingElement in custom binding.");
						xmlDictionaryReaderQuotas.MaxArrayLength = XmlDictionaryReaderQuotas.Max.MaxArrayLength;
						xmlDictionaryReaderQuotas.MaxBytesPerRead = XmlDictionaryReaderQuotas.Max.MaxBytesPerRead;
						xmlDictionaryReaderQuotas.MaxDepth = XmlDictionaryReaderQuotas.Max.MaxDepth;
						xmlDictionaryReaderQuotas.MaxNameTableCharCount = XmlDictionaryReaderQuotas.Max.MaxNameTableCharCount;
						xmlDictionaryReaderQuotas.MaxStringContentLength = XmlDictionaryReaderQuotas.Max.MaxStringContentLength;
					}
				}
			}
		}

		// Token: 0x0602104C RID: 135244 RVA: 0x00B74440 File Offset: 0x00B72640
		private static void SetMaxReceivedMessageSize(Binding binding, int overrideMax)
		{
			WSHttpBindingBase wshttpBindingBase = binding as WSHttpBindingBase;
			if (wshttpBindingBase != null)
			{
				wshttpBindingBase.MaxReceivedMessageSize = (long)overrideMax;
				WSFederationHttpBinding wsfederationHttpBinding = binding as WSFederationHttpBinding;
				if (wsfederationHttpBinding != null && wsfederationHttpBinding.Security != null && wsfederationHttpBinding.Security.Message != null && wsfederationHttpBinding.Security.Message.IssuerBinding != null)
				{
					BindingConfigurator.SetMaxReceivedMessageSize(wsfederationHttpBinding.Security.Message.IssuerBinding, overrideMax);
				}
				return;
			}
			CustomBinding customBinding = binding as CustomBinding;
			if (customBinding != null)
			{
				BindingElementCollection elements = customBinding.Elements;
				foreach (BindingElement bindingElement in elements)
				{
					TransportBindingElement transportBindingElement = bindingElement as TransportBindingElement;
					if (transportBindingElement != null)
					{
						transportBindingElement.MaxReceivedMessageSize = (long)overrideMax;
					}
					else
					{
						SecurityBindingElement securityBindingElement = bindingElement as SecurityBindingElement;
						if (securityBindingElement != null)
						{
							BindingConfigurator.SetReceivedMessageSizeOnSecurityBindingElement(securityBindingElement, overrideMax);
						}
						else
						{
							MessageEncodingBindingElement messageEncodingBindingElement = bindingElement as MessageEncodingBindingElement;
							if (messageEncodingBindingElement != null)
							{
								MtomMessageEncodingBindingElement mtomMessageEncodingBindingElement = messageEncodingBindingElement as MtomMessageEncodingBindingElement;
								if (mtomMessageEncodingBindingElement != null)
								{
									mtomMessageEncodingBindingElement.MaxBufferSize = overrideMax;
								}
							}
						}
					}
				}
				return;
			}
			BasicHttpBinding basicHttpBinding = binding as BasicHttpBinding;
			if (basicHttpBinding != null)
			{
				basicHttpBinding.MaxReceivedMessageSize = (long)overrideMax;
				basicHttpBinding.MaxBufferSize = overrideMax;
				return;
			}
			WebHttpBinding webHttpBinding = binding as WebHttpBinding;
			if (webHttpBinding != null)
			{
				webHttpBinding.MaxReceivedMessageSize = (long)overrideMax;
				webHttpBinding.MaxBufferSize = overrideMax;
				return;
			}
			NetTcpBinding netTcpBinding = binding as NetTcpBinding;
			if (netTcpBinding != null)
			{
				netTcpBinding.MaxReceivedMessageSize = (long)overrideMax;
				netTcpBinding.MaxBufferSize = overrideMax;
				return;
			}
			NetNamedPipeBinding netNamedPipeBinding = binding as NetNamedPipeBinding;
			if (netNamedPipeBinding != null)
			{
				netNamedPipeBinding.MaxReceivedMessageSize = (long)overrideMax;
				netNamedPipeBinding.MaxBufferSize = overrideMax;
				return;
			}
			MsmqBindingBase msmqBindingBase = binding as MsmqBindingBase;
			if (msmqBindingBase != null)
			{
				msmqBindingBase.MaxReceivedMessageSize = (long)overrideMax;
				return;
			}
			WSDualHttpBinding wsdualHttpBinding = binding as WSDualHttpBinding;
			if (wsdualHttpBinding != null)
			{
				wsdualHttpBinding.MaxReceivedMessageSize = (long)overrideMax;
			}
		}

		// Token: 0x0602104D RID: 135245 RVA: 0x00B745EC File Offset: 0x00B727EC
		private static void SetReceivedMessageSizeOnSecurityBindingElement(SecurityBindingElement securityBindingElement, int size)
		{
			SymmetricSecurityBindingElement symmetricSecurityBindingElement = securityBindingElement as SymmetricSecurityBindingElement;
			if (symmetricSecurityBindingElement != null)
			{
				BindingConfigurator.SetReceivedMessageSizeOnProtectionTokenParameters(symmetricSecurityBindingElement.ProtectionTokenParameters, size);
				return;
			}
			AsymmetricSecurityBindingElement asymmetricSecurityBindingElement = securityBindingElement as AsymmetricSecurityBindingElement;
			if (asymmetricSecurityBindingElement != null)
			{
				BindingConfigurator.SetReceivedMessageSizeOnProtectionTokenParameters(asymmetricSecurityBindingElement.RecipientTokenParameters, size);
			}
		}

		// Token: 0x0602104E RID: 135246 RVA: 0x00B74628 File Offset: 0x00B72828
		private static void SetReceivedMessageSizeOnProtectionTokenParameters(SecurityTokenParameters tokenParameters, int size)
		{
			IssuedSecurityTokenParameters issuedSecurityTokenParameters = tokenParameters as IssuedSecurityTokenParameters;
			if (issuedSecurityTokenParameters != null && issuedSecurityTokenParameters.IssuerBinding != null)
			{
				BindingConfigurator.SetMaxReceivedMessageSize(issuedSecurityTokenParameters.IssuerBinding, size);
				return;
			}
			SecureConversationSecurityTokenParameters secureConversationSecurityTokenParameters = tokenParameters as SecureConversationSecurityTokenParameters;
			if (secureConversationSecurityTokenParameters != null)
			{
				BindingConfigurator.SetReceivedMessageSizeOnSecurityBindingElement(secureConversationSecurityTokenParameters.BootstrapSecurityBindingElement, size);
			}
		}

		// Token: 0x0401AC4F RID: 109647
		private Binding binding;
	}
}
