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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003822 RID: 14370
	internal class EntityMaterializer : IEntityMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x0602127F RID: 135807 RVA: 0x00B80B50 File Offset: 0x00B7ED50
		internal EntityMaterializer(DataClassMaterializer dataClassMaterializer)
		{
			this.dataClassMaterializer = dataClassMaterializer;
		}

		// Token: 0x1700A7F1 RID: 42993
		// (get) Token: 0x06021280 RID: 135808 RVA: 0x00B80B5F File Offset: 0x00B7ED5F
		protected virtual int MaxObjectCount
		{
			get
			{
				return 5000;
			}
		}

		// Token: 0x06021281 RID: 135809 RVA: 0x00B80B68 File Offset: 0x00B7ED68
		public MetadataObject GetById(uint id)
		{
			MetadataObject byId;
			try
			{
				byId = this.dataClassMaterializer.GetById(id);
			}
			catch (Microsoft.BusinessData.MetadataModel.MetadataObjectNotFoundException)
			{
				throw new Microsoft.BusinessData.MetadataModel.MetadataObjectNotFoundException(this.InterfaceType, "Id=" + id, ExceptionHelper.Instance);
			}
			return byId;
		}

		// Token: 0x1700A7F2 RID: 42994
		// (get) Token: 0x06021282 RID: 135810 RVA: 0x00B80BB8 File Offset: 0x00B7EDB8
		public uint RelationshipCacheInvalidationStamp
		{
			get
			{
				return this.dataClassMaterializer.RelationshipCacheInvalidationStamp;
			}
		}

		// Token: 0x1700A7F3 RID: 42995
		// (get) Token: 0x06021283 RID: 135811 RVA: 0x00B80BC5 File Offset: 0x00B7EDC5
		public uint ObjectCacheInvalidationStamp
		{
			get
			{
				return this.dataClassMaterializer.ObjectCacheInvalidationStamp;
			}
		}

		// Token: 0x06021284 RID: 135812 RVA: 0x00B80BD2 File Offset: 0x00B7EDD2
		public virtual void InvalidateCache()
		{
			this.dataClassMaterializer.InvalidateCache();
		}

		// Token: 0x06021285 RID: 135813 RVA: 0x00B80BDF File Offset: 0x00B7EDDF
		public virtual void InvalidateCachedObjects()
		{
			this.dataClassMaterializer.InvalidateCachedObjects();
		}

		// Token: 0x06021286 RID: 135814 RVA: 0x00B80BEC File Offset: 0x00B7EDEC
		public virtual void InvalidateCachedRelationships()
		{
			this.dataClassMaterializer.InvalidateCachedRelationships();
		}

		// Token: 0x06021287 RID: 135815 RVA: 0x00B80BFC File Offset: 0x00B7EDFC
		public uint[] GetEntityIdsForSystem(uint lobSystemId)
		{
			EntityStruct[] entitiesForSystem = this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntitiesForSystem(lobSystemId, true, this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			if (entitiesForSystem.Length > 500)
			{
				throw new Microsoft.BusinessData.MetadataModel.ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityMaterializer_cs0"), new object[]
				{
					500,
					this.InterfaceType.Name
				}), this.InterfaceType, 500, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998889U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Entity records for LobSystem with Id '{1}'", new object[] { entitiesForSystem.Length, lobSystemId });
			uint[] array = new uint[entitiesForSystem.Length];
			int num = 0;
			foreach (EntityStruct entityStruct in entitiesForSystem)
			{
				array[num++] = entityStruct.Id;
			}
			return array;
		}

		// Token: 0x06021288 RID: 135816 RVA: 0x00B80D06 File Offset: 0x00B7EF06
		public uint[] GetSourceEntityIdsForAssociation(uint associationId)
		{
			return this.GetEntityIdsForAssociationAndRole(associationId, 0, true);
		}

		// Token: 0x06021289 RID: 135817 RVA: 0x00B80D14 File Offset: 0x00B7EF14
		public uint GetDestinationEntityIdForAssociation(uint associationId)
		{
			uint[] entityIdsForAssociationAndRole = this.GetEntityIdsForAssociationAndRole(associationId, 1, true);
			if (entityIdsForAssociationAndRole.Length == 0)
			{
				return 0U;
			}
			return entityIdsForAssociationAndRole[0];
		}

		// Token: 0x0602128A RID: 135818 RVA: 0x00B80D38 File Offset: 0x00B7EF38
		private uint[] GetEntityIdsForAssociationAndRole(uint associationId, byte role, bool activeOnly)
		{
			EntityStruct[] entitiesForAssociationAndRole = this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntitiesForAssociationAndRole(associationId, role, activeOnly, this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			if (role == 0 && entitiesForAssociationAndRole.Length > 10)
			{
				throw new Microsoft.BusinessData.MetadataModel.ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityMaterializer_cs1"), new object[]
				{
					10,
					this.InterfaceType.Name
				}), this.InterfaceType, 10, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998890U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Source Entity records for Association with Id '{1}'", new object[] { entitiesForAssociationAndRole.Length, associationId });
			uint[] array = new uint[entitiesForAssociationAndRole.Length];
			this.dataClassMaterializer.ProcessRecordSet(array, entitiesForAssociationAndRole);
			return array;
		}

		// Token: 0x0602128B RID: 135819 RVA: 0x00B80E18 File Offset: 0x00B7F018
		public Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity GetEntityByNameAndNamespace(string @namespace, string name)
		{
			EntityStruct entityStruct = null;
			try
			{
				entityStruct = this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntityWithNameAndNamespace(@namespace, name, this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException ex)
			{
				throw new Microsoft.BusinessData.MetadataModel.MetadataObjectNotFoundException(ex.MetadataObjectType, ex.SearchCriteria, ExceptionHelper.Instance);
			}
			uint[] array = new uint[1];
			this.dataClassMaterializer.ProcessRecordSet(array, new EntityStruct[] { entityStruct });
			if (array[0] == 0U)
			{
				throw new Microsoft.BusinessData.MetadataModel.MetadataObjectNotFoundException(typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectSearchCriterion_ByNameAndNamespace"), new object[] { name, @namespace }), ExceptionHelper.Instance);
			}
			return (Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity)this.GetById(array[0]);
		}

		// Token: 0x0602128C RID: 135820 RVA: 0x00B80EF8 File Offset: 0x00B7F0F8
		public NamespacedEntityDictionaryDictionary GetNamespacedEntityDictionaryDictionary(string wildcardedNamespace, string wildcardedName)
		{
			EntityStruct[] entitiesLikeNameAndNamespace = this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntitiesLikeNameAndNamespace(wildcardedNamespace, wildcardedName, CultureInfo.CurrentUICulture.LCID, true, this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			if (entitiesLikeNameAndNamespace.Length > 500)
			{
				throw new Microsoft.BusinessData.MetadataModel.ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_EntityMaterializer_cs0"), new object[]
				{
					500,
					this.InterfaceType.Name
				}), this.InterfaceType, 500, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998891U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Entity records for criteria Namespace = '{1}', Name= '{2}'", new object[] { entitiesLikeNameAndNamespace.Length, wildcardedNamespace, wildcardedName });
			uint[] array = new uint[entitiesLikeNameAndNamespace.Length];
			this.dataClassMaterializer.ProcessRecordSet(array, entitiesLikeNameAndNamespace);
			return this.GetNamedEntityDictionary(array);
		}

		// Token: 0x0602128D RID: 135821 RVA: 0x00B80FEC File Offset: 0x00B7F1EC
		public NamespacedEntityDictionaryDictionary GetNamedEntityDictionary(uint[] entityIds)
		{
			NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary(entityIds.Length);
			this.dataClassMaterializer.AcquireCacheReadLock();
			try
			{
				foreach (uint num in entityIds)
				{
					Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity entity = (Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity)this.dataClassMaterializer.GetByIdInternal(num);
					INamedEntityDictionary namedEntityDictionary = null;
					namespacedEntityDictionaryDictionary.TryGetValue(entity.Namespace, out namedEntityDictionary);
					if (namedEntityDictionary == null)
					{
						namedEntityDictionary = new NamedEntityDictionary(5);
						namespacedEntityDictionaryDictionary.Set(entity.Namespace, namedEntityDictionary);
					}
					((NamedEntityDictionary)namedEntityDictionary).Set(entity.Name, entity);
				}
			}
			finally
			{
				this.dataClassMaterializer.ReleaseCacheReadLock();
			}
			return namespacedEntityDictionaryDictionary;
		}

		// Token: 0x0602128E RID: 135822 RVA: 0x00B81094 File Offset: 0x00B7F294
		public IEntityReferenceCollection GetSourceReferencesForAssociation(uint associationId)
		{
			string[] array;
			string[] array2;
			this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntityNameAndNamespacesForAssociationAndRole(associationId, 0, out array, out array2, this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			ULS.SendTraceTag(1668312114U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried source Names and Namespaces for Association with Id '{1}', and obtained {0} results.", new object[] { array2.Length, associationId });
			Microsoft.SharePoint.BusinessData.MetadataModel.Collections.EntityReferenceCollection entityReferenceCollection = new Microsoft.SharePoint.BusinessData.MetadataModel.Collections.EntityReferenceCollection(array2.Length);
			for (int i = 0; i < array2.Length; i++)
			{
				entityReferenceCollection.Add(new UnboundEntityReference(array[i], array2[i]));
			}
			return entityReferenceCollection;
		}

		// Token: 0x0602128F RID: 135823 RVA: 0x00B81138 File Offset: 0x00B7F338
		public IEntityReference GetDestinationReferenceForAssociation(uint associationId)
		{
			string[] array;
			string[] array2;
			this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetEntityNameAndNamespacesForAssociationAndRole(associationId, 1, out array, out array2, this.dataClassMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			ULS.SendTraceTag(1668312116U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried destination Names and Namespaces for Association with Id '{1}', and obtained {0} results.", new object[] { array2.Length, associationId });
			return new UnboundEntityReference(array[0], array2[0]);
		}

		// Token: 0x1700A7F4 RID: 42996
		// (get) Token: 0x06021290 RID: 135824 RVA: 0x00B811B7 File Offset: 0x00B7F3B7
		protected virtual Type InterfaceType
		{
			get
			{
				return typeof(IEntity);
			}
		}

		// Token: 0x0401AE56 RID: 110166
		private DataClassMaterializer dataClassMaterializer;
	}
}
