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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class BindingConfigurator
{
	private Binding binding;

	public Binding Binding => binding;

	public BindingConfigurator(Binding configBinding)
	{
		if (configBinding == null)
		{
			throw new ArgumentNullException("configBinding");
		}
		binding = configBinding;
	}

	public void SetMaxBindingProperties()
	{
		SetMaxReceivedMessageSize(binding, 2147483646);
		if (binding is WSHttpBindingBase wSHttpBindingBase)
		{
			wSHttpBindingBase.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
			ULS.SendTraceTag(1664645746u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for WSHttpBindingBase, MaxReceivedMessageSize: {0},  ReaderQuotas : XmlDictionaryReaderQuotas.Max", wSHttpBindingBase.MaxReceivedMessageSize);
		}
		else if (binding is CustomBinding maxCustomBindingProperties)
		{
			ULS.SendTraceTag(1668429925u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties called for CustomBinding");
			SetMaxCustomBindingProperties(maxCustomBindingProperties);
		}
		else if (binding is BasicHttpBinding basicHttpBinding)
		{
			basicHttpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
			ULS.SendTraceTag(1664645747u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for BasicHttpBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", basicHttpBinding.MaxReceivedMessageSize, basicHttpBinding.MaxBufferSize);
		}
		else if (binding is WebHttpBinding webHttpBinding)
		{
			webHttpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
			ULS.SendTraceTag(1664645748u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for WebHttpBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", webHttpBinding.MaxReceivedMessageSize, webHttpBinding.MaxBufferSize);
		}
		else if (binding is NetTcpBinding netTcpBinding)
		{
			netTcpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
			ULS.SendTraceTag(1664645749u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for NetTcpBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", netTcpBinding.MaxReceivedMessageSize, netTcpBinding.MaxBufferSize);
		}
		else if (binding is NetNamedPipeBinding netNamedPipeBinding)
		{
			netNamedPipeBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
			ULS.SendTraceTag(1664645750u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for NetNamedPipeBinding, MaxReceivedMessageSize: {0}, MaxBufferSize: {1} ReaderQuotas : XmlDictionaryReaderQuotas.Max", netNamedPipeBinding.MaxReceivedMessageSize, netNamedPipeBinding.MaxBufferSize);
		}
		else if (binding is MsmqBindingBase msmqBindingBase)
		{
			ULS.SendTraceTag(1664645752u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for MsmqBindingBase, MaxReceivedMessageSize: {0}", msmqBindingBase.MaxReceivedMessageSize);
		}
		else if (binding is WSDualHttpBinding wSDualHttpBinding)
		{
			wSDualHttpBinding.ReaderQuotas = XmlDictionaryReaderQuotas.Max;
			ULS.SendTraceTag(1664645753u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "SetMaxBindingProperties for WSDualHttpBinding, MaxReceivedMessageSize: {0}, ReaderQuotas : XmlDictionaryReaderQuotas.Max", wSDualHttpBinding.MaxReceivedMessageSize);
		}
	}

	public void OverrideMaxReceivedMessageSize(int overrideMax)
	{
		SetMaxReceivedMessageSize(binding, overrideMax);
	}

	public void TestForAndFixupBasicHttpBinding(WcfAuthenticationMode authMode, TokenImpersonationLevel tokenImpersonationLevel)
	{
		if (!(binding is BasicHttpBinding basicHttpBinding))
		{
			throw new InvalidOperationException();
		}
		SetMaxBindingProperties();
		if (basicHttpBinding.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(75714u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Basic Http Binding for {0} using Scheme {1} will be secured with default selection of {2}.", new object[3]
			{
				(binding.Name == null) ? "<null>" : binding.Name,
				binding.Scheme,
				basicHttpBinding.Security.Mode
			}));
		}
		else
		{
			ULS.SendTraceTag(75715u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Basic Http Binding for {0} using Scheme {1} will be secured with TransportCredentialOnly.", new object[2]
			{
				(binding.Name == null) ? "<null>" : binding.Name,
				binding.Scheme
			}));
			basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
		}
		switch (authMode)
		{
		case WcfAuthenticationMode.PassThrough:
		case WcfAuthenticationMode.RevertToSelf:
		case WcfAuthenticationMode.WindowsCredentials:
			basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
			if (tokenImpersonationLevel == TokenImpersonationLevel.Delegation)
			{
				basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Windows;
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
			}
			else
			{
				basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Ntlm;
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
			}
			break;
		case WcfAuthenticationMode.DigestCredentials:
			basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
			basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Digest;
			break;
		case WcfAuthenticationMode.Credentials:
			basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
			basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
			break;
		}
	}

	public void InitializeWebProxy(Uri proxyUri)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (proxyUri != null)
		{
			ULS.SendTraceTag(1714843757u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat("Configuring proxy uri on bindings: '", proxyUri, "'"));
			if (binding is BasicHttpBinding)
			{
				BasicHttpBinding basicHttpBinding = (BasicHttpBinding)binding;
				basicHttpBinding.ProxyAddress = proxyUri;
				basicHttpBinding.UseDefaultWebProxy = false;
				return;
			}
			if (binding is WSHttpBindingBase)
			{
				WSHttpBindingBase wSHttpBindingBase = (WSHttpBindingBase)binding;
				wSHttpBindingBase.ProxyAddress = proxyUri;
				wSHttpBindingBase.UseDefaultWebProxy = false;
				return;
			}
			if (binding is WebHttpBinding)
			{
				WebHttpBinding webHttpBinding = (WebHttpBinding)binding;
				webHttpBinding.ProxyAddress = proxyUri;
				webHttpBinding.UseDefaultWebProxy = false;
				return;
			}
			if (!(binding is WSDualHttpBinding))
			{
				ULS.SendTraceTag(1714843758u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The LobSystemInstance Property with Name '{0}' and value '{1}' is not supported in the current WCF binding - {2}", "WebProxyServerConfiguration", proxyUri, binding.Name);
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_InvalidBindingProperty"), new object[3] { "WebProxyServerConfiguration", proxyUri, binding.Name }));
			}
			WSDualHttpBinding wSDualHttpBinding = (WSDualHttpBinding)binding;
			wSDualHttpBinding.ProxyAddress = proxyUri;
			wSDualHttpBinding.UseDefaultWebProxy = false;
		}
		else
		{
			ULS.SendTraceTag(1714843759u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "No proxy configuration detected");
		}
	}

	public void SetDefaultWebProxy()
	{
		if (binding is WSHttpBindingBase wSHttpBindingBase)
		{
			wSHttpBindingBase.UseDefaultWebProxy = false;
			return;
		}
		if (binding is CustomBinding customBinding)
		{
			{
				foreach (BindingElement element in customBinding.Elements)
				{
					if (element is HttpTransportBindingElement httpTransportBindingElement)
					{
						httpTransportBindingElement.UseDefaultWebProxy = false;
					}
				}
				return;
			}
		}
		if (binding is BasicHttpBinding basicHttpBinding)
		{
			basicHttpBinding.UseDefaultWebProxy = false;
		}
		else if (binding is WebHttpBinding webHttpBinding)
		{
			webHttpBinding.UseDefaultWebProxy = false;
		}
		else if (binding is WSDualHttpBinding wSDualHttpBinding)
		{
			wSDualHttpBinding.UseDefaultWebProxy = false;
		}
	}

	private static void SetMaxCustomBindingProperties(CustomBinding customBinding)
	{
		ULS.SendTraceTag(1668429926u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting max custom binding properties on the CustomBinding");
		BindingElementCollection elements = customBinding.Elements;
		foreach (BindingElement item in elements)
		{
			if (item is MessageEncodingBindingElement messageEncodingBindingElement)
			{
				XmlDictionaryReaderQuotas xmlDictionaryReaderQuotas = null;
				if (messageEncodingBindingElement is TextMessageEncodingBindingElement textMessageEncodingBindingElement)
				{
					ULS.SendTraceTag(1668429928u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses TextMessageEncodingBindingElement.");
					xmlDictionaryReaderQuotas = textMessageEncodingBindingElement.ReaderQuotas;
				}
				else if (messageEncodingBindingElement is BinaryMessageEncodingBindingElement binaryMessageEncodingBindingElement)
				{
					ULS.SendTraceTag(1668429929u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses BinaryMessageEncodingBindingElement.");
					xmlDictionaryReaderQuotas = binaryMessageEncodingBindingElement.ReaderQuotas;
				}
				else if (messageEncodingBindingElement is MtomMessageEncodingBindingElement mtomMessageEncodingBindingElement)
				{
					ULS.SendTraceTag(1668429930u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses MtomMessageEncodingBindingElement.");
					xmlDictionaryReaderQuotas = mtomMessageEncodingBindingElement.ReaderQuotas;
				}
				else if (messageEncodingBindingElement is WebMessageEncodingBindingElement webMessageEncodingBindingElement)
				{
					ULS.SendTraceTag(1668429931u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "CustomBinding uses WebMessageEncodingBindingElement.");
					xmlDictionaryReaderQuotas = webMessageEncodingBindingElement.ReaderQuotas;
				}
				if (xmlDictionaryReaderQuotas != null)
				{
					ULS.SendTraceTag(1668429932u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting max readerQuotas for MessageEncodingBindingElement in custom binding.");
					xmlDictionaryReaderQuotas.MaxArrayLength = XmlDictionaryReaderQuotas.Max.MaxArrayLength;
					xmlDictionaryReaderQuotas.MaxBytesPerRead = XmlDictionaryReaderQuotas.Max.MaxBytesPerRead;
					xmlDictionaryReaderQuotas.MaxDepth = XmlDictionaryReaderQuotas.Max.MaxDepth;
					xmlDictionaryReaderQuotas.MaxNameTableCharCount = XmlDictionaryReaderQuotas.Max.MaxNameTableCharCount;
					xmlDictionaryReaderQuotas.MaxStringContentLength = XmlDictionaryReaderQuotas.Max.MaxStringContentLength;
				}
			}
		}
	}

	private static void SetMaxReceivedMessageSize(Binding binding, int overrideMax)
	{
		if (binding is WSHttpBindingBase wSHttpBindingBase)
		{
			wSHttpBindingBase.MaxReceivedMessageSize = overrideMax;
			if (binding is WSFederationHttpBinding { Security: not null } wSFederationHttpBinding && wSFederationHttpBinding.Security.Message != null && wSFederationHttpBinding.Security.Message.IssuerBinding != null)
			{
				SetMaxReceivedMessageSize(wSFederationHttpBinding.Security.Message.IssuerBinding, overrideMax);
			}
			return;
		}
		if (binding is CustomBinding { Elements: var elements })
		{
			{
				foreach (BindingElement item in elements)
				{
					if (item is TransportBindingElement transportBindingElement)
					{
						transportBindingElement.MaxReceivedMessageSize = overrideMax;
					}
					else if (item is SecurityBindingElement securityBindingElement)
					{
						SetReceivedMessageSizeOnSecurityBindingElement(securityBindingElement, overrideMax);
					}
					else if (item is MessageEncodingBindingElement messageEncodingBindingElement && messageEncodingBindingElement is MtomMessageEncodingBindingElement mtomMessageEncodingBindingElement)
					{
						mtomMessageEncodingBindingElement.MaxBufferSize = overrideMax;
					}
				}
				return;
			}
		}
		if (binding is BasicHttpBinding basicHttpBinding)
		{
			basicHttpBinding.MaxReceivedMessageSize = overrideMax;
			basicHttpBinding.MaxBufferSize = overrideMax;
		}
		else if (binding is WebHttpBinding webHttpBinding)
		{
			webHttpBinding.MaxReceivedMessageSize = overrideMax;
			webHttpBinding.MaxBufferSize = overrideMax;
		}
		else if (binding is NetTcpBinding netTcpBinding)
		{
			netTcpBinding.MaxReceivedMessageSize = overrideMax;
			netTcpBinding.MaxBufferSize = overrideMax;
		}
		else if (binding is NetNamedPipeBinding netNamedPipeBinding)
		{
			netNamedPipeBinding.MaxReceivedMessageSize = overrideMax;
			netNamedPipeBinding.MaxBufferSize = overrideMax;
		}
		else if (binding is MsmqBindingBase msmqBindingBase)
		{
			msmqBindingBase.MaxReceivedMessageSize = overrideMax;
		}
		else if (binding is WSDualHttpBinding wSDualHttpBinding)
		{
			wSDualHttpBinding.MaxReceivedMessageSize = overrideMax;
		}
	}

	private static void SetReceivedMessageSizeOnSecurityBindingElement(SecurityBindingElement securityBindingElement, int size)
	{
		if (securityBindingElement is SymmetricSecurityBindingElement symmetricSecurityBindingElement)
		{
			SetReceivedMessageSizeOnProtectionTokenParameters(symmetricSecurityBindingElement.ProtectionTokenParameters, size);
		}
		else if (securityBindingElement is AsymmetricSecurityBindingElement asymmetricSecurityBindingElement)
		{
			SetReceivedMessageSizeOnProtectionTokenParameters(asymmetricSecurityBindingElement.RecipientTokenParameters, size);
		}
	}

	private static void SetReceivedMessageSizeOnProtectionTokenParameters(SecurityTokenParameters tokenParameters, int size)
	{
		if (tokenParameters is IssuedSecurityTokenParameters { IssuerBinding: not null } issuedSecurityTokenParameters)
		{
			SetMaxReceivedMessageSize(issuedSecurityTokenParameters.IssuerBinding, size);
		}
		else if (tokenParameters is SecureConversationSecurityTokenParameters secureConversationSecurityTokenParameters)
		{
			SetReceivedMessageSizeOnSecurityBindingElement(secureConversationSecurityTokenParameters.BootstrapSecurityBindingElement, size);
		}
	}
}
