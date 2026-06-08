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
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037B1 RID: 14257
	internal sealed class WcfEndpointCache
	{
		// Token: 0x06021017 RID: 135191 RVA: 0x00B715C4 File Offset: 0x00B6F7C4
		private WcfEndpointCache()
		{
			BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(new ObjectCacheInvalidationDelegate(this.OnObjectCacheInvalidation));
		}

		// Token: 0x1700A7A1 RID: 42913
		// (get) Token: 0x06021018 RID: 135192 RVA: 0x00B7161C File Offset: 0x00B6F81C
		public static WcfEndpointCache Instance
		{
			get
			{
				if (WcfEndpointCache.instance == null)
				{
					lock (WcfEndpointCache.syncRoot)
					{
						if (WcfEndpointCache.instance == null)
						{
							WcfEndpointCache.instance = new WcfEndpointCache();
						}
					}
				}
				return WcfEndpointCache.instance;
			}
		}

		// Token: 0x06021019 RID: 135193 RVA: 0x00B71674 File Offset: 0x00B6F874
		public WcfEndpointComponents GetEndpointComponents(ILobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			WcfEndpointComponents wcfEndpointComponents = null;
			this.rwLock.AcquireReaderLock(300000);
			try
			{
				if (this.endpointCache.TryGetValue(lobSystemInstance, out wcfEndpointComponents))
				{
					ULS.SendTraceTag(1630892900U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading cached endpoint bits...");
				}
				else
				{
					ULS.SendTraceTag(1630892901U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initializing new endpoint bits...");
					wcfEndpointComponents = this.GetWcfEndpointComponents(lobSystemInstance);
					LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(300000);
					try
					{
						this.endpointCache.Add(lobSystemInstance, wcfEndpointComponents);
					}
					finally
					{
						this.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
			return wcfEndpointComponents;
		}

		// Token: 0x0602101A RID: 135194 RVA: 0x00B71740 File Offset: 0x00B6F940
		private WcfEndpointComponents GetWcfEndpointComponents(ILobSystemInstance lobSystemInstance)
		{
			ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
			INamedPropertyDictionary properties = lobSystem.GetProperties();
			INamedPropertyDictionary properties2 = lobSystemInstance.GetProperties();
			MetadataDiscoveryMode metadataDiscoveryMode = WcfSystemPropertyParser.GetMetadataDiscoveryMode(properties, "WcfMexDiscoMode");
			WcfEndpointComponents wcfEndpointComponents;
			if (metadataDiscoveryMode == MetadataDiscoveryMode.CustomProxy)
			{
				ULS.SendTraceTag(1630892902U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading custom user generated proxy");
				wcfEndpointComponents = this.GetComponentsFromCustomProxy(lobSystemInstance);
			}
			else
			{
				ULS.SendTraceTag(1630892903U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Reading cached data from service discovery");
				wcfEndpointComponents = this.GetComponentsFromCachedAssembly(lobSystemInstance);
			}
			BindingConfigurator bindingConfigurator = new BindingConfigurator(wcfEndpointComponents.Binding);
			bindingConfigurator.SetMaxBindingProperties();
			bool flag;
			Uri webProxyUri = WcfSystemPropertyParser.GetWebProxyUri(properties2, "WebProxyServerConfiguration", out flag);
			if (flag)
			{
				bindingConfigurator.SetDefaultWebProxy();
			}
			else if (webProxyUri != null)
			{
				bindingConfigurator.InitializeWebProxy(webProxyUri);
			}
			if (properties2.ContainsKey("WcfEndpointAddressOverride"))
			{
				Uri uri = WcfSystemPropertyParser.GetUri(properties2, "WcfEndpointAddressOverride");
				ULS.SendTraceTag(1630892904U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Overriding endpoint address as '{0}'", new object[] { uri });
				wcfEndpointComponents.EndpointAddress = new EndpointAddress(uri, new AddressHeader[0]);
			}
			return wcfEndpointComponents;
		}

		// Token: 0x0602101B RID: 135195 RVA: 0x00B7184C File Offset: 0x00B6FA4C
		private WcfEndpointComponents GetComponentsFromCachedAssembly(ILobSystemInstance lobSystemInstance)
		{
			EndpointAddress endpointAddress = null;
			Binding binding = null;
			Type type = null;
			ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			Assembly proxyAssembly = ProxyAssemblyCache.Value.GetProxyAssembly(lobSystem);
			Dictionary<string, ContractDescription> dictionary = new Dictionary<string, ContractDescription>();
			foreach (Type type2 in proxyAssembly.GetTypes())
			{
				object[] customAttributes = type2.GetCustomAttributes(typeof(ServiceContractAttribute), false);
				if (customAttributes.Length > 0)
				{
					ContractDescription contract = ContractDescription.GetContract(type2);
					string text = contract.Namespace + contract.Name;
					if (!dictionary.ContainsKey(text))
					{
						dictionary.Add(text, contract);
					}
				}
			}
			Uri uri = WcfSystemPropertyParser.GetUri(properties, "WcfEndpointAddress");
			Type type3 = null;
			string wcfProxyNamespace = WcfSystemPropertyParser.GetWcfProxyNamespace(lobSystem.GetProperties());
			string assemblyEmbeddedWsdl = WcfProxyGenerator.GetAssemblyEmbeddedWsdl(proxyAssembly, wcfProxyNamespace);
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(assemblyEmbeddedWsdl)))
			{
				MetadataSet metadataSet = MetadataSet.ReadFrom(xmlReader);
				WsdlImporter wsdlImporter = new WsdlImporter(metadataSet);
				ServiceEndpointCollection serviceEndpointCollection = wsdlImporter.ImportAllEndpoints();
				foreach (ServiceEndpoint serviceEndpoint in serviceEndpointCollection)
				{
					ULS.SendTraceTag(1714974769U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Endpoint.ListenUri '{0}' found for LobSystemInstance : '{1}'", new object[] { serviceEndpoint.ListenUri, lobSystemInstance.Name });
					if (serviceEndpoint.ListenUri.ToString().Equals(uri.ToString(), StringComparison.OrdinalIgnoreCase))
					{
						binding = serviceEndpoint.Binding;
						binding = this.TryBindingWithIWcfBindingProvider(lobSystemInstance, binding, false);
						if (binding == null)
						{
							binding = serviceEndpoint.Binding;
							if (binding != null && binding is BasicHttpBinding)
							{
								WcfAuthenticationMode wcfAuthenticationMode = WcfSystemPropertyParser.GetWcfAuthenticationMode(properties, "WcfAuthenticationMode");
								TokenImpersonationLevel wcfImpersonationLevel = WcfSystemPropertyParser.GetWcfImpersonationLevel(properties);
								BindingConfigurator bindingConfigurator = new BindingConfigurator(binding);
								bindingConfigurator.TestForAndFixupBasicHttpBinding(wcfAuthenticationMode, wcfImpersonationLevel);
							}
						}
						endpointAddress = serviceEndpoint.Address;
						ContractDescription contract2 = serviceEndpoint.Contract;
						string text2 = (contract2.Namespace ?? "http://tempuri.org/") + contract2.Name;
						if (dictionary.ContainsKey(text2))
						{
							ContractDescription contractDescription = dictionary[text2];
							type3 = contractDescription.ContractType;
							break;
						}
						ULS.SendTraceTag(1630892906U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Could not find contract type for contract description");
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
					}
				}
			}
			if (endpointAddress == null || binding == null || type3 == null)
			{
				ULS.SendTraceTag(1630892908U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not initialize the endpoint components");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfConnectionManager_NoMatchingEndpoint"));
			}
			Type typeFromHandle = typeof(ClientBase<>);
			Type[] array = new Type[] { type3 };
			Type type4 = typeFromHandle.MakeGenericType(array);
			Type typeFromHandle2 = typeof(BdcClientBase<>);
			Type type5 = typeFromHandle2.MakeGenericType(array);
			if (properties.ContainsKey("WcfPortProxyType"))
			{
				ULS.SendTraceTag(1651127089U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Generating wcf client base through port property, type '{0}'", new object[] { properties["WcfPortProxyType"] });
				type = WcfSystemPropertyParser.GetWcfPortProxyType(properties, proxyAssembly);
			}
			else
			{
				foreach (Type type6 in proxyAssembly.GetTypes())
				{
					if (type6.IsSubclassOf(type4) || type6.IsSubclassOf(type5))
					{
						type = type6;
						break;
					}
				}
			}
			if (type == null)
			{
				ULS.SendTraceTag(1630892909U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Could not find ClientBase<> type for contract");
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_UnableToReadEndpointInformation"));
			}
			return new WcfEndpointComponents(type, binding, endpointAddress);
		}

		// Token: 0x0602101C RID: 135196 RVA: 0x00B71C20 File Offset: 0x00B6FE20
		private WcfEndpointComponents GetComponentsFromCustomProxy(ILobSystemInstance lobSystemInstance)
		{
			INamedPropertyDictionary properties = lobSystemInstance.GetLobSystem().GetProperties();
			INamedPropertyDictionary properties2 = lobSystemInstance.GetProperties();
			Uri uri = WcfSystemPropertyParser.GetUri(properties2, "WcfEndpointAddress");
			EndpointAddress endpointAddress = new EndpointAddress(uri, new AddressHeader[0]);
			Binding binding = this.TryBindingWithIWcfBindingProvider(lobSystemInstance, null, true);
			Type wcfClientBaseType = WcfSystemPropertyParser.GetWcfClientBaseType(properties);
			return new WcfEndpointComponents(wcfClientBaseType, binding, endpointAddress);
		}

		// Token: 0x0602101D RID: 135197 RVA: 0x00B71C78 File Offset: 0x00B6FE78
		private Binding TryBindingWithIWcfBindingProvider(ILobSystemInstance lobSystemInstance, Binding existingBinding, bool throwIfNotFound)
		{
			Binding binding = null;
			INamedPropertyDictionary properties = lobSystemInstance.GetLobSystem().GetProperties();
			string wcfBindingProviderTypeName = WcfSystemPropertyParser.GetWcfBindingProviderTypeName(properties, throwIfNotFound);
			if (wcfBindingProviderTypeName != null)
			{
				this.rwLockBindProviders.AcquireReaderLock(300000);
				try
				{
					if (!this.failedWcfBindingProviders.ContainsKey(wcfBindingProviderTypeName))
					{
						IWcfBindingProvider wcfBindingProvider = null;
						try
						{
							using (new SPMonitoredScope("WcfEndpointCache.TryBindingWithIWcfBindingProvider: Create Binding Provider: wcfBindingProviderTypeName : " + wcfBindingProviderTypeName))
							{
								wcfBindingProvider = WcfSystemPropertyParser.GetWcfBindingProvider(wcfBindingProviderTypeName);
							}
						}
						catch (InvalidMetadataPropertyException)
						{
							binding = existingBinding;
							LockCookie lockCookie = this.rwLockBindProviders.UpgradeToWriterLock(300000);
							try
							{
								this.failedWcfBindingProviders[wcfBindingProviderTypeName] = wcfBindingProviderTypeName;
							}
							finally
							{
								this.rwLockBindProviders.DowngradeFromWriterLock(ref lockCookie);
							}
						}
						if (wcfBindingProvider != null)
						{
							try
							{
								using (new SPMonitoredScope("WcfEndpointCache.TryBindingWithIWcfBindingProvider: CreateBinding : wcfBindingProviderTypeName : " + wcfBindingProviderTypeName))
								{
									binding = wcfBindingProvider.CreateBinding(lobSystemInstance, existingBinding);
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1668429924U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Unable to create binding from the provider implementation : {0}", new object[] { wcfBindingProvider.GetType().FullName });
								ULS.SendTraceTag(1630892910U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, ex.ToString());
								throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WcfEndpointCache_IBindingProvider"), new object[] { wcfBindingProvider.GetType().FullName }), ex);
							}
						}
					}
				}
				finally
				{
					this.rwLockBindProviders.ReleaseReaderLock();
				}
			}
			return binding;
		}

		// Token: 0x0602101E RID: 135198 RVA: 0x00B71E7C File Offset: 0x00B7007C
		private void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
		{
			if (typeof(ILobSystemStruct).IsAssignableFrom(metadataObjectType))
			{
				ULS.SendTraceTag(1731491692U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Clearing WcfEndpointCache.");
				this.rwLock.AcquireReaderLock(300000);
				try
				{
					LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(300000);
					try
					{
						this.endpointCache.Clear();
					}
					finally
					{
						this.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
				finally
				{
					this.rwLock.ReleaseReaderLock();
				}
				ULS.SendTraceTag(1731491693U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "WcfEndpointCache cleared.");
			}
		}

		// Token: 0x0401AC30 RID: 109616
		private const int LockTimeout = 300000;

		// Token: 0x0401AC31 RID: 109617
		private readonly IDictionary<ILobSystemInstance, WcfEndpointComponents> endpointCache = new Dictionary<ILobSystemInstance, WcfEndpointComponents>();

		// Token: 0x0401AC32 RID: 109618
		private readonly ReaderWriterLock rwLock = new ReaderWriterLock();

		// Token: 0x0401AC33 RID: 109619
		private static readonly object syncRoot = new object();

		// Token: 0x0401AC34 RID: 109620
		private static WcfEndpointCache instance;

		// Token: 0x0401AC35 RID: 109621
		private readonly ReaderWriterLock rwLockBindProviders = new ReaderWriterLock();

		// Token: 0x0401AC36 RID: 109622
		private Dictionary<string, string> failedWcfBindingProviders = new Dictionary<string, string>();
	}
}
