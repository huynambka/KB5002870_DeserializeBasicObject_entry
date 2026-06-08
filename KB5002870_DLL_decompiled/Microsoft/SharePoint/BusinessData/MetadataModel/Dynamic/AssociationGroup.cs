using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Offlining;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class AssociationGroup : MetadataObject, IAssociationGroup, IMetadataObject, IMetadataStruct
{
	private class AssociationReference
	{
		private IAssociation association;

		private string entityName;

		private string entityNamespace;

		private string associationName;

		private bool reverse;

		public IAssociation Association => association;

		public bool Reverse => reverse;

		public AssociationReference(string entityName, string entityNamespace, string associationName, bool reverse)
		{
			this.entityName = entityName;
			this.entityNamespace = entityNamespace;
			this.associationName = associationName;
			this.reverse = reverse;
		}

		public void EnsureBinding(IMetadataCatalog catalog)
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			if (association != null)
			{
				return;
			}
			IEntity val = null;
			INamedEntityDictionary entities = catalog.GetEntities(entityNamespace, entityName.Replace("\\", "\\\\").Replace("*", "\\*"));
			if (((IReadOnlyCollection<KeyValuePair<string, IEntity>>)(object)entities).Count == 1)
			{
				val = ((IReadOnlyCollection<KeyValuePair<string, IEntity>>)(object)entities)[0].Value;
			}
			if (val != null)
			{
				ref IAssociation reference = ref association;
				IMethodInstance obj = ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)val).GetMethodInstances())[associationName];
				reference = (IAssociation)(object)((obj is IAssociation) ? obj : null);
				if (association == null)
				{
					throw new MetadataObjectNotFoundException(typeof(IAssociation), associationName, ExceptionHelper.Instance);
				}
				entityName = null;
				entityNamespace = null;
				associationName = null;
			}
		}
	}

	private IList<AssociationReference> references;

	private IMetadataCatalog catalog;

	private bool bound;

	private HybridDictionary bulkAssociatedIdEnumerators;

	private IEntityReference destination;

	private EntityReferenceCollection sources;

	private object syncRoot = new object();

	public bool IsBound
	{
		get
		{
			foreach (AssociationReference reference in references)
			{
				if (reference.Association != null)
				{
					return true;
				}
			}
			return false;
		}
	}

	public IEntityReference DestinationReference => destination;

	public IEntityReferenceCollection SourceReferences => (IEntityReferenceCollection)(object)sources;

	internal AssociationGroup(string name, IEntity entity, IDynamicMetadataProvider provider, IMetadataCatalog catalog)
		: base(name, provider)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		references = new List<AssociationReference>();
		this.catalog = catalog;
		destination = (IEntityReference)entity;
	}

	public IEntity GetDestination()
	{
		EnsureBindAll();
		IEntityReference obj = destination;
		return (IEntity)(object)((obj is IEntity) ? obj : null);
	}

	public INamespacedEntityDictionaryDictionary GetSources()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		EnsureBindAll();
		NamespacedEntityDictionaryDictionary namespacedEntityDictionaryDictionary = new NamespacedEntityDictionaryDictionary();
		int num = 0;
		for (num = 0; num < sources.Count; num++)
		{
			IEntityReference val = sources[num];
			IEntity val2 = (IEntity)(object)((val is IEntity) ? val : null);
			if (val2 == null)
			{
				lock (syncRoot)
				{
					val = sources[num];
					if (val is UnboundEntityReference unboundEntityReference)
					{
						val2 = unboundEntityReference.Bind(catalog);
						sources[num] = (IEntityReference)val2;
					}
					else
					{
						val2 = (IEntity)(object)((val is IEntity) ? val : null);
					}
				}
			}
			if (val2 == null)
			{
				throw new InvalidProgramException();
			}
			namespacedEntityDictionaryDictionary.AddEntity(val2);
		}
		return (INamespacedEntityDictionaryDictionary)(object)namespacedEntityDictionaryDictionary;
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
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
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
		foreach (IEntityReference source2 in sources)
		{
			if (source2.Name == ((IMetadataStruct)source).Name && source2.Namespace == ((IDataClass)source).Namespace)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotHaveAssociatedIdEnumerator"), ((IMetadataStruct)source).Name, ((IDataClass)source).Namespace, base.Name, destination.Name, destination.Namespace));
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_EntityDoesNotBelongToThisGroup"), ((IMetadataStruct)source).Name, ((IDataClass)source).Namespace, base.Name, destination.Name, destination.Namespace));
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
		EnsureBindAll();
		foreach (AssociationReference reference in references)
		{
			if (((IMetadataStruct)reference.Association).Id == ((IMetadataStruct)association).Id)
			{
				return reference.Reverse;
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_AssociationDoesNotBelongToThisGroup"), ((IMetadataStruct)association).Name, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, base.Name, destination.Name, destination.Namespace));
	}

	internal void AddReference(string entityName, string entityNamespace, string associationName, bool reverse)
	{
		references.Add(new AssociationReference(entityName, entityNamespace, associationName, reverse));
	}

	internal void EnsureBindAll()
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		if (bound)
		{
			return;
		}
		bool flag = true;
		bool hasAssociator = false;
		bool hasDisassociator = false;
		lock (syncRoot)
		{
			foreach (AssociationReference reference in references)
			{
				reference.EnsureBinding(catalog);
				IAssociation association = reference.Association;
				if (association == null)
				{
					flag = false;
					continue;
				}
				Association association2 = association as Association;
				if (association2.AssociationGroupInternal != null)
				{
					AssociationGroup associationGroup = association2.AssociationGroupInternal as AssociationGroup;
					if (associationGroup.Id != base.Id)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_AssociationCanBeInOnlyOneGroup"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, base.Name, destination.Namespace, destination.Name, ((IMetadataStruct)association2.AssociationGroupInternal).Name, associationGroup.destination.Namespace, associationGroup.destination.Name));
					}
				}
				association2.AssociationGroup = (IAssociationGroup)(object)this;
				TypeValidations(ref hasAssociator, ref hasDisassociator, reference, association);
				if (sources == null)
				{
					IEntityReference val;
					EntityReferenceCollection entityReferenceCollection;
					if (!reference.Reverse)
					{
						val = association.DestinationReference;
						entityReferenceCollection = new EntityReferenceCollection((IReadOnlyCollection<IEntityReference>)(object)association.SourceReferences);
					}
					else
					{
						IEnumerator<IEntityReference> enumerator2 = ((IEnumerable<IEntityReference>)association.SourceReferences).GetEnumerator();
						enumerator2.MoveNext();
						val = enumerator2.Current;
						if (enumerator2.MoveNext())
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_MultiSourceCannotBeReverse"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, base.Name, val.Namespace, val.Name, association.GetSources().EntityCount));
						}
						IEntityReference destinationReference = association.DestinationReference;
						EntityReferenceCollection entityReferenceCollection2 = new EntityReferenceCollection();
						entityReferenceCollection2.Add(destinationReference);
						entityReferenceCollection = entityReferenceCollection2;
					}
					if (destination.Name != val.Name || destination.Namespace != val.Namespace)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_MustBeOnDestination"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, base.Name, val.Namespace, val.Name, destination.Namespace, destination.Name, association.GetSources().EntityCount));
					}
					sources = entityReferenceCollection;
					continue;
				}
				IEntityReference val2;
				IList<IEntityReference> list2;
				if (reference.Reverse)
				{
					IEnumerator<IEntityReference> enumerator3 = ((IEnumerable<IEntityReference>)association.SourceReferences).GetEnumerator();
					enumerator3.MoveNext();
					val2 = enumerator3.Current;
					if (enumerator3.MoveNext())
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_MultiSourceCannotBeReverse"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, base.Name, destination.Namespace, destination.Name, association.GetSources().EntityCount));
					}
					IEntityReference destinationReference2 = association.DestinationReference;
					List<IEntityReference> list = new List<IEntityReference>();
					list.Add(destinationReference2);
					list2 = list;
				}
				else
				{
					val2 = association.DestinationReference;
					list2 = new List<IEntityReference>((IEnumerable<IEntityReference>)association.SourceReferences);
				}
				if (val2.Name != destination.Name || val2.Namespace != destination.Namespace)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ReferenceDestinationMismatch"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, val2.Namespace, val2.Name, base.Name, destination.Namespace, destination.Name));
				}
				if (list2.Count != sources.Count)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ReferenceSourceMismatch"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, base.Name, destination.Namespace, destination.Name));
				}
				foreach (IEntityReference item in list2)
				{
					if (!sources.Contains(item))
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ReferenceSourceMismatch"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, base.Name, destination.Namespace, destination.Name));
					}
				}
			}
		}
		bound = flag;
		VerifyFKStatus();
	}

	private void VerifyFKStatus()
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		bool? flag = null;
		bool? flag2 = null;
		foreach (AssociationReference reference in references)
		{
			if (reference.Association == null || !reference.Association.IsBound)
			{
				continue;
			}
			bool flag3 = ModelHelper.DoesAssociationDestinationHaveFK(reference.Association);
			if (reference.Reverse)
			{
				if (!flag2.HasValue)
				{
					flag2 = flag3;
				}
				else if (flag2 != flag3)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_FKMismatch"), ((IMetadataStruct)reference.Association).Name, ((IMethodInstance)reference.Association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)reference.Association).GetMethod().GetDataClass()).Name, base.Name, destination.Namespace, destination.Name));
				}
			}
			else if (!flag.HasValue)
			{
				flag = flag3;
			}
			else if (flag != flag3)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_FKMismatch"), ((IMetadataStruct)reference.Association).Name, ((IMethodInstance)reference.Association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)reference.Association).GetMethod().GetDataClass()).Name, base.Name, destination.Namespace, destination.Name));
			}
		}
	}

	private void TypeValidations(ref bool hasAssociator, ref bool hasDisassociator, AssociationReference ar, IAssociation association)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Invalid comparison between Unknown and I4
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Invalid comparison between Unknown and I4
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((IMethodInstance)association).MethodInstanceType == 14)
		{
			if (hasAssociator)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ThereCanBeSingleOfMethodInstanceType"), (object)(MethodInstanceType)14, base.Name, destination.Namespace, destination.Name, ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name));
			}
			hasAssociator = true;
		}
		if ((int)((IMethodInstance)association).MethodInstanceType == 15)
		{
			if (hasDisassociator)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_ThereCanBeSingleOfMethodInstanceType"), (object)(MethodInstanceType)15, base.Name, destination.Namespace, destination.Name, ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name));
			}
			hasDisassociator = true;
		}
		if (ar.Reverse && (int)((IMethodInstance)association).MethodInstanceType != 13 && (int)((IMethodInstance)association).MethodInstanceType != 22 && (int)((IMethodInstance)association).MethodInstanceType != 23)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_StereotypeCannotBeReverse"), ((IMetadataStruct)association).Name, ((IMethodInstance)association).GetMethod().GetDataClass().Namespace, ((IMetadataStruct)((IMethodInstance)association).GetMethod().GetDataClass()).Name, ((IMethodInstance)association).MethodInstanceType, base.Name, destination.Namespace, destination.Name));
		}
	}

	private INamedAssociationDictionary GetAssociations(MethodInstanceType type, bool reverse)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		EnsureBindAll();
		NamedAssociationDictionary namedAssociationDictionary = new NamedAssociationDictionary();
		foreach (AssociationReference reference in references)
		{
			IAssociation association = reference.Association;
			if (association != null && ((IMethodInstance)association).MethodInstanceType == type && reference.Reverse == reverse)
			{
				namedAssociationDictionary.Set(((IMetadataStruct)association).Name, association);
			}
		}
		return (INamedAssociationDictionary)(object)namedAssociationDictionary;
	}

	private IAssociation TryGetFirstAssociation(MethodInstanceType type, bool reverse)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		EnsureBindAll();
		foreach (AssociationReference reference in references)
		{
			IAssociation association = reference.Association;
			if (association != null && ((IMethodInstance)association).MethodInstanceType == type && reference.Reverse == reverse)
			{
				return association;
			}
		}
		return null;
	}

	private void CreateBulkAssociatedIdEnumeratorDictionary()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Invalid comparison between Unknown and I4
		bulkAssociatedIdEnumerators = new HybridDictionary();
		INamedAssociationDictionary associations = GetAssociations((MethodInstanceType)22, reverse: false);
		if (sources.Count == 1)
		{
			if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)associations).Count != 1)
			{
				return;
			}
			IEntityReference val = sources[0];
			IEntity entity = (IEntity)(object)((val is IEntity) ? val : null);
			if (entity == null)
			{
				UnboundEntityReference unboundEntityReference = val as UnboundEntityReference;
				if (unboundEntityReference.TryBind(catalog, out entity))
				{
					sources[0] = (IEntityReference)entity;
				}
			}
			if (entity != null)
			{
				bulkAssociatedIdEnumerators.Add(((IMetadataStruct)entity).Id, ((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)associations)[0].Value);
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
				ITypeDescriptor val2 = item.GetRootTypeDescriptor();
				if (!val2.ContainsIdentifier)
				{
					continue;
				}
				using (IEnumerator<ITypeDescriptor> enumerator3 = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(val2).GetEnumerator())
				{
					if (enumerator3.MoveNext())
					{
						ITypeDescriptor current3 = enumerator3.Current;
						val2 = current3;
					}
				}
				bulkAssociatedIdEnumerators.Add(((IMetadataStruct)val2.GetIdentifier().GetEntity()).Id, value);
				break;
			}
		}
	}

	internal static AssociationGroup ReadXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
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
		return AssociationGroupParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
		{
			AssociationGroup associationGroup = new AssociationGroup(name, (IEntity)(object)entity, null, metadataCatalog);
			associationGroup.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return associationGroup;
		}, delegate(AssociationGroup groupToAdd, string entityName, string entityNamespace, string associationName, bool reverse)
		{
			groupToAdd.AddReference(entityName, entityNamespace, associationName, reverse);
			return groupToAdd;
		}, delegate(out string entityName, out string entityNamespace)
		{
			entityName = entity.Name;
			entityNamespace = entity.Namespace;
		}, delegate(AssociationGroup associationGroup)
		{
			associationGroup.ReadResources(xmlReader, parseContext, packageContents);
		});
	}

	internal static AssociationGroup MergeXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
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
		return AssociationGroupParser.MergeXml(xmlReader, parseContext, (string name) => ((IReadOnlyDictionary<string, IAssociationGroup>)(object)entity.GetAssociationGroups())[name] as AssociationGroup, delegate(AssociationGroup associationGroup)
		{
			associationGroup.ReadResources(xmlReader, parseContext, packageContents);
		}, packageContents);
	}
}
