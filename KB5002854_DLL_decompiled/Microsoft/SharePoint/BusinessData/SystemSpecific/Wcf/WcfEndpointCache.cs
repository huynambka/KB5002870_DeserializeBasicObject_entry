using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Threading;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal sealed class WcfEndpointCache
{
	private const int LockTimeout = 300000;

	private readonly IDictionary<ILobSystemInstance, WcfEndpointComponents> endpointCache = new Dictionary<ILobSystemInstance, WcfEndpointComponents>();

	private readonly ReaderWriterLock rwLock = new ReaderWriterLock();

	private static readonly object syncRoot = new object();

	private static WcfEndpointCache instance;

	private readonly ReaderWriterLock rwLockBindProviders = new ReaderWriterLock();

	private Dictionary<string, string> failedWcfBindingProviders = new Dictionary<string, string>();

	public static WcfEndpointCache Instance
	{
		get
		{
			if (instance == null)
			{
				lock (syncRoot)
				{
					if (instance == null)
					{
						instance = new WcfEndpointCache();
					}
				}
			}
			return instance;
		}
	}

	private WcfEndpointCache()
	{
		BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(OnObjectCacheInvalidation);
	}

	public WcfEndpointComponents GetEndpointComponents(ILobSystemInstance lobSystemInstance)
	{
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		WcfEndpointComponents value = null;
		rwLock.AcquireReaderLock(300000);
		try
		{
			if (endpointCache.TryGetValue(lobSystemInstance, out value))
			{
				ULS.SendTraceTag(1630892900u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading cached endpoint bits...");
			}
			else
			{
				ULS.SendTraceTag(1630892901u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initializing new endpoint bits...");
				value = GetWcfEndpointComponents(lobSystemInstance);
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(300000);
				try
				{
					endpointCache.Add(lobSystemInstance, value);
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		return value;
	}

	private WcfEndpointComponents GetWcfEndpointComponents(ILobSystemInstance lobSystemInstance)
	{
		WcfEndpointComponents wcfEndpointComponents = null;
		ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystem).GetProperties();
		INamedPropertyDictionary properties2 = ((IMetadataObject)lobSystemInstance).GetProperties();
		MetadataDiscoveryMode metadataDiscoveryMode = WcfSystemPropertyParser.GetMetadataDiscoveryMode(properties, "WcfMexDiscoMode");
		if (metadataDiscoveryMode == MetadataDiscoveryMode.CustomProxy)
		{
			ULS.SendTraceTag(1630892902u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading custom user generated proxy");
			wcfEndpointComponents = GetComponentsFromCustomProxy(lobSystemInstance);
		}
		else
		{
			ULS.SendTraceTag(1630892903u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading cached data from service discovery");
			wcfEndpointComponents = GetComponentsFromCachedAssembly(lobSystemInstance);
		}
		BindingConfigurator bindingConfigurator = new BindingConfigurator(wcfEndpointComponents.Binding);
		bindingConfigurator.SetMaxBindingProperties();
		bool useDefaultWebProxy;
		Uri webProxyUri = WcfSystemPropertyParser.GetWebProxyUri(properties2, "WebProxyServerConfiguration", out useDefaultWebProxy);
		if (useDefaultWebProxy)
		{
			bindingConfigurator.SetDefaultWebProxy();
		}
		else if (webProxyUri != null)
		{
			bindingConfigurator.InitializeWebProxy(webProxyUri);
		}
		if (((IReadOnlyDictionary<string, object>)(object)properties2).ContainsKey("WcfEndpointAddressOverride"))
		{
			Uri uri = WcfSystemPropertyParser.GetUri(properties2, "WcfEndpointAddressOverride");
			ULS.SendTraceTag(1630892904u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Overriding endpoint address as '{0}'", uri);
			wcfEndpointComponents.EndpointAddress = new EndpointAddress(uri);
		}
		return wcfEndpointComponents;
	}

	private WcfEndpointComponents GetComponentsFromCachedAssembly(ILobSystemInstance lobSystemInstance)
	{
		EndpointAddress endpointAddress = null;
		Binding binding = null;
		Type type = null;
		ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		Assembly proxyAssembly = ProxyAssemblyCache.Value.GetProxyAssembly((ILobSystemStruct)(object)lobSystem);
		Dictionary<string, ContractDescription> dictionary = new Dictionary<string, ContractDescription>();
		Type[] types = proxyAssembly.GetTypes();
		foreach (Type type2 in types)
		{
			object[] customAttributes = type2.GetCustomAttributes(typeof(ServiceContractAttribute), inherit: false);
			if (customAttributes.Length > 0)
			{
				ContractDescription contract = ContractDescription.GetContract(type2);
				string key = contract.Namespace + contract.Name;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, contract);
				}
			}
		}
		Uri uri = WcfSystemPropertyParser.GetUri(properties, "WcfEndpointAddress");
		Type type3 = null;
		string wcfProxyNamespace = WcfSystemPropertyParser.GetWcfProxyNamespace(((IMetadataObject)lobSystem).GetProperties());
		string assemblyEmbeddedWsdl = WcfProxyGenerator.GetAssemblyEmbeddedWsdl(proxyAssembly, wcfProxyNamespace);
		using (XmlReader reader = XmlReader.Create(new StringReader(assemblyEmbeddedWsdl)))
		{
			MetadataSet metadata = MetadataSet.ReadFrom(reader);
			WsdlImporter wsdlImporter = new WsdlImporter(metadata);
			ServiceEndpointCollection serviceEndpointCollection = wsdlImporter.ImportAllEndpoints();
			foreach (ServiceEndpoint item in serviceEndpointCollection)
			{
				ULS.SendTraceTag(1714974769u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Endpoint.ListenUri '{0}' found for LobSystemInstance : '{1}'", item.ListenUri, ((IMetadataStruct)lobSystemInstance).Name);
				if (!item.ListenUri.ToString().Equals(uri.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				binding = item.Binding;
				binding = TryBindingWithIWcfBindingProvider(lobSystemInstance, binding, throwIfNotFound: false);
				if (binding == null)
				{
					binding = item.Binding;
					if (binding != null && binding is BasicHttpBinding)
					{
						WcfAuthenticationMode wcfAuthenticationMode = WcfSystemPropertyParser.GetWcfAuthenticationMode(properties, "WcfAuthenticationMode");
						TokenImpersonationLevel wcfImpersonationLevel = WcfSystemPropertyParser.GetWcfImpersonationLevel(properties);
						BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
						bindingConfigurator.TestForAndFixupBasicHttpBinding(wcfAuthenticationMode, wcfImpersonationLevel);
					}
				}
				endpointAddress = item.Address;
				ContractDescription contract2 = item.Contract;
				string key2 = (contract2.Namespace ?? "http://tempuri.org/") + contract2.Name;
				if (dictionary.ContainsKey(key2))
				{
					ContractDescription contractDescription = dictionary[key2];
					type3 = contractDescription.ContractType;
					break;
				}
				ULS.SendTraceTag(1630892906u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Could not find contract type for contract description");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
			}
		}
		if (endpointAddress == null || binding == null || type3 == null)
		{
			ULS.SendTraceTag(1630892908u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not initialize the endpoint components");
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_NoMatchingEndpoint"));
		}
		Type typeFromHandle = typeof(ClientBase<>);
		Type[] typeArguments = new Type[1] { type3 };
		Type c = typeFromHandle.MakeGenericType(typeArguments);
		Type typeFromHandle2 = typeof(BdcClientBase<>);
		Type c2 = typeFromHandle2.MakeGenericType(typeArguments);
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("WcfPortProxyType"))
		{
			ULS.SendTraceTag(1651127089u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating wcf client base through port property, type '{0}'", ((IReadOnlyDictionary<string, object>)(object)properties)["WcfPortProxyType"]);
			type = WcfSystemPropertyParser.GetWcfPortProxyType(properties, proxyAssembly);
		}
		else
		{
			Type[] types2 = proxyAssembly.GetTypes();
			foreach (Type type4 in types2)
			{
				if (type4.IsSubclassOf(c) || type4.IsSubclassOf(c2))
				{
					type = type4;
					break;
				}
			}
		}
		if (type == null)
		{
			ULS.SendTraceTag(1630892909u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Could not find ClientBase<> type for contract");
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
		}
		return new WcfEndpointComponents(type, binding, endpointAddress);
	}

	private WcfEndpointComponents GetComponentsFromCustomProxy(ILobSystemInstance lobSystemInstance)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance.GetLobSystem()).GetProperties();
		INamedPropertyDictionary properties2 = ((IMetadataObject)lobSystemInstance).GetProperties();
		Uri uri = WcfSystemPropertyParser.GetUri(properties2, "WcfEndpointAddress");
		EndpointAddress address = new EndpointAddress(uri);
		Binding endpointBinding = TryBindingWithIWcfBindingProvider(lobSystemInstance, null, throwIfNotFound: true);
		Type wcfClientBaseType = WcfSystemPropertyParser.GetWcfClientBaseType(properties);
		return new WcfEndpointComponents(wcfClientBaseType, endpointBinding, address);
	}

	private Binding TryBindingWithIWcfBindingProvider(ILobSystemInstance lobSystemInstance, Binding existingBinding, bool throwIfNotFound)
	{
		Binding result = null;
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance.GetLobSystem()).GetProperties();
		string wcfBindingProviderTypeName = WcfSystemPropertyParser.GetWcfBindingProviderTypeName(properties, throwIfNotFound);
		if (wcfBindingProviderTypeName != null)
		{
			rwLockBindProviders.AcquireReaderLock(300000);
			try
			{
				if (!failedWcfBindingProviders.ContainsKey(wcfBindingProviderTypeName))
				{
					IWcfBindingProvider val = null;
					try
					{
						using (new SPMonitoredScope("WcfEndpointCache.TryBindingWithIWcfBindingProvider: Create Binding Provider: wcfBindingProviderTypeName : " + wcfBindingProviderTypeName))
						{
							val = WcfSystemPropertyParser.GetWcfBindingProvider(wcfBindingProviderTypeName);
						}
					}
					catch (InvalidMetadataPropertyException)
					{
						result = existingBinding;
						LockCookie lockCookie = rwLockBindProviders.UpgradeToWriterLock(300000);
						try
						{
							failedWcfBindingProviders[wcfBindingProviderTypeName] = wcfBindingProviderTypeName;
						}
						finally
						{
							rwLockBindProviders.DowngradeFromWriterLock(ref lockCookie);
						}
					}
					if (val != null)
					{
						try
						{
							using (new SPMonitoredScope("WcfEndpointCache.TryBindingWithIWcfBindingProvider: CreateBinding : wcfBindingProviderTypeName : " + wcfBindingProviderTypeName))
							{
								result = val.CreateBinding(lobSystemInstance, existingBinding);
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1668429924u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to create binding from the provider implementation : {0}", ((object)val).GetType().FullName);
							ULS.SendTraceTag(1630892910u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex2.ToString());
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_IBindingProvider"), new object[1] { ((object)val).GetType().FullName }), ex2);
						}
					}
				}
			}
			finally
			{
				rwLockBindProviders.ReleaseReaderLock();
			}
		}
		return result;
	}

	private void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
	{
		if (!typeof(ILobSystemStruct).IsAssignableFrom(metadataObjectType))
		{
			return;
		}
		ULS.SendTraceTag(1731491692u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing WcfEndpointCache.");
		rwLock.AcquireReaderLock(300000);
		try
		{
			LockCookie lockCookie = rwLock.UpgradeToWriterLock(300000);
			try
			{
				endpointCache.Clear();
			}
			finally
			{
				rwLock.DowngradeFromWriterLock(ref lockCookie);
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		ULS.SendTraceTag(1731491693u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "WcfEndpointCache cleared.");
	}
}
