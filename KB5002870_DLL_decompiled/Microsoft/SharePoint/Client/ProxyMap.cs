using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Client;

internal static class ProxyMap
{
	private class UrlPathPartitionedInfo
	{
		private List<Type> m_metadataProviderTypes = new List<Type>();

		public string UrlPathPartition { get; set; }

		public string EntityContainerFullName { get; set; }

		public List<Type> MetadataProviderTypes => m_metadataProviderTypes;

		public string MetadataDocumentName { get; set; }

		public Assembly AssemblyDefinesMetadataDocument { get; set; }

		public Assembly AssemblyDefinesEntityContainerFullName { get; set; }

		public ODataProtocolVersion DefaultODataProtocolVersion { get; set; }

		public Assembly AssemblyDefinesDefaultODataProtocolVersion { get; set; }
	}

	private static object s_lock = new object();

	private static volatile bool s_inited;

	private static Dictionary<Type, ValueTypeConverter> s_typeToDataConverterMap;

	private static Dictionary<Guid, ValueTypeConverter> s_guidToDataConverterMap;

	private static Dictionary<Type, ServerStub> s_typeToServerProxyMap;

	private static Dictionary<Guid, ServerStub> s_guidToServerProxyMap;

	private static Dictionary<Guid, Type> s_guidToFactoryTypeMap;

	private static IDictionary<string, IDictionary<string, ServerStub>> s_edmTypeFullNameToServerProxyMap;

	private static IDictionary<string, IDictionary<string, ValueTypeConverter>> s_edmTypeFullNameToDataConverterMap;

	private static IDictionary<string, IDictionary<string, UrlSegmentAliasInfo>> s_urlSegmentAliasMap;

	private static IDictionary<string, IDictionary<string, Tuple<Type, Assembly>>> s_urlSegmentRequestHandlerMap;

	private static IDictionary<string, ISet<string>> s_excludedFromMetadataDocumentTypeFullNames;

	private static IDictionary<string, UrlPathPartitionedInfo> s_urlPathPartitionedInfoMap;

	private static List<Type> s_requestHandlerTypes;

	private static List<UrlPathPartitionedInfo> s_sortedUrlPathPartitionInfos;

	private static Hashtable s_clientObjectListServerStubs;

	private static void EnsureInited(ClientServiceHost processorSurrogate)
	{
		if (s_inited)
		{
			return;
		}
		lock (s_lock)
		{
			if (s_inited)
			{
				return;
			}
			using (processorSurrogate.CreateMonitoredScope("ProxyMap.Init", MonitoredScopeType.Default))
			{
				try
				{
					Init(processorSurrogate);
				}
				catch (Exception ex)
				{
					processorSurrogate.SendTraceTag(2151954u, TraceLevel.Error, "Error in ProxyMap.Init. Exception={0}", ex.ToString());
					throw;
				}
			}
			s_inited = true;
		}
	}

	private static void Init(ClientServiceHost processorSurrogate)
	{
		s_typeToDataConverterMap = new Dictionary<Type, ValueTypeConverter>();
		s_typeToServerProxyMap = new Dictionary<Type, ServerStub>();
		s_guidToDataConverterMap = new Dictionary<Guid, ValueTypeConverter>();
		s_guidToServerProxyMap = new Dictionary<Guid, ServerStub>();
		s_guidToFactoryTypeMap = new Dictionary<Guid, Type>();
		s_edmTypeFullNameToServerProxyMap = new Dictionary<string, IDictionary<string, ServerStub>>(StringComparer.OrdinalIgnoreCase);
		s_edmTypeFullNameToDataConverterMap = new Dictionary<string, IDictionary<string, ValueTypeConverter>>(StringComparer.OrdinalIgnoreCase);
		s_urlSegmentAliasMap = new Dictionary<string, IDictionary<string, UrlSegmentAliasInfo>>(StringComparer.OrdinalIgnoreCase);
		s_urlSegmentRequestHandlerMap = new Dictionary<string, IDictionary<string, Tuple<Type, Assembly>>>(StringComparer.OrdinalIgnoreCase);
		s_excludedFromMetadataDocumentTypeFullNames = new Dictionary<string, ISet<string>>(StringComparer.OrdinalIgnoreCase);
		s_urlPathPartitionedInfoMap = new Dictionary<string, UrlPathPartitionedInfo>(StringComparer.OrdinalIgnoreCase);
		s_requestHandlerTypes = new List<Type>();
		s_sortedUrlPathPartitionInfos = new List<UrlPathPartitionedInfo>();
		s_clientObjectListServerStubs = new Hashtable();
		HashSet<Assembly> hashSet = new HashSet<Assembly>();
		try
		{
			ProcessOneAssembly(Assembly.GetExecutingAssembly(), processorSurrogate);
			hashSet.Add(Assembly.GetExecutingAssembly());
		}
		catch (ReflectionTypeLoadException ex)
		{
			processorSurrogate.SendTraceTag(2213444u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Error when processing types in server stub DLL {0}, Error={1}", new object[2]
			{
				Assembly.GetExecutingAssembly().FullName,
				ex.ToString()
			}));
			LogLoaderExceptions(ex, processorSurrogate);
			throw;
		}
		catch (Exception ex2)
		{
			processorSurrogate.SendTraceTag(2213445u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Error when processing types in server stub DLL {0}, Error={1}", new object[2]
			{
				Assembly.GetExecutingAssembly().FullName,
				ex2.ToString()
			}));
			throw;
		}
		foreach (string proxyAssemblyName in processorSurrogate.ProxyAssemblyNames)
		{
			if (string.IsNullOrEmpty(proxyAssemblyName))
			{
				continue;
			}
			processorSurrogate.SendTraceTag(1622609u, TraceLevel.Info, string.Format(CultureInfo.InvariantCulture, "Processing server stub dll {0}.", new object[1] { proxyAssemblyName }));
			Assembly assembly = null;
			try
			{
				assembly = Utility.LoadAssembly(proxyAssemblyName);
			}
			catch (ReflectionTypeLoadException ex3)
			{
				processorSurrogate.SendTraceTag(1855883u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Error when loading {0}, Error={1}", new object[2]
				{
					proxyAssemblyName,
					ex3.ToString()
				}));
				LogLoaderExceptions(ex3, processorSurrogate);
			}
			catch (Exception ex4)
			{
				processorSurrogate.SendTraceTag(1622610u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Error when loading {0}, Error={1}", new object[2]
				{
					proxyAssemblyName,
					ex4.ToString()
				}));
				if (Utility.FIsFatalException(ex4))
				{
					throw;
				}
				processorSurrogate.SendTraceTag(1622611u, TraceLevel.Info, string.Format(CultureInfo.InvariantCulture, "Continue as it's not fatal error when loading {0}, Error={1}", new object[2]
				{
					proxyAssemblyName,
					ex4.ToString()
				}));
			}
			if (!(assembly == null) && !hashSet.Contains(assembly))
			{
				hashSet.Add(assembly);
				try
				{
					ProcessOneAssembly(assembly, processorSurrogate);
				}
				catch (ReflectionTypeLoadException ex5)
				{
					processorSurrogate.SendTraceTag(1855884u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Error when processing types in server stub DLL {0}, Error={1}", new object[2]
					{
						proxyAssemblyName,
						ex5.ToString()
					}));
					LogLoaderExceptions(ex5, processorSurrogate);
					throw;
				}
				catch (Exception ex6)
				{
					processorSurrogate.SendTraceTag(1622612u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Error when processing types in server stub DLL {0}, Error={1}", new object[2]
					{
						proxyAssemblyName,
						ex6.ToString()
					}));
					throw;
				}
			}
		}
		s_sortedUrlPathPartitionInfos = new List<UrlPathPartitionedInfo>(s_urlPathPartitionedInfoMap.Values);
		s_sortedUrlPathPartitionInfos.Sort(CompareStringByLengthDescendingOrder);
	}

	private static int CompareStringByLengthDescendingOrder(UrlPathPartitionedInfo leftInfo, UrlPathPartitionedInfo rightInfo)
	{
		string text = leftInfo.UrlPathPartition;
		string text2 = rightInfo.UrlPathPartition;
		if (text == null)
		{
			text = string.Empty;
		}
		if (text2 == null)
		{
			text2 = string.Empty;
		}
		return text2.Length.CompareTo(text.Length);
	}

	private static void ProcessOneAssembly(Assembly azzembly, ClientServiceHost processorSurrogate)
	{
		string urlPathPartition = GetUrlPathPartitionedInfoFromAssembly(azzembly, processorSurrogate).UrlPathPartition;
		IDictionary<string, ValueTypeConverter> dictionary = EnsurePartitionedDictionary(s_edmTypeFullNameToDataConverterMap, urlPathPartition);
		IDictionary<string, ServerStub> dictionary2 = EnsurePartitionedDictionary(s_edmTypeFullNameToServerProxyMap, urlPathPartition);
		ISet<string> set = EnsurePartitionedHashSet(s_excludedFromMetadataDocumentTypeFullNames, urlPathPartition);
		Type[] types = azzembly.GetTypes();
		foreach (Type type in types)
		{
			object obj = null;
			object[] customAttributes = type.GetCustomAttributes(typeof(ValueTypeConverterAttribute), inherit: false);
			if (customAttributes.Length > 0)
			{
				ValueTypeConverterAttribute valueTypeConverterAttribute = (ValueTypeConverterAttribute)customAttributes[0];
				if (valueTypeConverterAttribute.TargetType != null && typeof(ValueTypeConverter).IsAssignableFrom(type) && !string.IsNullOrEmpty(valueTypeConverterAttribute.TargetTypeId))
				{
					obj = Activator.CreateInstance(type);
					ValueTypeConverter valueTypeConverter = (ValueTypeConverter)obj;
					if (s_guidToDataConverterMap.TryGetValue(new Guid(valueTypeConverterAttribute.TargetTypeId), out var value))
					{
						processorSurrogate.SendTraceTag(6604112u, TraceLevel.Error, "The ServerTypeId '{0}' was used by both {1} and {2}", valueTypeConverterAttribute.TargetTypeId, value.TargetType, valueTypeConverter.TargetType);
					}
					s_typeToDataConverterMap[valueTypeConverterAttribute.TargetType] = valueTypeConverter;
					s_guidToDataConverterMap[new Guid(valueTypeConverterAttribute.TargetTypeId)] = valueTypeConverter;
					if (!string.IsNullOrEmpty(valueTypeConverter.TargetTypeScriptClientFullName))
					{
						if (TryGetTypeFullNameForEdmTypeFullName(urlPathPartition, valueTypeConverter.TargetTypeScriptClientFullName, out var typeFullName))
						{
							processorSurrogate.SendTraceTag(1622613u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "ScriptType '{0}' is duplicated for type '{1}' and type '{2}' in partition '{3}'.", valueTypeConverter.TargetTypeScriptClientFullName, typeFullName, valueTypeConverter.TargetType.FullName, urlPathPartition));
						}
						dictionary[valueTypeConverter.TargetTypeScriptClientFullName] = valueTypeConverter;
						if (valueTypeConverter.ExcludedFromMetadataDocument)
						{
							set.Add(valueTypeConverter.TargetTypeScriptClientFullName);
						}
					}
				}
			}
			customAttributes = type.GetCustomAttributes(typeof(ServerStubAttribute), inherit: false);
			if (customAttributes.Length <= 0)
			{
				continue;
			}
			ServerStubAttribute serverStubAttribute = (ServerStubAttribute)customAttributes[0];
			if (!(serverStubAttribute.TargetType != null) || !typeof(ServerStub).IsAssignableFrom(type) || string.IsNullOrEmpty(serverStubAttribute.TargetTypeId))
			{
				continue;
			}
			if (obj == null)
			{
				obj = Activator.CreateInstance(type);
			}
			ServerStub serverStub = (ServerStub)obj;
			if (s_guidToServerProxyMap.TryGetValue(new Guid(serverStubAttribute.TargetTypeId), out var value2))
			{
				processorSurrogate.SendTraceTag(6604113u, TraceLevel.Error, "ServerTypeId '{0}' was used by both {1} and {2}", serverStubAttribute.TargetTypeId, value2.TargetType, serverStub.TargetType);
			}
			s_typeToServerProxyMap[serverStubAttribute.TargetType] = serverStub;
			s_guidToServerProxyMap[new Guid(serverStubAttribute.TargetTypeId)] = serverStub;
			if (!string.IsNullOrEmpty(serverStub.TargetTypeScriptClientFullName))
			{
				if (TryGetTypeFullNameForEdmTypeFullName(urlPathPartition, serverStub.TargetTypeScriptClientFullName, out var typeFullName2))
				{
					processorSurrogate.SendTraceTag(1622614u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "ScriptType '{0}' is duplicated for type '{1}' and type '{2}' in partition '{3}'.", serverStub.TargetTypeScriptClientFullName, typeFullName2, serverStub.TargetType.FullName, urlPathPartition));
				}
				dictionary2[serverStub.TargetTypeScriptClientFullName] = serverStub;
				if (serverStub.ExcludedFromMetadataDocument)
				{
					set.Add(serverStub.TargetTypeScriptClientFullName);
				}
			}
		}
		object[] customAttributes2 = azzembly.GetCustomAttributes(typeof(ClientCallableObjectFactoryMapAttribute), inherit: false);
		if (customAttributes2 != null)
		{
			object[] array = customAttributes2;
			for (int j = 0; j < array.Length; j++)
			{
				ClientCallableObjectFactoryMapAttribute clientCallableObjectFactoryMapAttribute = (ClientCallableObjectFactoryMapAttribute)array[j];
				if (!string.IsNullOrEmpty(clientCallableObjectFactoryMapAttribute.Id) && clientCallableObjectFactoryMapAttribute.Type != null)
				{
					Guid key = new Guid(clientCallableObjectFactoryMapAttribute.Id);
					s_guidToFactoryTypeMap[key] = clientCallableObjectFactoryMapAttribute.Type;
				}
			}
		}
		ProcessUrlSegmentAliasMapAttribute(azzembly, processorSurrogate);
		ProcessClientServiceRequestHandlerAttribute(azzembly, processorSurrogate);
		ProcessMetadataProviderTypeAttribute(azzembly, processorSurrogate);
	}

	private static void LogLoaderExceptions(ReflectionTypeLoadException loadEx, ClientServiceHost serviceHost)
	{
		if (loadEx.LoaderExceptions != null)
		{
			Exception[] loaderExceptions = loadEx.LoaderExceptions;
			foreach (Exception ex in loaderExceptions)
			{
				serviceHost.SendTraceTag(1855885u, TraceLevel.Error, ex.ToString());
			}
		}
	}

	private static IDictionary<string, T> EnsurePartitionedDictionary<T>(IDictionary<string, IDictionary<string, T>> map, string partition)
	{
		if (!map.TryGetValue(partition, out var value))
		{
			value = (map[partition] = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase));
		}
		return value;
	}

	private static IDictionary<string, T> GetPartitionedDictionary<T>(IDictionary<string, IDictionary<string, T>> map, ClientServiceHost serviceHost)
	{
		string urlPathPartitionOrDefault = serviceHost.UrlPathPartitionOrDefault;
		if (map.TryGetValue(urlPathPartitionOrDefault, out var value))
		{
			return value;
		}
		serviceHost.SendTraceTag(6604114u, TraceLevel.Warning, "Cannot find partition '{0}'", urlPathPartitionOrDefault);
		throw new ResourceNotFoundException();
	}

	private static UrlPathPartitionedInfo GetUrlPathPartitionedInfo(ClientServiceHost serviceHost)
	{
		string urlPathPartitionOrDefault = serviceHost.UrlPathPartitionOrDefault;
		if (s_urlPathPartitionedInfoMap.TryGetValue(urlPathPartitionOrDefault, out var value))
		{
			return value;
		}
		serviceHost.SendTraceTag(6641360u, TraceLevel.Warning, "Cannot find partition '{0}'", urlPathPartitionOrDefault);
		throw new ResourceNotFoundException();
	}

	private static ISet<T> EnsurePartitionedHashSet<T>(IDictionary<string, ISet<T>> map, string partition)
	{
		if (!map.TryGetValue(partition, out var value))
		{
			value = (map[partition] = new HashSet<T>());
		}
		return value;
	}

	private static ISet<T> GetPartitionedHashSet<T>(IDictionary<string, ISet<T>> map, ClientServiceHost serviceHost)
	{
		string urlPathPartitionOrDefault = serviceHost.UrlPathPartitionOrDefault;
		if (map.TryGetValue(urlPathPartitionOrDefault, out var value))
		{
			return value;
		}
		serviceHost.SendTraceTag(6625374u, TraceLevel.Warning, "Cannot find partition '{0}'", urlPathPartitionOrDefault);
		throw new ResourceNotFoundException();
	}

	private static void ProcessUrlSegmentAliasMapAttribute(Assembly azzembly, ClientServiceHost serviceHost)
	{
		string urlPathPartition = GetUrlPathPartitionedInfoFromAssembly(azzembly, serviceHost).UrlPathPartition;
		IDictionary<string, UrlSegmentAliasInfo> dictionary = EnsurePartitionedDictionary(s_urlSegmentAliasMap, urlPathPartition);
		IDictionary<string, Tuple<Type, Assembly>> dictionary2 = EnsurePartitionedDictionary(s_urlSegmentRequestHandlerMap, urlPathPartition);
		object[] customAttributes = azzembly.GetCustomAttributes(typeof(UrlSegmentAliasMapAttribute), inherit: false);
		if (customAttributes == null)
		{
			return;
		}
		object[] array = customAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			UrlSegmentAliasMapAttribute urlSegmentAliasMapAttribute = (UrlSegmentAliasMapAttribute)array[i];
			string alias = urlSegmentAliasMapAttribute.Alias;
			string target = urlSegmentAliasMapAttribute.Target;
			serviceHost.SendTraceTag(1622615u, TraceLevel.Info, "Found URL segment alias '{0}' mapped to '{1}', type '{2}' in partition '{3}'.", alias, target, (urlSegmentAliasMapAttribute.RequestHandlerType == null) ? "<null>" : urlSegmentAliasMapAttribute.RequestHandlerType.FullName, urlPathPartition);
			UrlSegmentAliasInfo value;
			Tuple<Type, Assembly> value2;
			if (!string.IsNullOrEmpty(target))
			{
				if (dictionary.TryGetValue(alias, out value) && value.Target != target)
				{
					serviceHost.SendTraceTag(1622616u, TraceLevel.Error, "The URL segment alias '{0}' is mapped to different URLs '{1}' and '{2}' in partition {3}.", alias, value.Target, target, urlPathPartition);
				}
				if (dictionary2.TryGetValue(alias, out value2) && value2 != null)
				{
					serviceHost.SendTraceTag(1622617u, TraceLevel.Error, "The URL segment alias '{0}' is mapped to both url '{1}' and type '{2}' in partition '{3}'.", alias, target, value2.Item1.FullName, urlPathPartition);
				}
				dictionary[alias] = new UrlSegmentAliasInfo
				{
					Target = target,
					ResourceType = urlSegmentAliasMapAttribute.ResourceType,
					ExcludedFromServiceDocument = urlSegmentAliasMapAttribute.ExcludedFromServiceDocument
				};
			}
			else if (urlSegmentAliasMapAttribute.RequestHandlerType != null)
			{
				if (dictionary2.TryGetValue(alias, out value2) && value2.Item1 != urlSegmentAliasMapAttribute.RequestHandlerType)
				{
					serviceHost.SendTraceTag(1622618u, TraceLevel.Error, "The URL segment alias '{0}' is mapped to different request handler types '{1}' and '{2}' in partition '{3}'.", alias, value2.Item1.FullName, urlSegmentAliasMapAttribute.RequestHandlerType.FullName, urlPathPartition);
				}
				if (dictionary.TryGetValue(alias, out value))
				{
					serviceHost.SendTraceTag(1622619u, TraceLevel.Error, "The URL segment alias '{0}' is mapped to both url '{1}' and  type'{2}' in partition '{3}'.", alias, value.Target, urlSegmentAliasMapAttribute.RequestHandlerType.FullName, urlPathPartition);
				}
				dictionary2[alias] = new Tuple<Type, Assembly>(urlSegmentAliasMapAttribute.RequestHandlerType, azzembly);
			}
		}
	}

	private static void ProcessClientServiceRequestHandlerAttribute(Assembly azzembly, ClientServiceHost serviceHost)
	{
		object[] customAttributes = azzembly.GetCustomAttributes(typeof(ClientServiceProcessingHandlerTypeAttribute), inherit: false);
		if (customAttributes == null)
		{
			return;
		}
		object[] array = customAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			ClientServiceProcessingHandlerTypeAttribute clientServiceProcessingHandlerTypeAttribute = (ClientServiceProcessingHandlerTypeAttribute)array[i];
			if (!s_requestHandlerTypes.Contains(clientServiceProcessingHandlerTypeAttribute.ProcessingHandlerType))
			{
				serviceHost.SendTraceTag(1622620u, TraceLevel.Info, string.Format(CultureInfo.InvariantCulture, "Found client service request handler type {0}", new object[1] { clientServiceProcessingHandlerTypeAttribute.ProcessingHandlerType.FullName }));
				s_requestHandlerTypes.Add(clientServiceProcessingHandlerTypeAttribute.ProcessingHandlerType);
			}
		}
	}

	private static void ProcessMetadataProviderTypeAttribute(Assembly azzembly, ClientServiceHost serviceHost)
	{
		object[] customAttributes = azzembly.GetCustomAttributes(typeof(MetadataProviderTypeAttribute), inherit: false);
		if (customAttributes == null)
		{
			return;
		}
		UrlPathPartitionedInfo urlPathPartitionedInfoFromAssembly = GetUrlPathPartitionedInfoFromAssembly(azzembly, serviceHost);
		object[] array = customAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			MetadataProviderTypeAttribute metadataProviderTypeAttribute = (MetadataProviderTypeAttribute)array[i];
			if (!urlPathPartitionedInfoFromAssembly.MetadataProviderTypes.Contains(metadataProviderTypeAttribute.ProviderType))
			{
				serviceHost.SendTraceTag(1622621u, TraceLevel.Info, "Found metadata provider type {0}", metadataProviderTypeAttribute.ProviderType);
				urlPathPartitionedInfoFromAssembly.MetadataProviderTypes.Add(metadataProviderTypeAttribute.ProviderType);
			}
		}
	}

	private static bool TryGetTypeFullNameForEdmTypeFullName(string partition, string edmTypeName, out string typeFullName)
	{
		if (s_edmTypeFullNameToServerProxyMap.TryGetValue(partition, out var value) && value.TryGetValue(edmTypeName, out var value2))
		{
			typeFullName = value2.TargetType.FullName;
			return true;
		}
		if (s_edmTypeFullNameToDataConverterMap.TryGetValue(partition, out var value3) && value3.TryGetValue(edmTypeName, out var value4))
		{
			typeFullName = value4.TargetType.FullName;
			return true;
		}
		typeFullName = null;
		return false;
	}

	private static UrlPathPartitionedInfo GetUrlPathPartitionedInfoFromAssembly(Assembly azzembly, ClientServiceHost serviceHost)
	{
		object[] customAttributes = azzembly.GetCustomAttributes(typeof(RESTfulRequestPathPartitionAttribute), inherit: false);
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		ODataProtocolVersion oDataProtocolVersion = ODataProtocolVersion.None;
		if (customAttributes != null)
		{
			object[] array = customAttributes;
			int num = 0;
			if (num < array.Length)
			{
				RESTfulRequestPathPartitionAttribute rESTfulRequestPathPartitionAttribute = (RESTfulRequestPathPartitionAttribute)array[num];
				text = rESTfulRequestPathPartitionAttribute.Partition;
				if (text == null)
				{
					text = string.Empty;
				}
				text2 = rESTfulRequestPathPartitionAttribute.EntityContainerFullName;
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				if (!string.IsNullOrEmpty(rESTfulRequestPathPartitionAttribute.MetadataDocumentName))
				{
					text3 = rESTfulRequestPathPartitionAttribute.MetadataDocumentName;
				}
				oDataProtocolVersion = rESTfulRequestPathPartitionAttribute.DefaultODataProtocolVersion;
			}
		}
		text = text.Trim();
		text = text.Trim('/');
		serviceHost.SendTraceTag(6604115u, TraceLevel.Info, "Partition={0}, Assembly={1}, EntityContainerFullName={2}, DefaultODataProtocolVersion={3}", text, azzembly.FullName, text2, oDataProtocolVersion);
		text = text.ToLowerInvariant();
		if (s_urlPathPartitionedInfoMap.TryGetValue(text, out var value))
		{
			if (!string.IsNullOrEmpty(text3))
			{
				if (string.IsNullOrEmpty(value.MetadataDocumentName))
				{
					serviceHost.SendTraceTag(16801792u, TraceLevel.Info, "Assembly {0} specifies the MetadataDocumentName as '{1}'", azzembly.FullName, text3);
					value.MetadataDocumentName = text3;
					value.AssemblyDefinesMetadataDocument = azzembly;
				}
				else if (!string.Equals(text3, value.MetadataDocumentName))
				{
					serviceHost.SendTraceTag(16801793u, TraceLevel.Error, "Incompatible MetadataDocumentName between assemblies. Assembly {0} specifies MetadataDocumentName as '{1}'. Assembly {2} specifies MetadataDocumentName as '{3}'", value.AssemblyDefinesMetadataDocument.FullName, value.MetadataDocumentName, azzembly.FullName, text3);
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				if (string.IsNullOrEmpty(value.EntityContainerFullName))
				{
					serviceHost.SendTraceTag(6641361u, TraceLevel.Info, "Assembly {0} specifies the EntityContainerFullName as '{1}'", azzembly.FullName, text2);
					value.EntityContainerFullName = text2;
					value.AssemblyDefinesEntityContainerFullName = azzembly;
				}
				else if (!string.Equals(text2, value.EntityContainerFullName))
				{
					serviceHost.SendTraceTag(6641362u, TraceLevel.Error, "Incompatible EntityContainerFullName between assemblies. Assembly {0} specifies EntityCotnainerFullName as '{1}'. Assembly {2} specifies EntityContainerFullName as '{3}'", value.AssemblyDefinesEntityContainerFullName.FullName, value.EntityContainerFullName, azzembly.FullName, text2);
				}
			}
			if (oDataProtocolVersion != ODataProtocolVersion.None)
			{
				if (value.DefaultODataProtocolVersion == ODataProtocolVersion.None)
				{
					serviceHost.SendTraceTag(6670410u, TraceLevel.Info, "Assembly {0} specifies the DefaultODataProtocolVersion as '{1}'", azzembly.FullName, oDataProtocolVersion);
					value.DefaultODataProtocolVersion = oDataProtocolVersion;
					value.AssemblyDefinesDefaultODataProtocolVersion = azzembly;
				}
				else if (value.DefaultODataProtocolVersion != oDataProtocolVersion)
				{
					serviceHost.SendTraceTag(6670411u, TraceLevel.Error, "Incompatible DefaultODataProtocolVersion between assemblies. Assembly {0} specifies DefaultODataProtocolVersion as '{1}'. Assembly {2} specifies DefaultODataProtocolVersion as '{3}'", value.AssemblyDefinesDefaultODataProtocolVersion.FullName, value.DefaultODataProtocolVersion, azzembly.FullName, oDataProtocolVersion);
				}
			}
		}
		else
		{
			value = new UrlPathPartitionedInfo();
			value.UrlPathPartition = text;
			value.EntityContainerFullName = text2;
			value.AssemblyDefinesEntityContainerFullName = azzembly;
			value.DefaultODataProtocolVersion = oDataProtocolVersion;
			value.AssemblyDefinesDefaultODataProtocolVersion = azzembly;
			value.MetadataDocumentName = text3;
			value.AssemblyDefinesMetadataDocument = azzembly;
			s_urlPathPartitionedInfoMap[text] = value;
		}
		return value;
	}

	public static void GetUrlPathPartitionAndAdjustedPath(ClientServiceHost serviceHost, string path, out string partition, out string newPath)
	{
		EnsureInited(serviceHost);
		foreach (UrlPathPartitionedInfo s_sortedUrlPathPartitionInfo in s_sortedUrlPathPartitionInfos)
		{
			partition = s_sortedUrlPathPartitionInfo.UrlPathPartition;
			if (partition.Length > 0 && path.StartsWith(partition, StringComparison.OrdinalIgnoreCase) && (path.Length == partition.Length || path[partition.Length] == '/'))
			{
				if (path.Length == partition.Length)
				{
					newPath = string.Empty;
				}
				else
				{
					newPath = path.Substring(partition.Length + 1);
				}
				return;
			}
		}
		partition = string.Empty;
		newPath = path;
	}

	public static string GetEntityContainerFullName(ClientServiceHost serviceHost)
	{
		EnsureInited(serviceHost);
		UrlPathPartitionedInfo urlPathPartitionedInfo = GetUrlPathPartitionedInfo(serviceHost);
		return urlPathPartitionedInfo.EntityContainerFullName;
	}

	public static string GetMetadataDocumentName(ClientServiceHost serviceHost, out Assembly assembly)
	{
		EnsureInited(serviceHost);
		UrlPathPartitionedInfo urlPathPartitionedInfo = GetUrlPathPartitionedInfo(serviceHost);
		assembly = urlPathPartitionedInfo.AssemblyDefinesMetadataDocument;
		return urlPathPartitionedInfo.MetadataDocumentName;
	}

	public static ODataProtocolVersion GetDefaultODataProtocolVersion(ClientServiceHost serviceHost, string path)
	{
		EnsureInited(serviceHost);
		GetUrlPathPartitionAndAdjustedPath(serviceHost, path, out var partition, out var _);
		if (!s_urlPathPartitionedInfoMap.TryGetValue(partition, out var value))
		{
			serviceHost.SendTraceTag(6670412u, TraceLevel.Warning, "Cannot find partition '{0}'", partition);
			throw new ResourceNotFoundException();
		}
		return value.DefaultODataProtocolVersion;
	}

	public static IEnumerable<ValueTypeConverter> GetValueTypeConverters(ClientServiceHost serviceHost)
	{
		EnsureInited(serviceHost);
		IDictionary<string, ValueTypeConverter> partitionedDictionary = GetPartitionedDictionary(s_edmTypeFullNameToDataConverterMap, serviceHost);
		return partitionedDictionary.Values;
	}

	public static IEnumerable<ServerStub> GetServerStubs(ClientServiceHost serviceHost)
	{
		EnsureInited(serviceHost);
		IDictionary<string, ServerStub> partitionedDictionary = GetPartitionedDictionary(s_edmTypeFullNameToServerProxyMap, serviceHost);
		return partitionedDictionary.Values;
	}

	public static ValueTypeConverter GetValueTypeConverter(Type type, ClientServiceHost processorSurrogate)
	{
		EnsureInited(processorSurrogate);
		ValueTypeConverter value = null;
		if (s_typeToDataConverterMap.TryGetValue(type, out value))
		{
			return value;
		}
		return null;
	}

	public static ValueTypeConverter GetValueTypeConverter(Guid typeId, ClientServiceHost processorSurrogate)
	{
		EnsureInited(processorSurrogate);
		ValueTypeConverter value = null;
		if (s_guidToDataConverterMap.TryGetValue(typeId, out value))
		{
			return value;
		}
		return null;
	}

	public static ServerStub GetServerStub(Type type, ClientServiceHost processorSurrogate)
	{
		EnsureInited(processorSurrogate);
		ServerStub value = null;
		if (s_typeToServerProxyMap.TryGetValue(type, out value))
		{
			if (processorSurrogate.ShouldCheckBlockedServerStubAssembly)
			{
				processorSurrogate.CheckBlockedServerStubAssembly(value.GetType().Assembly);
			}
			return value;
		}
		Type type2 = type;
		type = type.BaseType;
		while (type != null && type != typeof(object))
		{
			if (s_typeToServerProxyMap.TryGetValue(type, out value))
			{
				if (processorSurrogate.ShouldCheckBlockedServerStubAssembly)
				{
					processorSurrogate.CheckBlockedServerStubAssembly(value.GetType().Assembly);
				}
				return value;
			}
			type = type.BaseType;
		}
		Type elementType = ExpressionUtility.GetElementType(type2);
		if (elementType != null && s_typeToServerProxyMap.TryGetValue(elementType, out var value2))
		{
			if (processorSurrogate.ShouldCheckBlockedServerStubAssembly)
			{
				processorSurrogate.CheckBlockedServerStubAssembly(value2.GetType().Assembly);
			}
			return GetClientObjectListServerStub(elementType);
		}
		if (processorSurrogate.IsFeatureEnabled(ClientServiceExpFeatureId.MicroService))
		{
			return processorSurrogate.GetLocalStubFromType(type2);
		}
		return null;
	}

	private static ServerStub GetClientObjectListServerStub(Type elementType)
	{
		ServerStub serverStub = s_clientObjectListServerStubs[elementType] as ServerStub;
		if (serverStub == null)
		{
			MethodInfo method = typeof(ProxyMap).GetMethod("CreateClientObjectListServerStub", BindingFlags.Static | BindingFlags.NonPublic);
			MethodInfo methodInfo = method.MakeGenericMethod(elementType);
			serverStub = (ServerStub)methodInfo.Invoke(null, null);
			lock (s_lock)
			{
				s_clientObjectListServerStubs[elementType] = serverStub;
			}
		}
		return serverStub;
	}

	private static ClientObjectListServerStub<T> CreateClientObjectListServerStub<T>()
	{
		return new ClientObjectListServerStub<T>();
	}

	public static ServerStub GetServerStub(Guid typeId, ClientServiceHost processorSurrogate)
	{
		EnsureInited(processorSurrogate);
		ServerStub value = null;
		if (s_guidToServerProxyMap.TryGetValue(typeId, out value))
		{
			if (processorSurrogate.ShouldCheckBlockedServerStubAssembly)
			{
				processorSurrogate.CheckBlockedServerStubAssembly(value.GetType().Assembly);
			}
			return value;
		}
		return null;
	}

	public static ServerStub GetServerStubForEdmTypeName(string edmTypeName, ClientServiceHost processorSurrogate)
	{
		if (edmTypeName == null)
		{
			throw new ArgumentNullException("edmTypeName");
		}
		EnsureInited(processorSurrogate);
		IDictionary<string, ServerStub> partitionedDictionary = GetPartitionedDictionary(s_edmTypeFullNameToServerProxyMap, processorSurrogate);
		ServerStub value = null;
		if (partitionedDictionary.TryGetValue(edmTypeName, out value))
		{
			if (processorSurrogate.ShouldCheckBlockedServerStubAssembly)
			{
				processorSurrogate.CheckBlockedServerStubAssembly(value.GetType().Assembly);
			}
			return value;
		}
		if (processorSurrogate.IsFeatureEnabled(ClientServiceExpFeatureId.MicroService))
		{
			return processorSurrogate.GetLocalServerStubForEdmTypeName(edmTypeName);
		}
		return null;
	}

	public static ValueTypeConverter GetValueTypeConverterForEdmTypeName(string edmTypeName, ClientServiceHost processorSurrogate)
	{
		if (edmTypeName == null)
		{
			throw new ArgumentNullException("edmTypeName");
		}
		EnsureInited(processorSurrogate);
		IDictionary<string, ValueTypeConverter> partitionedDictionary = GetPartitionedDictionary(s_edmTypeFullNameToDataConverterMap, processorSurrogate);
		ValueTypeConverter value = null;
		if (partitionedDictionary.TryGetValue(edmTypeName, out value))
		{
			return value;
		}
		return null;
	}

	internal static IDictionary<string, UrlSegmentAliasInfo> GetUrlSegmentAliasMap(ClientServiceHost serviceHost)
	{
		EnsureInited(serviceHost);
		return GetPartitionedDictionary(s_urlSegmentAliasMap, serviceHost);
	}

	internal static ISet<string> GetExcludedFromMetadataDocumentTypeFullNames(ClientServiceHost serviceHost)
	{
		EnsureInited(serviceHost);
		return GetPartitionedHashSet(s_excludedFromMetadataDocumentTypeFullNames, serviceHost);
	}

	public static string TryExpandUrlSegment(string urlSegment, ClientServiceHost processorSurrogate)
	{
		if (urlSegment == null)
		{
			throw new ArgumentNullException("urlSegment");
		}
		EnsureInited(processorSurrogate);
		UrlSegmentAliasInfo value = null;
		IDictionary<string, UrlSegmentAliasInfo> partitionedDictionary = GetPartitionedDictionary(s_urlSegmentAliasMap, processorSurrogate);
		if (partitionedDictionary.TryGetValue(urlSegment, out value))
		{
			return value.Target;
		}
		return null;
	}

	public static IRESTfulRequestHandler TryGetRequestHandler(string urlSegment, ClientServiceHost processorSurrogate)
	{
		if (urlSegment == null)
		{
			throw new ArgumentNullException("urlSegment");
		}
		EnsureInited(processorSurrogate);
		IDictionary<string, Tuple<Type, Assembly>> partitionedDictionary = GetPartitionedDictionary(s_urlSegmentRequestHandlerMap, processorSurrogate);
		if (partitionedDictionary.TryGetValue(urlSegment, out var value))
		{
			if (processorSurrogate.ShouldCheckBlockedServerStubAssembly)
			{
				processorSurrogate.CheckBlockedServerStubAssembly(value.Item2);
			}
			return Activator.CreateInstance(value.Item1) as IRESTfulRequestHandler;
		}
		return null;
	}

	public static ClientCallableObjectFactory CreateObjectFactory(Guid factoryTypeId, ClientServiceHost processorSurrogate)
	{
		EnsureInited(processorSurrogate);
		Type value = null;
		if (s_guidToFactoryTypeMap.TryGetValue(factoryTypeId, out value))
		{
			object obj = Activator.CreateInstance(value);
			return obj as ClientCallableObjectFactory;
		}
		return null;
	}

	public static IEnumerable<ClientServiceProcessingHandler> CreateServiceRequestHandlers(ClientServiceHost serviceHost)
	{
		EnsureInited(serviceHost);
		foreach (Type type in s_requestHandlerTypes)
		{
			if (!(Activator.CreateInstance(type) is ClientServiceProcessingHandler handler))
			{
				serviceHost.SendTraceTag(1622622u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Type '{0}' is not a ClientServiceRequestHandler type.", new object[1] { type.FullName }));
			}
			else
			{
				handler.Initialize(serviceHost);
				yield return handler;
			}
		}
	}

	public static IEnumerable<EdmModelProvider> CreateEdmModelProviders(ClientServiceHost serviceHost)
	{
		EnsureInited(serviceHost);
		UrlPathPartitionedInfo partitionInfo = GetUrlPathPartitionedInfo(serviceHost);
		foreach (Type type in partitionInfo.MetadataProviderTypes)
		{
			if (!(Activator.CreateInstance(type) is EdmModelProvider provider))
			{
				serviceHost.SendTraceTag(1622623u, TraceLevel.Error, "Type '{0}' is not a EdmModelProvider type.", type.FullName);
			}
			else
			{
				yield return provider;
			}
		}
	}

	internal static Type GetServerTypeFromTypeId(Guid typeId, ClientServiceHost serviceHost)
	{
		ServerStub serverStub = GetServerStub(typeId, serviceHost);
		if (serverStub != null)
		{
			return serverStub.TargetType;
		}
		return GetValueTypeConverter(typeId, serviceHost)?.TargetType;
	}
}
