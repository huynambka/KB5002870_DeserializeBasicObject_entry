using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x0200384B RID: 14411
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class LobSystem : MetadataObject, ILobSystem, IMetadataObject, ILobSystemStruct, IMetadataStruct, IScopedNameProvider, ICompositeAssemblyProvider
	{
		// Token: 0x060213E0 RID: 136160 RVA: 0x00B87440 File Offset: 0x00B85640
		internal static LobSystem GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			LobSystem lobSystem = (LobSystem)materializerFactory.CreateLobSystemMaterializer().GetById(metadataObjectId);
			lobSystem.catalog = materializerFactory.MetadataCatalog;
			return lobSystem;
		}

		// Token: 0x1700A828 RID: 43048
		// (get) Token: 0x060213E1 RID: 136161 RVA: 0x00B8746C File Offset: 0x00B8566C
		string IScopedNameProvider.ScopedName
		{
			get
			{
				return string.Concat(new string[]
				{
					base.MetadataCatalog.ServiceApplicationProxy.GetServiceApplicationId().ToString(),
					base.MetadataCatalog.PartitionId.ToString(),
					base.Name,
					"_",
					base.Id.ToString(CultureInfo.InvariantCulture)
				});
			}
		}

		// Token: 0x060213E2 RID: 136162 RVA: 0x00B87530 File Offset: 0x00B85730
		CompositeAssembly ICompositeAssemblyProvider.GetCompositeAssembly()
		{
			LobSystemStruct lobSystemStruct = new LobSystemStruct(Convert.ToUInt32(base.Id), base.Name, base.IsCached, 0, this.SystemType, base.MetadataCatalog.PartitionId);
			ProxyGenerationResult proxyGenerationResult = base.MetadataCatalog.ServiceApplicationProxy.GetLobSystemDataByLobSystem(lobSystemStruct);
			if (proxyGenerationResult == null || proxyGenerationResult.CompiledBytes == null)
			{
				ISystemProxyGenerator systemProxyGenerator = Activator.CreateInstance(this.SystemUtilityType) as ISystemProxyGenerator;
				if (systemProxyGenerator == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs3"), new object[] { base.Name, this.SystemUtilityType }));
				}
				byte[] array = BdcEventBroker.Instance.NotifyOnPreGenerateProxyAssembly(this, this.Catalog);
				if (array != null)
				{
					if (proxyGenerationResult == null)
					{
						proxyGenerationResult = new ProxyGenerationResult();
					}
					proxyGenerationResult.CompiledBytes = array;
				}
				else
				{
					proxyGenerationResult = systemProxyGenerator.GenerateProxyAssembly(this, this.GetProperties());
				}
				if (proxyGenerationResult != null || proxyGenerationResult.CompiledBytes != null)
				{
					BdcEventBroker.Instance.NotifyOnPostGenerateProxyAssembly(proxyGenerationResult.CompiledBytes, this, this.Catalog);
				}
				if (proxyGenerationResult != null && proxyGenerationResult.CompiledBytes != null)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						this.MetadataCatalog.ServiceApplicationProxy.SetLobSystemDataByLobSystemId(Convert.ToUInt32(this.Id), proxyGenerationResult, this.MetadataCatalog.PartitionId);
					});
				}
			}
			if (proxyGenerationResult == null || !proxyGenerationResult.IsValid)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[] { base.Name }));
			}
			if (proxyGenerationResult.CompiledBytes != null)
			{
				return CompositeAssembly.CreateCompositeAssembly(this, proxyGenerationResult);
			}
			return new CompositeAssembly(proxyGenerationResult.Assembly);
		}

		// Token: 0x060213E3 RID: 136163 RVA: 0x00B8772B File Offset: 0x00B8592B
		internal LobSystem(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
			this.catalog = metadataCatalog;
		}

		// Token: 0x1700A829 RID: 43049
		// (get) Token: 0x060213E4 RID: 136164 RVA: 0x00B8774C File Offset: 0x00B8594C
		public IMetadataCatalog Catalog
		{
			get
			{
				return this.catalog;
			}
		}

		// Token: 0x1700A82A RID: 43050
		// (get) Token: 0x060213E5 RID: 136165 RVA: 0x00B87754 File Offset: 0x00B85954
		public Type ConnectionManagerType
		{
			get
			{
				return this.lobSystemConnectionManagerType;
			}
		}

		// Token: 0x1700A82B RID: 43051
		// (get) Token: 0x060213E6 RID: 136166 RVA: 0x00B8775C File Offset: 0x00B8595C
		public Type SystemUtilityType
		{
			get
			{
				return this.lobSystemUtilityType;
			}
		}

		// Token: 0x1700A82C RID: 43052
		// (get) Token: 0x060213E7 RID: 136167 RVA: 0x00B87764 File Offset: 0x00B85964
		public SystemType SystemType
		{
			get
			{
				return this.lobSystemType;
			}
		}

		// Token: 0x060213E8 RID: 136168 RVA: 0x00B8776C File Offset: 0x00B8596C
		public INamedLobSystemInstanceDictionary GetLobSystemInstances()
		{
			uint[] array = null;
			ILobSystemInstanceMaterializer lobSystemInstanceMaterializer = base.MaterializerFactory.CreateLobSystemInstanceMaterializer();
			if (this.lobSystemInstances == null || this.lobSystemInstanceRelationshipCacheInvalidationStamp != lobSystemInstanceMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.lobSystemInstances == null || this.lobSystemInstanceRelationshipCacheInvalidationStamp != lobSystemInstanceMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = lobSystemInstanceMaterializer.GetLobSystemInstanceIdsForSystem((uint)base.Id);
						this.lobSystemInstanceRelationshipCacheInvalidationStamp = lobSystemInstanceMaterializer.RelationshipCacheInvalidationStamp;
						this.lobSystemInstances = null;
					}
				}
			}
			if (this.lobSystemInstances == null || this.lobSystemInstanceObjectCacheInvalidationStamp != lobSystemInstanceMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.lobSystemInstances == null || this.lobSystemInstanceObjectCacheInvalidationStamp != lobSystemInstanceMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = lobSystemInstanceMaterializer.GetLobSystemInstanceIdsForSystem((uint)base.Id);
						}
						this.lobSystemInstances = lobSystemInstanceMaterializer.GetNamedLobSystemInstanceDictionary(array);
						this.lobSystemInstanceObjectCacheInvalidationStamp = lobSystemInstanceMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.lobSystemInstances;
		}

		// Token: 0x060213E9 RID: 136169 RVA: 0x00B8788C File Offset: 0x00B85A8C
		public INamespacedDataClassDictionaryDictionary GetDataClasses()
		{
			uint[] array = null;
			IDataClassMaterializer dataClassMaterializer = base.MaterializerFactory.CreateDataClassMaterializer();
			if (this.dataClasses == null || this.dataClassRelationshipCacheInvalidationStamp != dataClassMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.dataClasses == null || this.dataClassRelationshipCacheInvalidationStamp != dataClassMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = dataClassMaterializer.GetDataClassIdsForSystem((uint)base.Id);
						this.dataClassRelationshipCacheInvalidationStamp = dataClassMaterializer.RelationshipCacheInvalidationStamp;
						this.dataClasses = null;
					}
				}
			}
			if (this.dataClasses == null || this.dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.dataClasses == null || this.dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = dataClassMaterializer.GetDataClassIdsForSystem((uint)base.Id);
						}
						this.dataClasses = dataClassMaterializer.GetNamedDataClassDictionary(array);
						this.dataClassObjectCacheInvalidationStamp = dataClassMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.dataClasses;
		}

		// Token: 0x060213EA RID: 136170 RVA: 0x00B879AC File Offset: 0x00B85BAC
		public INamespacedEntityDictionaryDictionary GetEntities()
		{
			uint[] array = null;
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (this.entities == null || this.entityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.entities == null || this.entityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = entityMaterializer.GetEntityIdsForSystem((uint)base.Id);
						this.entityRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
						this.entities = null;
					}
				}
			}
			if (this.entities == null || this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.entities == null || this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = entityMaterializer.GetEntityIdsForSystem((uint)base.Id);
						}
						this.entities = entityMaterializer.GetNamedEntityDictionary(array);
						this.entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.entities;
		}

		// Token: 0x060213EB RID: 136171 RVA: 0x00B87ACC File Offset: 0x00B85CCC
		public new void Initialize()
		{
			this.lobSystemType = (SystemType)0;
			this.lobSystemConnectionManagerType = null;
			this.lobSystemUtilityType = null;
			this.lobSystemInstances = null;
			this.lobSystemInstanceRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.lobSystemInstanceObjectCacheInvalidationStamp = uint.MaxValue;
			this.dataClasses = null;
			this.dataClassRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.dataClassObjectCacheInvalidationStamp = uint.MaxValue;
			this.entities = null;
			this.entityRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.entityObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x0401AF16 RID: 110358
		public const string SystemWildcardCharacterPropertyName = "WildcardCharacter";

		// Token: 0x0401AF17 RID: 110359
		public const string SystemWildcardCharacterEscapeFormatPropertyName = "WildcardCharacterEscapeFormat";

		// Token: 0x0401AF18 RID: 110360
		internal const string LobSystemUtilityTypeFieldName = "lobSystemUtilityType";

		// Token: 0x0401AF19 RID: 110361
		internal const string LobSystemConnectionManagerTypeFieldName = "lobSystemConnectionManagerType";

		// Token: 0x0401AF1A RID: 110362
		internal const string LobSystemTypeFieldName = "lobSystemType";

		// Token: 0x0401AF1B RID: 110363
		private object syncRoot1 = new object();

		// Token: 0x0401AF1C RID: 110364
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Type lobSystemUtilityType;

		// Token: 0x0401AF1D RID: 110365
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Type lobSystemConnectionManagerType;

		// Token: 0x0401AF1E RID: 110366
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private SystemType lobSystemType;

		// Token: 0x0401AF1F RID: 110367
		private IMetadataCatalog catalog;

		// Token: 0x0401AF20 RID: 110368
		private NamedLobSystemInstanceDictionary lobSystemInstances;

		// Token: 0x0401AF21 RID: 110369
		private uint lobSystemInstanceRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF22 RID: 110370
		private uint lobSystemInstanceObjectCacheInvalidationStamp;

		// Token: 0x0401AF23 RID: 110371
		private NamespacedDataClassDictionaryDictionary dataClasses;

		// Token: 0x0401AF24 RID: 110372
		private uint dataClassRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF25 RID: 110373
		private uint dataClassObjectCacheInvalidationStamp;

		// Token: 0x0401AF26 RID: 110374
		private NamespacedEntityDictionaryDictionary entities;

		// Token: 0x0401AF27 RID: 110375
		private uint entityRelationshipCacheInvalidationStamp;

		// Token: 0x0401AF28 RID: 110376
		private uint entityObjectCacheInvalidationStamp;
	}
}
