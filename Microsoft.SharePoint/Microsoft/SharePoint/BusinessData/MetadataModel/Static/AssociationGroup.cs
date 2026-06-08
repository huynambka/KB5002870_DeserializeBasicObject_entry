using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x02003845 RID: 14405
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class AssociationGroup : MetadataObject, IAssociationGroup, IMetadataObject, IMetadataStruct
	{
		// Token: 0x06021358 RID: 136024 RVA: 0x00B85360 File Offset: 0x00B83560
		internal AssociationGroup(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x06021359 RID: 136025 RVA: 0x00B8537C File Offset: 0x00B8357C
		internal static AssociationGroup GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (AssociationGroup)materializerFactory.CreateAssociationGroupMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x0602135A RID: 136026 RVA: 0x00B8539C File Offset: 0x00B8359C
		internal void EnsureAssociationReferences()
		{
			uint[] array = null;
			IAssociationMaterializer associationMaterializer = base.MaterializerFactory.CreateAssociationMaterializer();
			bool[] array2 = null;
			if (this.associationReferences == null || this.associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.associationReferences == null || this.associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
					{
						array = associationMaterializer.GetAssociationIdsForAssociationGroupId((uint)base.Id, out array2);
						this.associationRelationshipCacheInvalidationStamp = associationMaterializer.RelationshipCacheInvalidationStamp;
						this.associationReferences = null;
					}
				}
			}
			if (this.associationReferences == null || this.associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.associationReferences == null || this.associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
					{
						if (array == null)
						{
							array = associationMaterializer.GetAssociationIdsForAssociationGroupId((uint)base.Id, out array2);
						}
						this.associationReferences = associationMaterializer.GetAssociationsList(array);
						this.associationReverseBits = array2;
						this.associationObjectCacheInvalidationStamp = associationMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			if (this.sources == null && this.associationReferences.Count > 0 && this.associationReverseBits.Length > 0)
			{
				if (this.associationReverseBits[0])
				{
					IEntityReference destinationReference = this.associationReferences[0].DestinationReference;
					this.sourceReferences = new EntityReferenceCollection { destinationReference };
					IEntity destination = this.associationReferences[0].GetDestination();
					NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary();
					NamedEntityDictionary namedEntityDictionary = new NamedEntityDictionary();
					namespacedEntityDictionaryDictionary.Set(destination.Namespace, namedEntityDictionary);
					namedEntityDictionary.Set(destination.Name, destination);
					this.sources = namespacedEntityDictionaryDictionary;
					return;
				}
				this.sourceReferences = this.associationReferences[0].SourceReferences;
			}
		}

		// Token: 0x0602135B RID: 136027 RVA: 0x00B85584 File Offset: 0x00B83784
		internal IEntity GetEntity()
		{
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
					{
						this.entity = (Entity)entityMaterializer.GetById(Convert.ToUInt32(this.entity.Id, CultureInfo.InvariantCulture));
						this.entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.entity;
		}

		// Token: 0x0602135C RID: 136028 RVA: 0x00B85624 File Offset: 0x00B83824
		protected new void Initialize()
		{
			this.entity = null;
		}

		// Token: 0x0602135D RID: 136029 RVA: 0x00B8562D File Offset: 0x00B8382D
		public IEntity GetDestination()
		{
			return this.GetEntity();
		}

		// Token: 0x0602135E RID: 136030 RVA: 0x00B85635 File Offset: 0x00B83835
		public INamespacedEntityDictionaryDictionary GetSources()
		{
			this.EnsureAssociationReferences();
			return this.sources;
		}

		// Token: 0x0602135F RID: 136031 RVA: 0x00B85643 File Offset: 0x00B83843
		public INamedAssociationDictionary GetNavigators()
		{
			return this.GetAssociations(MethodInstanceType.AssociationNavigator, false);
		}

		// Token: 0x06021360 RID: 136032 RVA: 0x00B8564E File Offset: 0x00B8384E
		public INamedAssociationDictionary GetReverseNavigators()
		{
			return this.GetAssociations(MethodInstanceType.AssociationNavigator, true);
		}

		// Token: 0x06021361 RID: 136033 RVA: 0x00B85659 File Offset: 0x00B83859
		public IAssociation GetAssociator()
		{
			return this.TryGetFirstAssociation(MethodInstanceType.Associator, false);
		}

		// Token: 0x06021362 RID: 136034 RVA: 0x00B85664 File Offset: 0x00B83864
		public IAssociation GetDisassociator()
		{
			return this.TryGetFirstAssociation(MethodInstanceType.Disassociator, false);
		}

		// Token: 0x06021363 RID: 136035 RVA: 0x00B8566F File Offset: 0x00B8386F
		public INamedAssociationDictionary GetBulkNavigators()
		{
			return this.GetAssociations(MethodInstanceType.BulkAssociationNavigator, false);
		}

		// Token: 0x06021364 RID: 136036 RVA: 0x00B8567A File Offset: 0x00B8387A
		public INamedAssociationDictionary GetReverseBulkNavigators()
		{
			return this.GetAssociations(MethodInstanceType.BulkAssociationNavigator, true);
		}

		// Token: 0x06021365 RID: 136037 RVA: 0x00B85688 File Offset: 0x00B83888
		public IAssociation GetBulkAssociatedIdEnumerator(IEntity source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (this.bulkAssociatedIdEnumerators == null)
			{
				this.CreateBulkAssociatedIdEnumeratorDictionary();
			}
			if (this.bulkAssociatedIdEnumerators.Contains(source.Id))
			{
				return (IAssociation)this.bulkAssociatedIdEnumerators[source.Id];
			}
			foreach (IEntity entity in this.GetSources())
			{
				if (entity.Id == source.Id)
				{
					throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotHaveAssociatedIdEnumerator"), new object[]
					{
						source.Name,
						source.Namespace,
						base.Name,
						this.GetEntity().Name,
						this.GetEntity().Namespace
					}));
				}
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotBelongToThisGroup"), new object[]
			{
				source.Name,
				source.Namespace,
				base.Name,
				this.GetEntity().Name,
				this.GetEntity().Namespace
			}));
		}

		// Token: 0x06021366 RID: 136038 RVA: 0x00B857E8 File Offset: 0x00B839E8
		public IAssociation GetReverseBulkAssociatedIdEnumerator()
		{
			return this.TryGetFirstAssociation(MethodInstanceType.BulkAssociatedIdEnumerator, true);
		}

		// Token: 0x06021367 RID: 136039 RVA: 0x00B857F4 File Offset: 0x00B839F4
		public bool IsReverse(IAssociation association)
		{
			if (association == null)
			{
				throw new ArgumentNullException("association");
			}
			this.EnsureAssociationReferences();
			for (int i = 0; i < this.associationReferences.Count; i++)
			{
				if (this.associationReferences[i].Id == association.Id)
				{
					return this.associationReverseBits[i];
				}
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_AssociationDoesNotBelongToThisGroup"), new object[]
			{
				association.Name,
				association.GetMethod().GetDataClass().Name,
				association.GetMethod().GetDataClass().Namespace,
				base.Name,
				this.GetEntity().Name,
				this.GetEntity().Namespace
			}));
		}

		// Token: 0x1700A81B RID: 43035
		// (get) Token: 0x06021368 RID: 136040 RVA: 0x00B858C7 File Offset: 0x00B83AC7
		public bool IsBound
		{
			get
			{
				this.EnsureAssociationReferences();
				return this.SourceReferences.Count == this.GetSources().EntityCount;
			}
		}

		// Token: 0x1700A81C RID: 43036
		// (get) Token: 0x06021369 RID: 136041 RVA: 0x00B858E7 File Offset: 0x00B83AE7
		public IEntityReference DestinationReference
		{
			get
			{
				return this.entity;
			}
		}

		// Token: 0x1700A81D RID: 43037
		// (get) Token: 0x0602136A RID: 136042 RVA: 0x00B858EF File Offset: 0x00B83AEF
		public IEntityReferenceCollection SourceReferences
		{
			get
			{
				this.EnsureAssociationReferences();
				return this.sourceReferences;
			}
		}

		// Token: 0x0602136B RID: 136043 RVA: 0x00B85900 File Offset: 0x00B83B00
		private INamedAssociationDictionary GetAssociations(MethodInstanceType type, bool reverse)
		{
			this.EnsureAssociationReferences();
			NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary();
			for (int i = 0; i < this.associationReferences.Count; i++)
			{
				IAssociation association = this.associationReferences[i];
				if (association.MethodInstanceType == type && this.associationReverseBits[i] == reverse)
				{
					namedAssociationDictionary.Set(association.Name, association);
				}
			}
			return namedAssociationDictionary;
		}

		// Token: 0x0602136C RID: 136044 RVA: 0x00B85960 File Offset: 0x00B83B60
		private IAssociation TryGetFirstAssociation(MethodInstanceType type, bool reverse)
		{
			this.EnsureAssociationReferences();
			for (int i = 0; i < this.associationReferences.Count; i++)
			{
				IAssociation association = this.associationReferences[i];
				if (association.MethodInstanceType == type && this.associationReverseBits[i] == reverse)
				{
					return association;
				}
			}
			return null;
		}

		// Token: 0x0602136D RID: 136045 RVA: 0x00B859B0 File Offset: 0x00B83BB0
		private void CreateBulkAssociatedIdEnumeratorDictionary()
		{
			this.bulkAssociatedIdEnumerators = new HybridDictionary();
			INamedAssociationDictionary associations = this.GetAssociations(MethodInstanceType.BulkAssociatedIdEnumerator, false);
			if (this.sources.EntityCount == 1)
			{
				if (associations.Count == 1)
				{
					this.bulkAssociatedIdEnumerators.Add(this.sources[0].Value[0].Value.Id, associations[0].Value);
					return;
				}
			}
			else
			{
				foreach (IAssociation association in associations.Values)
				{
					foreach (IParameter parameter in association.GetMethod().GetParameters())
					{
						if (parameter.Direction != DirectionType.Out && parameter.Direction != DirectionType.Return)
						{
							ITypeDescriptor typeDescriptor = parameter.GetRootTypeDescriptor();
							if (typeDescriptor.ContainsIdentifier)
							{
								using (IEnumerator<ITypeDescriptor> enumerator3 = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(typeDescriptor).GetEnumerator())
								{
									if (enumerator3.MoveNext())
									{
										ITypeDescriptor typeDescriptor2 = enumerator3.Current;
										typeDescriptor = typeDescriptor2;
									}
								}
								this.bulkAssociatedIdEnumerators.Add(typeDescriptor.GetIdentifier().GetEntity().Id, association);
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x0401AED1 RID: 110289
		internal const string EntityFieldName = "entity";

		// Token: 0x0401AED2 RID: 110290
		private object syncRoot1 = new object();

		// Token: 0x0401AED3 RID: 110291
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Entity entity;

		// Token: 0x0401AED4 RID: 110292
		private uint entityObjectCacheInvalidationStamp;

		// Token: 0x0401AED5 RID: 110293
		private IList<IAssociation> associationReferences;

		// Token: 0x0401AED6 RID: 110294
		private bool[] associationReverseBits;

		// Token: 0x0401AED7 RID: 110295
		private uint associationRelationshipCacheInvalidationStamp;

		// Token: 0x0401AED8 RID: 110296
		private uint associationObjectCacheInvalidationStamp;

		// Token: 0x0401AED9 RID: 110297
		private HybridDictionary bulkAssociatedIdEnumerators;

		// Token: 0x0401AEDA RID: 110298
		private INamespacedEntityDictionaryDictionary sources;

		// Token: 0x0401AEDB RID: 110299
		private IEntityReferenceCollection sourceReferences;
	}
}
