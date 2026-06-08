using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class Association : MethodInstance, IAssociation, IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAssociationInternal, IAssociationReference
{
	private EntityReferenceCollection sources;

	private IEntityReference destination;

	private IAssociationGroup associationGroup;

	private AssociationTypeEnum? associationType;

	private object syncRoot = new object();

	internal IAssociationGroup AssociationGroupInternal => associationGroup;

	public IAssociationGroup AssociationGroup
	{
		get
		{
			if (IsDestinationBound && associationGroup == null)
			{
				foreach (IAssociationGroup value in ((IReadOnlyDictionary<string, IAssociationGroup>)(object)GetDestination().GetAssociationGroups()).Values)
				{
					value.GetDestination();
				}
			}
			if (AreSourcesBound)
			{
				INamespacedEntityDictionaryDictionary val = GetSources();
				if (val.EntityCount == 1)
				{
					foreach (IEntity item in val)
					{
						foreach (IAssociationGroup value2 in ((IReadOnlyDictionary<string, IAssociationGroup>)(object)item.GetAssociationGroups()).Values)
						{
							value2.GetDestination();
						}
					}
				}
			}
			return associationGroup;
		}
		internal set
		{
			associationGroup = value;
		}
	}

	public bool IsBound
	{
		get
		{
			if (IsDestinationBound)
			{
				return AreSourcesBound;
			}
			return false;
		}
	}

	private bool IsDestinationBound
	{
		get
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			if (!(destination is IEntity))
			{
				lock (syncRoot)
				{
					if (destination is UnboundEntityReference unboundEntityReference)
					{
						if (!unboundEntityReference.TryBind(GetMethod().GetDataClass().Catalog, out var entity))
						{
							return false;
						}
						destination = (IEntityReference)entity;
					}
				}
			}
			return true;
		}
	}

	private bool AreSourcesBound
	{
		get
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected O, but got Unknown
			bool result = true;
			int num = 0;
			for (num = 0; num < sources.Count; num++)
			{
				IEntityReference val = sources[num];
				if (val is IEntity)
				{
					continue;
				}
				lock (syncRoot)
				{
					if (val is UnboundEntityReference unboundEntityReference)
					{
						if (!unboundEntityReference.TryBind(GetMethod().GetDataClass().Catalog, out var entity))
						{
							result = false;
							break;
						}
						sources[num] = (IEntityReference)entity;
					}
				}
			}
			return result;
		}
	}

	public IEntityReference DestinationReference => destination;

	public IEntityReferenceCollection SourceReferences => (IEntityReferenceCollection)(object)sources;

	AssociationTypeEnum IAssociationInternal.AssociationType
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Invalid comparison between Unknown and I4
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Invalid comparison between Unknown and I4
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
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
						throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_BulkNavigatorAlone"), new object[3]
						{
							base.Name,
							GetMethod().GetDataClass().Namespace,
							((IMetadataStruct)GetMethod().GetDataClass()).Name
						}));
					}
					INamedAssociationDictionary val2 = ((!AssociationGroup.IsReverse((IAssociation)(object)this)) ? AssociationGroup.GetNavigators() : AssociationGroup.GetReverseNavigators());
					if (((IReadOnlyCollection<KeyValuePair<string, IAssociation>>)(object)val2).Count == 0)
					{
						throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_AssociationGroup_BulkNavigatorAlone"), new object[3]
						{
							base.Name,
							GetMethod().GetDataClass().Namespace,
							((IMetadataStruct)GetMethod().GetDataClass()).Name
						}));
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

	IEntityReference IAssociationReference.Entity => (IEntityReference)GetMethod().GetDataClass();

	string IAssociationReference.Name => base.Name;

	public Association(string name, IDynamicMetadataProvider provider, Method method, MethodInstanceType methodInstanceType, TypeDescriptor returnTypeDescriptor, IEntityReference[] sourceEntities, IEntityReference destinationEntity)
		: base(name, provider, methodInstanceType, method, returnTypeDescriptor, isDefault: false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (sourceEntities == null)
		{
			throw new ArgumentNullException("sourceEntities");
		}
		if (sourceEntities.Length == 0)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Association_NSourceEntities"), "sourceEntities");
		}
		if (destinationEntity == null)
		{
			throw new ArgumentNullException("destinationEntity");
		}
		sources = new EntityReferenceCollection((ICollection<IEntityReference>)sourceEntities);
		destination = destinationEntity;
	}

	public IEntity GetDestination()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		IEntityReference obj = destination;
		IEntity val = (IEntity)(object)((obj is IEntity) ? obj : null);
		if (val != null)
		{
			return val;
		}
		lock (syncRoot)
		{
			if (destination is UnboundEntityReference unboundEntityReference)
			{
				IEntity val2 = unboundEntityReference.Bind(GetMethod().GetDataClass().Catalog);
				destination = (IEntityReference)val2;
				return val2;
			}
		}
		IEntityReference obj2 = destination;
		val = (IEntity)(object)((obj2 is IEntity) ? obj2 : null);
		if (val != null)
		{
			return val;
		}
		throw new InvalidProgramException();
	}

	public INamespacedEntityDictionaryDictionary GetSources()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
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
						val2 = unboundEntityReference.Bind(GetMethod().GetDataClass().Catalog);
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

	internal new static Association ReadXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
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
		return AssociationParser.ReadXml<Association, TypeDescriptor, Entity, IEntityReference, Parameter>(xmlReader, parseContext, packageContents, (string entityName, string entityNamespace) => (IEntityReference)(object)new UnboundEntityReference(entityNamespace, entityName), delegate(string returnParameterName)
		{
			foreach (IParameter item in (IEnumerable<IParameter>)method.GetParameters())
			{
				if (((IMetadataStruct)item).Name.Equals(returnParameterName))
				{
					return (Parameter)(object)item;
				}
			}
			return (Parameter)null;
		}, delegate(string returnTypeDescriptorName, Parameter returnParameter)
		{
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(returnTypeDescriptorName))
			{
				return (TypeDescriptor)(object)returnParameter.GetRootTypeDescriptor();
			}
			if (returnTypeDescriptorName[0] == '\0')
			{
				returnTypeDescriptorName = returnTypeDescriptorName.Substring(1);
				ITypeDescriptorCollection typeDescriptorsRecursive = ((ITypeDescriptorInternal)returnParameter.GetRootTypeDescriptor()).GetTypeDescriptorsRecursive((ITypeDescriptor td) => ((IMetadataStruct)td).Name.Equals(returnTypeDescriptorName));
				if (((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsRecursive).Count != 1)
				{
					throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NotFoundByNameAndLevel"), new object[2] { "?", returnTypeDescriptorName }), ExceptionHelper.Instance);
				}
				return (TypeDescriptor)(object)((IReadOnlyCollection<ITypeDescriptor>)(object)typeDescriptorsRecursive)[0];
			}
			ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(returnParameter.GetRootTypeDescriptor(), returnTypeDescriptorName, null);
			return typeDescriptorByDotNotation as TypeDescriptor;
		}, delegate(string name, string displayName, bool isCached, MethodInstanceType miType, TypeDescriptor returnTypeDescriptor, IEntityReference destination, IEntityReference[] sources)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			Association association = new Association(name, null, method, miType, returnTypeDescriptor, sources, destination);
			association.SetDefaultDisplayName((displayName != null) ? displayName : name);
			BdcEventBroker.Instance.NotifyDynamicMetadataObjectCreation(association.GetType(), association, parseContext, metadataCatalog);
			return association;
		}, delegate(Association association2, IDictionary locNames, IDictionary props, IAccessControlList acl)
		{
			AppendLocalizedDisplayNamesPropertiesAndSecurity(association2, locNames, props, acl, parseContext);
		});
	}

	internal new static Association MergeXml(XmlReader xmlReader, ParseContext parseContext, Method method, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		return AssociationParser.MergeXml(xmlReader, parseContext, packageContents, (string name) => (Association)(object)((IReadOnlyDictionary<string, IMethodInstance>)(object)method.GetMethodInstances())[name], delegate(Association association)
		{
			association.ReadResources(xmlReader, parseContext, packageContents);
		});
	}

	private static void AppendLocalizedDisplayNamesPropertiesAndSecurity(Association association, IDictionary readLocalizedNames, IDictionary readProperties, IAccessControlList acl, ParseContext context)
	{
		if (readLocalizedNames.Count > 0)
		{
			LocalizedNameDictionary localizedNameDictionary = association.GetLocalizedNames() as LocalizedNameDictionary;
			IDictionary<int, string> dictionary = new Dictionary<int, string>();
			foreach (KeyValuePair<int, string> item in localizedNameDictionary)
			{
				dictionary[item.Key] = item.Value;
			}
			foreach (DictionaryEntry readLocalizedName in readLocalizedNames)
			{
				if (dictionary.ContainsKey((int)readLocalizedName.Key))
				{
					context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LocalizedNameCollectionAdmin_Exists"), new object[2] { readLocalizedName.Key, readLocalizedName.Value }));
				}
				localizedNameDictionary.Set((int)readLocalizedName.Key, (string)readLocalizedName.Value);
			}
		}
		if (readProperties.Count > 0)
		{
			NamedPropertyDictionary namedPropertyDictionary = association.GetProperties() as NamedPropertyDictionary;
			IDictionary<string, object> dictionary2 = new Dictionary<string, object>();
			foreach (KeyValuePair<string, object> item2 in namedPropertyDictionary)
			{
				dictionary2[item2.Key] = item2.Value;
			}
			if (namedPropertyDictionary.Count == 0)
			{
				namedPropertyDictionary = new NamedPropertyDictionary(dictionary2.Count);
				foreach (KeyValuePair<string, object> item3 in (IEnumerable<KeyValuePair<string, object>>)association.GetProperties())
				{
					namedPropertyDictionary.Set(item3.Key, item3.Value);
				}
			}
			foreach (DictionaryEntry readProperty in readProperties)
			{
				if (dictionary2.ContainsKey((string)readProperty.Key))
				{
					context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_PropertyCollectionAdmin_Exists"), new object[3]
					{
						readProperty.Key,
						(readProperty.Value != null) ? readProperty.Value.ToString() : "null",
						association.Name
					}));
				}
				namedPropertyDictionary.Set((string)readProperty.Key, readProperty.Value);
			}
			association.SetProperties(namedPropertyDictionary);
		}
		if (acl != null)
		{
			association.SetAccessControlList(acl);
		}
	}
}
