using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Security.Authentication;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using System.Text;
using System.Web.Services.Description;
using System.Web.Services.Discovery;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class WcfProxyGenerator : MarshalByRefObject
{
	private static WcfProxyGenerator instance = new WcfProxyGenerator();

	private Configuration configuration;

	private int maxMetadataSizeLimit;

	public static WcfProxyGenerator Instance => instance;

	private WcfProxyGenerator()
	{
		try
		{
			ULS.SendTraceTag(1630892916u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opening machine configuration");
			configuration = ConfigurationManager.OpenMachineConfiguration();
		}
		catch (ConfigurationErrorsException ex)
		{
			ULS.SendTraceTag(1630892917u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error opening machine configuration {0}", ex.ToString());
			throw;
		}
	}

	public virtual object[] GenerateProxyAssemblyInfo(Uri[] metadataDocumentUrl, MetadataDiscoveryMode metadataDiscoveryMode, string proxyNamespaceName, Uri webProxyUri, WcfAuthenticationMode authenticationMode, WcfSerializerMode serializerMode, bool referKnownTypes, bool ignoreCertificateErrors, string username, string password, int maxMetadataSize)
	{
		if (metadataDocumentUrl == null)
		{
			throw new ArgumentNullException("metadataDocumentUrl");
		}
		if (string.IsNullOrEmpty(proxyNamespaceName))
		{
			throw new ArgumentNullException("proxyNamespaceName");
		}
		SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
		maxMetadataSizeLimit = maxMetadataSize;
		if (SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool? == true)
		{
			bool flag = true;
			foreach (Uri serverUrl in metadataDocumentUrl)
			{
				if (CommonUtility.IsIntranetAddress(serverUrl))
				{
					ULS.SendTraceTag(2171226u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Intranet calls are not allowed in the Farm level setting. Blocking the intranet calls");
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ProxyGeneration_IntranetAddressBlocked"));
				}
				ULS.SendTraceTag(2171227u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "It's a internet BCS method call. Allowing the server to make the call.");
			}
		}
		MetadataSet metadataSet = DiscoverMetadataSet(metadataDocumentUrl, metadataDiscoveryMode, webProxyUri, authenticationMode, ignoreCertificateErrors, username, password, maxMetadataSize);
		string sourceCode = null;
		Assembly proxyAssembly = GenerateProxyAssembly(metadataSet, serializerMode, proxyNamespaceName, null, referKnownTypes, out sourceCode);
		if (string.IsNullOrEmpty(proxyAssembly.Location))
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs0"));
		}
		ULS.SendTraceTag(1630892914u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Trying to read generated assembly's binary data from filesystem");
		FileStream fs = null;
		byte[] array = null;
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				fs = new FileStream(proxyAssembly.Location, FileMode.Open, FileAccess.Read);
			});
			array = new byte[fs.Length];
			if (fs.Length >= int.MaxValue)
			{
				throw new OverflowException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs1"), new object[1] { int.MaxValue }));
			}
			fs.Read(array, 0, (int)fs.Length);
		}
		finally
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				if (fs != null)
				{
					fs.Close();
				}
			});
		}
		return new object[3] { array, proxyAssembly.Location, sourceCode };
	}

	internal static MetadataSet DiscoverMetadataSet(Uri[] metadataDocumentUris, MetadataDiscoveryMode mexDiscoveryMode)
	{
		return DiscoverMetadataSet(metadataDocumentUris, mexDiscoveryMode, null, WcfAuthenticationMode.PassThrough, ignoreCertificateErrors: false, null, null);
	}

	internal static MetadataSet DiscoverMetadataSet(Uri[] metadataDocumentUris, MetadataDiscoveryMode mexDiscoveryMode, bool ignoreCertificateErrors)
	{
		return DiscoverMetadataSet(metadataDocumentUris, mexDiscoveryMode, null, WcfAuthenticationMode.PassThrough, ignoreCertificateErrors, null, null);
	}

	private Assembly GenerateProxyAssembly(MetadataSet metadataSet, WcfSerializerMode serializerMode, string proxyNamespaceName, string assemblyName, bool referKnownTypes, out string sourceCode)
	{
		MetadataSetAssemblyGenerator metadataSetAssemblyGenerator = new MetadataSetAssemblyGenerator(configuration, metadataSet, serializerMode, proxyNamespaceName, assemblyName, referKnownTypes, maxMetadataSizeLimit);
		Assembly assembly = null;
		try
		{
			ULS.SendTraceTag(1731491694u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating proxy assembly using IFieldAccessor.");
			return metadataSetAssemblyGenerator.Generate(generateFieldAccessor: true, out sourceCode);
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(1731491695u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Proxy assembly generation with IFieldAccessor failed. Reverting to proxy generation without IFieldAccessor.");
			return metadataSetAssemblyGenerator.Generate(generateFieldAccessor: false, out sourceCode);
		}
	}

	private static MetadataSet DiscoverMetadataSet(Uri[] metadataDocumentUris, MetadataDiscoveryMode mexDiscoveryMode, Uri webProxyUri, WcfAuthenticationMode authenticationMode, bool ignoreCertificateErrors, string username, string password, int maxMetadataSize = -1)
	{
		MetadataSet metadataSet = null;
		ULS.SendTraceTag(1630892919u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using metadata discovery mode '{0}' to discover MetadataSet.", mexDiscoveryMode);
		ICredentials wsdlCredentials = GetWsdlCredentials(authenticationMode, username, password);
		if (ignoreCertificateErrors)
		{
			ServerCertificateValidator.Instance.AddIgnore(metadataDocumentUris[0]);
		}
		try
		{
			return mexDiscoveryMode switch
			{
				MetadataDiscoveryMode.WsMetadataExchange => DiscoverMetadataSetUsingWsMetadataExchange(metadataDocumentUris[0], webProxyUri, authenticationMode, wsdlCredentials, maxMetadataSize), 
				MetadataDiscoveryMode.Disco => DiscoverMetadataSetUsingDisco(metadataDocumentUris, webProxyUri, wsdlCredentials), 
				_ => throw new InvalidProgramException("Should never reach here."), 
			};
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(1718171234u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Metadata discovery failed with the following error: {0}.", ex);
			throw;
		}
		catch (MessageSecurityException ex2)
		{
			ULS.SendTraceTag(1718171235u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Metadata discovery failed with the following error: {0}.", ex2);
			throw;
		}
	}

	private static ICredentials GetWsdlCredentials(WcfAuthenticationMode authenticationMode, string username, string password)
	{
		ICredentials result = CredentialCache.DefaultNetworkCredentials;
		if (authenticationMode.Equals(WcfAuthenticationMode.Credentials) || authenticationMode.Equals(WcfAuthenticationMode.WindowsCredentials) || authenticationMode.Equals(WcfAuthenticationMode.DigestCredentials))
		{
			if (username == null || password == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
			}
			if (authenticationMode == WcfAuthenticationMode.Credentials)
			{
				result = new NetworkCredential(username, password);
			}
			else
			{
				string[] array = username.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length < 2)
				{
					throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_BadSsoUsernameCredential"));
				}
				string userName = array[1].Trim();
				string domain = array[0].Trim();
				result = new NetworkCredential(userName, password, domain);
			}
		}
		return result;
	}

	private static void AddDocumentToSet(ref MetadataSet metadataSet, object document)
	{
		if (document is System.Web.Services.Description.ServiceDescription serviceDescription)
		{
			metadataSet.MetadataSections.Add(MetadataSection.CreateFromServiceDescription(serviceDescription));
			return;
		}
		if (document is XmlSchema schema)
		{
			metadataSet.MetadataSections.Add(MetadataSection.CreateFromSchema(schema));
			return;
		}
		if (document is XmlElement policy && IsPolicyElement(policy))
		{
			metadataSet.MetadataSections.Add(MetadataSection.CreateFromPolicy(policy, null));
			return;
		}
		MetadataSection metadataSection = new MetadataSection();
		metadataSection.Metadata = document;
		metadataSet.MetadataSections.Add(metadataSection);
	}

	private static bool IsPolicyElement(XmlElement policy)
	{
		if (!(policy.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/09/policy") && !(policy.NamespaceURI == "http://www.w3.org/ns/ws-policy"))
		{
			return false;
		}
		return policy.LocalName == "Policy";
	}

	private static MetadataSet DiscoverMetadataSetUsingWsMetadataExchange(Uri metadataExchangeUri, Uri webProxyUri, WcfAuthenticationMode authenticationMode, ICredentials credentials, int maxMetadataSize)
	{
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		MetadataSet metadataSet = null;
		System.ServiceModel.Channels.Binding binding = CreateMexBinding(authenticationMode, metadataExchangeUri, webProxyUri);
		BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
		bindingConfigurator.SetMaxBindingProperties();
		if (maxMetadataSize > 0)
		{
			bindingConfigurator.OverrideMaxReceivedMessageSize(maxMetadataSize);
		}
		MetadataExchangeClient metadataExchangeClient = new MetadataExchangeClient(binding);
		metadataExchangeClient.ResolveMetadataReferences = true;
		metadataExchangeClient.HttpCredentials = credentials;
		NetworkCredential networkCredential = credentials as NetworkCredential;
		switch (authenticationMode)
		{
		case WcfAuthenticationMode.Credentials:
			metadataExchangeClient.SoapCredentials.UserName.UserName = networkCredential.UserName;
			metadataExchangeClient.SoapCredentials.UserName.Password = networkCredential.Password;
			break;
		case WcfAuthenticationMode.WindowsCredentials:
			metadataExchangeClient.SoapCredentials.Windows.ClientCredential = networkCredential;
			break;
		case WcfAuthenticationMode.DigestCredentials:
			metadataExchangeClient.SoapCredentials.HttpDigest.ClientCredential.UserName = networkCredential.UserName;
			metadataExchangeClient.SoapCredentials.HttpDigest.ClientCredential.Password = networkCredential.Password;
			metadataExchangeClient.SoapCredentials.HttpDigest.ClientCredential.Domain = networkCredential.Domain;
			break;
		}
		metadataExchangeClient.OperationTimeout = TimeSpan.FromMinutes(5.0);
		EndpointAddress address = new EndpointAddress(metadataExchangeUri);
		try
		{
			return metadataExchangeClient.GetMetadata(address);
		}
		catch (InvalidOperationException ex)
		{
			if (ex.InnerException is MessageSecurityException ex2)
			{
				ULS.SendTraceTag(1714843756u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				throw ex2;
			}
			if (ex.InnerException is SecurityNegotiationException { InnerException: not null } ex3 && ex3.InnerException.InnerException != null && ex3.InnerException.InnerException is AuthenticationException)
			{
				throw new InvalidOperationException(ex3.InnerException.InnerException.Message, ex3);
			}
			WebException exception = null;
			if (ex.InnerException is TimeoutException { InnerException: not null } ex4 && ex4.InnerException.InnerException != null && ex4.InnerException.InnerException is WebException)
			{
				exception = ex4.InnerException.InnerException as WebException;
			}
			else if (ex.InnerException is ProtocolException { InnerException: not null } ex5 && ex5.InnerException is WebException)
			{
				exception = ex5.InnerException as WebException;
			}
			if (ex.InnerException is CommunicationException { InnerException: not null, InnerException: QuotaExceededException })
			{
				throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxMetadataSizeExceededError"), new object[1] { maxMetadataSize }));
			}
			WcfSystemUtility.RaiseRetriableExceptionForQualifyingErrors(exception);
			ULS.SendTraceTag(1630892920u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
			throw;
		}
		catch (TimeoutException ex7)
		{
			ULS.SendTraceTag(1630892921u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex7.ToString());
			throw;
		}
		catch (FaultException ex8)
		{
			ULS.SendTraceTag(1630892922u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex8.ToString());
			throw;
		}
		catch (CommunicationException ex9)
		{
			ULS.SendTraceTag(1630893104u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex9.ToString());
			throw;
		}
	}

	private static MetadataSet DiscoverMetadataSetUsingDisco(Uri[] metadataDocumentUris, Uri webProxyUri, ICredentials credentials)
	{
		MetadataSet metadataSet = new MetadataSet();
		using DiscoveryClientProtocol discoveryClientProtocol = new DiscoveryClientProtocol();
		if (webProxyUri != null)
		{
			WebProxy proxy = new WebProxy(webProxyUri);
			discoveryClientProtocol.Proxy = proxy;
		}
		discoveryClientProtocol.Credentials = credentials;
		discoveryClientProtocol.AllowAutoRedirect = true;
		foreach (Uri uri in metadataDocumentUris)
		{
			ULS.SendTraceTag(1630893105u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Trying to discover service document at '" + uri.ToString() + "'");
			try
			{
				discoveryClientProtocol.DiscoverAny(uri.AbsoluteUri);
			}
			catch (WebException ex)
			{
				if (ex.InnerException is WebException ex2)
				{
					switch (ex2.Status)
					{
					case WebExceptionStatus.ProtocolError:
						if (ex2.Response is HttpWebResponse { StatusCode: HttpStatusCode.Unauthorized })
						{
							throw ex2;
						}
						WcfSystemUtility.RaiseRetriableExceptionForQualifyingErrors(ex2);
						break;
					case WebExceptionStatus.TrustFailure:
						if (ex2.InnerException is AuthenticationException ex3)
						{
							throw new InvalidOperationException(ex3.Message, ex3);
						}
						break;
					}
				}
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfProxyGenerator_cs1"), new object[1] { uri.AbsoluteUri }), ex);
			}
			catch (InvalidOperationException ex4)
			{
				ULS.SendTraceTag(1630893106u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to discover : {0}", ex4.ToString());
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfProxyGenerator_cs1"), new object[1] { uri.AbsoluteUri }), ex4);
			}
		}
		discoveryClientProtocol.ResolveAll();
		foreach (object value in discoveryClientProtocol.Documents.Values)
		{
			AddDocumentToSet(ref metadataSet, value);
		}
		return metadataSet;
	}

	private static MetadataSet DiscoverMetadataSetUsingMetadataDocument(Uri metadataDocumentUri)
	{
		MetadataSet metadataSet = null;
		ULS.SendTraceTag(1630893107u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading serialized metadata document at '{0}'", metadataDocumentUri.ToString());
		try
		{
			using XmlReader reader = XmlReader.Create(metadataDocumentUri.AbsoluteUri);
			return MetadataSet.ReadFrom(reader);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1630893108u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
			throw;
		}
		catch (SecurityException ex2)
		{
			ULS.SendTraceTag(1630893109u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
			throw;
		}
	}

	private static System.ServiceModel.Channels.Binding CreateMexBinding(WcfAuthenticationMode authenticationMode, Uri metadataExchangeUri, Uri webProxyUri)
	{
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		System.ServiceModel.Channels.Binding binding = null;
		switch (metadataExchangeUri.Scheme)
		{
		case "http":
			switch (authenticationMode)
			{
			case WcfAuthenticationMode.WindowsCredentials:
			{
				BasicHttpBinding basicHttpBinding3 = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly);
				basicHttpBinding3.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
				binding = basicHttpBinding3;
				break;
			}
			case WcfAuthenticationMode.DigestCredentials:
			{
				BasicHttpBinding basicHttpBinding2 = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly);
				basicHttpBinding2.Security.Transport.ClientCredentialType = HttpClientCredentialType.Digest;
				binding = basicHttpBinding2;
				break;
			}
			case WcfAuthenticationMode.Credentials:
			{
				BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly);
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
				binding = basicHttpBinding;
				break;
			}
			default:
				binding = MetadataExchangeBindings.CreateMexHttpBinding();
				break;
			}
			break;
		case "https":
		{
			WSHttpBinding wSHttpBinding = null;
			switch (authenticationMode)
			{
			case WcfAuthenticationMode.WindowsCredentials:
				wSHttpBinding = new WSHttpBinding(SecurityMode.Transport);
				wSHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
				break;
			case WcfAuthenticationMode.DigestCredentials:
				wSHttpBinding = new WSHttpBinding(SecurityMode.Transport);
				wSHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Digest;
				break;
			case WcfAuthenticationMode.Credentials:
				wSHttpBinding = new WSHttpBinding(SecurityMode.Transport);
				wSHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
				break;
			default:
				wSHttpBinding = MetadataExchangeBindings.CreateMexHttpsBinding() as WSHttpBinding;
				break;
			}
			binding = wSHttpBinding;
			break;
		}
		case "net.tcp":
			binding = MetadataExchangeBindings.CreateMexTcpBinding();
			break;
		case "net.pipe":
			binding = MetadataExchangeBindings.CreateMexNamedPipeBinding();
			break;
		default:
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_InvalidMexUrlScheme"), new object[2] { "WcfMexDocumentUrl", metadataExchangeUri.Scheme }));
		}
		BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
		bindingConfigurator.InitializeWebProxy(webProxyUri);
		return binding;
	}

	internal static string GetAssemblyEmbeddedNamespace(string proxyNamespaceName)
	{
		if (string.IsNullOrEmpty(proxyNamespaceName))
		{
			throw new ArgumentNullException("proxyNamespaceName");
		}
		CodeDomProvider codeDomProvider = CodeDomProvider.CreateProvider("CSharp");
		string text = "Internal__AutoGenerated_" + proxyNamespaceName;
		string[] array = text.Split('.');
		List<string> list = new List<string>();
		string[] array2 = array;
		foreach (string value in array2)
		{
			string item = codeDomProvider.CreateEscapedIdentifier(value);
			if (!codeDomProvider.IsValidIdentifier(value))
			{
				throw new ArgumentException("Invalid proxyNamespaceName");
			}
			list.Add(item);
		}
		return string.Join(".", list);
	}

	internal static string GetAssemblyEmbeddedWsdl(Assembly proxyAssembly, string proxyNamespaceName)
	{
		string name = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
		{
			GetAssemblyEmbeddedNamespace(proxyNamespaceName),
			"WsdlMetadataImport"
		});
		Type type = proxyAssembly.GetType(name, throwOnError: false);
		if (type == null)
		{
			ULS.SendTraceTag(1664645754u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Cached proxy assembly did not contain stored metadata string in expected location");
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
		}
		FieldInfo field = type.GetField("wsdlString");
		if (field == null)
		{
			ULS.SendTraceTag(1664692272u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Could not retrieve metadata information from stored proxy");
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
		}
		string s = (string)field.GetValue(null);
		return Encoding.Unicode.GetString(Convert.FromBase64String(s));
	}
}
