using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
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
internal class AssociationGroup : MetadataObject, IAssociationGroup, IMetadataObject, IMetadataStruct
{
	internal const string EntityFieldName = "entity";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Entity entity;

	private uint entityObjectCacheInvalidationStamp;

	private IList<IAssociation> associationReferences;

	private bool[] associationReverseBits;

	private uint associationRelationshipCacheInvalidationStamp;

	private uint associationObjectCacheInvalidationStamp;

	private HybridDictionary bulkAssociatedIdEnumerators;

	private INamespacedEntityDictionaryDictionary sources;

	private IEntityReferenceCollection sourceReferences;

	public bool IsBound
	{
		get
		{
			EnsureAssociationReferences();
			return ((IReadOnlyCollection<IEntityReference>)(object)SourceReferences).Count == GetSources().EntityCount;
		}
	}

	public IEntityReference DestinationReference => (IEntityReference)(object)entity;

	public IEntityReferenceCollection SourceReferences
	{
		get
		{
			EnsureAssociationReferences();
			return sourceReferences;
		}
	}

	internal AssociationGroup(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal static AssociationGroup GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (AssociationGroup)materializerFactory.CreateAssociationGroupMaterializer().GetById(metadataObjectId);
	}

	internal void EnsureAssociationReferences()
	{
		uint[] array = null;
		IAssociationMaterializer associationMaterializer = base.MaterializerFactory.CreateAssociationMaterializer();
		bool[] reverseBits = null;
		if (associationReferences == null || associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (associationReferences == null || associationRelationshipCacheInvalidationStamp != associationMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = associationMaterializer.GetAssociationIdsForAssociationGroupId((uint)base.Id, out reverseBits);
					associationRelationshipCacheInvalidationStamp = associationMaterializer.RelationshipCacheInvalidationStamp;
					associationReferences = null;
				}
			}
		}
		if (associationReferences == null || associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (associationReferences == null || associationObjectCacheInvalidationStamp != associationMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = associationMaterializer.GetAssociationIdsForAssociationGroupId((uint)base.Id, out reverseBits);
					}
					associationReferences = associationMaterializer.GetAssociationsList(array);
					associationReverseBits = reverseBits;
					associationObjectCacheInvalidationStamp = associationMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		if (sources == null && associationReferences.Count > 0 && associationReverseBits.Length > 0)
		{
			if (associationReverseBits[0])
			{
				IEntityReference destinationReference = associationReferences[0].DestinationReference;
				sourceReferences = (IEntityReferenceCollection)(object)new EntityReferenceCollection { destinationReference };
				IEntity destination = associationReferences[0].GetDestination();
				NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary();
				NamedEntityDictionary namedEntityDictionary = new NamedEntityDictionary();
				namespacedEntityDictionaryDictionary.Set(((IDataClass)destination).Namespace, (INamedEntityDictionary)(object)namedEntityDictionary);
				namedEntityDictionary.Set(((IMetadataStruct)destination).Name, destination);
				sources = (INamespacedEntityDictionaryDictionary)(object)namespacedEntityDictionaryDictionary;
			}
			else
			{
				sourceReferences = associationReferences[0].SourceReferences;
			}
		}
	}

	internal IEntity GetEntity()
	{
		IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
		if (entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
				{
					entity = (Entity)entityMaterializer.GetById(Convert.ToUInt32(entity.Id, CultureInfo.InvariantCulture));
					entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IEntity)(object)entity;
	}

	protected new void Initialize()
	{
		entity = null;
	}

	public IEntity GetDestination()
	{
		return GetEntity();
	}

	public INamespacedEntityDictionaryDictionary GetSources()
	{
		EnsureAssociationReferences();
		return sources;
	}

	public INamedAssociationDictionary GetNavigators()
	{
		return GetAssociations((MethodInstanceType)13, reverse: false);
	}

	public INamedAssociationDictionary GetReverseNavigators()
	{
		return GetAssociations((MethodInstanceType)13, reverse: true);
	}

	public IAssociation GetAssociator()
	{
		return TryGetFirstAssociation((MethodInstanceType)14, reverse: false);
	}

	public IAssociation GetDisassociator()
	{
		return TryGetFirstAssociation((MethodInstanceType)15, reverse: false);
	}

	public INamedAssociationDictionary GetBulkNavigators()
	{
		return GetAssociations((MethodInstanceType)23, reverse: false);
	}

	public INamedAssociationDictionary GetReverseBulkNavigators()
	{
		return GetAssociations((MethodInstanceType)23, reverse: true);
	}

	public IAssociation GetBulkAssociatedIdEnumerator(IEntity source)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (bulkAssociatedIdEnumerators == null)
		{
			CreateBulkAssociatedIdEnumeratorDictionary();
		}
		if (bulkAssociatedIdEnumerators.Contains(((IMetadataStruct)source).Id))
		{
			return (IAssociation)bulkAssociatedIdEnumerators[((IMetadataStruct)source).Id];
		}
		foreach (IEntity source2 in GetSources())
		{
			if (((IMetadataStruct)source2).Id == ((IMetadataStruct)source).Id)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotHaveAssociatedIdEnumerator"), ((IMetadataStruct)source).Name, ((IDataClass)source).Namespace, base.Name, ((IMetadataStruct)GetEntity()).Name, ((IDataClass)GetEntity()).Namespace));
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotBelongToThisGroup"), ((IMetadataStruct)source).Name, ((IDataClass)source).Namespace, base.Name, ((IMetadataStruct)GetEntity()).Name, ((IDataClass)GetEntity()).Namespace));
	}

	public IAssociation GetReverseBulkAssociatedIdEnumerator()
	{
		return TryGetFirstAssociation((MethodInstanceType)22, reverse: true);
	}

	public bool IsReverse(IAssociation association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		EnsureAssociationReferences();
		for (int i = 0; i < associationReferences.Count; i++)
		{
			if (((IMetadataStruct)associationReferences[i]).Id == ((IMetadataStruct)association).Id)
			{
				return associationReverseBits[i];
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_AssociationDoesNotBelongToThisGroup"), ((IMetadataStruct)association).Name, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, base.Name, ((IMetadataStruct)GetEntity()).Name, ((IDataClass)GetEntity()).Namespace));
	}

	private INamedAssociationDictionary GetAssociations(MethodInstanceType type, bool reverse)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		EnsureAssociationReferences();
		NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary();
		for (int i = 0; i < associationReferences.Count; i++)
		{
			IAssociation val = associationReferences[i];
			if (((IMethodInstance)val).MethodInstanceType == type && associationReverseBits[i] == reverse)
			{
				namedAssociationDictionary.Set(((IMetadataStruct)val).Name, val);
			}
		}
		return (INamedAssociationDictionary)(object)namedAssociationDictionary;
	}

	private IAssociation TryGetFirstAssociation(MethodInstanceType type, bool reverse)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		EnsureAssociationReferences();
		for (int i = 0; i < associationReferences.Count; i++)
		{
			IAssociation val = associationReferences[i];
			if (((IMethodInstance)val).MethodInstanceType == type && associationReverseBits[i] == reverse)
			{
				return val;
			}
		}
		return null;
	}

	private void CreateBulkAssociatedIdEnumeratorDictionary()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Invalid comparison between Unknown and I4
		bulkAssociatedIdEnumerators = new HybridDictionary();
		INamedAssociationDictionary associations = GetAssociations((MethodInstanceType)22, reverse: false);
		if (sources.EntityCount == 1)
		{
			if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)associations).Count == 1)
			{
				bulkAssociatedIdEnumerators.Add(((IMetadataStruct)((IReadOnlyCollection<KeyValuePair<string, IEntity>>)(object)((IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>)(object)sources)[0].Value)[0].Value).Id, ((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)associations)[0].Value);
			}
			return;
		}
		foreach (IAssociation value in ((IReadOnlyDictionary<string, IAssociation>)(object)associations).Values)
		{
			foreach (IParameter item in (IEnumerable<IParameter>)((IMethodInstance)value).GetMethod().GetParameters())
			{
				if ((int)item.Direction == 2 || (int)item.Direction == 4)
				{
					continue;
				}
				ITypeDescriptor val = item.GetRootTypeDescriptor();
				if (!val.ContainsIdentifier)
				{
					continue;
				}
				using (IEnumerator<ITypeDescriptor> enumerator3 = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(val).GetEnumerator())
				{
					if (enumerator3.MoveNext())
					{
						ITypeDescriptor current3 = enumerator3.Current;
						val = current3;
					}
				}
				bulkAssociatedIdEnumerators.Add(((IMetadataStruct)val.GetIdentifier().GetEntity()).Id, value);
				break;
			}
		}
	}
}
