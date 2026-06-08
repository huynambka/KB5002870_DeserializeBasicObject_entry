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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class LobSystem : MetadataObject, ILobSystem, IMetadataObject, ILobSystemStruct, IMetadataStruct, IScopedNameProvider, ICompositeAssemblyProvider
{
	public const string SystemWildcardCharacterPropertyName = "WildcardCharacter";

	public const string SystemWildcardCharacterEscapeFormatPropertyName = "WildcardCharacterEscapeFormat";

	internal const string LobSystemUtilityTypeFieldName = "lobSystemUtilityType";

	internal const string LobSystemConnectionManagerTypeFieldName = "lobSystemConnectionManagerType";

	internal const string LobSystemTypeFieldName = "lobSystemType";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type lobSystemUtilityType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Type lobSystemConnectionManagerType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private SystemType lobSystemType;

	private IMetadataCatalog catalog;

	private NamedLobSystemInstanceDictionary lobSystemInstances;

	private uint lobSystemInstanceRelationshipCacheInvalidationStamp;

	private uint lobSystemInstanceObjectCacheInvalidationStamp;

	private NamespacedDataClassDictionaryDictionary dataClasses;

	private uint dataClassRelationshipCacheInvalidationStamp;

	private uint dataClassObjectCacheInvalidationStamp;

	private NamespacedEntityDictionaryDictionary entities;

	private uint entityRelationshipCacheInvalidationStamp;

	private uint entityObjectCacheInvalidationStamp;

	string IScopedNameProvider.ScopedName => base.MetadataCatalog.ServiceApplicationProxy.GetServiceApplicationId().ToString() + base.MetadataCatalog.PartitionId.ToString() + base.Name + "_" + base.Id.ToString(CultureInfo.InvariantCulture);

	public IMetadataCatalog Catalog => catalog;

	public Type ConnectionManagerType => lobSystemConnectionManagerType;

	public Type SystemUtilityType => lobSystemUtilityType;

	public SystemType SystemType => lobSystemType;

	internal static LobSystem GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		LobSystem lobSystem = (LobSystem)materializerFactory.CreateLobSystemMaterializer().GetById(metadataObjectId);
		lobSystem.catalog = (IMetadataCatalog)(object)materializerFactory.MetadataCatalog;
		return lobSystem;
	}

	CompositeAssembly ICompositeAssemblyProvider.GetCompositeAssembly()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		LobSystemStruct lobSystemStruct = new LobSystemStruct(Convert.ToUInt32(base.Id), base.Name, base.IsCached, 0, SystemType, base.MetadataCatalog.PartitionId);
		ProxyGenerationResult proxyGenerationResult = base.MetadataCatalog.ServiceApplicationProxy.GetLobSystemDataByLobSystem(lobSystemStruct);
		if (proxyGenerationResult == null || proxyGenerationResult.CompiledBytes == null)
		{
			object obj = Activator.CreateInstance(SystemUtilityType);
			ISystemProxyGenerator val = (ISystemProxyGenerator)((obj is ISystemProxyGenerator) ? obj : null);
			if (val == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs3"), new object[2] { base.Name, SystemUtilityType }));
			}
			byte[] array = BdcEventBroker.Instance.NotifyOnPreGenerateProxyAssembly((ILobSystemStruct)(object)this, Catalog);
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
				proxyGenerationResult = val.GenerateProxyAssembly((ILobSystemStruct)(object)this, GetProperties());
			}
			if (proxyGenerationResult != null || proxyGenerationResult.CompiledBytes != null)
			{
				BdcEventBroker.Instance.NotifyOnPostGenerateProxyAssembly(proxyGenerationResult.CompiledBytes, (ILobSystemStruct)(object)this, Catalog);
			}
			if (proxyGenerationResult != null && proxyGenerationResult.CompiledBytes != null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					base.MetadataCatalog.ServiceApplicationProxy.SetLobSystemDataByLobSystemId(Convert.ToUInt32(base.Id), proxyGenerationResult, base.MetadataCatalog.PartitionId);
				});
			}
		}
		if (proxyGenerationResult == null || !proxyGenerationResult.IsValid)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ProxyAssemblyCache_cs2"), new object[1] { base.Name }));
		}
		if (proxyGenerationResult.CompiledBytes != null)
		{
			return CompositeAssembly.CreateCompositeAssembly((ILobSystemStruct)(object)this, proxyGenerationResult);
		}
		return new CompositeAssembly(proxyGenerationResult.Assembly);
	}

	internal LobSystem(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
		catalog = (IMetadataCatalog)(object)metadataCatalog;
	}

	public INamedLobSystemInstanceDictionary GetLobSystemInstances()
	{
		uint[] array = null;
		ILobSystemInstanceMaterializer lobSystemInstanceMaterializer = base.MaterializerFactory.CreateLobSystemInstanceMaterializer();
		if (lobSystemInstances == null || lobSystemInstanceRelationshipCacheInvalidationStamp != lobSystemInstanceMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (lobSystemInstances == null || lobSystemInstanceRelationshipCacheInvalidationStamp != lobSystemInstanceMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = lobSystemInstanceMaterializer.GetLobSystemInstanceIdsForSystem((uint)base.Id);
					lobSystemInstanceRelationshipCacheInvalidationStamp = lobSystemInstanceMaterializer.RelationshipCacheInvalidationStamp;
					lobSystemInstances = null;
				}
			}
		}
		if (lobSystemInstances == null || lobSystemInstanceObjectCacheInvalidationStamp != lobSystemInstanceMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (lobSystemInstances == null || lobSystemInstanceObjectCacheInvalidationStamp != lobSystemInstanceMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = lobSystemInstanceMaterializer.GetLobSystemInstanceIdsForSystem((uint)base.Id);
					}
					lobSystemInstances = lobSystemInstanceMaterializer.GetNamedLobSystemInstanceDictionary(array);
					lobSystemInstanceObjectCacheInvalidationStamp = lobSystemInstanceMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamedLobSystemInstanceDictionary)(object)lobSystemInstances;
	}

	public INamespacedDataClassDictionaryDictionary GetDataClasses()
	{
		uint[] array = null;
		IDataClassMaterializer dataClassMaterializer = base.MaterializerFactory.CreateDataClassMaterializer();
		if (dataClasses == null || dataClassRelationshipCacheInvalidationStamp != dataClassMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (dataClasses == null || dataClassRelationshipCacheInvalidationStamp != dataClassMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = dataClassMaterializer.GetDataClassIdsForSystem((uint)base.Id);
					dataClassRelationshipCacheInvalidationStamp = dataClassMaterializer.RelationshipCacheInvalidationStamp;
					dataClasses = null;
				}
			}
		}
		if (dataClasses == null || dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (dataClasses == null || dataClassObjectCacheInvalidationStamp != dataClassMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = dataClassMaterializer.GetDataClassIdsForSystem((uint)base.Id);
					}
					dataClasses = dataClassMaterializer.GetNamedDataClassDictionary(array);
					dataClassObjectCacheInvalidationStamp = dataClassMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamespacedDataClassDictionaryDictionary)(object)dataClasses;
	}

	public INamespacedEntityDictionaryDictionary GetEntities()
	{
		uint[] array = null;
		IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
		if (entities == null || entityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (entities == null || entityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = entityMaterializer.GetEntityIdsForSystem((uint)base.Id);
					entityRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
					entities = null;
				}
			}
		}
		if (entities == null || entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (entities == null || entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = entityMaterializer.GetEntityIdsForSystem((uint)base.Id);
					}
					entities = entityMaterializer.GetNamedEntityDictionary(array);
					entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamespacedEntityDictionaryDictionary)(object)entities;
	}

	public new void Initialize()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		lobSystemType = (SystemType)0;
		lobSystemConnectionManagerType = null;
		lobSystemUtilityType = null;
		lobSystemInstances = null;
		lobSystemInstanceRelationshipCacheInvalidationStamp = uint.MaxValue;
		lobSystemInstanceObjectCacheInvalidationStamp = uint.MaxValue;
		dataClasses = null;
		dataClassRelationshipCacheInvalidationStamp = uint.MaxValue;
		dataClassObjectCacheInvalidationStamp = uint.MaxValue;
		entities = null;
		entityRelationshipCacheInvalidationStamp = uint.MaxValue;
		entityObjectCacheInvalidationStamp = uint.MaxValue;
	}
}
