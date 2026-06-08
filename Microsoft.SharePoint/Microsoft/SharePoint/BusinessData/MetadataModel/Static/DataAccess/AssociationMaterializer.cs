using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200381A RID: 14362
	internal class AssociationMaterializer : IAssociationMaterializer, IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x0602124F RID: 135759 RVA: 0x00B7FFE1 File Offset: 0x00B7E1E1
		internal AssociationMaterializer(MethodInstanceMaterializer methodInstanceMaterializer)
		{
			this.methodInstanceMaterializer = methodInstanceMaterializer;
		}

		// Token: 0x06021250 RID: 135760 RVA: 0x00B7FFF0 File Offset: 0x00B7E1F0
		public MetadataObject GetById(uint id)
		{
			MetadataObject byId;
			try
			{
				byId = this.methodInstanceMaterializer.GetById(id);
			}
			catch (MetadataObjectNotFoundException)
			{
				throw new MetadataObjectNotFoundException(this.InterfaceType, "Id=" + id, ExceptionHelper.Instance);
			}
			return byId;
		}

		// Token: 0x1700A7E9 RID: 42985
		// (get) Token: 0x06021251 RID: 135761 RVA: 0x00B80040 File Offset: 0x00B7E240
		protected virtual int MaxObjectCount
		{
			get
			{
				return 30000;
			}
		}

		// Token: 0x1700A7EA RID: 42986
		// (get) Token: 0x06021252 RID: 135762 RVA: 0x00B80047 File Offset: 0x00B7E247
		public uint RelationshipCacheInvalidationStamp
		{
			get
			{
				return this.methodInstanceMaterializer.RelationshipCacheInvalidationStamp;
			}
		}

		// Token: 0x1700A7EB RID: 42987
		// (get) Token: 0x06021253 RID: 135763 RVA: 0x00B80054 File Offset: 0x00B7E254
		public uint ObjectCacheInvalidationStamp
		{
			get
			{
				return this.methodInstanceMaterializer.ObjectCacheInvalidationStamp;
			}
		}

		// Token: 0x06021254 RID: 135764 RVA: 0x00B80061 File Offset: 0x00B7E261
		public virtual void InvalidateCache()
		{
			this.methodInstanceMaterializer.InvalidateCache();
		}

		// Token: 0x06021255 RID: 135765 RVA: 0x00B8006E File Offset: 0x00B7E26E
		public virtual void InvalidateCachedObjects()
		{
			this.methodInstanceMaterializer.InvalidateCachedObjects();
		}

		// Token: 0x06021256 RID: 135766 RVA: 0x00B8007B File Offset: 0x00B7E27B
		public virtual void InvalidateCachedRelationships()
		{
			this.methodInstanceMaterializer.InvalidateCachedRelationships();
		}

		// Token: 0x06021257 RID: 135767 RVA: 0x00B80088 File Offset: 0x00B7E288
		public uint[] GetAssociationIdsForDestinationEntityId(uint entityId)
		{
			return this.GetAssociationIdsForEntityInRole(entityId, 1);
		}

		// Token: 0x06021258 RID: 135768 RVA: 0x00B80092 File Offset: 0x00B7E292
		public uint[] GetAssociationIdsForSourceEntityId(uint entityId)
		{
			return this.GetAssociationIdsForEntityInRole(entityId, 0);
		}

		// Token: 0x06021259 RID: 135769 RVA: 0x00B8009C File Offset: 0x00B7E29C
		private uint[] GetAssociationIdsForEntityInRole(uint entityId, byte role)
		{
			AssociationStruct[] associationsForEntityAndRole = this.methodInstanceMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAssociationsForEntityAndRole(entityId, role, true, this.methodInstanceMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			if (associationsForEntityAndRole.Length > 30000)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AssociationMaterializer_cs0"), new object[]
				{
					30000,
					this.InterfaceType.Name
				}), this.InterfaceType, 30000, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998884U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Association records for {1} Entity with Id '{2}'", new object[] { role, associationsForEntityAndRole.Length, entityId });
			uint[] array = new uint[associationsForEntityAndRole.Length];
			this.methodInstanceMaterializer.ProcessRecordSet(array, associationsForEntityAndRole);
			this.ValidateAssociations(array);
			return array;
		}

		// Token: 0x0602125A RID: 135770 RVA: 0x00B80194 File Offset: 0x00B7E394
		public uint[] GetAssociationIdsForAssociationGroupId(uint associationGroupId, out bool[] reverseBits)
		{
			AssociationReferenceStruct[] associationReferencesForAssociationGroup = this.methodInstanceMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAssociationReferencesForAssociationGroup(associationGroupId, this.methodInstanceMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			if (associationReferencesForAssociationGroup.Length > 20)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AssociationGroupMaterializer_cs0"), new object[]
				{
					20,
					this.InterfaceType.Name
				}), this.InterfaceType, 20, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(1647866230U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} AssociationReference records for AssociationGroup with Id '{1}'", new object[] { associationReferencesForAssociationGroup.Length, associationGroupId });
			IDictionary<uint, bool> dictionary = new Dictionary<uint, bool>(associationReferencesForAssociationGroup.Length);
			for (int i = 0; i < associationReferencesForAssociationGroup.Length; i++)
			{
				if (associationReferencesForAssociationGroup[i].AssociationId != 0U)
				{
					dictionary.Add(associationReferencesForAssociationGroup[i].AssociationId, associationReferencesForAssociationGroup[i].IsReverse);
				}
			}
			uint[] array = new uint[dictionary.Count];
			reverseBits = new bool[dictionary.Count];
			dictionary.Keys.CopyTo(array, 0);
			dictionary.Values.CopyTo(reverseBits, 0);
			return array;
		}

		// Token: 0x0602125B RID: 135771 RVA: 0x00B802CC File Offset: 0x00B7E4CC
		public uint[] GetAssociationIdsForDataClassId(uint classId)
		{
			AssociationStruct[] associationsForDataClass = this.methodInstanceMaterializer.MaterializerFactory.MetadataCatalog.ServiceApplicationProxy.GetAssociationsForDataClass(classId, this.methodInstanceMaterializer.MaterializerFactory.MetadataCatalog.PartitionId);
			if (associationsForDataClass.Length > 30000)
			{
				throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AssociationMaterializer_cs0"), new object[]
				{
					30000,
					this.InterfaceType.Name
				}), this.InterfaceType, 30000, ExceptionHelper.Instance);
			}
			ULS.SendTraceTag(962998885U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Queried {0} Association records for Data Class with Id '{1}'", new object[] { associationsForDataClass.Length, classId });
			uint[] array = new uint[associationsForDataClass.Length];
			this.methodInstanceMaterializer.ProcessRecordSet(array, associationsForDataClass);
			this.ValidateAssociations(array);
			return array;
		}

		// Token: 0x0602125C RID: 135772 RVA: 0x00B803B8 File Offset: 0x00B7E5B8
		public NamedAssociationDictionary GetNamedAssociationDictionary(uint[] associationIds)
		{
			NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary(associationIds.Length);
			this.methodInstanceMaterializer.AcquireCacheReadLock();
			try
			{
				foreach (uint num in associationIds)
				{
					IAssociation association = (IAssociation)this.methodInstanceMaterializer.GetByIdInternal(num);
					namedAssociationDictionary.Set(association.Name, association);
				}
			}
			finally
			{
				this.methodInstanceMaterializer.ReleaseCacheReadLock();
			}
			return namedAssociationDictionary;
		}

		// Token: 0x0602125D RID: 135773 RVA: 0x00B80430 File Offset: 0x00B7E630
		public IList<IAssociation> GetAssociationsList(uint[] associationids)
		{
			IList<IAssociation> list = new List<IAssociation>();
			this.methodInstanceMaterializer.AcquireCacheReadLock();
			try
			{
				foreach (uint num in associationids)
				{
					IAssociation association = (IAssociation)this.methodInstanceMaterializer.GetByIdInternal(num);
					list.Add(association);
				}
			}
			finally
			{
				this.methodInstanceMaterializer.ReleaseCacheReadLock();
			}
			return list;
		}

		// Token: 0x0602125E RID: 135774 RVA: 0x00B804A0 File Offset: 0x00B7E6A0
		protected void ValidateAssociations(uint[] associationIds)
		{
			this.methodInstanceMaterializer.AcquireCacheReadLock();
			try
			{
				foreach (uint num in associationIds)
				{
					Association association = (Association)this.methodInstanceMaterializer.GetByIdInternal(num);
					if (association.MethodInstanceType != MethodInstanceType.AssociationNavigator && association.MethodInstanceType != MethodInstanceType.Associator && association.MethodInstanceType != MethodInstanceType.Disassociator && association.MethodInstanceType != MethodInstanceType.BulkAssociatedIdEnumerator && association.MethodInstanceType != MethodInstanceType.BulkAssociationNavigator)
					{
						throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AssociationMaterializer_cs1"), association, "MethodInstanceType", ExceptionHelper.Instance);
					}
				}
			}
			finally
			{
				this.methodInstanceMaterializer.ReleaseCacheReadLock();
			}
		}

		// Token: 0x1700A7EC RID: 42988
		// (get) Token: 0x0602125F RID: 135775 RVA: 0x00B80550 File Offset: 0x00B7E750
		protected virtual Type InterfaceType
		{
			get
			{
				return typeof(IAssociation);
			}
		}

		// Token: 0x0401AE4B RID: 110155
		private MethodInstanceMaterializer methodInstanceMaterializer;
	}
}
