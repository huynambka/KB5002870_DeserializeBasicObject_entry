using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Db;
using Microsoft.SharePoint.BusinessData.SystemSpecific.DotNetAssembly;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003690 RID: 13968
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class LobSystem : MetadataObject, ILobSystem, IMetadataObject, ILobSystemStruct, IMetadataStruct, IParseContextLobSystem, IParseContextMetadataObject, ICompositeAssemblyProvider, IScopedNameProvider
	{
		// Token: 0x06020624 RID: 132644 RVA: 0x00B359BF File Offset: 0x00B33BBF
		internal LobSystem(string name, IDynamicMetadataProvider provider, SystemType type, IMetadataCatalog metadataCatalog)
			: base(name, provider)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.systemType = type;
			this.catalog = metadataCatalog;
		}

		// Token: 0x1700A5A4 RID: 42404
		// (get) Token: 0x06020625 RID: 132645 RVA: 0x00B359E8 File Offset: 0x00B33BE8
		string IScopedNameProvider.ScopedName
		{
			get
			{
				FileBackedMetadataCatalog fileBackedMetadataCatalog = this.Catalog as FileBackedMetadataCatalog;
				if (fileBackedMetadataCatalog != null && fileBackedMetadataCatalog.AppWebId != Guid.Empty)
				{
					return fileBackedMetadataCatalog.AppWebId.ToString() + base.Name + fileBackedMetadataCatalog.AppBdcModelVersion.ToString(CultureInfo.InvariantCulture);
				}
				return base.Name;
			}
		}

		// Token: 0x06020626 RID: 132646 RVA: 0x00B35A50 File Offset: 0x00B33C50
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		CompositeAssembly ICompositeAssemblyProvider.GetCompositeAssembly()
		{
			CompositeAssembly compositeAssembly;
			using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem.GetCompositeAssembly:  SystemUtilityType : " + this.SystemUtilityType))
			{
				ISystemProxyGenerator systemProxyGenerator = Activator.CreateInstance(this.SystemUtilityType) as ISystemProxyGenerator;
				if (systemProxyGenerator == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[] { base.Name }));
				}
				byte[] array = BdcEventBroker.Instance.NotifyOnPreGenerateProxyAssembly(this, this.Catalog);
				ProxyGenerationResult proxyGenerationResult;
				if (array != null)
				{
					proxyGenerationResult = new ProxyGenerationResult();
					proxyGenerationResult.CompiledBytes = array;
				}
				else
				{
					proxyGenerationResult = systemProxyGenerator.GenerateProxyAssembly(this, base.GetProperties());
				}
				if (proxyGenerationResult.CompiledBytes != null)
				{
					BdcEventBroker.Instance.NotifyOnPostGenerateProxyAssembly(proxyGenerationResult.CompiledBytes, this, this.Catalog);
				}
				if (!proxyGenerationResult.IsValid)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[] { base.Name }));
				}
				if (proxyGenerationResult.CompiledBytes != null)
				{
					compositeAssembly = CompositeAssembly.CreateCompositeAssembly(this, proxyGenerationResult);
				}
				else
				{
					compositeAssembly = new CompositeAssembly(proxyGenerationResult.Assembly);
				}
			}
			return compositeAssembly;
		}

		// Token: 0x1700A5A5 RID: 42405
		// (get) Token: 0x06020627 RID: 132647 RVA: 0x00B35B8C File Offset: 0x00B33D8C
		public IMetadataCatalog Catalog
		{
			get
			{
				return this.catalog;
			}
		}

		// Token: 0x1700A5A6 RID: 42406
		// (get) Token: 0x06020628 RID: 132648 RVA: 0x00B35B94 File Offset: 0x00B33D94
		public Type ConnectionManagerType
		{
			get
			{
				if (this.connectionManagerType == null)
				{
					switch (this.SystemType)
					{
					case SystemType.Database:
						this.connectionManagerType = typeof(DbConnectionManager);
						break;
					case SystemType.WebService:
						this.connectionManagerType = typeof(WebServiceConnectionManager);
						break;
					case SystemType.Custom:
						this.connectionManagerType = this.GetCustomConnectionManagerType();
						break;
					case SystemType.Wcf:
						this.connectionManagerType = typeof(WcfConnectionManager);
						break;
					case SystemType.DotNetAssembly:
						this.connectionManagerType = typeof(DotNetAssemblyConnectionManager);
						break;
					case SystemType.OData:
						this.connectionManagerType = typeof(ODataConnectionManager);
						break;
					}
				}
				return this.connectionManagerType;
			}
		}

		// Token: 0x1700A5A7 RID: 42407
		// (get) Token: 0x06020629 RID: 132649 RVA: 0x00B35C58 File Offset: 0x00B33E58
		public Type SystemUtilityType
		{
			get
			{
				if (this.systemUtilityType == null)
				{
					switch (this.SystemType)
					{
					case SystemType.Database:
						this.systemUtilityType = typeof(DbSystemUtility);
						break;
					case SystemType.WebService:
						this.systemUtilityType = typeof(WebServiceSystemUtility);
						break;
					case SystemType.Custom:
						this.systemUtilityType = this.GetCustomSystemUtilityType();
						break;
					case SystemType.Wcf:
						this.systemUtilityType = typeof(WcfSystemUtility);
						break;
					case SystemType.DotNetAssembly:
						this.systemUtilityType = typeof(DotNetAssemblySystemUtility);
						break;
					case SystemType.OData:
						this.systemUtilityType = typeof(ODataSystemUtility);
						break;
					}
				}
				return this.systemUtilityType;
			}
		}

		// Token: 0x1700A5A8 RID: 42408
		// (get) Token: 0x0602062A RID: 132650 RVA: 0x00B35D1B File Offset: 0x00B33F1B
		public SystemType SystemType
		{
			get
			{
				return this.systemType;
			}
		}

		// Token: 0x0602062B RID: 132651 RVA: 0x00B35D23 File Offset: 0x00B33F23
		public INamedLobSystemInstanceDictionary GetLobSystemInstances()
		{
			if (this.lobSystemInstances == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.lobSystemInstances = base.DynamicMetadataProvider.GetLobSystemInstances(this);
				}
				else
				{
					this.lobSystemInstances = new NamedLobSystemInstanceDictionary();
				}
			}
			return this.lobSystemInstances;
		}

		// Token: 0x0602062C RID: 132652 RVA: 0x00B35D5A File Offset: 0x00B33F5A
		public INamespacedDataClassDictionaryDictionary GetDataClasses()
		{
			if (this.dataClasses == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.dataClasses = base.DynamicMetadataProvider.GetDataClasses(this);
				}
				else
				{
					this.dataClasses = new NamespacedDataClassDictionaryDictionary();
				}
			}
			return this.dataClasses;
		}

		// Token: 0x0602062D RID: 132653 RVA: 0x00B35D91 File Offset: 0x00B33F91
		public INamespacedEntityDictionaryDictionary GetEntities()
		{
			if (this.entities == null)
			{
				if (base.DynamicMetadataProvider != null)
				{
					this.entities = base.DynamicMetadataProvider.GetEntities(this);
				}
				else
				{
					this.entities = new NamespacedEntityDictionaryDictionary();
				}
			}
			return this.entities;
		}

		// Token: 0x0602062E RID: 132654 RVA: 0x00B35DC8 File Offset: 0x00B33FC8
		private Type GetCustomSystemUtilityType()
		{
			Type type;
			try
			{
				object obj = null;
				if (!base.GetProperties().TryGetValue("SystemUtilityTypeName", out obj))
				{
					throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_MissingCustomSystemUtilityTypeNameProperty"), new object[] { base.Name }));
				}
				string text = obj as string;
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_InvalidCustomSystemUtilityTypeNameProperty"), new object[] { base.Name }));
				}
				type = Type.GetType(text, true);
			}
			catch (TypeLoadException ex)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeLoad"), "systemUtilityTypeName", ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileNotFound"), "systemUtilityTypeName", ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_TypeFileLoad"), "systemUtilityTypeName", ex3);
			}
			if (!typeof(ISystemUtility).IsAssignableFrom(type))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadSubclassSysUtil"), "systemUtilityTypeName");
			}
			return type;
		}

		// Token: 0x0602062F RID: 132655 RVA: 0x00B35F18 File Offset: 0x00B34118
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private Type GetCustomConnectionManagerType()
		{
			Type customSystemUtilityType = this.GetCustomSystemUtilityType();
			Type type = typeof(NullConnectionManager);
			ISystemUtility systemUtility = null;
			try
			{
				systemUtility = Activator.CreateInstance(customSystemUtilityType) as ISystemUtility;
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(963997814U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to instantiate System Utility of Type '{0}'", new object[] { this.SystemUtilityType });
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					ULS.SendTraceTag(963997815U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner exception {0} : ", new object[] { num });
					ULS.SendTraceTag(963997816U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex2.ToString());
					ex2 = ex2.InnerException;
					num++;
				}
				throw;
			}
			if (systemUtility.DefaultConnectionManager != null)
			{
				type = systemUtility.DefaultConnectionManager.GetType();
			}
			return type;
		}

		// Token: 0x06020630 RID: 132656 RVA: 0x00B36194 File Offset: 0x00B34394
		internal static LobSystem ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			bool flag = false;
			return LobSystemParser.ReadXml<LobSystem, LobSystemInstance, Entity>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, SystemType type)
			{
				LobSystem lobSystem2 = new LobSystem(name, null, type, metadataCatalog);
				lobSystem2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return lobSystem2;
			}, delegate(LobSystem lobSystem, string unused)
			{
				lobSystem.ReadResources(xmlReader, parseContext, packageContents);
				return true;
			}, (string name) => (LobSystem)metadataCatalog.GetLobSystem(name), delegate(LobSystem lobSystem)
			{
				LobSystemInstance lobSystemInstance = LobSystemInstance.ReadXml(xmlReader, parseContext, lobSystem, packageContents, metadataCatalog);
				if (!lobSystem.AddLobSystemInstance(lobSystemInstance))
				{
					parseContext.AddError(string.Format(CultureInfo.CurrentCulture, "Not adding LobSystemInstance with Name '{0}' to LobSystem '{1}' as a similarly named version is already present.", new object[]
					{
						lobSystemInstance.Name,
						lobSystemInstance.GetLobSystem().Name
					}));
				}
				BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(lobSystemInstance.GetType(), lobSystemInstance, parseContext, metadataCatalog);
				return lobSystemInstance;
			}, delegate(LobSystem lobSystem)
			{
				Entity entity = Entity.ReadXml(xmlReader, parseContext, lobSystem, packageContents, metadataCatalog);
				lobSystem.AddDataClass(entity);
				if (!lobSystem.AddEntity(entity))
				{
					parseContext.AddError(string.Format(CultureInfo.CurrentCulture, "Not adding Entity with Namespace '{0}', Name '{1}' and Version '{2}' to LobSystem '{3}' as the same, or a more recent version is already present.", new object[]
					{
						entity.Namespace,
						entity.Name,
						entity.Version,
						entity.GetLobSystem().Name
					}));
				}
				else
				{
					BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(entity.GetType(), entity, parseContext, metadataCatalog);
				}
				return entity;
			}, null, false, out flag);
		}

		// Token: 0x06020631 RID: 132657 RVA: 0x00B362F0 File Offset: 0x00B344F0
		internal static LobSystem MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, IMetadataCatalog metadataCatalog)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			return LobSystemParser.MergeXml<LobSystem, LobSystemInstance, Entity>(xmlReader, parseContext, packageContents, (string name) => (LobSystem)metadataCatalog.GetLobSystem(name), delegate(LobSystem lobSystem)
			{
				lobSystem.ReadResources(xmlReader, parseContext, packageContents);
			}, (LobSystem lobSystem) => LobSystemInstance.MergeXml(xmlReader, parseContext, lobSystem, packageContents, metadataCatalog), (LobSystem lobSystem) => Entity.MergeXml(xmlReader, parseContext, lobSystem, packageContents, metadataCatalog));
		}

		// Token: 0x06020632 RID: 132658 RVA: 0x00B363C4 File Offset: 0x00B345C4
		protected override void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
		{
			base.ReadResources(xmlReader, parseContext, packageContents);
			base.ReadXmlSecurity(xmlReader, parseContext, true);
		}

		// Token: 0x06020633 RID: 132659 RVA: 0x00B363D8 File Offset: 0x00B345D8
		internal bool AddDataClass(DataClass dataClass)
		{
			NamespacedDataClassDictionaryDictionary namespacedDataClassDictionaryDictionary = this.GetDataClasses() as NamespacedDataClassDictionaryDictionary;
			if (namespacedDataClassDictionaryDictionary == null)
			{
				if (this.dataClasses != null)
				{
					namespacedDataClassDictionaryDictionary = new NamespacedDataClassDictionaryDictionary(this.dataClasses.Count);
					using (IEnumerator<KeyValuePair<string, INamedDataClassDictionary>> enumerator = this.dataClasses.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, INamedDataClassDictionary> keyValuePair = enumerator.Current;
							namespacedDataClassDictionaryDictionary.Set(keyValuePair.Key, keyValuePair.Value);
						}
						goto IL_0070;
					}
				}
				namespacedDataClassDictionaryDictionary = new NamespacedDataClassDictionaryDictionary();
				IL_0070:
				this.dataClasses = namespacedDataClassDictionaryDictionary;
			}
			NamedDataClassDictionary namedDataClassDictionary = null;
			if (!namespacedDataClassDictionaryDictionary.ContainsKey(dataClass.Namespace))
			{
				namedDataClassDictionary = new NamedDataClassDictionary();
				namespacedDataClassDictionaryDictionary.Set(dataClass.Namespace, namedDataClassDictionary);
			}
			else
			{
				namedDataClassDictionary = namespacedDataClassDictionaryDictionary[dataClass.Namespace] as NamedDataClassDictionary;
				if (namedDataClassDictionary == null)
				{
					INamedDataClassDictionary namedDataClassDictionary2 = null;
					namespacedDataClassDictionaryDictionary.TryGetValue(dataClass.Namespace, out namedDataClassDictionary2);
					if (namedDataClassDictionary2 != null)
					{
						namedDataClassDictionary = new NamedDataClassDictionary(namedDataClassDictionary2.Count);
						using (IEnumerator<KeyValuePair<string, IDataClass>> enumerator2 = namedDataClassDictionary2.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								KeyValuePair<string, IDataClass> keyValuePair2 = enumerator2.Current;
								namedDataClassDictionary.Set(keyValuePair2.Key, keyValuePair2.Value);
							}
							goto IL_0118;
						}
					}
					namedDataClassDictionary = new NamedDataClassDictionary();
					IL_0118:
					namespacedDataClassDictionaryDictionary.Set(dataClass.Namespace, namedDataClassDictionary);
				}
			}
			IDataClass dataClass2 = null;
			namedDataClassDictionary.TryGetValue(dataClass.Name, out dataClass2);
			if (dataClass2 != null && dataClass2.Version.CompareTo(dataClass.Version) >= 0)
			{
				return false;
			}
			namedDataClassDictionary.Set(dataClass.Name, dataClass);
			return true;
		}

		// Token: 0x06020634 RID: 132660 RVA: 0x00B36564 File Offset: 0x00B34764
		internal bool AddEntity(Entity entity)
		{
			NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = this.GetEntities() as NamespacedEntityDictionaryDictionary;
			if (namespacedEntityDictionaryDictionary == null)
			{
				if (this.entities != null)
				{
					namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary(this.entities.Count);
					using (IEnumerator<KeyValuePair<string, INamedEntityDictionary>> enumerator = this.entities.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, INamedEntityDictionary> keyValuePair = enumerator.Current;
							namespacedEntityDictionaryDictionary.Set(keyValuePair.Key, keyValuePair.Value);
						}
						goto IL_0070;
					}
				}
				namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary();
				IL_0070:
				this.entities = namespacedEntityDictionaryDictionary;
			}
			NamedEntityDictionary namedEntityDictionary = null;
			if (!namespacedEntityDictionaryDictionary.ContainsKey(entity.Namespace))
			{
				namedEntityDictionary = new NamedEntityDictionary();
				namespacedEntityDictionaryDictionary.Set(entity.Namespace, namedEntityDictionary);
			}
			else
			{
				namedEntityDictionary = namespacedEntityDictionaryDictionary[entity.Namespace] as NamedEntityDictionary;
				if (namedEntityDictionary == null)
				{
					INamedEntityDictionary namedEntityDictionary2 = null;
					namespacedEntityDictionaryDictionary.TryGetValue(entity.Namespace, out namedEntityDictionary2);
					if (namedEntityDictionary2 != null)
					{
						namedEntityDictionary = new NamedEntityDictionary(namedEntityDictionary2.Count);
						using (IEnumerator<KeyValuePair<string, IEntity>> enumerator2 = namedEntityDictionary2.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								KeyValuePair<string, IEntity> keyValuePair2 = enumerator2.Current;
								namedEntityDictionary.Set(keyValuePair2.Key, keyValuePair2.Value);
							}
							goto IL_0118;
						}
					}
					namedEntityDictionary = new NamedEntityDictionary();
					IL_0118:
					namespacedEntityDictionaryDictionary.Set(entity.Namespace, namedEntityDictionary);
				}
			}
			IEntity entity2 = null;
			namedEntityDictionary.TryGetValue(entity.Name, out entity2);
			if (entity2 != null && entity2.Version.CompareTo(entity.Version) >= 0)
			{
				return false;
			}
			namedEntityDictionary.Set(entity.Name, entity);
			return true;
		}

		// Token: 0x06020635 RID: 132661 RVA: 0x00B366F0 File Offset: 0x00B348F0
		private bool AddLobSystemInstance(LobSystemInstance lsi)
		{
			NamedLobSystemInstanceDictionary namedLobSystemInstanceDictionary = this.GetLobSystemInstances() as NamedLobSystemInstanceDictionary;
			if (namedLobSystemInstanceDictionary == null)
			{
				if (this.lobSystemInstances != null)
				{
					namedLobSystemInstanceDictionary = new NamedLobSystemInstanceDictionary(this.lobSystemInstances.Count);
					using (IEnumerator<KeyValuePair<string, ILobSystemInstance>> enumerator = this.lobSystemInstances.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, ILobSystemInstance> keyValuePair = enumerator.Current;
							namedLobSystemInstanceDictionary.Set(keyValuePair.Key, keyValuePair.Value);
						}
						goto IL_006B;
					}
				}
				namedLobSystemInstanceDictionary = new NamedLobSystemInstanceDictionary();
				IL_006B:
				this.lobSystemInstances = namedLobSystemInstanceDictionary;
			}
			if (!namedLobSystemInstanceDictionary.ContainsKey(lsi.Name))
			{
				namedLobSystemInstanceDictionary.Set(lsi.Name, lsi);
				return true;
			}
			return false;
		}

		// Token: 0x0401A894 RID: 108692
		private IMetadataCatalog catalog;

		// Token: 0x0401A895 RID: 108693
		private Type connectionManagerType;

		// Token: 0x0401A896 RID: 108694
		private Type systemUtilityType;

		// Token: 0x0401A897 RID: 108695
		private SystemType systemType;

		// Token: 0x0401A898 RID: 108696
		private NamedLobSystemInstanceDictionary lobSystemInstances;

		// Token: 0x0401A899 RID: 108697
		private NamespacedDataClassDictionaryDictionary dataClasses;

		// Token: 0x0401A89A RID: 108698
		private NamespacedEntityDictionaryDictionary entities;

		// Token: 0x0401A89B RID: 108699
		internal static RuntimeTypeHandle TypeHandle = typeof(LobSystem).TypeHandle;
	}
}
