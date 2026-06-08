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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B3 RID: 14259
	internal class WcfProxyGenerator : MarshalByRefObject
	{
		// Token: 0x06021027 RID: 135207 RVA: 0x00B71F8C File Offset: 0x00B7018C
		private WcfProxyGenerator()
		{
			try
			{
				ULS.SendTraceTag(1630892916U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Opening machine configuration");
				this.configuration = ConfigurationManager.OpenMachineConfiguration();
			}
			catch (ConfigurationErrorsException ex)
			{
				ULS.SendTraceTag(1630892917U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Error opening machine configuration {0}", new object[] { ex.ToString() });
				throw;
			}
		}

		// Token: 0x1700A7A5 RID: 42917
		// (get) Token: 0x06021028 RID: 135208 RVA: 0x00B71FFC File Offset: 0x00B701FC
		public static WcfProxyGenerator Instance
		{
			get
			{
				return WcfProxyGenerator.instance;
			}
		}

		// Token: 0x06021029 RID: 135209 RVA: 0x00B7203C File Offset: 0x00B7023C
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
			this.maxMetadataSizeLimit = maxMetadataSize;
			if (SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool? == true)
			{
				foreach (Uri uri in metadataDocumentUrl)
				{
					bool flag = CommonUtility.IsIntranetAddress(uri);
					if (flag)
					{
						ULS.SendTraceTag(2171226U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Intranet calls are not allowed in the Farm level setting. Blocking the intranet calls");
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_ProxyGeneration_IntranetAddressBlocked"));
					}
					ULS.SendTraceTag(2171227U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "It's a internet BCS method call. Allowing the server to make the call.");
				}
			}
			MetadataSet metadataSet = WcfProxyGenerator.DiscoverMetadataSet(metadataDocumentUrl, metadataDiscoveryMode, webProxyUri, authenticationMode, ignoreCertificateErrors, username, password, maxMetadataSize);
			string text = null;
			Assembly proxyAssembly = this.GenerateProxyAssembly(metadataSet, serializerMode, proxyNamespaceName, null, referKnownTypes, out text);
			if (string.IsNullOrEmpty(proxyAssembly.Location))
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs0"));
			}
			ULS.SendTraceTag(1630892914U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Trying to read generated assembly's binary data from filesystem");
			FileStream fs = null;
			byte[] array = null;
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					fs = new FileStream(proxyAssembly.Location, FileMode.Open, FileAccess.Read);
				});
				array = new byte[fs.Length];
				if (fs.Length >= 2147483647L)
				{
					throw new OverflowException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs1"), new object[] { int.MaxValue }));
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
			return new object[] { array, proxyAssembly.Location, text };
		}

		// Token: 0x0602102A RID: 135210 RVA: 0x00B72288 File Offset: 0x00B70488
		internal static MetadataSet DiscoverMetadataSet(Uri[] metadataDocumentUris, MetadataDiscoveryMode mexDiscoveryMode)
		{
			return WcfProxyGenerator.DiscoverMetadataSet(metadataDocumentUris, mexDiscoveryMode, null, WcfAuthenticationMode.PassThrough, false, null, null, -1);
		}

		// Token: 0x0602102B RID: 135211 RVA: 0x00B72297 File Offset: 0x00B70497
		internal static MetadataSet DiscoverMetadataSet(Uri[] metadataDocumentUris, MetadataDiscoveryMode mexDiscoveryMode, bool ignoreCertificateErrors)
		{
			return WcfProxyGenerator.DiscoverMetadataSet(metadataDocumentUris, mexDiscoveryMode, null, WcfAuthenticationMode.PassThrough, ignoreCertificateErrors, null, null, -1);
		}

		// Token: 0x0602102C RID: 135212 RVA: 0x00B722A8 File Offset: 0x00B704A8
		private Assembly GenerateProxyAssembly(MetadataSet metadataSet, WcfSerializerMode serializerMode, string proxyNamespaceName, string assemblyName, bool referKnownTypes, out string sourceCode)
		{
			MetadataSetAssemblyGenerator metadataSetAssemblyGenerator = new MetadataSetAssemblyGenerator(this.configuration, metadataSet, serializerMode, proxyNamespaceName, assemblyName, referKnownTypes, this.maxMetadataSizeLimit);
			Assembly assembly = null;
			try
			{
				ULS.SendTraceTag(1731491694U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating proxy assembly using IFieldAccessor.");
				assembly = metadataSetAssemblyGenerator.Generate(true, out sourceCode);
			}
			catch (InvalidOperationException)
			{
				ULS.SendTraceTag(1731491695U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Proxy assembly generation with IFieldAccessor failed. Reverting to proxy generation without IFieldAccessor.");
				assembly = metadataSetAssemblyGenerator.Generate(false, out sourceCode);
			}
			return assembly;
		}

		// Token: 0x0602102D RID: 135213 RVA: 0x00B72328 File Offset: 0x00B70528
		private static MetadataSet DiscoverMetadataSet(Uri[] metadataDocumentUris, MetadataDiscoveryMode mexDiscoveryMode, Uri webProxyUri, WcfAuthenticationMode authenticationMode, bool ignoreCertificateErrors, string username, string password, int maxMetadataSize = -1)
		{
			MetadataSet metadataSet = null;
			ULS.SendTraceTag(1630892919U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using metadata discovery mode '{0}' to discover MetadataSet.", new object[] { mexDiscoveryMode });
			ICredentials wsdlCredentials = WcfProxyGenerator.GetWsdlCredentials(authenticationMode, username, password);
			if (ignoreCertificateErrors)
			{
				ServerCertificateValidator.Instance.AddIgnore(metadataDocumentUris[0]);
			}
			try
			{
				if (mexDiscoveryMode != MetadataDiscoveryMode.WsMetadataExchange)
				{
					if (mexDiscoveryMode != MetadataDiscoveryMode.Disco)
					{
						throw new InvalidProgramException("Should never reach here.");
					}
					metadataSet = WcfProxyGenerator.DiscoverMetadataSetUsingDisco(metadataDocumentUris, webProxyUri, wsdlCredentials);
				}
				else
				{
					metadataSet = WcfProxyGenerator.DiscoverMetadataSetUsingWsMetadataExchange(metadataDocumentUris[0], webProxyUri, authenticationMode, wsdlCredentials, maxMetadataSize);
				}
			}
			catch (WebException ex)
			{
				ULS.SendTraceTag(1718171234U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Metadata discovery failed with the following error: {0}.", new object[] { ex });
				throw;
			}
			catch (MessageSecurityException ex2)
			{
				ULS.SendTraceTag(1718171235U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Metadata discovery failed with the following error: {0}.", new object[] { ex2 });
				throw;
			}
			return metadataSet;
		}

		// Token: 0x0602102E RID: 135214 RVA: 0x00B72424 File Offset: 0x00B70624
		private static ICredentials GetWsdlCredentials(WcfAuthenticationMode authenticationMode, string username, string password)
		{
			ICredentials credentials = CredentialCache.DefaultNetworkCredentials;
			if (authenticationMode.Equals(WcfAuthenticationMode.Credentials) || authenticationMode.Equals(WcfAuthenticationMode.WindowsCredentials) || authenticationMode.Equals(WcfAuthenticationMode.DigestCredentials))
			{
				if (username == null || password == null)
				{
					throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
				}
				if (authenticationMode == WcfAuthenticationMode.Credentials)
				{
					credentials = new NetworkCredential(username, password);
				}
				else
				{
					string[] array = username.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length < 2)
					{
						throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_BadSsoUsernameCredential"));
					}
					string text = array[1].Trim();
					string text2 = array[0].Trim();
					credentials = new NetworkCredential(text, password, text2);
				}
			}
			return credentials;
		}

		// Token: 0x0602102F RID: 135215 RVA: 0x00B724E8 File Offset: 0x00B706E8
		private static void AddDocumentToSet(ref MetadataSet metadataSet, object document)
		{
			global::System.Web.Services.Description.ServiceDescription serviceDescription;
			if ((serviceDescription = document as global::System.Web.Services.Description.ServiceDescription) != null)
			{
				metadataSet.MetadataSections.Add(MetadataSection.CreateFromServiceDescription(serviceDescription));
				return;
			}
			XmlSchema xmlSchema;
			if ((xmlSchema = document as XmlSchema) != null)
			{
				metadataSet.MetadataSections.Add(MetadataSection.CreateFromSchema(xmlSchema));
				return;
			}
			XmlElement xmlElement;
			if ((xmlElement = document as XmlElement) != null && WcfProxyGenerator.IsPolicyElement(xmlElement))
			{
				metadataSet.MetadataSections.Add(MetadataSection.CreateFromPolicy(xmlElement, null));
				return;
			}
			MetadataSection metadataSection = new MetadataSection();
			metadataSection.Metadata = document;
			metadataSet.MetadataSections.Add(metadataSection);
		}

		// Token: 0x06021030 RID: 135216 RVA: 0x00B7256F File Offset: 0x00B7076F
		private static bool IsPolicyElement(XmlElement policy)
		{
			return (policy.NamespaceURI == "http://schemas.xmlsoap.org/ws/2004/09/policy" || policy.NamespaceURI == "http://www.w3.org/ns/ws-policy") && policy.LocalName == "Policy";
		}

		// Token: 0x06021031 RID: 135217 RVA: 0x00B725A8 File Offset: 0x00B707A8
		private static MetadataSet DiscoverMetadataSetUsingWsMetadataExchange(Uri metadataExchangeUri, Uri webProxyUri, WcfAuthenticationMode authenticationMode, ICredentials credentials, int maxMetadataSize)
		{
			MetadataSet metadataSet = null;
			global::System.ServiceModel.Channels.Binding binding = WcfProxyGenerator.CreateMexBinding(authenticationMode, metadataExchangeUri, webProxyUri);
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
			if (authenticationMode == WcfAuthenticationMode.Credentials)
			{
				metadataExchangeClient.SoapCredentials.UserName.UserName = networkCredential.UserName;
				metadataExchangeClient.SoapCredentials.UserName.Password = networkCredential.Password;
			}
			else if (authenticationMode == WcfAuthenticationMode.WindowsCredentials)
			{
				metadataExchangeClient.SoapCredentials.Windows.ClientCredential = networkCredential;
			}
			else if (authenticationMode == WcfAuthenticationMode.DigestCredentials)
			{
				metadataExchangeClient.SoapCredentials.HttpDigest.ClientCredential.UserName = networkCredential.UserName;
				metadataExchangeClient.SoapCredentials.HttpDigest.ClientCredential.Password = networkCredential.Password;
				metadataExchangeClient.SoapCredentials.HttpDigest.ClientCredential.Domain = networkCredential.Domain;
			}
			metadataExchangeClient.OperationTimeout = TimeSpan.FromMinutes(5.0);
			EndpointAddress endpointAddress = new EndpointAddress(metadataExchangeUri, new AddressHeader[0]);
			try
			{
				metadataSet = metadataExchangeClient.GetMetadata(endpointAddress);
			}
			catch (InvalidOperationException ex)
			{
				MessageSecurityException ex2 = ex.InnerException as MessageSecurityException;
				if (ex2 != null)
				{
					ULS.SendTraceTag(1714843756U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
					throw ex2;
				}
				SecurityNegotiationException ex3 = ex.InnerException as SecurityNegotiationException;
				if (ex3 != null && ex3.InnerException != null && ex3.InnerException.InnerException != null && ex3.InnerException.InnerException is global::System.Security.Authentication.AuthenticationException)
				{
					throw new InvalidOperationException(ex3.InnerException.InnerException.Message, ex3);
				}
				WebException ex4 = null;
				TimeoutException ex5 = ex.InnerException as TimeoutException;
				if (ex5 != null && ex5.InnerException != null && ex5.InnerException.InnerException != null && ex5.InnerException.InnerException is WebException)
				{
					ex4 = ex5.InnerException.InnerException as WebException;
				}
				else
				{
					ProtocolException ex6 = ex.InnerException as ProtocolException;
					if (ex6 != null && ex6.InnerException != null && ex6.InnerException is WebException)
					{
						ex4 = ex6.InnerException as WebException;
					}
				}
				CommunicationException ex7 = ex.InnerException as CommunicationException;
				if (ex7 != null && ex7.InnerException != null)
				{
					QuotaExceededException ex8 = ex7.InnerException as QuotaExceededException;
					if (ex8 != null)
					{
						throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("BCSApplicationProxy_MaxMetadataSizeExceededError"), new object[] { maxMetadataSize }));
					}
				}
				WcfSystemUtility.RaiseRetriableExceptionForQualifyingErrors(ex4);
				ULS.SendTraceTag(1630892920U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
				throw;
			}
			catch (TimeoutException ex9)
			{
				ULS.SendTraceTag(1630892921U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex9.ToString());
				throw;
			}
			catch (FaultException ex10)
			{
				ULS.SendTraceTag(1630892922U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex10.ToString());
				throw;
			}
			catch (CommunicationException ex11)
			{
				ULS.SendTraceTag(1630893104U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex11.ToString());
				throw;
			}
			return metadataSet;
		}

		// Token: 0x06021032 RID: 135218 RVA: 0x00B72918 File Offset: 0x00B70B18
		private static MetadataSet DiscoverMetadataSetUsingDisco(Uri[] metadataDocumentUris, Uri webProxyUri, ICredentials credentials)
		{
			MetadataSet metadataSet = new MetadataSet();
			using (DiscoveryClientProtocol discoveryClientProtocol = new DiscoveryClientProtocol())
			{
				if (webProxyUri != null)
				{
					WebProxy webProxy = new WebProxy(webProxyUri);
					discoveryClientProtocol.Proxy = webProxy;
				}
				discoveryClientProtocol.Credentials = credentials;
				discoveryClientProtocol.AllowAutoRedirect = true;
				foreach (Uri uri in metadataDocumentUris)
				{
					ULS.SendTraceTag(1630893105U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Trying to discover service document at '" + uri.ToString() + "'");
					try
					{
						discoveryClientProtocol.DiscoverAny(uri.AbsoluteUri);
					}
					catch (WebException ex)
					{
						WebException ex2 = ex.InnerException as WebException;
						if (ex2 != null)
						{
							switch (ex2.Status)
							{
							case WebExceptionStatus.ProtocolError:
							{
								HttpWebResponse httpWebResponse = ex2.Response as HttpWebResponse;
								if (httpWebResponse != null && httpWebResponse.StatusCode == HttpStatusCode.Unauthorized)
								{
									throw ex2;
								}
								WcfSystemUtility.RaiseRetriableExceptionForQualifyingErrors(ex2);
								break;
							}
							case WebExceptionStatus.TrustFailure:
							{
								global::System.Security.Authentication.AuthenticationException ex3 = ex2.InnerException as global::System.Security.Authentication.AuthenticationException;
								if (ex3 != null)
								{
									throw new InvalidOperationException(ex3.Message, ex3);
								}
								break;
							}
							}
						}
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfProxyGenerator_cs1"), new object[] { uri.AbsoluteUri }), ex);
					}
					catch (InvalidOperationException ex4)
					{
						ULS.SendTraceTag(1630893106U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to discover : {0}", new object[] { ex4.ToString() });
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfProxyGenerator_cs1"), new object[] { uri.AbsoluteUri }), ex4);
					}
				}
				discoveryClientProtocol.ResolveAll();
				foreach (object obj in discoveryClientProtocol.Documents.Values)
				{
					WcfProxyGenerator.AddDocumentToSet(ref metadataSet, obj);
				}
			}
			return metadataSet;
		}

		// Token: 0x06021033 RID: 135219 RVA: 0x00B72B88 File Offset: 0x00B70D88
		private static MetadataSet DiscoverMetadataSetUsingMetadataDocument(Uri metadataDocumentUri)
		{
			MetadataSet metadataSet = null;
			ULS.SendTraceTag(1630893107U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading serialized metadata document at '{0}'", new object[] { metadataDocumentUri.ToString() });
			try
			{
				using (XmlReader xmlReader = XmlReader.Create(metadataDocumentUri.AbsoluteUri))
				{
					metadataSet = MetadataSet.ReadFrom(xmlReader);
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(1630893108U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
				throw;
			}
			catch (SecurityException ex2)
			{
				ULS.SendTraceTag(1630893109U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
				throw;
			}
			return metadataSet;
		}

		// Token: 0x06021034 RID: 135220 RVA: 0x00B72C40 File Offset: 0x00B70E40
		private static global::System.ServiceModel.Channels.Binding CreateMexBinding(WcfAuthenticationMode authenticationMode, Uri metadataExchangeUri, Uri webProxyUri)
		{
			string scheme;
			if ((scheme = metadataExchangeUri.Scheme) != null)
			{
				global::System.ServiceModel.Channels.Binding binding;
				if (!(scheme == "http"))
				{
					if (!(scheme == "https"))
					{
						if (!(scheme == "net.tcp"))
						{
							if (!(scheme == "net.pipe"))
							{
								goto IL_014E;
							}
							binding = MetadataExchangeBindings.CreateMexNamedPipeBinding();
						}
						else
						{
							binding = MetadataExchangeBindings.CreateMexTcpBinding();
						}
					}
					else
					{
						WSHttpBinding wshttpBinding;
						if (authenticationMode == WcfAuthenticationMode.WindowsCredentials)
						{
							wshttpBinding = new WSHttpBinding(SecurityMode.Transport);
							wshttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
						}
						else if (authenticationMode == WcfAuthenticationMode.DigestCredentials)
						{
							wshttpBinding = new WSHttpBinding(SecurityMode.Transport);
							wshttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Digest;
						}
						else if (authenticationMode == WcfAuthenticationMode.Credentials)
						{
							wshttpBinding = new WSHttpBinding(SecurityMode.Transport);
							wshttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
						}
						else
						{
							wshttpBinding = MetadataExchangeBindings.CreateMexHttpsBinding() as WSHttpBinding;
						}
						binding = wshttpBinding;
					}
				}
				else if (authenticationMode == WcfAuthenticationMode.WindowsCredentials)
				{
					binding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly)
					{
						Security = 
						{
							Transport = 
							{
								ClientCredentialType = HttpClientCredentialType.Windows
							}
						}
					};
				}
				else if (authenticationMode == WcfAuthenticationMode.DigestCredentials)
				{
					binding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly)
					{
						Security = 
						{
							Transport = 
							{
								ClientCredentialType = HttpClientCredentialType.Digest
							}
						}
					};
				}
				else if (authenticationMode == WcfAuthenticationMode.Credentials)
				{
					binding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly)
					{
						Security = 
						{
							Transport = 
							{
								ClientCredentialType = HttpClientCredentialType.Basic
							}
						}
					};
				}
				else
				{
					binding = MetadataExchangeBindings.CreateMexHttpBinding();
				}
				BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
				bindingConfigurator.InitializeWebProxy(webProxyUri);
				return binding;
			}
			IL_014E:
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_InvalidMexUrlScheme"), new object[] { "WcfMexDocumentUrl", metadataExchangeUri.Scheme }));
		}

		// Token: 0x06021035 RID: 135221 RVA: 0x00B72DE8 File Offset: 0x00B70FE8
		internal static string GetAssemblyEmbeddedNamespace(string proxyNamespaceName)
		{
			if (string.IsNullOrEmpty(proxyNamespaceName))
			{
				throw new ArgumentNullException("proxyNamespaceName");
			}
			CodeDomProvider codeDomProvider = CodeDomProvider.CreateProvider("CSharp");
			string text = "Internal__AutoGenerated_" + proxyNamespaceName;
			string[] array = text.Split(new char[] { '.' });
			List<string> list = new List<string>();
			foreach (string text2 in array)
			{
				string text3 = codeDomProvider.CreateEscapedIdentifier(text2);
				if (!codeDomProvider.IsValidIdentifier(text2))
				{
					throw new ArgumentException("Invalid proxyNamespaceName");
				}
				list.Add(text3);
			}
			return string.Join(".", list);
		}

		// Token: 0x06021036 RID: 135222 RVA: 0x00B72E8C File Offset: 0x00B7108C
		internal static string GetAssemblyEmbeddedWsdl(Assembly proxyAssembly, string proxyNamespaceName)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
			{
				WcfProxyGenerator.GetAssemblyEmbeddedNamespace(proxyNamespaceName),
				"WsdlMetadataImport"
			});
			Type type = proxyAssembly.GetType(text, false);
			if (type == null)
			{
				ULS.SendTraceTag(1664645754U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Cached proxy assembly did not contain stored metadata string in expected location");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
			}
			FieldInfo field = type.GetField("wsdlString");
			if (field == null)
			{
				ULS.SendTraceTag(1664692272U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Could not retrieve metadata information from stored proxy");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
			}
			string text2 = (string)field.GetValue(null);
			return Encoding.Unicode.GetString(Convert.FromBase64String(text2));
		}

		// Token: 0x0401AC3A RID: 109626
		private static WcfProxyGenerator instance = new WcfProxyGenerator();

		// Token: 0x0401AC3B RID: 109627
		private Configuration configuration;

		// Token: 0x0401AC3C RID: 109628
		private int maxMetadataSizeLimit;
	}
}
