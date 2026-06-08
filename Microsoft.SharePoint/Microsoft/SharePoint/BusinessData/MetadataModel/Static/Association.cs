using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003844 RID: 14404
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class Association : MethodInstance, IAssociation, IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAssociationInternal
	{
		// Token: 0x0602134D RID: 136013 RVA: 0x00B84CE9 File Offset: 0x00B82EE9
		internal Association(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x0602134E RID: 136014 RVA: 0x00B84D04 File Offset: 0x00B82F04
		internal new static Association GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (Association)materializerFactory.CreateAssociationMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x1700A816 RID: 43030
		// (get) Token: 0x0602134F RID: 136015 RVA: 0x00B84D24 File Offset: 0x00B82F24
		public IAssociationGroup AssociationGroup
		{
			get
			{
				if (this.associationGroup == null)
				{
					return null;
				}
				IAssociationGroupMaterializer associationGroupMaterializer = base.MaterializerFactory.CreateAssociationGroupMaterializer();
				if (this.associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
				{
					lock (this.syncRoot1)
					{
						if (this.associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
						{
							this.associationGroup = (AssociationGroup)associationGroupMaterializer.GetById(Convert.ToUInt32(this.associationGroup.Id, CultureInfo.InvariantCulture));
							this.associationGroupObjectCacheInvalidationStamp = associationGroupMaterializer.ObjectCacheInvalidationStamp;
						}
					}
				}
				return this.associationGroup;
			}
		}

		// Token: 0x06021350 RID: 136016 RVA: 0x00B84DD0 File Offset: 0x00B82FD0
		public IEntity GetDestination()
		{
			this.GetDestinationInternal(true);
			return this.destinationEntity;
		}

		// Token: 0x06021351 RID: 136017 RVA: 0x00B84DE0 File Offset: 0x00B82FE0
		private uint GetDestinationInternal(bool throwIfNotFound)
		{
			uint num = ((this.destinationEntity == null) ? 0U : ((uint)this.destinationEntity.Id));
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (this.destinationEntity == null || this.destinationEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.destinationEntity == null || this.destinationEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
					{
						num = entityMaterializer.GetDestinationEntityIdForAssociation((uint)base.Id);
						this.destinationEntityRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
						this.destinationEntity = null;
					}
				}
			}
			if (this.destinationEntity == null || this.destinationEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.destinationEntity == null || this.destinationEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
					{
						if (num == 0U)
						{
							num = entityMaterializer.GetDestinationEntityIdForAssociation((uint)base.Id);
						}
						if (num != 0U || throwIfNotFound)
						{
							this.destinationEntity = (Entity)entityMaterializer.GetById(num);
						}
						this.destinationEntityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return num;
		}

		// Token: 0x06021352 RID: 136018 RVA: 0x00B84F1C File Offset: 0x00B8311C
		public INamespacedEntityDictionaryDictionary GetSources()
		{
			uint[] array = null;
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (this.sourceEntities == null || this.sourceEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.sourceEntities == null || this.sourceEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = entityMaterializer.GetSourceEntityIdsForAssociation((uint)base.Id);
						this.sourceEntityRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
						this.sourceEntities = null;
					}
				}
			}
			if (this.sourceEntities == null || this.sourceEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.sourceEntities == null || this.sourceEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = entityMaterializer.GetSourceEntityIdsForAssociation((uint)base.Id);
						}
						this.sourceEntities = entityMaterializer.GetNamedEntityDictionary(array);
						this.sourceEntityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.sourceEntities;
		}

		// Token: 0x1700A817 RID: 43031
		// (get) Token: 0x06021353 RID: 136019 RVA: 0x00B8503C File Offset: 0x00B8323C
		public bool IsBound
		{
			get
			{
				return this.GetDestinationInternal(false) != 0U && this.SourceReferences.Count == this.GetSources().EntityCount;
			}
		}

		// Token: 0x06021354 RID: 136020 RVA: 0x00B85061 File Offset: 0x00B83261
		protected new void Initialize()
		{
			this.destinationEntity = null;
			this.destinationEntityRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.destinationEntityObjectCacheInvalidationStamp = uint.MaxValue;
			this.sourceEntities = null;
			this.sourceEntityRelationshipCacheInvalidationStamp = uint.MaxValue;
			this.sourceEntityObjectCacheInvalidationStamp = uint.MaxValue;
		}

		// Token: 0x1700A818 RID: 43032
		// (get) Token: 0x06021355 RID: 136021 RVA: 0x00B85090 File Offset: 0x00B83290
		AssociationTypeEnum IAssociationInternal.AssociationType
		{
			get
			{
				if (this.associationType == null)
				{
					if (base.MethodInstanceType == MethodInstanceType.AssociationNavigator)
					{
						if (base.GetReturnTypeDescriptor().IsCollection)
						{
							this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ToMany);
						}
						else
						{
							bool? flag = null;
							foreach (IParameter parameter in base.GetMethod().GetParameters())
							{
								if (parameter.Direction != DirectionType.Out && parameter.Direction != DirectionType.Return)
								{
									ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(parameter.GetRootTypeDescriptor());
									if (typeDescriptorsWithIdentifiers.Count != 0)
									{
										ITypeDescriptor typeDescriptor = typeDescriptorsWithIdentifiers[0];
										flag = new bool?(!typeDescriptor.IsAssociationSet);
										break;
									}
								}
							}
							if (flag.Value)
							{
								this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ToOneByDestination);
							}
							else
							{
								this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ToOneBySource);
							}
						}
					}
					else if (base.MethodInstanceType == MethodInstanceType.BulkAssociationNavigator)
					{
						if (this.AssociationGroup == null)
						{
							throw new MetadataObjectNotFoundException("Bulk navigator has to be in an association Group!");
						}
						INamedAssociationDictionary namedAssociationDictionary;
						if (this.AssociationGroup.IsReverse(this))
						{
							namedAssociationDictionary = this.AssociationGroup.GetReverseNavigators();
						}
						else
						{
							namedAssociationDictionary = this.AssociationGroup.GetNavigators();
						}
						if (namedAssociationDictionary.Count == 0)
						{
							throw new MetadataObjectNotFoundException("Bulknavigator must always exist with a navigator");
						}
						IAssociationInternal associationInternal = namedAssociationDictionary[0].Value as IAssociationInternal;
						this.associationType = new AssociationTypeEnum?(associationInternal.AssociationType);
					}
					else
					{
						this.associationType = new AssociationTypeEnum?(AssociationTypeEnum.ViewLess);
					}
				}
				return this.associationType.Value;
			}
		}

		// Token: 0x1700A819 RID: 43033
		// (get) Token: 0x06021356 RID: 136022 RVA: 0x00B85230 File Offset: 0x00B83430
		public IEntityReference DestinationReference
		{
			get
			{
				IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
				if (this.destinationReference == null || this.destinationReferenceRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
				{
					lock (this.syncRoot1)
					{
						if (this.destinationReference == null || this.destinationReferenceRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
						{
							this.destinationReference = entityMaterializer.GetDestinationReferenceForAssociation((uint)base.Id);
							this.destinationReferenceRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
						}
					}
				}
				return this.destinationReference;
			}
		}

		// Token: 0x1700A81A RID: 43034
		// (get) Token: 0x06021357 RID: 136023 RVA: 0x00B852C8 File Offset: 0x00B834C8
		public IEntityReferenceCollection SourceReferences
		{
			get
			{
				IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
				if (this.sourceReferences == null || this.sourceReferencesRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
				{
					lock (this.syncRoot1)
					{
						if (this.sourceReferences == null || this.sourceReferencesRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
						{
							this.sourceReferences = entityMaterializer.GetSourceReferencesForAssociation((uint)base.Id);
							this.sourceReferencesRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
						}
					}
				}
				return this.sourceReferences;
			}
		}

		// Token: 0x0401AEC2 RID: 110274
		internal const string AssociationGroupFieldName = "associationGroup";

		// Token: 0x0401AEC3 RID: 110275
		private object syncRoot1 = new object();

		// Token: 0x0401AEC4 RID: 110276
		private NamespacedEntityDictionaryDictionary sourceEntities;

		// Token: 0x0401AEC5 RID: 110277
		private uint sourceEntityRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEC6 RID: 110278
		private uint sourceEntityObjectCacheInvalidationStamp;

		// Token: 0x0401AEC7 RID: 110279
		private Entity destinationEntity;

		// Token: 0x0401AEC8 RID: 110280
		private uint destinationEntityRelationshipCacheInvalidationStamp;

		// Token: 0x0401AEC9 RID: 110281
		private uint destinationEntityObjectCacheInvalidationStamp;

		// Token: 0x0401AECA RID: 110282
		private AssociationTypeEnum? associationType;

		// Token: 0x0401AECB RID: 110283
		private IEntityReference destinationReference;

		// Token: 0x0401AECC RID: 110284
		private IEntityReferenceCollection sourceReferences;

		// Token: 0x0401AECD RID: 110285
		private uint sourceReferencesRelationshipCacheInvalidationStamp;

		// Token: 0x0401AECE RID: 110286
		private uint destinationReferenceRelationshipCacheInvalidationStamp;

		// Token: 0x0401AECF RID: 110287
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private AssociationGroup associationGroup;

		// Token: 0x0401AED0 RID: 110288
		private uint associationGroupObjectCacheInvalidationStamp;
	}
}
