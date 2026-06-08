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

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200308B RID: 12427
	internal sealed class SPDelegateManager
	{
		// Token: 0x17009AA6 RID: 39590
		// (get) Token: 0x0601E137 RID: 123191 RVA: 0x00A64944 File Offset: 0x00A62B44
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x17009AA7 RID: 39591
		// (get) Token: 0x0601E138 RID: 123192 RVA: 0x00A64965 File Offset: 0x00A62B65
		private SPXmlConfigurationManager XmlConfigurationManager
		{
			get
			{
				if (this.m_xmlConfigurationManager == null)
				{
					this.m_xmlConfigurationManager = SPXmlConfigurationManager.InstanceCurrentVersion;
				}
				return this.m_xmlConfigurationManager;
			}
		}

		// Token: 0x17009AA8 RID: 39592
		// (get) Token: 0x0601E139 RID: 123193 RVA: 0x00A64980 File Offset: 0x00A62B80
		private Mutex TypeDictionaryMutex
		{
			get
			{
				if (SPDelegateManager.s_mutex == null)
				{
					Mutex mutex = new Mutex();
					Interlocked.CompareExchange<Mutex>(ref SPDelegateManager.s_mutex, mutex, null);
				}
				return SPDelegateManager.s_mutex;
			}
		}

		// Token: 0x17009AA9 RID: 39593
		// (get) Token: 0x0601E13A RID: 123194 RVA: 0x00A649AC File Offset: 0x00A62BAC
		private bool IgnoreMissingUpgradeAssembly
		{
			get
			{
				if (SPDelegateManager.s_ignoreMissingUpgradeAssembly == null)
				{
					int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "IgnoreMissingUpgradeAssembly", 0);
					this.Log.DebugTag(2459097U, "IgnoreMissingUpgradeAssembly = " + localMachineRegistryValue.ToString(CultureInfo.InvariantCulture));
					SPDelegateManager.s_ignoreMissingUpgradeAssembly = new bool?(localMachineRegistryValue != 0);
				}
				return SPDelegateManager.s_ignoreMissingUpgradeAssembly == true;
			}
		}

		// Token: 0x17009AAA RID: 39594
		// (get) Token: 0x0601E13B RID: 123195 RVA: 0x00A64A30 File Offset: 0x00A62C30
		private Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> InitialTypeDictionary
		{
			get
			{
				if (SPDelegateManager.s_dictInitialType == null)
				{
					Mutex typeDictionaryMutex = this.TypeDictionaryMutex;
					try
					{
						this.Log.DebugTag(2459098U, string.Format(CultureInfo.InvariantCulture, "Waiting for mutex to initialize type dictionary", new object[0]));
						typeDictionaryMutex.WaitOne();
						this.Log.DebugTag(2459099U, string.Format(CultureInfo.InvariantCulture, "Obtained mutex", new object[0]));
						if (SPDelegateManager.s_dictInitialType == null)
						{
							this.Log.DebugTag(2459100U, string.Format(CultureInfo.InvariantCulture, "Registering assemblies and sequences", new object[0]));
							Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> dictionary = new Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>();
							this.m_dictDelegateId = new Dictionary<Guid, Type>();
							Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
							List<Assembly> list = new List<Assembly>();
							list.Add(Assembly.GetExecutingAssembly());
							this.GetAssembliesForDatabaseExtensions(list);
							foreach (Assembly assembly in list)
							{
								uint num = 0U;
								this.RegisterAssembly(dictionary, assembly, num);
								dictionary2[assembly.FullName] = "database extensions";
							}
							List<SPXmlConfiguration> list2 = this.XmlConfigurationManager.SelectXmlConfigurations(SPXmlConfiguration.AssemblyXPath);
							foreach (SPXmlConfiguration spxmlConfiguration in list2)
							{
								if (spxmlConfiguration.Assembly != null)
								{
									if (!dictionary2.ContainsKey(spxmlConfiguration.Assembly.FullName))
									{
										this.RegisterAssembly(dictionary, spxmlConfiguration.Assembly, spxmlConfiguration.AssemblyOrder);
										dictionary2[spxmlConfiguration.Assembly.FullName] = spxmlConfiguration.FileName;
									}
									else
									{
										this.Log.DebugTag(2459101U, string.Format(CultureInfo.InvariantCulture, "Assembly [{0}] is registered in both [{1}] and [{2}]. Do not process it twice.", new object[]
										{
											spxmlConfiguration.Assembly.FullName,
											spxmlConfiguration.FileName,
											dictionary2[spxmlConfiguration.Assembly.FullName]
										}));
									}
								}
							}
							list2 = this.XmlConfigurationManager.SelectXmlConfigurations(SPXmlConfiguration.DelegatePropertyXPath);
							foreach (SPXmlConfiguration spxmlConfiguration2 in list2)
							{
								this.RegisterDelegateProperty(SPDelegateManager.DictDelegateProperties, spxmlConfiguration2);
							}
							this.Log.DebugTag(2459102U, string.Format(CultureInfo.InvariantCulture, "Ready to initialize the type dictionary", new object[0]));
							Interlocked.CompareExchange<Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>>(ref SPDelegateManager.s_dictInitialType, dictionary, null);
							this.Log.DebugTag(2459103U, string.Format(CultureInfo.InvariantCulture, "Type dictionary initialized.", new object[0]));
						}
						else
						{
							this.Log.DebugTag(2459104U, string.Format(CultureInfo.InvariantCulture, "Type dictionary already initialized.", new object[0]));
						}
					}
					finally
					{
						typeDictionaryMutex.ReleaseMutex();
						this.Log.DebugTag(2459105U, string.Format(CultureInfo.InvariantCulture, "Mutex released.", new object[0]));
					}
				}
				return SPDelegateManager.s_dictInitialType;
			}
		}

		// Token: 0x0601E13C RID: 123196 RVA: 0x00A64DA0 File Offset: 0x00A62FA0
		private void GetAssembliesForDatabaseExtensions(List<Assembly> list)
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				this.Log.DebugTag(3731535U, string.Format(CultureInfo.InvariantCulture, "ContentService is null; will not consider database extensions.", new object[0]));
				return;
			}
			foreach (Type type in ((IEnumerable<Type>)contentService.RegisteredDatabaseExtensionTypes))
			{
				Assembly assembly = type.Assembly;
				if (!list.Contains(assembly))
				{
					list.Add(type.Assembly);
				}
			}
		}

		// Token: 0x17009AAB RID: 39595
		// (get) Token: 0x0601E13D RID: 123197 RVA: 0x00A64E38 File Offset: 0x00A63038
		private Dictionary<Type, Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>> CompleteTypeDictionary
		{
			get
			{
				if (this.m_dictCompleteType == null)
				{
					this.m_dictCompleteType = new Dictionary<Type, Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>>();
				}
				return this.m_dictCompleteType;
			}
		}

		// Token: 0x17009AAC RID: 39596
		// (get) Token: 0x0601E13E RID: 123198 RVA: 0x00A64E54 File Offset: 0x00A63054
		private static Dictionary<Guid, Dictionary<string, string>> DictDelegateProperties
		{
			get
			{
				if (SPDelegateManager.s_dictDelegateProperties == null)
				{
					Dictionary<Guid, Dictionary<string, string>> dictionary = new Dictionary<Guid, Dictionary<string, string>>();
					Interlocked.CompareExchange<Dictionary<Guid, Dictionary<string, string>>>(ref SPDelegateManager.s_dictDelegateProperties, dictionary, null);
				}
				return SPDelegateManager.s_dictDelegateProperties;
			}
		}

		// Token: 0x17009AAD RID: 39597
		// (get) Token: 0x0601E13F RID: 123199 RVA: 0x00A64E80 File Offset: 0x00A63080
		private SPVolatileCache<object, Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>> DelegateCache
		{
			get
			{
				if (this.m_cacheDelegate == null)
				{
					this.m_cacheDelegate = new SPVolatileCache<object, Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>>();
				}
				return this.m_cacheDelegate;
			}
		}

		// Token: 0x17009AAE RID: 39598
		// (get) Token: 0x0601E140 RID: 123200 RVA: 0x00A64E9B File Offset: 0x00A6309B
		private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<SPDelegate>>>>> DelegateListCache
		{
			get
			{
				if (this.m_cacheDelegateList == null)
				{
					this.m_cacheDelegateList = new SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<SPDelegate>>>>>();
				}
				return this.m_cacheDelegateList;
			}
		}

		// Token: 0x17009AAF RID: 39599
		// (get) Token: 0x0601E141 RID: 123201 RVA: 0x00A64EB6 File Offset: 0x00A630B6
		private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IUpgrader>>>>> UpgraderListCache
		{
			get
			{
				if (this.m_cacheUpgraders == null)
				{
					this.m_cacheUpgraders = new SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IUpgrader>>>>>();
				}
				return this.m_cacheUpgraders;
			}
		}

		// Token: 0x17009AB0 RID: 39600
		// (get) Token: 0x0601E142 RID: 123202 RVA: 0x00A64ED1 File Offset: 0x00A630D1
		private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>> HierarchyBuilderListCache
		{
			get
			{
				if (this.m_cacheHierarchyBuilders == null)
				{
					this.m_cacheHierarchyBuilders = new SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>>();
				}
				return this.m_cacheHierarchyBuilders;
			}
		}

		// Token: 0x0601E143 RID: 123203 RVA: 0x00A64EEC File Offset: 0x00A630EC
		internal SPDelegateManager()
		{
		}

		// Token: 0x0601E144 RID: 123204 RVA: 0x00A64F00 File Offset: 0x00A63100
		private void RegisterAssembly(Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> dictInitialType, Assembly asm, uint nOrder)
		{
			this.Log.DebugTag(2459106U, string.Format(CultureInfo.InvariantCulture, "Begin registering {0}.", new object[] { asm.FullName }));
			IList<Type> list = null;
			string text = string.Empty;
			new FileIOPermission(PermissionState.None)
			{
				AllFiles = FileIOPermissionAccess.PathDiscovery
			}.Assert();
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
				Type type = asm.GetType(name.Name + ".UpgradeAssemblyManifest", false);
				IAssemblyManifest assemblyManifest;
				if (null != type && (assemblyManifest = Activator.CreateInstance(type) as IAssemblyManifest) != null)
				{
					this.Log.DebugTag(2459107U, string.Format(CultureInfo.InvariantCulture, "Using assembly manifest {0}.", new object[] { type }));
					list = assemblyManifest.Delegates;
				}
				else
				{
					this.Log.DebugTag(2459136U, string.Format(CultureInfo.InvariantCulture, "No assembly manifest found.", new object[0]));
					list = asm.GetTypes();
				}
			}
			catch (InvalidProgramException ex)
			{
				text = string.Format("Error in method Register Assembly. Could not get Delegates for Assembly {0}. Exception thrown is {1}", asm.FullName, ex.ToString());
				this.Log.ErrorTag(8726239U, text);
				SPUpgradeException ex2 = new SPUpgradeException(text);
				throw ex2;
			}
			catch (ReflectionTypeLoadException ex3)
			{
				Exception[] loaderExceptions = ex3.LoaderExceptions;
				text = string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes on assembly {0}.", new object[] { asm.FullName });
				foreach (Exception ex4 in loaderExceptions)
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[] { text, ex4.Message });
				}
				this.Log.ErrorTag(2459137U, text);
				if (this.IgnoreMissingUpgradeAssembly)
				{
					return;
				}
				SPUpgradeException ex5 = new SPUpgradeException(text);
				throw ex5;
			}
			catch (Exception ex6)
			{
				this.Log.ErrorTag(2459138U, string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes()", new object[0]), ex6);
				throw;
			}
			Type type2 = null;
			foreach (Type type3 in list)
			{
				if (this.IsValidDelegate(type3, out type2))
				{
					PhaseAttribute phaseAttribute = SPUtility.GetAttribute(type3, typeof(PhaseAttribute), false) as PhaseAttribute;
					int num = ((phaseAttribute != null) ? phaseAttribute.Phase : int.MaxValue);
					this.RegisterDelegateType(dictInitialType, type3, type2, num, nOrder);
				}
			}
			this.Log.DebugTag(2459139U, string.Format(CultureInfo.InvariantCulture, "End registering {0}.", new object[] { asm.FullName }));
		}

		// Token: 0x0601E145 RID: 123205 RVA: 0x00A651F8 File Offset: 0x00A633F8
		private void RegisterDelegateProperty(Dictionary<Guid, Dictionary<string, string>> dictDelegateProperties, SPXmlConfiguration xc)
		{
			XmlNodeList xmlNodeList = xc.SelectNodes(SPXmlConfiguration.DelegatePropertyXPath, SPXmlConfiguration.XmlNamespaceManager);
			if (xmlNodeList == null || xmlNodeList.Count == 0)
			{
				this.Log.DebugTag(2459140U, "Xml config file " + xc.FileName + " unexpectedly has no SequenceProperties nodes");
				return;
			}
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				Guid guid;
				try
				{
					guid = new Guid(xmlNode.Attributes["Id"].Value);
				}
				catch (Exception ex)
				{
					this.Log.DebugTag(2459141U, "Error reading guid: " + ex.Message);
					throw;
				}
				this.Log.VerboseTag(2459142U, "Registering delegate properties for sequence " + guid);
				Dictionary<string, string> dictionary;
				if (!dictDelegateProperties.TryGetValue(guid, out dictionary))
				{
					dictionary = new Dictionary<string, string>();
					dictDelegateProperties[guid] = dictionary;
				}
				string text = "u:Property";
				XmlNodeList xmlNodeList2 = xmlNode.SelectNodes(text, SPXmlConfiguration.XmlNamespaceManager);
				foreach (object obj2 in xmlNodeList2)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					try
					{
						string value = xmlNode2.Attributes["Name"].Value;
						string value2 = xmlNode2.Attributes["Value"].Value;
						dictionary[value] = value2;
						this.Log.VerboseTag(2459143U, "Read property, name = '" + value + "'");
						this.Log.VerboseTag(2459144U, "Read property, value = '" + value2 + "'");
					}
					catch (Exception ex2)
					{
						this.Log.DebugTag(2459145U, "Error reading sequence property: " + ex2.Message);
						throw;
					}
				}
			}
		}

		// Token: 0x0601E146 RID: 123206 RVA: 0x00A6545C File Offset: 0x00A6365C
		internal string GetProperty(Guid id, string name)
		{
			Dictionary<string, string> dictionary;
			if (SPDelegateManager.DictDelegateProperties == null || !SPDelegateManager.DictDelegateProperties.TryGetValue(id, out dictionary))
			{
				this.Log.DebugTag(2459146U, "No properties registered for sequence " + id);
				return null;
			}
			string text;
			if (!dictionary.TryGetValue(name, out text))
			{
				this.Log.DebugTag(2459147U, string.Concat(new object[] { "Sequence ", id, " has no property named ", name }));
				return null;
			}
			this.Log.VerboseTag(2459148U, string.Concat(new object[] { "Returning property ", name, " for sequence ", id, ": ", text }));
			return text;
		}

		// Token: 0x0601E147 RID: 123207 RVA: 0x00A65530 File Offset: 0x00A63730
		private bool IsValidDelegate(Type tpDelegate, out Type tpTarget)
		{
			tpTarget = null;
			if (!tpDelegate.IsSubclassOf(typeof(SPDelegate)) || tpDelegate.IsAbstract)
			{
				return false;
			}
			TargetUpgradableObjectAttribute targetUpgradableObjectAttribute = SPUtility.GetAttribute(tpDelegate, typeof(TargetUpgradableObjectAttribute), false) as TargetUpgradableObjectAttribute;
			if (targetUpgradableObjectAttribute == null)
			{
				this.Log.ErrorTag(2459149U, string.Format(CultureInfo.InvariantCulture, "Delegate type [{0}] does not have a target upgradable object attribute defined.", new object[] { tpDelegate }));
				return false;
			}
			if (targetUpgradableObjectAttribute.TargetUpgradableObjectType.GetCustomAttributes(typeof(UpgradableAttribute), true).Length == 0)
			{
				this.Log.ErrorTag(2459150U, string.Format(CultureInfo.InvariantCulture, "Delegate type [{0}] has a target upgradable object [{1}] that is not marked as upgradable", new object[] { tpDelegate, targetUpgradableObjectAttribute.TargetUpgradableObjectType }));
				return false;
			}
			if (null != tpDelegate.GetInterface("Microsoft.SharePoint.Upgrade.ISchemaVersioned"))
			{
				Guid guid = new Guid(((GuidAttribute)SPUtility.GetAttribute(tpDelegate, typeof(GuidAttribute), true)).Value);
				if (this.m_dictDelegateId.ContainsKey(guid))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Duplicate Id [{0}] on sequence [{1}] and [{2}]", new object[]
					{
						guid,
						this.m_dictDelegateId[guid].FullName,
						tpDelegate.FullName
					}));
				}
				this.m_dictDelegateId[guid] = tpDelegate;
			}
			ContentDatabaseExtensionAttribute contentDatabaseExtensionAttribute = SPUtility.GetAttribute(tpDelegate, typeof(ContentDatabaseExtensionAttribute), false) as ContentDatabaseExtensionAttribute;
			if (contentDatabaseExtensionAttribute != null && (contentDatabaseExtensionAttribute.ContentDatabaseExtensionType == null || SPWebService.ContentService == null || SPWebService.ContentService.RegisteredDatabaseExtensionTypes == null || !SPWebService.ContentService.RegisteredDatabaseExtensionTypes.Contains(contentDatabaseExtensionAttribute.ContentDatabaseExtensionType)))
			{
				this.Log.InfoTag(5771928U, string.Format(CultureInfo.InvariantCulture, "Ignoring upgrade sequence: {0} because related content database extension {1} is not enabled.", new object[]
				{
					tpDelegate.ToString(),
					contentDatabaseExtensionAttribute.ContentDatabaseExtensionType.ToString()
				}));
				return false;
			}
			tpTarget = targetUpgradableObjectAttribute.TargetUpgradableObjectType;
			return null != tpTarget;
		}

		// Token: 0x0601E148 RID: 123208 RVA: 0x00A65744 File Offset: 0x00A63944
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
			this.Log.DebugTag(2459151U, string.Format(CultureInfo.InvariantCulture, "Registering [{0}] for [{1}], Phase: {2}, Order: {3}.", new object[] { tpDelegate.FullName, tpObject.FullName, nPhase, nOrder }));
			SortedList<int, SortedList<uint, List<Type>>> sortedList;
			if (!dictInitialType.TryGetValue(tpObject, out sortedList))
			{
				sortedList = (dictInitialType[tpObject] = new SortedList<int, SortedList<uint, List<Type>>>());
			}
			SortedList<uint, List<Type>> sortedList2;
			if (!sortedList.TryGetValue(nPhase, out sortedList2))
			{
				sortedList2 = (sortedList[nPhase] = new SortedList<uint, List<Type>>());
			}
			List<Type> list;
			if (!sortedList2.TryGetValue(nOrder, out list))
			{
				list = (sortedList2[nOrder] = new List<Type>());
			}
			list.Add(tpDelegate);
		}

		// Token: 0x0601E149 RID: 123209 RVA: 0x00A65828 File Offset: 0x00A63A28
		private bool ObjectNeedsRefresh(List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass, object o)
		{
			if (lstClass == null)
			{
				return false;
			}
			SPPersistedObject sppersistedObject = o as SPPersistedObject;
			if (sppersistedObject == null)
			{
				return false;
			}
			for (int i = 0; i < lstClass.Count; i++)
			{
				SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList = lstClass[i];
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (IUpgrader upgrader in keyValuePair2.Value)
						{
							SPDelegate spdelegate = upgrader as SPDelegate;
							if (spdelegate != null)
							{
								SPPersistedObject sppersistedObject2 = spdelegate.Object as SPPersistedObject;
								if (!(sppersistedObject2 == null) && (sppersistedObject2.WasDeleted || (sppersistedObject2.Version != -1L && sppersistedObject.Version == -1L) || (sppersistedObject2.Version != -1L && sppersistedObject2.Version < sppersistedObject.Version)))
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

		// Token: 0x0601E14A RID: 123210 RVA: 0x00A65990 File Offset: 0x00A63B90
		internal List<SortedList<int, SortedList<uint, List<IUpgrader>>>> GetUpgradersFromType(Type type)
		{
			List<SortedList<int, SortedList<uint, List<SPDelegate>>>> delegatesFromType = this.GetDelegatesFromType(type);
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> list = new List<SortedList<int, SortedList<uint, List<IUpgrader>>>>(delegatesFromType.Count);
			for (int i = 0; i < delegatesFromType.Count; i++)
			{
				SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = delegatesFromType[i];
				foreach (KeyValuePair<int, SortedList<uint, List<SPDelegate>>> keyValuePair in sortedList)
				{
					foreach (KeyValuePair<uint, List<SPDelegate>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (SPDelegate spdelegate in keyValuePair2.Value)
						{
							IUpgrader upgrader = spdelegate as IUpgrader;
							if (upgrader != null)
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
								SortedList<uint, List<IUpgrader>> sortedList3;
								if (!sortedList2.TryGetValue(keyValuePair.Key, out sortedList3))
								{
									sortedList3 = (sortedList2[keyValuePair.Key] = new SortedList<uint, List<IUpgrader>>());
								}
								List<IUpgrader> list2;
								if (!sortedList3.TryGetValue(keyValuePair2.Key, out list2))
								{
									list2 = (sortedList3[keyValuePair2.Key] = new List<IUpgrader>());
								}
								list2.Add(upgrader);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0601E14B RID: 123211 RVA: 0x00A65B50 File Offset: 0x00A63D50
		internal List<SortedList<int, SortedList<uint, List<IUpgrader>>>> GetUpgraders(object o)
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> list = null;
			lock (o)
			{
				list = this.UpgraderListCache[o];
				if (this.ObjectNeedsRefresh(list, o))
				{
					list = null;
					this.Invalidate(o);
				}
				if (list == null)
				{
					List<SortedList<int, SortedList<uint, List<SPDelegate>>>> delegates = this.GetDelegates(o);
					list = (this.UpgraderListCache[o] = new List<SortedList<int, SortedList<uint, List<IUpgrader>>>>(delegates.Count));
					for (int i = 0; i < delegates.Count; i++)
					{
						SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = delegates[i];
						foreach (KeyValuePair<int, SortedList<uint, List<SPDelegate>>> keyValuePair in sortedList)
						{
							foreach (KeyValuePair<uint, List<SPDelegate>> keyValuePair2 in keyValuePair.Value)
							{
								foreach (SPDelegate spdelegate in keyValuePair2.Value)
								{
									IUpgrader upgrader = spdelegate as IUpgrader;
									if (upgrader != null)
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
										SortedList<uint, List<IUpgrader>> sortedList3;
										if (!sortedList2.TryGetValue(keyValuePair.Key, out sortedList3))
										{
											sortedList3 = (sortedList2[keyValuePair.Key] = new SortedList<uint, List<IUpgrader>>());
										}
										List<IUpgrader> list2;
										if (!sortedList3.TryGetValue(keyValuePair2.Key, out list2))
										{
											list2 = (sortedList3[keyValuePair2.Key] = new List<IUpgrader>());
										}
										list2.Add(upgrader);
									}
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0601E14C RID: 123212 RVA: 0x00A65D7C File Offset: 0x00A63F7C
		internal List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>> GetHierarchyBuilders(object o)
		{
			List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>> list = null;
			lock (o)
			{
				list = this.HierarchyBuilderListCache[o];
				if (list == null)
				{
					List<SortedList<int, SortedList<uint, List<SPDelegate>>>> delegates = this.GetDelegates(o);
					list = (this.HierarchyBuilderListCache[o] = new List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>(delegates.Count));
					for (int i = 0; i < delegates.Count; i++)
					{
						SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList = delegates[i];
						foreach (KeyValuePair<int, SortedList<uint, List<SPDelegate>>> keyValuePair in sortedList)
						{
							foreach (KeyValuePair<uint, List<SPDelegate>> keyValuePair2 in keyValuePair.Value)
							{
								foreach (SPDelegate spdelegate in keyValuePair2.Value)
								{
									IHierarchyBuilder hierarchyBuilder = spdelegate as IHierarchyBuilder;
									if (hierarchyBuilder != null)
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
										SortedList<uint, List<IHierarchyBuilder>> sortedList3;
										if (!sortedList2.TryGetValue(keyValuePair.Key, out sortedList3))
										{
											sortedList3 = (sortedList2[keyValuePair.Key] = new SortedList<uint, List<IHierarchyBuilder>>());
										}
										List<IHierarchyBuilder> list2;
										if (!sortedList3.TryGetValue(keyValuePair2.Key, out list2))
										{
											list2 = (sortedList3[keyValuePair2.Key] = new List<IHierarchyBuilder>());
										}
										list2.Add(hierarchyBuilder);
									}
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0601E14D RID: 123213 RVA: 0x00A65F98 File Offset: 0x00A64198
		private List<SortedList<int, SortedList<uint, List<SPDelegate>>>> GetDelegates(object o)
		{
			List<SortedList<int, SortedList<uint, List<SPDelegate>>>> list = null;
			lock (o)
			{
				list = this.DelegateListCache[o];
				if (list == null)
				{
					list = (this.DelegateListCache[o] = new List<SortedList<int, SortedList<uint, List<SPDelegate>>>>());
					Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>> dictionary = this.DelegateCache[o];
					if (dictionary == null)
					{
						Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> delegateTypes = this.GetDelegateTypes(o.GetType());
						dictionary = new Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>();
						foreach (KeyValuePair<Type, SortedList<int, SortedList<uint, List<Type>>>> keyValuePair in delegateTypes)
						{
							foreach (KeyValuePair<int, SortedList<uint, List<Type>>> keyValuePair2 in keyValuePair.Value)
							{
								foreach (KeyValuePair<uint, List<Type>> keyValuePair3 in keyValuePair2.Value)
								{
									foreach (Type type in keyValuePair3.Value)
									{
										SPDelegate spdelegate = null;
										try
										{
											spdelegate = (SPDelegate)Activator.CreateInstance(type);
										}
										catch (Exception ex)
										{
											string text = string.Format(CultureInfo.InvariantCulture, "Could not instantiate {0}.", new object[] { type });
											this.Log.ErrorTag(2459152U, text, ex);
											throw;
										}
										try
										{
											spdelegate.Initialize(o);
										}
										catch (Exception ex2)
										{
											this.Log.ErrorTag(2459153U, string.Format(CultureInfo.InvariantCulture, "Could not initialize {0}.", new object[] { type }), ex2);
											throw;
										}
										if (!spdelegate.IsApplicable)
										{
											this.Log.DebugTag(2459154U, string.Format(CultureInfo.InvariantCulture, "Delegate [{0}] returned not applicable for [{1}].", new object[] { spdelegate, o }));
										}
										else
										{
											SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList;
											if (!dictionary.TryGetValue(keyValuePair.Key, out sortedList))
											{
												sortedList = (dictionary[keyValuePair.Key] = new SortedList<int, SortedList<uint, List<SPDelegate>>>());
											}
											SortedList<uint, List<SPDelegate>> sortedList2;
											if (!sortedList.TryGetValue(keyValuePair2.Key, out sortedList2))
											{
												sortedList2 = (sortedList[keyValuePair2.Key] = new SortedList<uint, List<SPDelegate>>());
											}
											List<SPDelegate> list2;
											if (!sortedList2.TryGetValue(keyValuePair3.Key, out list2))
											{
												list2 = (sortedList2[keyValuePair3.Key] = new List<SPDelegate>());
											}
											list2.Add(spdelegate);
										}
									}
								}
							}
						}
						this.DelegateCache[o] = dictionary;
					}
					Type[] array = this.m_cacheTypes[o.GetType()];
					if (array == null)
					{
						this.Log.ErrorTag(2459155U, string.Format(CultureInfo.InvariantCulture, "Could not find any cached type [{0}], object = [{1}].", new object[]
						{
							o.GetType(),
							o
						}));
					}
					foreach (Type type2 in array)
					{
						SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList3;
						if (dictionary.TryGetValue(type2, out sortedList3))
						{
							list.Add(sortedList3);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0601E14E RID: 123214 RVA: 0x00A6637C File Offset: 0x00A6457C
		private List<SortedList<int, SortedList<uint, List<SPDelegate>>>> GetDelegatesFromType(Type type)
		{
			this.Log.VerboseTag(2459156U, string.Format(CultureInfo.InvariantCulture, "GetDelegatesFromType on type [{0}]", new object[] { type }));
			List<SortedList<int, SortedList<uint, List<SPDelegate>>>> list = new List<SortedList<int, SortedList<uint, List<SPDelegate>>>>();
			Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>> dictionary = new Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>();
			Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> delegateTypes = this.GetDelegateTypes(type);
			foreach (KeyValuePair<Type, SortedList<int, SortedList<uint, List<Type>>>> keyValuePair in delegateTypes)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<Type>>> keyValuePair2 in keyValuePair.Value)
				{
					foreach (KeyValuePair<uint, List<Type>> keyValuePair3 in keyValuePair2.Value)
					{
						foreach (Type type2 in keyValuePair3.Value)
						{
							SPDelegate spdelegate = null;
							try
							{
								spdelegate = (SPDelegate)Activator.CreateInstance(type2);
							}
							catch (Exception ex)
							{
								string text = string.Format(CultureInfo.InvariantCulture, "Could not instantiate {0}.", new object[] { type2 });
								this.Log.ErrorTag(2459157U, text, ex);
								throw;
							}
							SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList;
							if (!dictionary.TryGetValue(keyValuePair.Key, out sortedList))
							{
								sortedList = (dictionary[keyValuePair.Key] = new SortedList<int, SortedList<uint, List<SPDelegate>>>());
							}
							SortedList<uint, List<SPDelegate>> sortedList2;
							if (!sortedList.TryGetValue(keyValuePair2.Key, out sortedList2))
							{
								sortedList2 = (sortedList[keyValuePair2.Key] = new SortedList<uint, List<SPDelegate>>());
							}
							List<SPDelegate> list2;
							if (!sortedList2.TryGetValue(keyValuePair3.Key, out list2))
							{
								list2 = (sortedList2[keyValuePair3.Key] = new List<SPDelegate>());
							}
							list2.Add(spdelegate);
						}
					}
				}
			}
			Type[] array = this.m_cacheTypes[type];
			foreach (Type type3 in array)
			{
				SortedList<int, SortedList<uint, List<SPDelegate>>> sortedList3;
				if (dictionary.TryGetValue(type3, out sortedList3))
				{
					list.Add(sortedList3);
				}
			}
			return list;
		}

		// Token: 0x0601E14F RID: 123215 RVA: 0x00A66634 File Offset: 0x00A64834
		internal List<SortedList<int, SortedList<uint, List<IUpgrader>>>> GetAllUpgraders()
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> list = new List<SortedList<int, SortedList<uint, List<IUpgrader>>>>();
			lock (SPDelegateManager.s_sync)
			{
				foreach (KeyValuePair<Type, SortedList<int, SortedList<uint, List<Type>>>> keyValuePair in this.InitialTypeDictionary)
				{
					SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList = new SortedList<int, SortedList<uint, List<IUpgrader>>>();
					foreach (KeyValuePair<int, SortedList<uint, List<Type>>> keyValuePair2 in keyValuePair.Value)
					{
						foreach (KeyValuePair<uint, List<Type>> keyValuePair3 in keyValuePair2.Value)
						{
							foreach (Type type in keyValuePair3.Value)
							{
								SPDelegate spdelegate = null;
								try
								{
									spdelegate = (SPDelegate)Activator.CreateInstance(type);
								}
								catch (Exception ex)
								{
									string text = string.Format(CultureInfo.InvariantCulture, "Could not instantiate {0}.", new object[] { type });
									this.Log.ErrorTag(2459158U, text, ex);
									throw;
								}
								IUpgrader upgrader = spdelegate as IUpgrader;
								if (upgrader != null)
								{
									SortedList<uint, List<IUpgrader>> sortedList2;
									if (!sortedList.TryGetValue(keyValuePair2.Key, out sortedList2))
									{
										sortedList2 = (sortedList[keyValuePair2.Key] = new SortedList<uint, List<IUpgrader>>());
									}
									List<IUpgrader> list2;
									if (!sortedList2.TryGetValue(keyValuePair3.Key, out list2))
									{
										list2 = (sortedList2[keyValuePair3.Key] = new List<IUpgrader>());
									}
									list2.Add(upgrader);
								}
							}
						}
					}
					list.Add(sortedList);
				}
			}
			return list;
		}

		// Token: 0x0601E150 RID: 123216 RVA: 0x00A6689C File Offset: 0x00A64A9C
		internal void Invalidate()
		{
			this.m_log = null;
			this.m_cacheDelegate = null;
			this.m_cacheDelegateList = null;
			this.m_cacheUpgraders = null;
			this.m_cacheHierarchyBuilders = null;
		}

		// Token: 0x0601E151 RID: 123217 RVA: 0x00A668C1 File Offset: 0x00A64AC1
		internal void InvalidateIncludingUpgraderTypeCaches()
		{
			this.Invalidate();
			this.m_dictCompleteType = null;
			SPDelegateManager.s_dictInitialType = null;
			if (this.m_xmlConfigurationManager != null)
			{
				this.m_xmlConfigurationManager.Invalidate();
			}
		}

		// Token: 0x0601E152 RID: 123218 RVA: 0x00A668E9 File Offset: 0x00A64AE9
		internal void Invalidate(object o)
		{
			this.DelegateCache.Invalidate(o);
			this.DelegateListCache.Invalidate(o);
			this.UpgraderListCache.Invalidate(o);
			this.HierarchyBuilderListCache.Invalidate(o);
		}

		// Token: 0x0601E153 RID: 123219 RVA: 0x00A66920 File Offset: 0x00A64B20
		private Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> GetDelegateTypes(Type tpObject)
		{
			Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> dictionary;
			lock (SPDelegateManager.s_sync)
			{
				if (!this.CompleteTypeDictionary.TryGetValue(tpObject, out dictionary))
				{
					dictionary = new Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>();
					Type[] array = this.m_cacheTypes[tpObject];
					if (array == null)
					{
						Type type = tpObject;
						List<Type> list = new List<Type>();
						do
						{
							list.Add(type);
							type = type.BaseType;
						}
						while (type != null && type.GetCustomAttributes(typeof(UpgradableAttribute), true).Length != 0);
						list.Reverse();
						array = (this.m_cacheTypes[tpObject] = list.ToArray());
					}
					foreach (Type type2 in array)
					{
						if (this.InitialTypeDictionary.ContainsKey(type2))
						{
							dictionary[type2] = this.InitialTypeDictionary[type2];
						}
					}
					this.CompleteTypeDictionary[tpObject] = dictionary;
				}
			}
			return dictionary;
		}

		// Token: 0x040191C0 RID: 102848
		private static object s_sync = new object();

		// Token: 0x040191C1 RID: 102849
		private static Mutex s_mutex;

		// Token: 0x040191C2 RID: 102850
		private static Dictionary<Guid, Dictionary<string, string>> s_dictDelegateProperties;

		// Token: 0x040191C3 RID: 102851
		private static Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>> s_dictInitialType;

		// Token: 0x040191C4 RID: 102852
		private static bool? s_ignoreMissingUpgradeAssembly;

		// Token: 0x040191C5 RID: 102853
		private Dictionary<Guid, Type> m_dictDelegateId;

		// Token: 0x040191C6 RID: 102854
		private Dictionary<Type, Dictionary<Type, SortedList<int, SortedList<uint, List<Type>>>>> m_dictCompleteType;

		// Token: 0x040191C7 RID: 102855
		private SPVolatileCache<Type, Type[]> m_cacheTypes = new SPVolatileCache<Type, Type[]>();

		// Token: 0x040191C8 RID: 102856
		private SPVolatileCache<object, Dictionary<Type, SortedList<int, SortedList<uint, List<SPDelegate>>>>> m_cacheDelegate;

		// Token: 0x040191C9 RID: 102857
		private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<SPDelegate>>>>> m_cacheDelegateList;

		// Token: 0x040191CA RID: 102858
		private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IUpgrader>>>>> m_cacheUpgraders;

		// Token: 0x040191CB RID: 102859
		private SPVolatileCache<object, List<SortedList<int, SortedList<uint, List<IHierarchyBuilder>>>>> m_cacheHierarchyBuilders;

		// Token: 0x040191CC RID: 102860
		private SPLog m_log;

		// Token: 0x040191CD RID: 102861
		private SPXmlConfigurationManager m_xmlConfigurationManager;
	}
}
