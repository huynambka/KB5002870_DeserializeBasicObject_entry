using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal sealed class SPDelegateManager
{
	private static object s_sync = new object();

	private static Mutex s_mutex;

	private static Dictionary<Guid, Dictionary<string, string>> s_dictDelegateProperties;

	private static Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> s_dictInitialType;

	private static bool? s_ignoreMissingUpgradeAssembly;

	private Dictionary<Guid, Type> m_dictDelegateId;

	private Dictionary<Type, Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>> m_dictCompleteType;

	private SPVolatileCache<Type, Type[]> m_cacheTypes = new SPVolatileCache<Type, Type[]>();

	private SPVolatileCache<object, Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>> m_cacheDelegate;

	private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<SPDelegate>>>>> m_cacheDelegateList;

	private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IUpgrader>>>>> m_cacheUpgraders;

	private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>> m_cacheHierarchyBuilders;

	private SPLog m_log;

	private SPXmlConfigurationManager m_xmlConfigurationManager;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	private SPXmlConfigurationManager XmlConfigurationManager
	{
		get
		{
			if (m_xmlConfigurationManager == null)
			{
				m_xmlConfigurationManager = SPXmlConfigurationManager.InstanceCurrentVersion;
			}
			return m_xmlConfigurationManager;
		}
	}

	private Mutex TypeDictionaryMutex
	{
		get
		{
			if (s_mutex == null)
			{
				Mutex value = new Mutex();
				Interlocked.CompareExchange(ref s_mutex, value, null);
			}
			return s_mutex;
		}
	}

	private bool IgnoreMissingUpgradeAssembly
	{
		get
		{
			if (!s_ignoreMissingUpgradeAssembly.HasValue)
			{
				int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "IgnoreMissingUpgradeAssembly", 0);
				Log.DebugTag(2459097u, "IgnoreMissingUpgradeAssembly = " + localMachineRegistryValue.ToString(CultureInfo.InvariantCulture));
				s_ignoreMissingUpgradeAssembly = localMachineRegistryValue != 0;
			}
			return s_ignoreMissingUpgradeAssembly == true;
		}
	}

	private Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> InitialTypeDictionary
	{
		get
		{
			if (s_dictInitialType == null)
			{
				Mutex typeDictionaryMutex = TypeDictionaryMutex;
				try
				{
					Log.DebugTag(2459098u, string.Format(CultureInfo.InvariantCulture, "Waiting for mutex to initialize type dictionary"));
					typeDictionaryMutex.WaitOne();
					Log.DebugTag(2459099u, string.Format(CultureInfo.InvariantCulture, "Obtained mutex"));
					if (s_dictInitialType == null)
					{
						Log.DebugTag(2459100u, string.Format(CultureInfo.InvariantCulture, "Registering assemblies and sequences"));
						Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> dictionary = new Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>();
						m_dictDelegateId = new Dictionary<Guid, Type>();
						Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
						List<Assembly> list = new List<Assembly>();
						list.Add(Assembly.GetExecutingAssembly());
						GetAssembliesForDatabaseExtensions(list);
						foreach (Assembly item in list)
						{
							uint nOrder = 0u;
							RegisterAssembly(dictionary, item, nOrder);
							dictionary2[item.FullName] = "database extensions";
						}
						List<SPXmlConfiguration> list2 = XmlConfigurationManager.SelectXmlConfigurations(SPXmlConfiguration.AssemblyXPath);
						foreach (SPXmlConfiguration item2 in list2)
						{
							if (item2.Assembly != null)
							{
								if (!dictionary2.ContainsKey(item2.Assembly.FullName))
								{
									RegisterAssembly(dictionary, item2.Assembly, item2.AssemblyOrder);
									dictionary2[item2.Assembly.FullName] = item2.FileName;
									continue;
								}
								Log.DebugTag(2459101u, string.Format(CultureInfo.InvariantCulture, "Assembly [{0}] is registered in both [{1}] and [{2}]. Do not process it twice.", new object[3]
								{
									item2.Assembly.FullName,
									item2.FileName,
									dictionary2[item2.Assembly.FullName]
								}));
							}
						}
						list2 = XmlConfigurationManager.SelectXmlConfigurations(SPXmlConfiguration.DelegatePropertyXPath);
						foreach (SPXmlConfiguration item3 in list2)
						{
							RegisterDelegateProperty(DictDelegateProperties, item3);
						}
						Log.DebugTag(2459102u, string.Format(CultureInfo.InvariantCulture, "Ready to initialize the type dictionary"));
						Interlocked.CompareExchange(ref s_dictInitialType, dictionary, null);
						Log.DebugTag(2459103u, string.Format(CultureInfo.InvariantCulture, "Type dictionary initialized."));
					}
					else
					{
						Log.DebugTag(2459104u, string.Format(CultureInfo.InvariantCulture, "Type dictionary already initialized."));
					}
				}
				finally
				{
					typeDictionaryMutex.ReleaseMutex();
					Log.DebugTag(2459105u, string.Format(CultureInfo.InvariantCulture, "Mutex released."));
				}
			}
			return s_dictInitialType;
		}
	}

	private Dictionary<Type, Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>> CompleteTypeDictionary
	{
		get
		{
			if (m_dictCompleteType == null)
			{
				m_dictCompleteType = new Dictionary<Type, Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>>();
			}
			return m_dictCompleteType;
		}
	}

	private static Dictionary<Guid, Dictionary<string, string>> DictDelegateProperties
	{
		get
		{
			if (s_dictDelegateProperties == null)
			{
				Dictionary<Guid, Dictionary<string, string>> value = new Dictionary<Guid, Dictionary<string, string>>();
				Interlocked.CompareExchange(ref s_dictDelegateProperties, value, null);
			}
			return s_dictDelegateProperties;
		}
	}

	private SPVolatileCache<object, Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>> DelegateCache
	{
		get
		{
			if (m_cacheDelegate == null)
			{
				m_cacheDelegate = new SPVolatileCache<object, Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>>();
			}
			return m_cacheDelegate;
		}
	}

	private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<SPDelegate>>>>> DelegateListCache
	{
		get
		{
			if (m_cacheDelegateList == null)
			{
				m_cacheDelegateList = new SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<SPDelegate>>>>>();
			}
			return m_cacheDelegateList;
		}
	}

	private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IUpgrader>>>>> UpgraderListCache
	{
		get
		{
			if (m_cacheUpgraders == null)
			{
				m_cacheUpgraders = new SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IUpgrader>>>>>();
			}
			return m_cacheUpgraders;
		}
	}

	private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>> HierarchyBuilderListCache
	{
		get
		{
			if (m_cacheHierarchyBuilders == null)
			{
				m_cacheHierarchyBuilders = new SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>>();
			}
			return m_cacheHierarchyBuilders;
		}
	}

	private void GetAssembliesForDatabaseExtensions(List<Assembly> list)
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			Log.DebugTag(3731535u, string.Format(CultureInfo.InvariantCulture, "ContentService is null; will not consider database extensions."));
			return;
		}
		foreach (Type item in (IEnumerable<Type>)contentService.RegisteredDatabaseExtensionTypes)
		{
			Assembly assembly = item.Assembly;
			if (!list.Contains(assembly))
			{
				list.Add(item.Assembly);
			}
		}
	}

	internal SPDelegateManager()
	{
	}

	private void RegisterAssembly(Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> dictInitialType, Assembly asm, uint nOrder)
	{
		Log.DebugTag(2459106u, string.Format(CultureInfo.InvariantCulture, "Begin registering {0}.", new object[1] { asm.FullName }));
		IList<Type> list = null;
		string empty = string.Empty;
		FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.None);
		fileIOPermission.AllFiles = FileIOPermissionAccess.PathDiscovery;
		fileIOPermission.Assert();
		AssemblyName name;
		try
		{
			name = asm.GetName();
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
		try
		{
			Type type = asm.GetType(name.Name + ".UpgradeAssemblyManifest", throwOnError: false);
			IAssemblyManifest assemblyManifest = null;
			if (null != type && Activator.CreateInstance(type) is IAssemblyManifest assemblyManifest2)
			{
				Log.DebugTag(2459107u, string.Format(CultureInfo.InvariantCulture, "Using assembly manifest {0}.", new object[1] { type }));
				list = assemblyManifest2.Delegates;
			}
			else
			{
				Log.DebugTag(2459136u, string.Format(CultureInfo.InvariantCulture, "No assembly manifest found."));
				list = asm.GetTypes();
			}
		}
		catch (InvalidProgramException ex)
		{
			empty = $"Error in method Register Assembly. Could not get Delegates for Assembly {asm.FullName}. Exception thrown is {ex.ToString()}";
			Log.ErrorTag(8726239u, empty);
			SPUpgradeException ex2 = new SPUpgradeException(empty);
			throw ex2;
		}
		catch (ReflectionTypeLoadException ex3)
		{
			Exception[] loaderExceptions = ex3.LoaderExceptions;
			empty = string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes on assembly {0}.", new object[1] { asm.FullName });
			Exception[] array = loaderExceptions;
			foreach (Exception ex4 in array)
			{
				empty = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2] { empty, ex4.Message });
			}
			Log.ErrorTag(2459137u, empty);
			if (IgnoreMissingUpgradeAssembly)
			{
				return;
			}
			SPUpgradeException ex5 = new SPUpgradeException(empty);
			throw ex5;
		}
		catch (Exception exception)
		{
			Log.ErrorTag(2459138u, string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes()"), exception);
			throw;
		}
		Type tpTarget = null;
		PhaseAttribute phaseAttribute = null;
		foreach (Type item in list)
		{
			if (IsValidDelegate(item, out tpTarget))
			{
				int nPhase = ((SPUtility.GetAttribute(item, typeof(PhaseAttribute), bRequired: false) is PhaseAttribute phaseAttribute2) ? phaseAttribute2.Phase : int.MaxValue);
				RegisterDelegateType(dictInitialType, item, tpTarget, nPhase, nOrder);
			}
		}
		Log.DebugTag(2459139u, string.Format(CultureInfo.InvariantCulture, "End registering {0}.", new object[1] { asm.FullName }));
	}

	private void RegisterDelegateProperty(Dictionary<Guid, Dictionary<string, string>> dictDelegateProperties, SPXmlConfiguration xc)
	{
		XmlNodeList xmlNodeList = xc.SelectNodes(SPXmlConfiguration.DelegatePropertyXPath, SPXmlConfiguration.XmlNamespaceManager);
		if (xmlNodeList == null || xmlNodeList.Count == 0)
		{
			Log.DebugTag(2459140u, "Xml config file " + xc.FileName + " unexpectedly has no SequenceProperties nodes");
			return;
		}
		foreach (XmlNode item in xmlNodeList)
		{
			Guid guid;
			try
			{
				guid = new Guid(item.Attributes["Id"].Value);
			}
			catch (Exception ex)
			{
				Log.DebugTag(2459141u, "Error reading guid: " + ex.Message);
				throw;
			}
			Log.VerboseTag(2459142u, "Registering delegate properties for sequence " + guid);
			if (!dictDelegateProperties.TryGetValue(guid, out var value))
			{
				value = (dictDelegateProperties[guid] = new Dictionary<string, string>());
			}
			string xpath = "u:Property";
			XmlNodeList xmlNodeList2 = item.SelectNodes(xpath, SPXmlConfiguration.XmlNamespaceManager);
			foreach (XmlNode item2 in xmlNodeList2)
			{
				try
				{
					string value2 = item2.Attributes["Name"].Value;
					string text = (value[value2] = item2.Attributes["Value"].Value);
					Log.VerboseTag(2459143u, "Read property, name = '" + value2 + "'");
					Log.VerboseTag(2459144u, "Read property, value = '" + text + "'");
				}
				catch (Exception ex2)
				{
					Log.DebugTag(2459145u, "Error reading sequence property: " + ex2.Message);
					throw;
				}
			}
		}
	}

	internal string GetProperty(Guid id, string name)
	{
		if (DictDelegateProperties == null || !DictDelegateProperties.TryGetValue(id, out var value))
		{
			Log.DebugTag(2459146u, "No properties registered for sequence " + id);
			return null;
		}
		if (!value.TryGetValue(name, out var value2))
		{
			Log.DebugTag(2459147u, string.Concat("Sequence ", id, " has no property named ", name));
			return null;
		}
		Log.VerboseTag(2459148u, string.Concat("Returning property ", name, " for sequence ", id, ": ", value2));
		return value2;
	}

	private bool IsValidDelegate(Type tpDelegate, out Type tpTarget)
	{
		tpTarget = null;
		if (!tpDelegate.IsSubclassOf(typeof(SPDelegate)) || tpDelegate.IsAbstract)
		{
			return false;
		}
		if (!(SPUtility.GetAttribute(tpDelegate, typeof(TargetUpgradableObjectAttribute), bRequired: false) is TargetUpgradableObjectAttribute targetUpgradableObjectAttribute))
		{
			Log.ErrorTag(2459149u, string.Format(CultureInfo.InvariantCulture, "Delegate type [{0}] does not have a target upgradable object attribute defined.", new object[1] { tpDelegate }));
			return false;
		}
		if (targetUpgradableObjectAttribute.TargetUpgradableObjectType.GetCustomAttributes(typeof(UpgradableAttribute), inherit: true).Length == 0)
		{
			Log.ErrorTag(2459150u, string.Format(CultureInfo.InvariantCulture, "Delegate type [{0}] has a target upgradable object [{1}] that is not marked as upgradable", new object[2] { tpDelegate, targetUpgradableObjectAttribute.TargetUpgradableObjectType }));
			return false;
		}
		if (null != tpDelegate.GetInterface("Microsoft.SharePoint.Upgrade.ISchemaVersioned"))
		{
			Guid guid = new Guid(((GuidAttribute)SPUtility.GetAttribute(tpDelegate, typeof(GuidAttribute), bRequired: true)).Value);
			if (m_dictDelegateId.ContainsKey(guid))
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Duplicate Id [{0}] on sequence [{1}] and [{2}]", new object[3]
				{
					guid,
					m_dictDelegateId[guid].FullName,
					tpDelegate.FullName
				}));
			}
			m_dictDelegateId[guid] = tpDelegate;
		}
		if (SPUtility.GetAttribute(tpDelegate, typeof(ContentDatabaseExtensionAttribute), bRequired: false) is ContentDatabaseExtensionAttribute contentDatabaseExtensionAttribute && (contentDatabaseExtensionAttribute.ContentDatabaseExtensionType == null || SPWebService.ContentService == null || SPWebService.ContentService.RegisteredDatabaseExtensionTypes == null || !SPWebService.ContentService.RegisteredDatabaseExtensionTypes.Contains(contentDatabaseExtensionAttribute.ContentDatabaseExtensionType)))
		{
			Log.InfoTag(5771928u, string.Format(CultureInfo.InvariantCulture, "Ignoring upgrade sequence: {0} because related content database extension {1} is not enabled.", new object[2]
			{
				tpDelegate.ToString(),
				contentDatabaseExtensionAttribute.ContentDatabaseExtensionType.ToString()
			}));
			return false;
		}
		tpTarget = targetUpgradableObjectAttribute.TargetUpgradableObjectType;
		return null != tpTarget;
	}

	private void RegisterDelegateType(Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> dictInitialType, Type tpDelegate, Type tpObject, int nPhase, uint nOrder)
	{
		if (null == tpDelegate)
		{
			throw new ArgumentNullException("tpDelegate");
		}
		if (null == tpObject)
		{
			throw new ArgumentNullException("tpObject");
		}
		Log.DebugTag(2459151u, string.Format(CultureInfo.InvariantCulture, "Registering [{0}] for [{1}], Phase: {2}, Order: {3}.", tpDelegate.FullName, tpObject.FullName, nPhase, nOrder));
		if (!dictInitialType.TryGetValue(tpObject, out var value))
		{
			SortedList<int, SortedList<uint, List<Type>>> sortedList = (dictInitialType[tpObject] = new SortedList<int, SortedList<uint, List<Type>>>());
			value = sortedList;
		}
		if (!value.TryGetValue(nPhase, out var value2))
		{
			SortedList<uint, List<Type>> sortedList3 = (value[nPhase] = new SortedList<uint, List<Type>>());
			value2 = sortedList3;
		}
		if (!value2.TryGetValue(nOrder, out var value3))
		{
			List<Type> list = (value2[nOrder] = new List<Type>());
			value3 = list;
		}
		value3.Add(tpDelegate);
	}

	private bool ObjectNeedsRefresh(List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass, object o)
	{
		if (lstClass == null)
		{
			return false;
		}
		SPPersistedObject sPPersistedObject = o as SPPersistedObject;
		if (sPPersistedObject == null)
		{
			return false;
		}
		for (int i = 0; i < lstClass.Count; i++)
		{
			SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList = lstClass[i];
			foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item in sortedList)
			{
				foreach (KeyValuePair<uint, List<IUpgrader>> item2 in item.Value)
				{
					foreach (IUpgrader item3 in item2.Value)
					{
						if (item3 is SPDelegate sPDelegate)
						{
							SPPersistedObject sPPersistedObject2 = sPDelegate.Object as SPPersistedObject;
							if (!(sPPersistedObject2 == null) && (sPPersistedObject2.WasDeleted || (sPPersistedObject2.Version != -1 && sPPersistedObject.Version == -1) || (sPPersistedObject2.Version != -1 && sPPersistedObject2.Version < sPPersistedObject.Version)))
							{
								return true;
							}
						}
					}
				}
			}
		}
		return false;
	}

	internal List<SortedList<int, SortedList<uint, List<IUpgrader>>>> GetUpgradersFromType(Type type)
	{
		List<SortedList<int, SortedList<uint, List<SPDelegate>>>> delegatesFromType = GetDelegatesFromType(type);
		List<SortedList<int, SortedList<uint, List<IUpgrader>>>> list = new List<SortedList<int, SortedList<uint, List<IUpgrader>>>>(delegatesFromType.Count);
		for (int i = 0; i < delegatesFromType.Count; i++)
		{
			SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = delegatesFromType[i];
			foreach (KeyValuePair<int, SortedList<uint, List<SPDelegate>>> item2 in sortedList)
			{
				foreach (KeyValuePair<uint, List<SPDelegate>> item3 in item2.Value)
				{
					foreach (SPDelegate item4 in item3.Value)
					{
						if (item4 is IUpgrader item)
						{
							SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList2;
							if (list.Count > i)
							{
								sortedList2 = list[i];
							}
							else
							{
								sortedList2 = new SortedList<int, SortedList<uint, List<IUpgrader>>>();
								list.Add(sortedList2);
							}
							if (!sortedList2.TryGetValue(item2.Key, out var value))
							{
								SortedList<uint, List<IUpgrader>> sortedList3 = (sortedList2[item2.Key] = new SortedList<uint, List<IUpgrader>>());
								value = sortedList3;
							}
							if (!value.TryGetValue(item3.Key, out var value2))
							{
								List<IUpgrader> list2 = (value[item3.Key] = new List<IUpgrader>());
								value2 = list2;
							}
							value2.Add(item);
						}
					}
				}
			}
		}
		return list;
	}

	internal List<SortedList<int, SortedList<uint, List<IUpgrader>>>> GetUpgraders(object o)
	{
		List<SortedList<int, SortedList<uint, List<IUpgrader>>>> list = null;
		lock (o)
		{
			list = UpgraderListCache[o];
			if (ObjectNeedsRefresh(list, o))
			{
				list = null;
				Invalidate(o);
			}
			if (list == null)
			{
				List<SortedList<int, SortedList<uint, List<SPDelegate>>>> delegates = GetDelegates(o);
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> list2 = (UpgraderListCache[o] = new List<SortedList<int, SortedList<uint, List<IUpgrader>>>>(delegates.Count));
				list = list2;
				for (int i = 0; i < delegates.Count; i++)
				{
					SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = delegates[i];
					foreach (KeyValuePair<int, SortedList<uint, List<SPDelegate>>> item2 in sortedList)
					{
						foreach (KeyValuePair<uint, List<SPDelegate>> item3 in item2.Value)
						{
							foreach (SPDelegate item4 in item3.Value)
							{
								if (item4 is IUpgrader item)
								{
									SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList2;
									if (list.Count > i)
									{
										sortedList2 = list[i];
									}
									else
									{
										sortedList2 = new SortedList<int, SortedList<uint, List<IUpgrader>>>();
										list.Add(sortedList2);
									}
									if (!sortedList2.TryGetValue(item2.Key, out var value))
									{
										SortedList<uint, List<IUpgrader>> sortedList3 = (sortedList2[item2.Key] = new SortedList<uint, List<IUpgrader>>());
										value = sortedList3;
									}
									if (!value.TryGetValue(item3.Key, out var value2))
									{
										List<IUpgrader> list4 = (value[item3.Key] = new List<IUpgrader>());
										value2 = list4;
									}
									value2.Add(item);
								}
							}
						}
					}
				}
			}
		}
		return list;
	}

	internal List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>> GetHierarchyBuilders(object o)
	{
		List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>> list = null;
		lock (o)
		{
			list = HierarchyBuilderListCache[o];
			if (list == null)
			{
				List<SortedList<int, SortedList<uint, List<SPDelegate>>>> delegates = GetDelegates(o);
				List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>> list2 = (HierarchyBuilderListCache[o] = new List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>(delegates.Count));
				list = list2;
				for (int i = 0; i < delegates.Count; i++)
				{
					SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = delegates[i];
					foreach (KeyValuePair<int, SortedList<uint, List<SPDelegate>>> item2 in sortedList)
					{
						foreach (KeyValuePair<uint, List<SPDelegate>> item3 in item2.Value)
						{
							foreach (SPDelegate item4 in item3.Value)
							{
								if (item4 is IHierarchyBuilder item)
								{
									SortedList<int, SortedList<uint, List<IHierarchyBuilder>>> sortedList2;
									if (list.Count > i)
									{
										sortedList2 = list[i];
									}
									else
									{
										sortedList2 = new SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>();
										list.Add(sortedList2);
									}
									if (!sortedList2.TryGetValue(item2.Key, out var value))
									{
										SortedList<uint, List<IHierarchyBuilder>> sortedList3 = (sortedList2[item2.Key] = new SortedList<uint, List<IHierarchyBuilder>>());
										value = sortedList3;
									}
									if (!value.TryGetValue(item3.Key, out var value2))
									{
										List<IHierarchyBuilder> list4 = (value[item3.Key] = new List<IHierarchyBuilder>());
										value2 = list4;
									}
									value2.Add(item);
								}
							}
						}
					}
				}
			}
		}
		return list;
	}

	private List<SortedList<int, SortedList<uint, List<SPDelegate>>>> GetDelegates(object o)
	{
		List<SortedList<int, SortedList<uint, List<SPDelegate>>>> list = null;
		lock (o)
		{
			list = DelegateListCache[o];
			if (list == null)
			{
				List<SortedList<int, SortedList<uint, List<SPDelegate>>>> list2 = (DelegateListCache[o] = new List<SortedList<int, SortedList<uint, List<SPDelegate>>>>());
				list = list2;
				Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>> dictionary = DelegateCache[o];
				if (dictionary == null)
				{
					Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> delegateTypes = GetDelegateTypes(o.GetType());
					dictionary = new Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>();
					foreach (KeyValuePair<Type, SortedList<int, SortedList<uint, List<Type>>>> item in delegateTypes)
					{
						foreach (KeyValuePair<int, SortedList<uint, List<Type>>> item2 in item.Value)
						{
							foreach (KeyValuePair<uint, List<Type>> item3 in item2.Value)
							{
								foreach (Type item4 in item3.Value)
								{
									SPDelegate sPDelegate = null;
									try
									{
										sPDelegate = (SPDelegate)Activator.CreateInstance(item4);
									}
									catch (Exception exception)
									{
										string output = string.Format(CultureInfo.InvariantCulture, "Could not instantiate {0}.", new object[1] { item4 });
										Log.ErrorTag(2459152u, output, exception);
										throw;
									}
									try
									{
										sPDelegate.Initialize(o);
									}
									catch (Exception exception2)
									{
										Log.ErrorTag(2459153u, string.Format(CultureInfo.InvariantCulture, "Could not initialize {0}.", new object[1] { item4 }), exception2);
										throw;
									}
									if (!sPDelegate.IsApplicable)
									{
										Log.DebugTag(2459154u, string.Format(CultureInfo.InvariantCulture, "Delegate [{0}] returned not applicable for [{1}].", new object[2] { sPDelegate, o }));
										continue;
									}
									if (!dictionary.TryGetValue(item.Key, out var value))
									{
										SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = (dictionary[item.Key] = new SortedList<int, SortedList<uint, List<SPDelegate>>>());
										value = sortedList;
									}
									if (!value.TryGetValue(item2.Key, out var value2))
									{
										SortedList<uint, List<SPDelegate>> sortedList3 = (value[item2.Key] = new SortedList<uint, List<SPDelegate>>());
										value2 = sortedList3;
									}
									if (!value2.TryGetValue(item3.Key, out var value3))
									{
										List<SPDelegate> list4 = (value2[item3.Key] = new List<SPDelegate>());
										value3 = list4;
									}
									value3.Add(sPDelegate);
								}
							}
						}
					}
					DelegateCache[o] = dictionary;
				}
				Type[] array = m_cacheTypes[o.GetType()];
				if (array == null)
				{
					Log.ErrorTag(2459155u, string.Format(CultureInfo.InvariantCulture, "Could not find any cached type [{0}], object = [{1}].", new object[2]
					{
						o.GetType(),
						o
					}));
				}
				Type[] array2 = array;
				foreach (Type key in array2)
				{
					if (dictionary.TryGetValue(key, out var value4))
					{
						list.Add(value4);
					}
				}
			}
		}
		return list;
	}

	private List<SortedList<int, SortedList<uint, List<SPDelegate>>>> GetDelegatesFromType(Type type)
	{
		Log.VerboseTag(2459156u, string.Format(CultureInfo.InvariantCulture, "GetDelegatesFromType on type [{0}]", new object[1] { type }));
		List<SortedList<int, SortedList<uint, List<SPDelegate>>>> list = new List<SortedList<int, SortedList<uint, List<SPDelegate>>>>();
		Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>> dictionary = new Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>();
		Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> delegateTypes = GetDelegateTypes(type);
		foreach (KeyValuePair<Type, SortedList<int, SortedList<uint, List<Type>>>> item in delegateTypes)
		{
			foreach (KeyValuePair<int, SortedList<uint, List<Type>>> item2 in item.Value)
			{
				foreach (KeyValuePair<uint, List<Type>> item3 in item2.Value)
				{
					foreach (Type item4 in item3.Value)
					{
						SPDelegate sPDelegate = null;
						try
						{
							sPDelegate = (SPDelegate)Activator.CreateInstance(item4);
						}
						catch (Exception exception)
						{
							string output = string.Format(CultureInfo.InvariantCulture, "Could not instantiate {0}.", new object[1] { item4 });
							Log.ErrorTag(2459157u, output, exception);
							throw;
						}
						if (!dictionary.TryGetValue(item.Key, out var value))
						{
							SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = (dictionary[item.Key] = new SortedList<int, SortedList<uint, List<SPDelegate>>>());
							value = sortedList;
						}
						if (!value.TryGetValue(item2.Key, out var value2))
						{
							SortedList<uint, List<SPDelegate>> sortedList3 = (value[item2.Key] = new SortedList<uint, List<SPDelegate>>());
							value2 = sortedList3;
						}
						if (!value2.TryGetValue(item3.Key, out var value3))
						{
							List<SPDelegate> list2 = (value2[item3.Key] = new List<SPDelegate>());
							value3 = list2;
						}
						value3.Add(sPDelegate);
					}
				}
			}
		}
		Type[] array = m_cacheTypes[type];
		Type[] array2 = array;
		foreach (Type key in array2)
		{
			if (dictionary.TryGetValue(key, out var value4))
			{
				list.Add(value4);
			}
		}
		return list;
	}

	internal List<SortedList<int, SortedList<uint, List<IUpgrader>>>> GetAllUpgraders()
	{
		List<SortedList<int, SortedList<uint, List<IUpgrader>>>> list = new List<SortedList<int, SortedList<uint, List<IUpgrader>>>>();
		lock (s_sync)
		{
			foreach (KeyValuePair<Type, SortedList<int, SortedList<uint, List<Type>>>> item2 in InitialTypeDictionary)
			{
				SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList = new SortedList<int, SortedList<uint, List<IUpgrader>>>();
				foreach (KeyValuePair<int, SortedList<uint, List<Type>>> item3 in item2.Value)
				{
					foreach (KeyValuePair<uint, List<Type>> item4 in item3.Value)
					{
						foreach (Type item5 in item4.Value)
						{
							SPDelegate sPDelegate = null;
							try
							{
								sPDelegate = (SPDelegate)Activator.CreateInstance(item5);
							}
							catch (Exception exception)
							{
								string output = string.Format(CultureInfo.InvariantCulture, "Could not instantiate {0}.", new object[1] { item5 });
								Log.ErrorTag(2459158u, output, exception);
								throw;
							}
							if (sPDelegate is IUpgrader item)
							{
								if (!sortedList.TryGetValue(item3.Key, out var value))
								{
									SortedList<uint, List<IUpgrader>> sortedList2 = (sortedList[item3.Key] = new SortedList<uint, List<IUpgrader>>());
									value = sortedList2;
								}
								if (!value.TryGetValue(item4.Key, out var value2))
								{
									List<IUpgrader> list2 = (value[item4.Key] = new List<IUpgrader>());
									value2 = list2;
								}
								value2.Add(item);
							}
						}
					}
				}
				list.Add(sortedList);
			}
			return list;
		}
	}

	internal void Invalidate()
	{
		m_log = null;
		m_cacheDelegate = null;
		m_cacheDelegateList = null;
		m_cacheUpgraders = null;
		m_cacheHierarchyBuilders = null;
	}

	internal void InvalidateIncludingUpgraderTypeCaches()
	{
		Invalidate();
		m_dictCompleteType = null;
		s_dictInitialType = null;
		if (m_xmlConfigurationManager != null)
		{
			m_xmlConfigurationManager.Invalidate();
		}
	}

	internal void Invalidate(object o)
	{
		DelegateCache.Invalidate(o);
		DelegateListCache.Invalidate(o);
		UpgraderListCache.Invalidate(o);
		HierarchyBuilderListCache.Invalidate(o);
	}

	private Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> GetDelegateTypes(Type tpObject)
	{
		Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> value;
		lock (s_sync)
		{
			if (!CompleteTypeDictionary.TryGetValue(tpObject, out value))
			{
				value = new Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>();
				Type[] array = m_cacheTypes[tpObject];
				if (array == null)
				{
					Type type = tpObject;
					List<Type> list = new List<Type>();
					do
					{
						list.Add(type);
						type = type.BaseType;
					}
					while (type != null && type.GetCustomAttributes(typeof(UpgradableAttribute), inherit: true).Length != 0);
					list.Reverse();
					Type[] array2 = (m_cacheTypes[tpObject] = list.ToArray());
					array = array2;
				}
				Type[] array4 = array;
				foreach (Type key in array4)
				{
					if (InitialTypeDictionary.ContainsKey(key))
					{
						value[key] = InitialTypeDictionary[key];
					}
				}
				CompleteTypeDictionary[tpObject] = value;
			}
		}
		return value;
	}
}
