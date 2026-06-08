using System;
using System.Collections.ObjectModel;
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
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class WcfConnectionManager : AbstractConnectionManager
{
	private WcfAuthenticationMode wcfAuthenticationMode;

	private ISecureStoreProvider ssoProvider;

	private string ssoApplicationId;

	private TokenImpersonationLevel tokenImpersonationLevel = TokenImpersonationLevel.Identification;

	private EndpointAddress endpointAddress;

	private Binding binding;

	private Type dynamicWcfProxyClientBaseType;

	private IEndpointBehavior customSoapHeaderBehavior;

	private static EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);

	private LoadController loadController;

	private bool useStsAuthentication;

	public override void Initialize(ILobSystemInstance lobSystemInstance)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		base.Initialize(lobSystemInstance);
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		InitializeServiceEndpointMembers(lobSystemInstance);
		InitializeServiceAuthentication(properties);
		if (useStsAuthentication && !WcfSystemPropertyParser.GetBoolean(properties, "AllowInsecureTokenExchange", defaultValue: false) && endpointAddress.Uri.Scheme != Uri.UriSchemeHttps)
		{
			ULS.SendTraceTag(1735275875u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Endpoint '{0}' is not secure. Set property '{1}' value 'true' for the LobSystemInstance to allow insecure token exchange.", endpointAddress.Uri, "AllowInsecureTokenExchange");
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InsecureTokenExchange"), new object[2] { endpointAddress.Uri, "AllowInsecureTokenExchange" }));
		}
		InitializeCustomHeaders(properties);
		if (WcfSystemPropertyParser.IsIgnoreCertificateErrors(properties))
		{
			ServerCertificateValidator.Instance.AddIgnore(endpointAddress.Uri);
		}
		loadController = LoadController.GetLoadController(lobSystemInstance) as LoadController;
	}

	public override object GetConnection()
	{
		//IL_00d5: Expected O, but got Unknown
		object result = null;
		loadController.IncrementConnectionCounter();
		try
		{
			result = CreateClientBase();
			IncrementPool();
		}
		catch (FormatException ex)
		{
			loadController.DecrementConnectionCounter();
			ULS.SendTraceTag(1668952164u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", ex);
			RaiseAuthenticationException(ex);
		}
		catch (AuthenticationException ex2)
		{
			loadController.DecrementConnectionCounter();
			ULS.SendTraceTag(1668952165u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", ex2);
			RaiseAuthenticationException(ex2);
		}
		catch (MessageSecurityException ex3)
		{
			loadController.DecrementConnectionCounter();
			ULS.SendTraceTag(1668952166u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the WCF proxy : {0}", ex3);
			RaiseAuthenticationException(ex3);
		}
		catch (SecureStoreCredentialsNotFoundException ex4)
		{
			SecureStoreCredentialsNotFoundException ex5 = ex4;
			loadController.DecrementConnectionCounter();
			ULS.SendTraceTag(1668952167u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", ex5);
			RaiseAuthenticationException((Exception)(object)ex5);
		}
		catch (Exception)
		{
			loadController.DecrementConnectionCounter();
			throw;
		}
		return result;
	}

	public override void CloseConnection(object connection)
	{
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		loadController.DecrementConnectionCounter();
		if (connection is ICommunicationObject communicationObject)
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
				ULS.SendTraceTag(1630892855u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Timeout exception closing WCF connection : {0}", ex.ToString());
				communicationObject.Abort();
			}
			catch (CommunicationObjectFaultedException ex2)
			{
				ULS.SendTraceTag(1630892856u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CommunicationObjectFaultedException exception closing WCF connection : {0}", ex2.ToString());
				communicationObject.Abort();
			}
			catch (WebException ex3)
			{
				ULS.SendTraceTag(1701143347u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "WebException closing WCF connection : {0}", ex3.ToString());
				communicationObject.Abort();
			}
			catch (MessageSecurityException ex4)
			{
				ULS.SendTraceTag(1701143348u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "MessageSecurityException closing WCF connection : {0}", ex4.ToString());
				communicationObject.Abort();
			}
			finally
			{
				connection = null;
			}
		}
		DecrementPool();
	}

	internal void DisallowEndpointRedirect()
	{
		if (endpointAddress != null)
		{
			IConnectionRedirectBlocker connectionRedirectBlocker = GetConnectionRedirectBlocker();
			connectionRedirectBlocker.DisallowRedirect(endpointAddress.Uri);
		}
	}

	internal void AllowEndpointRedirect()
	{
		if (endpointAddress != null)
		{
			IConnectionRedirectBlocker connectionRedirectBlocker = GetConnectionRedirectBlocker();
			connectionRedirectBlocker.AllowRedirect(endpointAddress.Uri);
		}
	}

	private IConnectionRedirectBlocker GetConnectionRedirectBlocker()
	{
		return WebRequestCreateFactory.Instance;
	}

	protected override ISecureStoreProvider RetrieveSecureStoreInformation(out string targetAppId)
	{
		targetAppId = ssoApplicationId;
		return ssoProvider;
	}

	internal static object GetPortObject(Assembly dotnetAssembly, ILobSystemInstance lsi)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		if (dotnetAssembly == null)
		{
			throw new ArgumentNullException("dotnetAssembly");
		}
		if (lsi == null)
		{
			throw new ArgumentNullException("lsi");
		}
		if (!((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lsi).GetProperties()).ContainsKey("WcfPortProxyType"))
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs1"), ((IMetadataStruct)lsi).Name, "LobSystemPortType", ((object)(SystemType)8).ToString(), "WcfPortProxyType"));
		}
		string text = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lsi).GetProperties())["WcfPortProxyType"].ToString();
		ULS.SendTraceTag(1634561329u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Will try to get WcfPortProxyType '{0}' from the main dotnetassembly.", text);
		Type type = dotnetAssembly.GetType(text);
		if (type == null)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DotNetAssemblyConnectionManager_cs2"), new object[3]
			{
				((IMetadataStruct)lsi).Name,
				"WcfPortProxyType",
				((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lsi).GetProperties())["WcfPortProxyType"]
			}));
		}
		if (!IsClientBaseType(type))
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs2"), new object[2] { "WcfPortProxyType", text }));
		}
		Uri uri = WcfSystemPropertyParser.GetUri(((IMetadataObject)lsi).GetProperties(), "WcfEndpointAddress");
		if (uri == null)
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs3"), ((IMetadataStruct)lsi).Name, "LobSystemPortType", ((object)(SystemType)8).ToString(), "WcfEndpointAddress"));
		}
		ULS.SendTraceTag(1634561330u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "EndpointAddress specified for port : '{0}'", uri);
		Binding portBinding = GetPortBinding(lsi, uri);
		EndpointAddress address = new EndpointAddress(uri.AbsoluteUri);
		ULS.SendTraceTag(1634561331u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "EndpointAddress specified for port : '{0}'", uri);
		LoadController loadController = LoadController.GetLoadController(lsi) as LoadController;
		object obj = CreateClientBaseInstance(type, portBinding, address, isProxyObject: true, loadController);
		ConfigureCustomHeaders(type, obj, new WsdlSoapHeaderBehavior(((IMetadataObject)lsi).GetProperties()));
		return obj;
	}

	private void InitializeServiceEndpointMembers(ILobSystemInstance lobSystemInstance)
	{
		WcfEndpointComponents endpointComponents = WcfEndpointCache.Instance.GetEndpointComponents(lobSystemInstance);
		endpointAddress = endpointComponents.EndpointAddress;
		binding = endpointComponents.Binding;
		dynamicWcfProxyClientBaseType = endpointComponents.ClientBaseType;
	}

	private void InitializeSsoProvider(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(lobSystemInstanceProperties, "SsoProviderImplementation");
		ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(ssoProviderTypeName);
	}

	private void InitializeServiceAuthentication(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		wcfAuthenticationMode = WcfSystemPropertyParser.GetWcfAuthenticationMode(lobSystemInstanceProperties, "WcfAuthenticationMode");
		if (wcfAuthenticationMode.Equals(WcfAuthenticationMode.WindowsCredentials) || wcfAuthenticationMode.Equals(WcfAuthenticationMode.Credentials) || wcfAuthenticationMode.Equals(WcfAuthenticationMode.DigestCredentials))
		{
			if (ssoProvider == null)
			{
				InitializeSsoProvider(lobSystemInstanceProperties);
			}
			ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SsoApplicationId");
			tokenImpersonationLevel = WcfSystemPropertyParser.GetWcfImpersonationLevel(lobSystemInstanceProperties);
		}
		useStsAuthentication = WcfSystemPropertyParser.GetBoolean(lobSystemInstanceProperties, "UseStsIdentityFederation", defaultValue: false);
		if (useStsAuthentication && wcfAuthenticationMode != WcfAuthenticationMode.PassThrough)
		{
			ULS.SendTraceTag(1735275876u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "WCFConnectionManager:ConfigureCredentials - Property {0} is set true. {0} is supported only when the property {1} is set '{2}'.", "UseStsIdentityFederation", "WcfAuthenticationMode", WcfAuthenticationMode.PassThrough);
			throw new BdcException();
		}
	}

	private void InitializeCustomHeaders(INamedPropertyDictionary lobSystemInstanceProperties)
	{
		customSoapHeaderBehavior = new WsdlSoapHeaderBehavior(lobSystemInstanceProperties);
	}

	private object CreateClientBase()
	{
		ULS.SendTraceTag(1630892857u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Creating ClientBase object with type : {0}", dynamicWcfProxyClientBaseType);
		object obj = CreateClientBaseInstance(dynamicWcfProxyClientBaseType, binding, endpointAddress, isProxyObject: false, loadController);
		ConfigureCredentials(dynamicWcfProxyClientBaseType, obj);
		ConfigureCustomHeaders(dynamicWcfProxyClientBaseType, obj);
		return obj;
	}

	private static object CreateClientBaseInstance(Type wcfProxyClientBaseType, Binding binding, EndpointAddress address, bool isProxyObject, LoadController loadController)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (loadController.IsThrottleRuleEnabled((ThrottleScope)3, (ThrottleType)4))
		{
			int throttleRuleDefault = loadController.GetThrottleRuleDefault((ThrottleScope)3, (ThrottleType)4);
			TimeSpan receiveTimeout = (binding.OpenTimeout = (binding.SendTimeout = (binding.CloseTimeout = new TimeSpan(0, 0, 0, 0, throttleRuleDefault))));
			binding.ReceiveTimeout = receiveTimeout;
		}
		if (loadController.IsThrottleRuleEnabled((ThrottleScope)3, (ThrottleType)2))
		{
			int throttleRuleDefault2 = loadController.GetThrottleRuleDefault((ThrottleScope)3, (ThrottleType)2);
			BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
			bindingConfigurator.OverrideMaxReceivedMessageSize(throttleRuleDefault2);
		}
		object obj = null;
		string fullName = wcfProxyClientBaseType.FullName;
		try
		{
			obj = Activator.CreateInstance(wcfProxyClientBaseType, binding, address);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1634561332u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to create ClientBase object with Type : {0}. Exception : {1}", fullName, ex);
			if (isProxyObject)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs4"), new object[2] { "WcfPortProxyType", fullName }), ex);
			}
			throw;
		}
		PropertyInfo property = wcfProxyClientBaseType.GetProperty("Endpoint");
		ServiceEndpoint serviceEndpoint = (ServiceEndpoint)property.GetValue(obj, null);
		foreach (OperationDescription operation in serviceEndpoint.Contract.Operations)
		{
			DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operation.Behaviors.Find<DataContractSerializerOperationBehavior>();
			if (dataContractSerializerOperationBehavior != null)
			{
				dataContractSerializerOperationBehavior.MaxItemsInObjectGraph = int.MaxValue;
			}
		}
		return obj;
	}

	private void ConfigureCredentials(Type clientBaseType, object clientBase)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected I4, but got Unknown
		PropertyInfo property = clientBaseType.GetProperty("ClientCredentials");
		ClientCredentials clientCredentials = (ClientCredentials)property.GetValue(clientBase, null);
		ULS.SendTraceTag(1630892898u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using WCF authentication mode : {0} ", wcfAuthenticationMode.ToString());
		if (wcfAuthenticationMode == WcfAuthenticationMode.PassThrough || wcfAuthenticationMode == WcfAuthenticationMode.RevertToSelf)
		{
			environmentPermission.Assert();
			try
			{
				clientCredentials.Windows.ClientCredential = CredentialCache.DefaultNetworkCredentials;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (useStsAuthentication && wcfAuthenticationMode == WcfAuthenticationMode.PassThrough)
			{
				ULS.SendTraceTag(1735275877u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "WCFConnectionManager:ConfigureCredentials - Property is set to use STS, setting BdcClientBase properties.");
				IBdcClientBase val = (IBdcClientBase)((clientBase is IBdcClientBase) ? clientBase : null);
				if (val != null)
				{
					val.ClientBaseExtender = (IBdcClientBaseExtender)(object)new BdcClientBaseExtender();
					ULS.SendTraceTag(1718838837u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "WCFConnectionManager:ConfigureCredentials - Setting the BdcClientBaseExtender to the BdcClientBase.");
				}
			}
		}
		else
		{
			if (wcfAuthenticationMode != WcfAuthenticationMode.WindowsCredentials && wcfAuthenticationMode != WcfAuthenticationMode.Credentials && wcfAuthenticationMode != WcfAuthenticationMode.DigestCredentials)
			{
				return;
			}
			string text = null;
			string password = null;
			using (new SPMonitoredScope("WcfConnectionManager.ConfigureCredentials: ssoProvider.GetRestrictedCredentials: ssoProviderType : " + ((object)ssoProvider).GetType()))
			{
				SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(ssoApplicationId);
				try
				{
					SecureString secureString = null;
					SecureString secureString2 = null;
					if (restrictedCredentials == null)
					{
						return;
					}
					foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
					{
						SecureStoreCredentialType credentialType = item.CredentialType;
						switch ((int)credentialType)
						{
						case 0:
						case 5:
							secureString = item.Credential;
							break;
						case 1:
						case 6:
							secureString2 = item.Credential;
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
					IntPtr ptr = (IntPtr)0;
					try
					{
						ptr = Marshal.SecureStringToBSTR(secureString);
						text = Marshal.PtrToStringBSTR(ptr);
					}
					finally
					{
						Marshal.FreeBSTR(ptr);
					}
					try
					{
						ptr = Marshal.SecureStringToBSTR(secureString2);
						password = Marshal.PtrToStringBSTR(ptr);
					}
					finally
					{
						Marshal.FreeBSTR(ptr);
					}
					if (wcfAuthenticationMode == WcfAuthenticationMode.Credentials)
					{
						clientCredentials.UserName.UserName = text;
						clientCredentials.UserName.Password = password;
						return;
					}
					string[] array = text.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length < 2)
					{
						throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_BadSsoUsernameCredential"));
					}
					string userName = array[1].Trim();
					string domain = array[0].Trim();
					switch (wcfAuthenticationMode)
					{
					case WcfAuthenticationMode.WindowsCredentials:
						clientCredentials.Windows.ClientCredential = new NetworkCredential(userName, password, domain);
						ULS.SendTraceTag(1630892899u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using WCF impersonation level: " + tokenImpersonationLevel);
						clientCredentials.Windows.AllowedImpersonationLevel = tokenImpersonationLevel;
						break;
					case WcfAuthenticationMode.DigestCredentials:
						clientCredentials.HttpDigest.ClientCredential.UserName = userName;
						clientCredentials.HttpDigest.ClientCredential.Password = password;
						clientCredentials.HttpDigest.ClientCredential.Domain = domain;
						clientCredentials.HttpDigest.AllowedImpersonationLevel = tokenImpersonationLevel;
						break;
					}
				}
				finally
				{
					((IDisposable)restrictedCredentials)?.Dispose();
				}
			}
		}
	}

	private void ConfigureCustomHeaders(Type clientBaseType, object clientBase)
	{
		ConfigureCustomHeaders(clientBaseType, clientBase, customSoapHeaderBehavior);
	}

	private static void ConfigureCustomHeaders(Type clientBaseType, object clientBase, IEndpointBehavior customSoapHeaderBehavior)
	{
		if (customSoapHeaderBehavior != null)
		{
			PropertyInfo property = clientBaseType.GetProperty("Endpoint");
			ServiceEndpoint serviceEndpoint = (ServiceEndpoint)property.GetValue(clientBase, null);
			serviceEndpoint.Behaviors.Add(customSoapHeaderBehavior);
		}
	}

	private static Binding GetPortBinding(ILobSystemInstance lsi, Uri endpointAddressUri)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		INamedPropertyDictionary properties = ((IMetadataObject)lsi).GetProperties();
		MetadataDiscoveryMode? metadataDiscoveryMode = null;
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("WcfMexDiscoMode"))
		{
			metadataDiscoveryMode = WcfSystemPropertyParser.GetMetadataDiscoveryMode(properties, "WcfMexDiscoMode");
		}
		if ((!metadataDiscoveryMode.HasValue && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("WcfMexDocumentUrl")) || (metadataDiscoveryMode.HasValue && !((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("WcfMexDocumentUrl")))
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs5"), new object[2] { "WcfMexDiscoMode", "WcfMexDocumentUrl" }));
		}
		Binding binding = null;
		if (metadataDiscoveryMode.HasValue)
		{
			Uri[] uris = WcfSystemPropertyParser.GetUris(properties, "WcfMexDocumentUrl");
			MetadataSet metadata = WcfProxyGenerator.DiscoverMetadataSet(uris, metadataDiscoveryMode.Value);
			WsdlImporter wsdlImporter = new WsdlImporter(metadata);
			ServiceEndpointCollection serviceEndpointCollection = wsdlImporter.ImportAllEndpoints();
			foreach (ServiceEndpoint item in serviceEndpointCollection)
			{
				if (item.ListenUri.Equals(endpointAddressUri))
				{
					binding = item.Binding;
					break;
				}
			}
			if (binding == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfProxyPort_cs6"), new object[2]
				{
					endpointAddressUri,
					((IReadOnlyDictionary<string, object>)(object)properties)["WcfMexDocumentUrl"]
				}));
			}
		}
		else
		{
			BasicHttpBinding basicHttpBinding = new BasicHttpBinding();
			basicHttpBinding.MaxReceivedMessageSize = 2147483646L;
			switch (WcfSystemPropertyParser.GetWcfAuthenticationMode(properties, "WcfAuthenticationMode"))
			{
			case WcfAuthenticationMode.PassThrough:
			case WcfAuthenticationMode.RevertToSelf:
			case WcfAuthenticationMode.WindowsCredentials:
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
				break;
			}
			case WcfAuthenticationMode.DigestCredentials:
				basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
				basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Digest;
				break;
			case WcfAuthenticationMode.Credentials:
				basicHttpBinding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
				basicHttpBinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
				basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
				break;
			}
			binding = basicHttpBinding;
		}
		bool useDefaultWebProxy = false;
		INamedPropertyDictionary properties2 = ((IMetadataObject)lsi).GetProperties();
		WcfSystemPropertyParser.GetWebProxyUri(properties2, "WebProxyServerConfiguration", out useDefaultWebProxy);
		if (useDefaultWebProxy)
		{
			BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
			bindingConfigurator.SetDefaultWebProxy();
		}
		ULS.SendTraceTag(1634561334u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Using '{0}' for wcf proxy port.", binding.ToString());
		return binding;
	}

	private static bool IsClientBaseType(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		bool result = false;
		Type type2 = type;
		while (!(type2 == null))
		{
			if (!type2.IsGenericType)
			{
				type2 = type2.BaseType;
				continue;
			}
			if (type2.GetGenericTypeDefinition() == typeof(ClientBase<>) || type2.GetGenericTypeDefinition() == typeof(BdcClientBase<>))
			{
				result = true;
				break;
			}
			type2 = type2.BaseType;
		}
		return result;
	}
}
