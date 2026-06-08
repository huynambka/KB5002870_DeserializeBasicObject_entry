using System;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Authentication;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B0 RID: 14256
	internal class WcfConnectionManager : AbstractConnectionManager
	{
		// Token: 0x06021002 RID: 135170 RVA: 0x00B703BC File Offset: 0x00B6E5BC
		public override void Initialize(ILobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			base.Initialize(lobSystemInstance);
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			this.InitializeServiceEndpointMembers(lobSystemInstance);
			this.InitializeServiceAuthentication(properties);
			if (this.useStsAuthentication && !WcfSystemPropertyParser.GetBoolean(properties, "AllowInsecureTokenExchange", false) && this.endpointAddress.Uri.Scheme != Uri.UriSchemeHttps)
			{
				ULS.SendTraceTag(1735275875U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Endpoint '{0}' is not secure. Set property '{1}' value 'true' for the LobSystemInstance to allow insecure token exchange.", new object[]
				{
					this.endpointAddress.Uri,
					"AllowInsecureTokenExchange"
				});
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InsecureTokenExchange"), new object[]
				{
					this.endpointAddress.Uri,
					"AllowInsecureTokenExchange"
				}));
			}
			this.InitializeCustomHeaders(properties);
			bool flag = WcfSystemPropertyParser.IsIgnoreCertificateErrors(properties);
			if (flag)
			{
				ServerCertificateValidator.Instance.AddIgnore(this.endpointAddress.Uri);
			}
			this.loadController = LoadController.GetLoadController(lobSystemInstance) as LoadController;
		}

		// Token: 0x06021003 RID: 135171 RVA: 0x00B704DC File Offset: 0x00B6E6DC
		public override object GetConnection()
		{
			object obj = null;
			this.loadController.IncrementConnectionCounter();
			try
			{
				obj = this.CreateClientBase();
				base.IncrementPool();
			}
			catch (FormatException ex)
			{
				this.loadController.DecrementConnectionCounter();
				ULS.SendTraceTag(1668952164U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex });
				base.RaiseAuthenticationException(ex);
			}
			catch (global::System.Security.Authentication.AuthenticationException ex2)
			{
				this.loadController.DecrementConnectionCounter();
				ULS.SendTraceTag(1668952165U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex2 });
				base.RaiseAuthenticationException(ex2);
			}
			catch (MessageSecurityException ex3)
			{
				this.loadController.DecrementConnectionCounter();
				ULS.SendTraceTag(1668952166U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the WCF proxy : {0}", new object[] { ex3 });
				base.RaiseAuthenticationException(ex3);
			}
			catch (SecureStoreCredentialsNotFoundException ex4)
			{
				this.loadController.DecrementConnectionCounter();
				ULS.SendTraceTag(1668952167U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex4 });
				base.RaiseAuthenticationException(ex4);
			}
			catch (Exception)
			{
				this.loadController.DecrementConnectionCounter();
				throw;
			}
			return obj;
		}

		// Token: 0x06021004 RID: 135172 RVA: 0x00B70648 File Offset: 0x00B6E848
		public override void CloseConnection(object connection)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			this.loadController.DecrementConnectionCounter();
			ICommunicationObject communicationObject = connection as ICommunicationObject;
			if (communicationObject != null)
			{
				try
				{
					if (communicationObject.State != CommunicationState.Faulted)
					{
						communicationObject.Close();
					}
				}
				catch (TimeoutException ex)
				{
					ULS.SendTraceTag(1630892855U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Timeout exception closing WCF connection : {0}", new object[] { ex.ToString() });
					communicationObject.Abort();
				}
				catch (CommunicationObjectFaultedException ex2)
				{
					ULS.SendTraceTag(1630892856U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CommunicationObjectFaultedException exception closing WCF connection : {0}", new object[] { ex2.ToString() });
					communicationObject.Abort();
				}
				catch (WebException ex3)
				{
					ULS.SendTraceTag(1701143347U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "WebException closing WCF connection : {0}", new object[] { ex3.ToString() });
					communicationObject.Abort();
				}
				catch (MessageSecurityException ex4)
				{
					ULS.SendTraceTag(1701143348U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "MessageSecurityException closing WCF connection : {0}", new object[] { ex4.ToString() });
					communicationObject.Abort();
				}
				finally
				{
					connection = null;
				}
			}
			base.DecrementPool();
		}

		// Token: 0x06021005 RID: 135173 RVA: 0x00B707AC File Offset: 0x00B6E9AC
		internal void DisallowEndpointRedirect()
		{
			if (this.endpointAddress != null)
			{
				IConnectionRedirectBlocker connectionRedirectBlocker = this.GetConnectionRedirectBlocker();
				connectionRedirectBlocker.DisallowRedirect(this.endpointAddress.Uri);
			}
		}

		// Token: 0x06021006 RID: 135174 RVA: 0x00B707E0 File Offset: 0x00B6E9E0
		internal void AllowEndpointRedirect()
		{
			if (this.endpointAddress != null)
			{
				IConnectionRedirectBlocker connectionRedirectBlocker = this.GetConnectionRedirectBlocker();
				connectionRedirectBlocker.AllowRedirect(this.endpointAddress.Uri);
			}
		}

		// Token: 0x06021007 RID: 135175 RVA: 0x00B70813 File Offset: 0x00B6EA13
		private IConnectionRedirectBlocker GetConnectionRedirectBlocker()
		{
			return WebRequestCreateFactory.Instance;
		}

		// Token: 0x06021008 RID: 135176 RVA: 0x00B7081A File Offset: 0x00B6EA1A
		protected override ISecureStoreProvider RetrieveSecureStoreInformation(out string targetAppId)
		{
			targetAppId = this.ssoApplicationId;
			return this.ssoProvider;
		}

		// Token: 0x06021009 RID: 135177 RVA: 0x00B7082C File Offset: 0x00B6EA2C
		internal static object GetPortObject(Assembly dotnetAssembly, ILobSystemInstance lsi)
		{
			if (dotnetAssembly == null)
			{
				throw new ArgumentNullException("dotnetAssembly");
			}
			if (lsi == null)
			{
				throw new ArgumentNullException("lsi");
			}
			if (!lsi.GetProperties().ContainsKey("WcfPortProxyType"))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs1"), new object[]
				{
					lsi.Name,
					"LobSystemPortType",
					SystemType.Wcf.ToString(),
					"WcfPortProxyType"
				}));
			}
			string text = lsi.GetProperties()["WcfPortProxyType"].ToString();
			ULS.SendTraceTag(1634561329U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Will try to get WcfPortProxyType '{0}' from the main dotnetassembly.", new object[] { text });
			Type type = dotnetAssembly.GetType(text);
			if (type == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs2"), new object[]
				{
					lsi.Name,
					"WcfPortProxyType",
					lsi.GetProperties()["WcfPortProxyType"]
				}));
			}
			if (!WcfConnectionManager.IsClientBaseType(type))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs2"), new object[] { "WcfPortProxyType", text }));
			}
			Uri uri = WcfSystemPropertyParser.GetUri(lsi.GetProperties(), "WcfEndpointAddress");
			if (uri == null)
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs3"), new object[]
				{
					lsi.Name,
					"LobSystemPortType",
					SystemType.Wcf.ToString(),
					"WcfEndpointAddress"
				}));
			}
			ULS.SendTraceTag(1634561330U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "EndpointAddress specified for port : '{0}'", new object[] { uri });
			Binding portBinding = WcfConnectionManager.GetPortBinding(lsi, uri);
			EndpointAddress endpointAddress = new EndpointAddress(uri.AbsoluteUri);
			ULS.SendTraceTag(1634561331U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "EndpointAddress specified for port : '{0}'", new object[] { uri });
			LoadController loadController = LoadController.GetLoadController(lsi) as LoadController;
			object obj = WcfConnectionManager.CreateClientBaseInstance(type, portBinding, endpointAddress, true, loadController);
			WcfConnectionManager.ConfigureCustomHeaders(type, obj, new WsdlSoapHeaderBehavior(lsi.GetProperties()));
			return obj;
		}

		// Token: 0x0602100A RID: 135178 RVA: 0x00B70A9C File Offset: 0x00B6EC9C
		private void InitializeServiceEndpointMembers(ILobSystemInstance lobSystemInstance)
		{
			WcfEndpointComponents endpointComponents = WcfEndpointCache.Instance.GetEndpointComponents(lobSystemInstance);
			this.endpointAddress = endpointComponents.EndpointAddress;
			this.binding = endpointComponents.Binding;
			this.dynamicWcfProxyClientBaseType = endpointComponents.ClientBaseType;
		}

		// Token: 0x0602100B RID: 135179 RVA: 0x00B70ADC File Offset: 0x00B6ECDC
		private void InitializeSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(lobSystemInstanceProperties, "SsoProviderImplementation");
			this.ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(ssoProviderTypeName);
		}

		// Token: 0x0602100C RID: 135180 RVA: 0x00B70B04 File Offset: 0x00B6ED04
		private void InitializeServiceAuthentication(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			this.wcfAuthenticationMode = WcfSystemPropertyParser.GetWcfAuthenticationMode(lobSystemInstanceProperties, "WcfAuthenticationMode");
			if (this.wcfAuthenticationMode.Equals(WcfAuthenticationMode.WindowsCredentials) || this.wcfAuthenticationMode.Equals(WcfAuthenticationMode.Credentials) || this.wcfAuthenticationMode.Equals(WcfAuthenticationMode.DigestCredentials))
			{
				if (this.ssoProvider == null)
				{
					this.InitializeSsoProvider(lobSystemInstanceProperties);
				}
				this.ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SsoApplicationId");
				this.tokenImpersonationLevel = WcfSystemPropertyParser.GetWcfImpersonationLevel(lobSystemInstanceProperties);
			}
			this.useStsAuthentication = WcfSystemPropertyParser.GetBoolean(lobSystemInstanceProperties, "UseStsIdentityFederation", false);
			if (this.useStsAuthentication && this.wcfAuthenticationMode != WcfAuthenticationMode.PassThrough)
			{
				ULS.SendTraceTag(1735275876U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "WCFConnectionManager:ConfigureCredentials - Property {0} is set true. {0} is supported only when the property {1} is set '{2}'.", new object[]
				{
					"UseStsIdentityFederation",
					"WcfAuthenticationMode",
					WcfAuthenticationMode.PassThrough
				});
				throw new BdcException();
			}
		}

		// Token: 0x0602100D RID: 135181 RVA: 0x00B70BF5 File Offset: 0x00B6EDF5
		private void InitializeCustomHeaders(INamedPropertyDictionary lobSystemInstanceProperties)
		{
			this.customSoapHeaderBehavior = new WsdlSoapHeaderBehavior(lobSystemInstanceProperties);
		}

		// Token: 0x0602100E RID: 135182 RVA: 0x00B70C04 File Offset: 0x00B6EE04
		private object CreateClientBase()
		{
			ULS.SendTraceTag(1630892857U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Creating ClientBase object with type : {0}", new object[] { this.dynamicWcfProxyClientBaseType });
			object obj = WcfConnectionManager.CreateClientBaseInstance(this.dynamicWcfProxyClientBaseType, this.binding, this.endpointAddress, false, this.loadController);
			this.ConfigureCredentials(this.dynamicWcfProxyClientBaseType, obj);
			this.ConfigureCustomHeaders(this.dynamicWcfProxyClientBaseType, obj);
			return obj;
		}

		// Token: 0x0602100F RID: 135183 RVA: 0x00B70C74 File Offset: 0x00B6EE74
		private static object CreateClientBaseInstance(Type wcfProxyClientBaseType, Binding binding, EndpointAddress address, bool isProxyObject, LoadController loadController)
		{
			if (loadController.IsThrottleRuleEnabled(ThrottleScope.Wcf, ThrottleType.Timeout))
			{
				int throttleRuleDefault = loadController.GetThrottleRuleDefault(ThrottleScope.Wcf, ThrottleType.Timeout);
				TimeSpan timeSpan = new TimeSpan(0, 0, 0, 0, throttleRuleDefault);
				binding.CloseTimeout = timeSpan;
				binding.SendTimeout = timeSpan;
				binding.OpenTimeout = timeSpan;
				binding.ReceiveTimeout = timeSpan;
			}
			if (loadController.IsThrottleRuleEnabled(ThrottleScope.Wcf, ThrottleType.Size))
			{
				int throttleRuleDefault2 = loadController.GetThrottleRuleDefault(ThrottleScope.Wcf, ThrottleType.Size);
				BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
				bindingConfigurator.OverrideMaxReceivedMessageSize(throttleRuleDefault2);
			}
			object obj = null;
			string fullName = wcfProxyClientBaseType.FullName;
			try
			{
				obj = Activator.CreateInstance(wcfProxyClientBaseType, new object[] { binding, address });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1634561332U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to create ClientBase object with Type : {0}. Exception : {1}", new object[] { fullName, ex });
				if (isProxyObject)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs4"), new object[] { "WcfPortProxyType", fullName }), ex);
				}
				throw;
			}
			PropertyInfo property = wcfProxyClientBaseType.GetProperty("Endpoint");
			ServiceEndpoint serviceEndpoint = (ServiceEndpoint)property.GetValue(obj, null);
			foreach (OperationDescription operationDescription in serviceEndpoint.Contract.Operations)
			{
				DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operationDescription.Behaviors.Find<DataContractSerializerOperationBehavior>();
				if (dataContractSerializerOperationBehavior != null)
				{
					dataContractSerializerOperationBehavior.MaxItemsInObjectGraph = int.MaxValue;
				}
			}
			return obj;
		}

		// Token: 0x06021010 RID: 135184 RVA: 0x00B70E08 File Offset: 0x00B6F008
		private void ConfigureCredentials(Type clientBaseType, object clientBase)
		{
			PropertyInfo property = clientBaseType.GetProperty("ClientCredentials");
			ClientCredentials clientCredentials = (ClientCredentials)property.GetValue(clientBase, null);
			ULS.SendTraceTag(1630892898U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using WCF authentication mode : {0} ", new object[] { this.wcfAuthenticationMode.ToString() });
			if (this.wcfAuthenticationMode == WcfAuthenticationMode.PassThrough || this.wcfAuthenticationMode == WcfAuthenticationMode.RevertToSelf)
			{
				WcfConnectionManager.environmentPermission.Assert();
				try
				{
					clientCredentials.Windows.ClientCredential = CredentialCache.DefaultNetworkCredentials;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (this.useStsAuthentication && this.wcfAuthenticationMode == WcfAuthenticationMode.PassThrough)
				{
					ULS.SendTraceTag(1735275877U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "WCFConnectionManager:ConfigureCredentials - Property is set to use STS, setting BdcClientBase properties.");
					IBdcClientBase bdcClientBase = clientBase as IBdcClientBase;
					if (bdcClientBase != null)
					{
						bdcClientBase.ClientBaseExtender = new BdcClientBaseExtender();
						ULS.SendTraceTag(1718838837U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "WCFConnectionManager:ConfigureCredentials - Setting the BdcClientBaseExtender to the BdcClientBase.");
						return;
					}
				}
			}
			else if (this.wcfAuthenticationMode == WcfAuthenticationMode.WindowsCredentials || this.wcfAuthenticationMode == WcfAuthenticationMode.Credentials || this.wcfAuthenticationMode == WcfAuthenticationMode.DigestCredentials)
			{
				string text = null;
				string text2 = null;
				using (new SPMonitoredScope("WcfConnectionManager.ConfigureCredentials: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + this.ssoProvider.GetType()))
				{
					using (SecureStoreCredentialCollection restrictedCredentials = this.ssoProvider.GetRestrictedCredentials(this.ssoApplicationId))
					{
						SecureString secureString = null;
						SecureString secureString2 = null;
						if (restrictedCredentials != null)
						{
							foreach (ISecureStoreCredential secureStoreCredential in restrictedCredentials)
							{
								switch (secureStoreCredential.CredentialType)
								{
								case SecureStoreCredentialType.UserName:
								case SecureStoreCredentialType.WindowsUserName:
									secureString = secureStoreCredential.Credential;
									break;
								case SecureStoreCredentialType.Password:
								case SecureStoreCredentialType.WindowsPassword:
									secureString2 = secureStoreCredential.Credential;
									break;
								}
								if (secureString2 != null && secureString != null)
								{
									break;
								}
							}
							if (secureString == null || secureString2 == null)
							{
								throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_SsoUsernameOrPwdNull"));
							}
							IntPtr intPtr = (IntPtr)0;
							try
							{
								intPtr = Marshal.SecureStringToBSTR(secureString);
								text = Marshal.PtrToStringBSTR(intPtr);
							}
							finally
							{
								Marshal.FreeBSTR(intPtr);
							}
							try
							{
								intPtr = Marshal.SecureStringToBSTR(secureString2);
								text2 = Marshal.PtrToStringBSTR(intPtr);
							}
							finally
							{
								Marshal.FreeBSTR(intPtr);
							}
							if (this.wcfAuthenticationMode == WcfAuthenticationMode.Credentials)
							{
								clientCredentials.UserName.UserName = text;
								clientCredentials.UserName.Password = text2;
							}
							else
							{
								string[] array = text.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
								if (array.Length < 2)
								{
									throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_BadSsoUsernameCredential"));
								}
								string text3 = array[1].Trim();
								string text4 = array[0].Trim();
								switch (this.wcfAuthenticationMode)
								{
								case WcfAuthenticationMode.WindowsCredentials:
									clientCredentials.Windows.ClientCredential = new NetworkCredential(text3, text2, text4);
									ULS.SendTraceTag(1630892899U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using WCF impersonation level: " + this.tokenImpersonationLevel.ToString());
									clientCredentials.Windows.AllowedImpersonationLevel = this.tokenImpersonationLevel;
									break;
								case WcfAuthenticationMode.DigestCredentials:
									clientCredentials.HttpDigest.ClientCredential.UserName = text3;
									clientCredentials.HttpDigest.ClientCredential.Password = text2;
									clientCredentials.HttpDigest.ClientCredential.Domain = text4;
									clientCredentials.HttpDigest.AllowedImpersonationLevel = this.tokenImpersonationLevel;
									break;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06021011 RID: 135185 RVA: 0x00B711FC File Offset: 0x00B6F3FC
		private void ConfigureCustomHeaders(Type clientBaseType, object clientBase)
		{
			WcfConnectionManager.ConfigureCustomHeaders(clientBaseType, clientBase, this.customSoapHeaderBehavior);
		}

		// Token: 0x06021012 RID: 135186 RVA: 0x00B7120C File Offset: 0x00B6F40C
		private static void ConfigureCustomHeaders(Type clientBaseType, object clientBase, IEndpointBehavior customSoapHeaderBehavior)
		{
			if (customSoapHeaderBehavior == null)
			{
				return;
			}
			PropertyInfo property = clientBaseType.GetProperty("Endpoint");
			ServiceEndpoint serviceEndpoint = (ServiceEndpoint)property.GetValue(clientBase, null);
			serviceEndpoint.Behaviors.Add(customSoapHeaderBehavior);
		}

		// Token: 0x06021013 RID: 135187 RVA: 0x00B71244 File Offset: 0x00B6F444
		private static Binding GetPortBinding(ILobSystemInstance lsi, Uri endpointAddressUri)
		{
			INamedPropertyDictionary properties = lsi.GetProperties();
			MetadataDiscoveryMode? metadataDiscoveryMode = null;
			if (properties.ContainsKey("WcfMexDiscoMode"))
			{
				metadataDiscoveryMode = new MetadataDiscoveryMode?(WcfSystemPropertyParser.GetMetadataDiscoveryMode(properties, "WcfMexDiscoMode"));
			}
			if ((metadataDiscoveryMode == null && properties.ContainsKey("WcfMexDocumentUrl")) || (metadataDiscoveryMode != null && !properties.ContainsKey("WcfMexDocumentUrl")))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs5"), new object[] { "WcfMexDiscoMode", "WcfMexDocumentUrl" }));
			}
			Binding binding = null;
			if (metadataDiscoveryMode != null)
			{
				Uri[] uris = WcfSystemPropertyParser.GetUris(properties, "WcfMexDocumentUrl");
				MetadataSet metadataSet = WcfProxyGenerator.DiscoverMetadataSet(uris, metadataDiscoveryMode.Value);
				WsdlImporter wsdlImporter = new WsdlImporter(metadataSet);
				ServiceEndpointCollection serviceEndpointCollection = wsdlImporter.ImportAllEndpoints();
				foreach (ServiceEndpoint serviceEndpoint in serviceEndpointCollection)
				{
					if (serviceEndpoint.ListenUri.Equals(endpointAddressUri))
					{
						binding = serviceEndpoint.Binding;
						break;
					}
				}
				if (binding == null)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs6"), new object[]
					{
						endpointAddressUri,
						properties["WcfMexDocumentUrl"]
					}));
				}
			}
			else
			{
				BasicHttpBinding basicHttpBinding = new BasicHttpBinding();
				basicHttpBinding.MaxReceivedMessageSize = 2147483646L;
				WcfAuthenticationMode wcfAuthenticationMode = WcfSystemPropertyParser.GetWcfAuthenticationMode(properties, "WcfAuthenticationMode");
				if (wcfAuthenticationMode == WcfAuthenticationMode.WindowsCredentials || wcfAuthenticationMode == WcfAuthenticationMode.PassThrough || wcfAuthenticationMode == WcfAuthenticationMode.RevertToSelf)
				{
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					TokenImpersonationLevel wcfImpersonationLevel = WcfSystemPropertyParser.GetWcfImpersonationLevel(properties);
					if (wcfImpersonationLevel == TokenImpersonationLevel.Delegation)
					{
						basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Windows;
						basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Windows;
					}
					else
					{
						basicHttpBinding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Ntlm;
						basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
					}
				}
				else if (wcfAuthenticationMode == WcfAuthenticationMode.DigestCredentials)
				{
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Digest;
				}
				else if (wcfAuthenticationMode == WcfAuthenticationMode.Credentials)
				{
					basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
					basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
					basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
				}
				binding = basicHttpBinding;
			}
			bool flag = false;
			INamedPropertyDictionary properties2 = lsi.GetProperties();
			WcfSystemPropertyParser.GetWebProxyUri(properties2, "WebProxyServerConfiguration", out flag);
			if (flag)
			{
				BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
				bindingConfigurator.SetDefaultWebProxy();
			}
			ULS.SendTraceTag(1634561334U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using '{0}' for wcf proxy port.", new object[] { binding.ToString() });
			return binding;
		}

		// Token: 0x06021014 RID: 135188 RVA: 0x00B7152C File Offset: 0x00B6F72C
		private static bool IsClientBaseType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			bool flag = false;
			Type type2 = type;
			while (!(type2 == null))
			{
				if (!type2.IsGenericType)
				{
					type2 = type2.BaseType;
				}
				else
				{
					if (type2.GetGenericTypeDefinition() == typeof(ClientBase<>) || type2.GetGenericTypeDefinition() == typeof(BdcClientBase<>))
					{
						flag = true;
						break;
					}
					type2 = type2.BaseType;
				}
			}
			return flag;
		}

		// Token: 0x0401AC25 RID: 109605
		private WcfAuthenticationMode wcfAuthenticationMode;

		// Token: 0x0401AC26 RID: 109606
		private ISecureStoreProvider ssoProvider;

		// Token: 0x0401AC27 RID: 109607
		private string ssoApplicationId;

		// Token: 0x0401AC28 RID: 109608
		private TokenImpersonationLevel tokenImpersonationLevel = TokenImpersonationLevel.Identification;

		// Token: 0x0401AC29 RID: 109609
		private EndpointAddress endpointAddress;

		// Token: 0x0401AC2A RID: 109610
		private Binding binding;

		// Token: 0x0401AC2B RID: 109611
		private Type dynamicWcfProxyClientBaseType;

		// Token: 0x0401AC2C RID: 109612
		private IEndpointBehavior customSoapHeaderBehavior;

		// Token: 0x0401AC2D RID: 109613
		private static EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);

		// Token: 0x0401AC2E RID: 109614
		private LoadController loadController;

		// Token: 0x0401AC2F RID: 109615
		private bool useStsAuthentication;
	}
}
