using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal class EntityMaterializer : IEntityMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	private DataClassMaterializer dataClassMaterializer;

	protected virtual int MaxObjectCount => 5000;

	public uint RelationshipCacheInvalidationStamp => dataClassMaterializer.RelationshipCacheInvalidationStamp;

	public uint ObjectCacheInvalidationStamp => dataClassMaterializer.ObjectCacheInvalidationStamp;

	protected virtual Type InterfaceType => typeof(IEntity);

	internal EntityMaterializer(DataClassMaterializer dataClassMaterializer)
	{
		this.dataClassMaterializer = dataClassMaterializer;
	}

	public MetadataObject GetById(uint id)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return dataClassMaterializer.GetById(id);
		}
		catch (MetadataObjectNotFoundException)
		{
			throw new MetadataObjectNotFoundException(InterfaceType, "Id=" + id, ExceptionHelper.Instance);
		}
	}

	public virtual void InvalidateCache()
	{
		dataClassMaterializer.InvalidateCache();
	}

	public virtual void InvalidateCachedObjects()
	{
		dataClassMaterializer.InvalidateCachedObjects();
	}

	public virtual void InvalidateCachedRelationships()
	{
		dataClassMaterializer.InvalidateCachedRelationships();
	}

	public uint[] GetEntityIdsForSystem(uint lobSystemId)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct[] entitiesForSystem = dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntitiesForSystem(lobSystemId, activeOnly: true, dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
		if (entitiesForSystem.Length > 500)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityMaterializer_cs0"), new object[2] { 500, InterfaceType.Name }), InterfaceType, 500, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998889u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Entity records for LobSystem with Id '{1}'", entitiesForSystem.Length, lobSystemId);
		uint[] array = new uint[entitiesForSystem.Length];
		int num = 0;
		EntityStruct[] array2 = entitiesForSystem;
		foreach (EntityStruct entityStruct in array2)
		{
			array[num++] = entityStruct.Id;
		}
		return array;
	}

	public uint[] GetSourceEntityIdsForAssociation(uint associationId)
	{
		return GetEntityIdsForAssociationAndRole(associationId, 0, activeOnly: true);
	}

	public uint GetDestinationEntityIdForAssociation(uint associationId)
	{
		uint[] entityIdsForAssociationAndRole = GetEntityIdsForAssociationAndRole(associationId, 1, activeOnly: true);
		if (entityIdsForAssociationAndRole.Length == 0)
		{
			return 0u;
		}
		return entityIdsForAssociationAndRole[0];
	}

	private uint[] GetEntityIdsForAssociationAndRole(uint associationId, byte role, bool activeOnly)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct[] entitiesForAssociationAndRole = dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntitiesForAssociationAndRole(associationId, role, activeOnly, dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
		if (role == 0 && entitiesForAssociationAndRole.Length > 10)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityMaterializer_cs1"), new object[2] { 10, InterfaceType.Name }), InterfaceType, 10, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998890u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Source Entity records for Association with Id '{1}'", entitiesForAssociationAndRole.Length, associationId);
		uint[] array = new uint[entitiesForAssociationAndRole.Length];
		dataClassMaterializer.ProcessRecordSet(array, entitiesForAssociationAndRole);
		return array;
	}

	public Entity GetEntityByNameAndNamespace(string @namespace, string name)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct entityStruct = null;
		try
		{
			entityStruct = dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntityWithNameAndNamespace(@namespace, name, dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
		}
		catch (MetadataObjectNotFoundException ex)
		{
			throw new MetadataObjectNotFoundException(ex.MetadataObjectType, ex.SearchCriteria, ExceptionHelper.Instance);
		}
		uint[] array = new uint[1];
		dataClassMaterializer.ProcessRecordSet(array, new EntityStruct[1] { entityStruct });
		if (array[0] == 0)
		{
			throw new MetadataObjectNotFoundException(typeof(Entity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByNameAndNamespace"), new object[2] { name, @namespace }), ExceptionHelper.Instance);
		}
		return (Entity)GetById(array[0]);
	}

	public NamespacedEntityDictionaryDictionary GetNamespacedEntityDictionaryDictionary(string wildcardedNamespace, string wildcardedName)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		EntityStruct[] entitiesLikeNameAndNamespace = dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntitiesLikeNameAndNamespace(wildcardedNamespace, wildcardedName, CultureInfo.CurrentUICulture.LCID, activeOnly: true, dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
		if (entitiesLikeNameAndNamespace.Length > 500)
		{
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityMaterializer_cs0"), new object[2] { 500, InterfaceType.Name }), InterfaceType, 500, ExceptionHelper.Instance);
		}
		ULS.SendTraceTag(962998891u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Entity records for criteria Namespace = '{1}', Name= '{2}'", entitiesLikeNameAndNamespace.Length, wildcardedNamespace, wildcardedName);
		uint[] array = new uint[entitiesLikeNameAndNamespace.Length];
		dataClassMaterializer.ProcessRecordSet(array, entitiesLikeNameAndNamespace);
		return GetNamedEntityDictionary(array);
	}

	public NamespacedEntityDictionaryDictionary GetNamedEntityDictionary(uint[] entityIds)
	{
		NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary(entityIds.Length);
		dataClassMaterializer.AcquireCacheReadLock();
		try
		{
			foreach (uint id in entityIds)
			{
				Entity entity = (Entity)dataClassMaterializer.GetByIdInternal(id);
				INamedEntityDictionary value = null;
				namespacedEntityDictionaryDictionary.TryGetValue(entity.Namespace, out value);
				if (value == null)
				{
					value = (INamedEntityDictionary)(object)new NamedEntityDictionary(5);
					namespacedEntityDictionaryDictionary.Set(entity.Namespace, value);
				}
				((NamedEntityDictionary)(object)value).Set(entity.Name, (IEntity)(object)entity);
			}
			return namespacedEntityDictionaryDictionary;
		}
		finally
		{
			dataClassMaterializer.ReleaseCacheReadLock();
		}
	}

	public IEntityReferenceCollection GetSourceReferencesForAssociation(uint associationId)
	{
		dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntityNameAndNamespacesForAssociationAndRole(associationId, 0, out var namespaces, out var names, dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
		ULS.SendTraceTag(1668312114u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried source Names and Namespaces for Association with Id '{1}', and obtained {0} results.", names.Length, associationId);
		Microsoft.SharePoint.BusinessData.MetadataModel.Collections.EntityReferenceCollection entityReferenceCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.EntityReferenceCollection(names.Length);
		for (int i = 0; i < names.Length; i++)
		{
			entityReferenceCollection.Add((IEntityReference)(object)new UnboundEntityReference(namespaces[i], names[i]));
		}
		return (IEntityReferenceCollection)(object)entityReferenceCollection;
	}

	public IEntityReference GetDestinationReferenceForAssociation(uint associationId)
	{
		dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntityNameAndNamespacesForAssociationAndRole(associationId, 1, out var namespaces, out var names, dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
		ULS.SendTraceTag(1668312116u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried destination Names and Namespaces for Association with Id '{1}', and obtained {0} results.", names.Length, associationId);
		return (IEntityReference)(object)new UnboundEntityReference(namespaces[0], names[0]);
	}
}
