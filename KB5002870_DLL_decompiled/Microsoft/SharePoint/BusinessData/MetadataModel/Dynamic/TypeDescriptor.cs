using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class TypeDescriptor : MetadataObject, ITypeDescriptor, IMetadataObject, IMetadataStruct, ITypeDescriptorInternal, IParseContextTypeDescriptor, IParseContextMetadataObject
{
	private string typeName;

	private string lobName;

	private short flags;

	private Parameter parameter;

	private TypeDescriptor parent;

	private FilterDescriptor filterDescriptor;

	private IIdentifierReference identifierUnion;

	private IAssociationReference associationUnion;

	private TypeDescriptorCollection childTypeDescriptors;

	private IDictionary<long, object> defaultValuesByMethodInstanceId;

	private MemberInfo memberInfo;

	private Type resolvedType;

	private InterpretedRule[] rules;

	private object syncRoot = new object();

	public string TypeName => typeName;

	public string InterpretedTypeName => typeName;

	public string LobName => lobName;

	public bool IsReadOnly => (short)(Flags & 0x10) == 16;

	public bool ContainsReadOnly => (short)(flags & 0x1000) == 4096;

	public TypeDescriptorFlags Flags => (TypeDescriptorFlags)flags;

	public bool IsCollection => (short)(flags & 8) == 8;

	public bool IsSortInput => (short)(flags & 0x40) == 64;

	public bool ContainsIdentifier => (short)(flags & 0x4000) == 16384;

	public bool ContainsFilterDescriptor => (short)(flags & 0x2000) == 8192;

	public bool IsIdentifierSet
	{
		get
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			if (identifierUnion != null)
			{
				if (associationUnion != null && !IsAssociationSet)
				{
					return false;
				}
				if (identifierUnion is IIdentifier)
				{
					return true;
				}
				lock (syncRoot)
				{
					if (identifierUnion is UnboundIdentifierReference unboundIdentifierReference)
					{
						if (unboundIdentifierReference.TryBind(GetParameter().GetMethod().GetDataClass().Catalog, out var identifier))
						{
							CheckIdentifierType(identifier);
							identifierUnion = (IIdentifierReference)identifier;
							return true;
						}
						return false;
					}
				}
				return identifierUnion is IIdentifier;
			}
			return false;
		}
	}

	public bool IsFilterDescriptorSet => filterDescriptor != null;

	public bool IsAssociationSet
	{
		get
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			if (associationUnion != null)
			{
				if (associationUnion is IAssociation)
				{
					return true;
				}
				lock (syncRoot)
				{
					if (associationUnion is UnboundAssociationReference unboundAssociationReference)
					{
						if (unboundAssociationReference.TryBind(GetParameter().GetMethod().GetDataClass().Catalog, out var association))
						{
							associationUnion = (IAssociationReference)association;
							return true;
						}
						return false;
					}
				}
				return associationUnion is IAssociation;
			}
			return false;
		}
	}

	MemberInfo ITypeDescriptorInternal.ReflectionMemberInfo
	{
		get
		{
			return memberInfo;
		}
		set
		{
			memberInfo = value;
		}
	}

	Type ITypeDescriptorInternal.ResolvedType
	{
		get
		{
			return resolvedType;
		}
		set
		{
			resolvedType = value;
		}
	}

	InterpretedRule[] ITypeDescriptorInternal.Rules
	{
		get
		{
			return rules;
		}
		set
		{
			rules = value;
		}
	}

	bool ITypeDescriptorInternal.DoesChildrenContainRules => (short)(flags & 0x800) == 2048;

	internal TypeDescriptor(string name, IDynamicMetadataProvider provider, string typeName, string lobName, TypeDescriptorFlags flags, Parameter parameter, TypeDescriptor parent, FilterDescriptor filterDescriptor, IIdentifierReference unboundIdentifierReference, IAssociationReference associationUnion)
		: base(name, provider)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected I4, but got Unknown
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadTypeName"), "typeName");
		}
		if ((flags & 0xFC00) > 0)
		{
			throw new ArgumentOutOfRangeException("flags");
		}
		if (associationUnion != null && !(associationUnion is IAssociation) && !(associationUnion is UnboundAssociationReference))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadAssociationUnion")), "associationUnion");
		}
		this.typeName = string.Intern(typeName);
		if (lobName != null)
		{
			this.lobName = string.Intern(lobName);
		}
		else
		{
			this.lobName = string.Intern(name);
		}
		this.flags = (short)(int)flags;
		this.parameter = parameter;
		this.parent = parent;
		this.filterDescriptor = filterDescriptor;
		identifierUnion = unboundIdentifierReference;
		this.associationUnion = associationUnion;
		Initialize((IParameter)(object)parameter);
	}

	public IParameter GetParameter()
	{
		return (IParameter)(object)parameter;
	}

	public ITypeDescriptorCollection GetChildTypeDescriptors()
	{
		if (childTypeDescriptors == null)
		{
			if (base.DynamicMetadataProvider != null)
			{
				childTypeDescriptors = base.DynamicMetadataProvider.GetChildTypeDescriptors(this);
			}
			else
			{
				childTypeDescriptors = new TypeDescriptorCollection();
			}
		}
		return (ITypeDescriptorCollection)(object)childTypeDescriptors;
	}

	public IIdentifier GetIdentifier()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		if (identifierUnion != null)
		{
			IIdentifierReference obj = identifierUnion;
			IIdentifier val = (IIdentifier)(object)((obj is IIdentifier) ? obj : null);
			if (val != null)
			{
				return val;
			}
			lock (syncRoot)
			{
				if (identifierUnion is UnboundIdentifierReference unboundIdentifierReference)
				{
					IIdentifier val2 = unboundIdentifierReference.Bind(GetParameter().GetMethod().GetDataClass().Catalog);
					CheckIdentifierType(val2);
					identifierUnion = (IIdentifierReference)val2;
					return val2;
				}
				IIdentifierReference obj2 = identifierUnion;
				val = (IIdentifier)(object)((obj2 is IIdentifier) ? obj2 : null);
				if (val != null)
				{
					return val;
				}
			}
			throw new InvalidProgramException();
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs0"));
	}

	private void CheckIdentifierType(IIdentifier resolvedId)
	{
		Type dotNetType = parameter.TypeReflector.GetDotNetType((ITypeDescriptor)(object)this);
		if (!resolvedId.IdentifierType.IsAssignableFrom(dotNetType) && (!dotNetType.IsGenericType || !dotNetType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)) || !resolvedId.IdentifierType.IsAssignableFrom(dotNetType.GetGenericArguments()[0])))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdentifierTypeDoesNotMatchTypeDescriptorType2"), base.Name, parameter.Name, ((IMetadataStruct)parameter.GetMethod()).Name, ((IMetadataStruct)parameter.GetMethod().GetDataClass()).Name, parameter.GetMethod().GetDataClass().Namespace, resolvedId.IdentifierType.FullName, dotNetType.FullName), "typeName");
		}
	}

	public IFilterDescriptor GetFilterDescriptor()
	{
		if (filterDescriptor != null)
		{
			return (IFilterDescriptor)(object)filterDescriptor;
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs1"));
	}

	public IAssociation GetAssociation()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		if (associationUnion != null)
		{
			IAssociationReference obj = associationUnion;
			IAssociation val = (IAssociation)(object)((obj is IAssociation) ? obj : null);
			if (val != null)
			{
				return val;
			}
			lock (syncRoot)
			{
				if (associationUnion is UnboundAssociationReference unboundAssociationReference)
				{
					IAssociation val2 = unboundAssociationReference.Bind(GetParameter().GetMethod().GetDataClass().Catalog);
					associationUnion = (IAssociationReference)val2;
					return val2;
				}
				IAssociationReference obj2 = associationUnion;
				val = (IAssociation)(object)((obj2 is IAssociation) ? obj2 : null);
				if (val != null)
				{
					return val;
				}
			}
			throw new InvalidProgramException();
		}
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_NoAssociation"), new object[3]
		{
			base.Name,
			((IMetadataStruct)GetParameter()).Name,
			((IMetadataStruct)GetParameter().GetMethod()).Name
		}));
	}

	public ITypeDescriptor GetParentTypeDescriptor()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (parent != null)
		{
			return (ITypeDescriptor)(object)parent;
		}
		throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), "ParentTypeDescriptor", ExceptionHelper.Instance);
	}

	public bool IsRoot()
	{
		return parent == null;
	}

	public bool IsLeaf()
	{
		if (childTypeDescriptors != null)
		{
			return childTypeDescriptors.Count == 0;
		}
		return true;
	}

	public bool TryGetDefaultValue(IMethodInstance forMethodInstance, out object value)
	{
		if (forMethodInstance == null)
		{
			throw new ArgumentNullException("forMethodInstance");
		}
		if (defaultValuesByMethodInstanceId == null && base.DynamicMetadataProvider != null)
		{
			defaultValuesByMethodInstanceId = base.DynamicMetadataProvider.GetDefaultValues(this);
		}
		if (defaultValuesByMethodInstanceId != null)
		{
			return defaultValuesByMethodInstanceId.TryGetValue((uint)((IMetadataStruct)forMethodInstance).Id, out value);
		}
		value = null;
		return false;
	}

	internal void SetDefaultValue(IMethodInstance forMethodInstance, object value)
	{
		if (defaultValuesByMethodInstanceId == null && base.DynamicMetadataProvider != null)
		{
			defaultValuesByMethodInstanceId = base.DynamicMetadataProvider.GetDefaultValues(this);
		}
		if (defaultValuesByMethodInstanceId == null)
		{
			defaultValuesByMethodInstanceId = new Dictionary<long, object>();
		}
		defaultValuesByMethodInstanceId[(uint)((IMetadataStruct)forMethodInstance).Id] = value;
	}

	ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsWithIdentifiers()
	{
		return (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers((ITypeDescriptor)(object)this);
	}

	ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsRecursive()
	{
		return (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive((ITypeDescriptor)(object)this);
	}

	ITypeDescriptorCollection ITypeDescriptorInternal.GetTypeDescriptorsRecursive(Filter filterDelegate)
	{
		return (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive((ITypeDescriptor)(object)this, filterDelegate);
	}

	ITypeDescriptorCollection ITypeDescriptorInternal.GetLeaves()
	{
		return (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsRecursive((ITypeDescriptor)(object)this, (ITypeDescriptor candidate) => base.Id == ((IMetadataStruct)candidate).Id || candidate.IsLeaf());
	}

	internal void SetDefaultValue(uint methodInstanceId, object value)
	{
		if (defaultValuesByMethodInstanceId == null && base.DynamicMetadataProvider != null)
		{
			defaultValuesByMethodInstanceId = base.DynamicMetadataProvider.GetDefaultValues(this);
		}
		if (defaultValuesByMethodInstanceId == null)
		{
			defaultValuesByMethodInstanceId = new Dictionary<long, object>();
		}
		defaultValuesByMethodInstanceId[methodInstanceId] = value;
	}

	internal static TypeDescriptor ReadXml(XmlReader xmlReader, ParseContext parseContext, Parameter parameter, TypeDescriptor parent, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return TypeDescriptorParser.ReadXml<Parameter, TypeDescriptor, UnboundIdentifierReference, FilterDescriptor, IAssociationReference, IEntityReference>(xmlReader, parseContext, packageContents, parameter, parent, (string identifierEntityNamespace, string identifierEntityName) => BuildEntityReference(identifierEntityNamespace, identifierEntityName, (IParameter)(object)parameter), delegate(string identifierName, IEntityReference entity)
		{
			if (entity is Entity entity2)
			{
				return new UnboundIdentifierReference(identifierName, (IEntity)(object)entity2);
			}
			if (entity is UnboundEntityReference identifierEntityReference)
			{
				return new UnboundIdentifierReference(identifierName, identifierEntityReference);
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadIdentifierName"), identifierName, parameter.Name, ((IMetadataStruct)parameter.GetMethod()).Name, ((IMetadataStruct)parameter.GetMethod().GetDataClass()).Name, parameter.GetMethod().GetDataClass().Namespace));
		}, delegate(string filterDescriptorName, Parameter parameter2)
		{
			IMethodInternal methodInternal = parameter2.GetMethod() as IMethodInternal;
			foreach (IFilterDescriptor item in (IEnumerable<IFilterDescriptor>)methodInternal.GetAllFilterDescriptors())
			{
				if (((IMetadataStruct)item).Name.Equals(filterDescriptorName))
				{
					return (FilterDescriptor)(object)item;
				}
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptorName"), filterDescriptorName, parameter2.Name, ((IMetadataStruct)parameter.GetMethod()).Name, ((IMetadataStruct)parameter.GetMethod().GetDataClass()).Name));
		}, (string associationEntityNamespace, string associationEntityName) => BuildEntityReference(associationEntityNamespace, associationEntityName, (IParameter)(object)parameter), delegate(string foreignIdentifierAssociationName, IEntityReference associationEntity)
		{
			IEntity val = (IEntity)(object)((associationEntity is IEntity) ? associationEntity : null);
			if (val != null)
			{
				return (IAssociationReference)(object)new UnboundAssociationReference(foreignIdentifierAssociationName, new UnboundEntityReference(((IDataClass)val).Namespace, ((IMetadataStruct)val).Name));
			}
			UnboundEntityReference entityReference = associationEntity as UnboundEntityReference;
			return (IAssociationReference)(object)new UnboundAssociationReference(foreignIdentifierAssociationName, entityReference);
		}, delegate(string name, string displayName, bool isCached, string typeName, string accessorName, TypeDescriptorFlags flags, UnboundIdentifierReference identifier, FilterDescriptor filterDescriptor, IAssociationReference association)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			TypeDescriptor typeDescriptor = new TypeDescriptor(name, null, typeName, accessorName, flags, parameter, parent, filterDescriptor, (IIdentifierReference)(object)identifier, association);
			typeDescriptor.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return typeDescriptor;
		}, delegate(TypeDescriptor typeDescriptor, IList<InterpretedRule> rules)
		{
			typeDescriptor.ReadResources(xmlReader, parseContext, packageContents);
			typeDescriptor.ReadXmlInterpreation(xmlReader, parseContext, packageContents, rules);
			typeDescriptor.ReadXmlDefaultValues(xmlReader, parseContext, packageContents);
		}, delegate(Parameter parameter2, TypeDescriptor typeDescriptor2)
		{
			TypeDescriptor typeDescriptor = ReadXml(xmlReader, parseContext, parameter2, typeDescriptor2, packageContents, metadataCatalog);
			typeDescriptor2.AddTypeDescriptor(typeDescriptor);
			return typeDescriptor;
		}, delegate(IList<InterpretedRule> rules, TypeDescriptor td)
		{
			Type type = null;
			type = td.GetParameter().TypeReflector.ResolveDotNetType(td.TypeName, (ILobSystemStruct)(object)td.GetParameter().GetMethod().GetDataClass()
				.GetLobSystem());
			if (type != null)
			{
				Type type2 = type;
				int num = 0;
				bool flag = false;
				bool flag2 = true;
				do
				{
					if (flag2 && (type == typeof(DateTime) || type == typeof(DateTime?)))
					{
						if (rules.Count <= num || rules[num].GetType() != typeof(DateTimeNormalize))
						{
							rules.Insert(num, new DateTimeNormalize(DateTimeKind.Utc));
							flag = true;
						}
						flag2 = false;
					}
					if (num < rules.Count)
					{
						type2 = type;
						if (!rules[num].CanApplyToType(type))
						{
							parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_RuleTypeMismatch"), td.Name, ((IMetadataStruct)td.GetParameter()).Name, ((IMetadataStruct)td.GetParameter().GetMethod()).Name, ((IMetadataStruct)td.GetParameter().GetMethod().GetDataClass()).Name, td.GetParameter().GetMethod().GetDataClass()
								.Namespace, num, type.FullName));
							}
							rules[num].ApplyToType(ref type);
							if (type2 != type)
							{
								flag2 = true;
							}
						}
					}
					while (num++ < rules.Count);
					if (flag)
					{
						parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_DateTimeHasNoRules"), td.Name, ((IMetadataStruct)td.GetParameter()).Name, ((IMetadataStruct)td.GetParameter().GetMethod()).Name, ((IMetadataStruct)td.GetParameter().GetMethod().GetDataClass()).Name, td.GetParameter().GetMethod().GetDataClass()
							.Namespace));
						}
					}
					if (rules.Count > 0)
					{
						InterpretedRule[] array = new InterpretedRule[rules.Count];
						rules.CopyTo(array, 0);
						((ITypeDescriptorInternal)td).Rules = array;
						td.InitializeRules();
					}
					return td;
				});
			}

			internal static TypeDescriptor MergeXml(XmlReader xmlReader, ParseContext parseContext, Parameter parameter, TypeDescriptor parent, PackageContents packageContents, IMetadataCatalog metadataCatalog)
			{
				if (xmlReader == null)
				{
					throw new ArgumentNullException("xmlReader");
				}
				if (parseContext == null)
				{
					throw new ArgumentNullException("parseContext");
				}
				if (parameter == null)
				{
					throw new ArgumentNullException("parameter");
				}
				if (metadataCatalog == null)
				{
					throw new ArgumentNullException("metadataCatalog");
				}
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
				}
				return TypeDescriptorParser.MergeXml(xmlReader, parseContext, packageContents, parameter, parent, (string name) => (TypeDescriptor)(object)parameter.GetRootTypeDescriptor(), delegate(string name)
				{
					foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)parent.GetChildTypeDescriptors())
					{
						if (((IMetadataStruct)item).Name.Equals(name))
						{
							return (TypeDescriptor)(object)item;
						}
					}
					return (TypeDescriptor)null;
				}, delegate(TypeDescriptor typeDescriptor, IList<InterpretedRule> rules)
				{
					typeDescriptor.ReadResources(xmlReader, parseContext, packageContents);
					typeDescriptor.ReadXmlDefaultValues(xmlReader, parseContext, packageContents);
				}, (Parameter parameter2, TypeDescriptor typeDescriptor) => MergeXml(xmlReader, parseContext, parameter2, typeDescriptor, packageContents, metadataCatalog));
			}

			internal void ReadXmlDefaultValues(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
			{
				TypeDescriptorParser.ReadXmlDefaultValues(xmlReader, parseContext, this, (string typeName, TypeDescriptor typeDescriptor) => typeDescriptor.GetParameter().TypeReflector.ResolveDotNetType(typeName, (ILobSystemStruct)(object)typeDescriptor.GetParameter().GetMethod().GetDataClass()
					.GetLobSystem()), packageContents);
			}

			internal void ReadXmlInterpreation(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, IList<InterpretedRule> inputRules)
			{
				TypeDescriptorParser.ReadXmlInterpretation(xmlReader, parseContext, this, (ILobSystemStruct)(object)GetParameter().GetMethod().GetDataClass().GetLobSystem(), inputRules, packageContents);
			}

			internal override void ReadXmlProperties(XmlReader xmlReader, ParseContext context, bool commit)
			{
				//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
				base.ReadXmlProperties(xmlReader, context, commit);
				if (identifierUnion == null)
				{
					return;
				}
				ITypeDescriptor val = (ITypeDescriptor)(object)this;
				while (val != null && (short)(val.Flags & 8) != 8)
				{
					foreach (KeyValuePair<string, object> item in (IEnumerable<KeyValuePair<string, object>>)((IMetadataObject)val).GetProperties())
					{
						if (item.Key.Equals("FormatString", StringComparison.Ordinal) || item.Key.Equals("RendererDefinition", StringComparison.Ordinal))
						{
							context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_IdTdWithComplexFormatting"), base.Name, ((IMetadataStruct)GetParameter()).Name, ((IMetadataStruct)GetParameter().GetMethod()).Name, ((IMetadataStruct)GetParameter().GetMethod().GetDataClass()).Name));
						}
					}
					if (val.IsRoot())
					{
						break;
					}
					val = val.GetParentTypeDescriptor();
				}
			}

			private void AddTypeDescriptor(TypeDescriptor typeDescriptor)
			{
				TypeDescriptorCollection typeDescriptorCollection = GetChildTypeDescriptors() as TypeDescriptorCollection;
				if (typeDescriptorCollection == null)
				{
					if (childTypeDescriptors != null)
					{
						typeDescriptorCollection = new TypeDescriptorCollection(childTypeDescriptors.Count);
						foreach (TypeDescriptor childTypeDescriptor in childTypeDescriptors)
						{
							typeDescriptorCollection.Add((ITypeDescriptor)(object)childTypeDescriptor);
						}
					}
					else
					{
						typeDescriptorCollection = new TypeDescriptorCollection(5);
					}
					childTypeDescriptors = typeDescriptorCollection;
				}
				typeDescriptorCollection.Add((ITypeDescriptor)(object)typeDescriptor);
			}

			private static IEntityReference BuildEntityReference(string @namespace, string name, IParameter parameter)
			{
				if (name != null && @namespace != null)
				{
					return (IEntityReference)(object)new UnboundEntityReference(@namespace, name);
				}
				return (IEntityReference)(object)(Entity)(object)parameter.GetMethod().GetDataClass();
			}

			private void Initialize(IParameter parameterInput)
			{
				//IL_0193: Unknown result type (might be due to invalid IL or missing references)
				TypeDescriptor typeDescriptor = this;
				TypeDescriptor typeDescriptor2 = this;
				while (typeDescriptor2 != null)
				{
					typeDescriptor2.flags |= (short)((typeDescriptor.filterDescriptor != null || typeDescriptor.ContainsFilterDescriptor) ? 8192 : 0);
					typeDescriptor2.flags |= (short)((typeDescriptor.identifierUnion != null || typeDescriptor.ContainsIdentifier) ? 16384 : 0);
					typeDescriptor2.flags |= (short)(((short)(typeDescriptor.flags & 0x10) == 16 || (short)(typeDescriptor.flags & 0x1000) == 4096) ? 4096 : 0);
					if (typeDescriptor2.IsRoot())
					{
						break;
					}
					typeDescriptor = typeDescriptor2;
					typeDescriptor2 = typeDescriptor2.GetParentTypeDescriptor() as TypeDescriptor;
					if (typeDescriptor2 == null)
					{
						ULS.SendTraceTag(2471649u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The parent of TypeDescriptor '{0}', for Parameter '{1}' of  Method '{2}' for Entity '{3}' in Namespace '{4}', has a foreign implementation. Implementations cannot be mixed.", base.Name, ((IMetadataStruct)parameterInput).Name, ((IMetadataStruct)parameterInput.GetMethod()).Name, ((IMetadataStruct)parameterInput.GetMethod().GetDataClass()).Name, parameterInput.GetMethod().GetDataClass().Namespace));
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityParentWithForeignImplementation"), base.Name, ((IMetadataStruct)parameterInput).Name, ((IMetadataStruct)parameterInput.GetMethod()).Name, ((IMetadataStruct)parameterInput.GetMethod().GetDataClass()).Name, parameterInput.GetMethod().GetDataClass().Namespace), (IMetadataObject)(object)typeDescriptor, "Parent", ExceptionHelper.Instance);
					}
				}
				if (IsFilterDescriptorSet && GetFilterDescriptor() is FilterDescriptor filterDescriptor)
				{
					filterDescriptor.AddTypeDescriptor((ITypeDescriptor)(object)this);
				}
			}

			private void InitializeRules()
			{
				//IL_0160: Unknown result type (might be due to invalid IL or missing references)
				TypeDescriptor typeDescriptor = this;
				TypeDescriptor typeDescriptor2 = this;
				while (typeDescriptor2 != null)
				{
					typeDescriptor2.flags |= (short)((((ITypeDescriptorInternal)typeDescriptor).Rules != null || (short)(typeDescriptor.flags & 0x800) == 2048) ? 2048 : 0);
					if (typeDescriptor2.IsRoot())
					{
						break;
					}
					typeDescriptor = typeDescriptor2;
					typeDescriptor2 = typeDescriptor2.GetParentTypeDescriptor() as TypeDescriptor;
					if (typeDescriptor2 == null)
					{
						ULS.SendTraceTag(2471650u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The parent of TypeDescriptor '{0}', for Parameter '{1}' of  Method '{2}' for Entity '{3}' in Namespace '{4}', has a foreign implementation. Implementations cannot be mixed.", base.Name, parameter.Name, ((IMetadataStruct)parameter.GetMethod()).Name, ((IMetadataStruct)parameter.GetMethod().GetDataClass()).Name, parameter.GetMethod().GetDataClass().Namespace));
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityParentWithForeignImplementation"), base.Name, parameter.Name, ((IMetadataStruct)parameter.GetMethod()).Name, ((IMetadataStruct)parameter.GetMethod().GetDataClass()).Name, parameter.GetMethod().GetDataClass().Namespace), (IMetadataObject)(object)typeDescriptor, "Parent", ExceptionHelper.Instance);
					}
				}
			}
		}
