using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class Association : MethodInstance, IAssociation, IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAssociationInternal
{
	internal const string AssociationGroupFieldName = "associationGroup";

	private object syncRoot1 = new object();

	private NamespacedEntityDictionaryDictionary sourceEntities;

	private uint sourceEntityRelationshipCacheInvalidationStamp;

	private uint sourceEntityObjectCacheInvalidationStamp;

	private Entity destinationEntity;

	private uint destinationEntityRelationshipCacheInvalidationStamp;

	private uint destinationEntityObjectCacheInvalidationStamp;

	private AssociationTypeEnum? associationType;

	private IEntityReference destinationReference;

	private IEntityReferenceCollection sourceReferences;

	private uint sourceReferencesRelationshipCacheInvalidationStamp;

	private uint destinationReferenceRelationshipCacheInvalidationStamp;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private AssociationGroup associationGroup;

	private uint associationGroupObjectCacheInvalidationStamp;

	public IAssociationGroup AssociationGroup
	{
		get
		{
			if (associationGroup == null)
			{
				return null;
			}
			IAssociationGroupMaterializer associationGroupMaterializer = base.MaterializerFactory.CreateAssociationGroupMaterializer();
			if (associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (syncRoot1)
				{
					if (associationGroupObjectCacheInvalidationStamp != associationGroupMaterializer.ObjectCacheInvalidationStamp)
					{
						associationGroup = (AssociationGroup)associationGroupMaterializer.GetById(Convert.ToUInt32(associationGroup.Id, CultureInfo.InvariantCulture));
						associationGroupObjectCacheInvalidationStamp = associationGroupMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return (IAssociationGroup)(object)associationGroup;
		}
	}

	public bool IsBound
	{
		get
		{
			if (GetDestinationInternal(throwIfNotFound: false) != 0)
			{
				return ((IReadOnlyCollection<IEntityReference>)(object)SourceReferences).Count == GetSources().EntityCount;
			}
			return false;
		}
	}

	AssociationTypeEnum IAssociationInternal.AssociationType
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Invalid comparison between Unknown and I4
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Invalid comparison between Unknown and I4
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Invalid comparison between Unknown and I4
			if (!associationType.HasValue)
			{
				if ((int)base.MethodInstanceType == 13)
				{
					if (GetReturnTypeDescriptor().IsCollection)
					{
						associationType = AssociationTypeEnum.ToMany;
					}
					else
					{
						bool? flag = null;
						foreach (IParameter item in (IEnumerable<IParameter>)GetMethod().GetParameters())
						{
							if ((int)item.Direction != 2 && (int)item.Direction != 4)
							{
								ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item.GetRootTypeDescriptor());
								if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers).Count != 0)
								{
									ITypeDescriptor val = ((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsWithIdentifiers)[0];
									flag = !val.IsAssociationSet;
									break;
								}
							}
						}
						if (flag.Value)
						{
							associationType = AssociationTypeEnum.ToOneByDestination;
						}
						else
						{
							associationType = AssociationTypeEnum.ToOneBySource;
						}
					}
				}
				else if ((int)base.MethodInstanceType == 23)
				{
					if (AssociationGroup == null)
					{
						throw new MetadataObjectNotFoundException("Bulk navigator has to be in an association Group!");
					}
					INamedAssociationDictionary val2 = ((!AssociationGroup.IsReverse((IAssociation)(object)this)) ? AssociationGroup.GetNavigators() : AssociationGroup.GetReverseNavigators());
					if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)val2).Count == 0)
					{
						throw new MetadataObjectNotFoundException("Bulknavigator must always exist with a navigator");
					}
					IAssociationInternal associationInternal = ((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)val2)[0].Value as IAssociationInternal;
					associationType = associationInternal.AssociationType;
				}
				else
				{
					associationType = AssociationTypeEnum.ViewLess;
				}
			}
			return associationType.Value;
		}
	}

	public IEntityReference DestinationReference
	{
		get
		{
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (destinationReference == null || destinationReferenceRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (syncRoot1)
				{
					if (destinationReference == null || destinationReferenceRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
					{
						destinationReference = entityMaterializer.GetDestinationReferenceForAssociation((uint)base.Id);
						destinationReferenceRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			return destinationReference;
		}
	}

	public IEntityReferenceCollection SourceReferences
	{
		get
		{
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (sourceReferences == null || sourceReferencesRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
			{
				lock (syncRoot1)
				{
					if (sourceReferences == null || sourceReferencesRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
					{
						sourceReferences = entityMaterializer.GetSourceReferencesForAssociation((uint)base.Id);
						sourceReferencesRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
					}
				}
			}
			return sourceReferences;
		}
	}

	internal Association(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal new static Association GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (Association)materializerFactory.CreateAssociationMaterializer().GetById(metadataObjectId);
	}

	public IEntity GetDestination()
	{
		GetDestinationInternal(throwIfNotFound: true);
		return (IEntity)(object)destinationEntity;
	}

	private uint GetDestinationInternal(bool throwIfNotFound)
	{
		uint num = (uint)((destinationEntity != null) ? destinationEntity.Id : 0u);
		IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
		if (destinationEntity == null || destinationEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (destinationEntity == null || destinationEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
				{
					num = entityMaterializer.GetDestinationEntityIdForAssociation((uint)base.Id);
					destinationEntityRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
					destinationEntity = null;
				}
			}
		}
		if (destinationEntity == null || destinationEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (destinationEntity == null || destinationEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
				{
					if (num == 0)
					{
						num = entityMaterializer.GetDestinationEntityIdForAssociation((uint)base.Id);
					}
					if (num != 0 || throwIfNotFound)
					{
						destinationEntity = (Entity)entityMaterializer.GetById(num);
					}
					destinationEntityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return num;
	}

	public INamespacedEntityDictionaryDictionary GetSources()
	{
		uint[] array = null;
		IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
		if (sourceEntities == null || sourceEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (sourceEntities == null || sourceEntityRelationshipCacheInvalidationStamp != entityMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = entityMaterializer.GetSourceEntityIdsForAssociation((uint)base.Id);
					sourceEntityRelationshipCacheInvalidationStamp = entityMaterializer.RelationshipCacheInvalidationStamp;
					sourceEntities = null;
				}
			}
		}
		if (sourceEntities == null || sourceEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (sourceEntities == null || sourceEntityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = entityMaterializer.GetSourceEntityIdsForAssociation((uint)base.Id);
					}
					sourceEntities = entityMaterializer.GetNamedEntityDictionary(array);
					sourceEntityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (INamespacedEntityDictionaryDictionary)(object)sourceEntities;
	}

	protected new void Initialize()
	{
		destinationEntity = null;
		destinationEntityRelationshipCacheInvalidationStamp = uint.MaxValue;
		destinationEntityObjectCacheInvalidationStamp = uint.MaxValue;
		sourceEntities = null;
		sourceEntityRelationshipCacheInvalidationStamp = uint.MaxValue;
		sourceEntityObjectCacheInvalidationStamp = uint.MaxValue;
	}
}
