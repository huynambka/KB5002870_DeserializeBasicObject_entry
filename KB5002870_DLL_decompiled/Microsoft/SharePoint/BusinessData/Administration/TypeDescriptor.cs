using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class TypeDescriptor : AccessControlledMetadataObject
{
	private uint parameterId;

	private uint parentTypeDescriptorId;

	private string typeName;

	private bool containsIdentifier;

	private IdentifierReference identifierReference;

	private bool containsFilterDescriptor;

	private uint filterDescriptorId;

	private AssociationReference associationReference;

	private bool containsReadOnly;

	private short flags;

	private string lobName;

	private ITypeReflector parameterTypeReflector;

	private TypeDescriptorCollection typeDescriptorCollection;

	private IList<InterpretedRule> rules;

	internal ITypeReflector ParameterTypeReflector
	{
		[ReflectionPermission(SecurityAction.Assert, Unrestricted = true)]
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			if (parameterTypeReflector == null)
			{
				parameterTypeReflector = (ITypeReflector)Activator.CreateInstance(Parameter.TypeReflectorType, nonPublic: true);
			}
			return parameterTypeReflector;
		}
	}

	public TypeDescriptorFlags Flags
	{
		get
		{
			return (TypeDescriptorFlags)flags;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			flags = (short)(int)value;
		}
	}

	public Parameter Parameter => Parameter.GetById(parameterId, MetadataCatalog);

	public TypeDescriptor ParentTypeDescriptor
	{
		get
		{
			if (parentTypeDescriptorId != 0)
			{
				return GetById(parentTypeDescriptorId, MetadataCatalog);
			}
			return null;
		}
		set
		{
			if (value != null)
			{
				parentTypeDescriptorId = value.Id;
			}
			else
			{
				parentTypeDescriptorId = 0u;
			}
			Update();
		}
	}

	public string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadTypeName"), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeNameTooLong"), "value");
			}
			try
			{
				ILobSystemStruct lobSystem = (ILobSystemStruct)(object)MetadataCatalog.ServiceApplicationProxy.GetDatabaseBackedMetadataCatalog().GetLobSystem(Parameter.Method.Entity.LobSystem.Name);
				ParameterTypeReflector.ResolveDotNetType(value, lobSystem);
			}
			catch (TypeLoadException innerException)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeLoad"), "value", innerException);
			}
			catch (FileNotFoundException innerException2)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileNotFound"), "value", innerException2);
			}
			catch (FileLoadException innerException3)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeFileLoad"), "value", innerException3);
			}
			typeName = value;
		}
	}

	public string LobName
	{
		get
		{
			return lobName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "MetadataObject" }), "value");
			}
			lobName = value;
		}
	}

	public bool ContainsIdentifier => containsIdentifier;

	public IdentifierReference IdentifierReference
	{
		get
		{
			return identifierReference;
		}
		set
		{
			identifierReference = value;
			Update();
		}
	}

	public AssociationReference AssociationReference
	{
		get
		{
			return associationReference;
		}
		set
		{
			associationReference = value;
		}
	}

	public bool ContainsFilterDescriptor => containsFilterDescriptor;

	public bool ContainsReadOnly => containsReadOnly;

	internal bool IsIdentifierSet => identifierReference != null;

	internal bool IsAssociationSet => associationReference != null;

	public FilterDescriptor FilterDescriptor
	{
		get
		{
			if (filterDescriptorId != 0)
			{
				return FilterDescriptor.GetById(filterDescriptorId, MetadataCatalog);
			}
			return null;
		}
		set
		{
			if (value != null && value.Method.Id != Parameter.Method.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptor"), new object[2] { value.Name, value.Id }), "value");
			}
			uint num = value?.Id ?? 0;
			if (num != filterDescriptorId)
			{
				filterDescriptorId = num;
				Update();
			}
		}
	}

	public bool IsCollection
	{
		get
		{
			return (flags & 8) == 8;
		}
		set
		{
			if (value)
			{
				flags |= 8;
			}
			else
			{
				flags &= -9;
			}
		}
	}

	public bool IsSortInput
	{
		get
		{
			return (flags & 0x40) == 64;
		}
		set
		{
			if (value)
			{
				flags |= 64;
			}
			else
			{
				flags &= -65;
			}
		}
	}

	public TypeDescriptorCollection ChildTypeDescriptors => typeDescriptorCollection;

	public IList<InterpretedRule> Interpretation => new List<InterpretedRule>(rules);

	internal string SerializedInterpretation => InterpretedRule.SerializeAll(rules);

	internal TypeDescriptor(TypeDescriptorStruct typeDescriptorStruct, AdministrationMetadataCatalog metadataCatalog)
		: this(typeDescriptorStruct.Id, typeDescriptorStruct.Name, typeDescriptorStruct.IsCached, typeDescriptorStruct.ObjectVersion, typeDescriptorStruct.ParameterId, typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.TypeName, typeDescriptorStruct.LobName, typeDescriptorStruct.ContainsIdentifier, ConstructIdentifierReference(typeDescriptorStruct, metadataCatalog), typeDescriptorStruct.ContainsFilterDescriptor, typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.ContainsReadOnly, typeDescriptorStruct.Flags, ConstructAssociationReference(typeDescriptorStruct, metadataCatalog), metadataCatalog)
	{
	}//IL_0051: Unknown result type (might be due to invalid IL or missing references)


	internal TypeDescriptor(uint id, string name, bool isCached, int version, uint parameterId, uint parentTypeDescriptorId, string typeName, string lobName, bool containsIdentifier, IdentifierReference identifierReference, bool containsFilterDescriptor, uint filterDescriptorId, bool containsReadOnly, TypeDescriptorFlags flags, AssociationReference associationReference, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected I4, but got Unknown
		LobName = lobName;
		this.parameterId = parameterId;
		if (this.parameterId == 0)
		{
			throw new ArgumentOutOfRangeException("parameterId");
		}
		if ((flags & 0xFC00) > 0)
		{
			throw new ArgumentOutOfRangeException("flags");
		}
		this.flags = (short)(int)flags;
		this.parentTypeDescriptorId = parentTypeDescriptorId;
		this.identifierReference = identifierReference;
		this.filterDescriptorId = filterDescriptorId;
		this.associationReference = associationReference;
		this.containsFilterDescriptor = containsFilterDescriptor;
		this.containsIdentifier = containsIdentifier;
		this.containsReadOnly = containsReadOnly;
		this.typeName = typeName;
		rules = new List<InterpretedRule>();
		typeDescriptorCollection = new TypeDescriptorCollection(this, metadataCatalog);
	}

	public uint GetLevel()
	{
		uint num = 0u;
		for (TypeDescriptor parentTypeDescriptor = ParentTypeDescriptor; parentTypeDescriptor != null; parentTypeDescriptor = parentTypeDescriptor.ParentTypeDescriptor)
		{
			num++;
		}
		return num;
	}

	public IList<InterpretedRule> SetAndFixupInterpretation(IList<InterpretedRule> inputRules)
	{
		string text = TypeName;
		string text2 = TypeName;
		ILobSystemStruct lobSystem = (ILobSystemStruct)(object)MetadataCatalog.ServiceApplicationProxy.GetDatabaseBackedMetadataCatalog().GetLobSystem(Parameter.Method.Entity.LobSystem.Name);
		Type type = ParameterTypeReflector.ResolveDotNetType(text2, lobSystem);
		int num = 0;
		bool flag = true;
		foreach (InterpretedRule inputRule in inputRules)
		{
			inputRule.Initialize(lobSystem);
		}
		do
		{
			if (flag && (type == typeof(DateTime) || type == typeof(DateTime?)))
			{
				if (inputRules.Count <= num || inputRules[num].GetType() != typeof(DateTimeNormalize))
				{
					inputRules.Insert(num, new DateTimeNormalize(DateTimeKind.Utc));
				}
				flag = false;
			}
			if (num < inputRules.Count)
			{
				text = text2;
				inputRules[num].ApplyToTypeName(ref text2);
				if (text != text2)
				{
					flag = true;
					type = Type.GetType(text2, throwOnError: true);
				}
			}
		}
		while (num++ < inputRules.Count);
		rules = new List<InterpretedRule>(inputRules);
		return rules;
	}

	public object GetDefaultValue(uint methodInstanceId)
	{
		DefaultValueStruct[] defaultValuesForTypeDescriptor = MetadataCatalog.ServiceApplicationProxy.GetDefaultValuesForTypeDescriptor(base.Id, MetadataCatalog.PartitionId);
		DefaultValueStruct[] array = defaultValuesForTypeDescriptor;
		foreach (DefaultValueStruct defaultValueStruct in array)
		{
			if (defaultValueStruct.MethodInstanceId == methodInstanceId)
			{
				return ExtractDefaultValue(defaultValueStruct, MetadataCatalog.ServiceApplicationProxy);
			}
		}
		return null;
	}

	internal IDictionary<string, object> GetDefaultValues()
	{
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		DefaultValueStruct[] defaultValuesForTypeDescriptor = MetadataCatalog.ServiceApplicationProxy.GetDefaultValuesForTypeDescriptor(base.Id, MetadataCatalog.PartitionId);
		DefaultValueStruct[] array = defaultValuesForTypeDescriptor;
		foreach (DefaultValueStruct defaultValueStruct in array)
		{
			dictionary[defaultValueStruct.MethodInstanceName] = ExtractDefaultValue(defaultValueStruct, MetadataCatalog.ServiceApplicationProxy);
		}
		return dictionary;
	}

	public void SetDefaultValue(uint methodInstanceId, object defaultValue)
	{
		MetadataCatalog.ServiceApplicationProxy.SetDefaultValuesForTypeDescriptor(new DefaultValueStruct(base.Id, methodInstanceId, defaultValue), MetadataCatalog.PartitionId);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public void DeleteDefaultValue(uint methodInstanceId)
	{
		MetadataCatalog.ServiceApplicationProxy.DeleteDefaultValueForTypeDescriptor(base.Id, methodInstanceId, MetadataCatalog.PartitionId);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public static TypeDescriptor GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		TypeDescriptorStruct typeDescriptorById = metadataCatalog.ServiceApplicationProxy.GetTypeDescriptorById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(typeDescriptorById, metadataCatalog);
	}

	internal static TypeDescriptor Create(string name, bool isCached, string typeName, string lobName, IdentifierReference identifierReference, FilterDescriptor filterDescriptor, TypeDescriptorFlags flags, AssociationReference associationReference, Parameter parameter, TypeDescriptor parent, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "TypeDescriptor" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "TypeDescriptor" }), "name");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadTypeName"), "typeName");
		}
		if (typeName.Length > 255)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_TypeNameTooLong"), "typeName");
		}
		if (lobName != null && lobName.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Entity" }), "lobName");
		}
		if (parent != null && parent.Parameter.Id != parameter.Id)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_ParentFromSameParameter"), parent.Name, parent.Id, name, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown")), "parent");
		}
		if (string.IsNullOrEmpty(lobName))
		{
			lobName = name;
		}
		uint identifierId = 0u;
		string text = null;
		string identifierReferenceEntityName = null;
		string identifierReferenceEntityNamespace = null;
		if (identifierReference != null)
		{
			text = identifierReference.Name;
			if (text != null)
			{
				EntityReference entityReference = identifierReference.EntityReference;
				identifierReferenceEntityName = entityReference.Name;
				identifierReferenceEntityNamespace = entityReference.Namespace;
			}
			else
			{
				identifierId = identifierReference.GetIdentifier().Id;
			}
		}
		uint associationId = 0u;
		string text2 = null;
		string associationReferenceEntityName = null;
		string associationReferenceEntityNamespace = null;
		if (associationReference != null)
		{
			text2 = associationReference.Name;
			if (text2 != null)
			{
				EntityReference entityReference2 = associationReference.EntityReference;
				associationReferenceEntityName = entityReference2.Name;
				associationReferenceEntityNamespace = entityReference2.Namespace;
			}
			else
			{
				associationId = associationReference.GetAssociation().Id;
			}
		}
		TypeDescriptorStruct rawValues = new TypeDescriptorStruct(0u, name, isCached, 0, typeName, lobName, flags, identifierReference != null, filterDescriptor != null, containsReadOnly: false, parameter.Id, parent?.Id ?? 0, filterDescriptor?.Id ?? 0, identifierId, associationId, text2, associationReferenceEntityName, associationReferenceEntityNamespace, text, identifierReferenceEntityName, identifierReferenceEntityNamespace, metadataCatalog.PartitionId);
		TypeDescriptorStruct typeDescriptorStruct = metadataCatalog.ServiceApplicationProxy.Create(rawValues, (parent != null) ? ((TypeDescriptorStruct)parent.CreateStruct()) : null, (ParameterStruct)parameter.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(typeDescriptorStruct, metadataCatalog);
	}

	public override void Read()
	{
		TypeDescriptorStruct typeDescriptorById = MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(typeDescriptorById);
	}

	protected override void ReadCommon(MetadataObjectStruct metadataObjectStruct)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		base.ReadCommon(metadataObjectStruct);
		TypeDescriptorStruct typeDescriptorStruct = metadataObjectStruct as TypeDescriptorStruct;
		flags = (short)(int)typeDescriptorStruct.Flags;
		TypeName = typeDescriptorStruct.TypeName;
		filterDescriptorId = typeDescriptorStruct.FilterDescriptorId;
		parentTypeDescriptorId = typeDescriptorStruct.ParentTypeDescriptorId;
		containsFilterDescriptor = typeDescriptorStruct.ContainsFilterDescriptor;
		containsIdentifier = typeDescriptorStruct.ContainsIdentifier;
		containsReadOnly = typeDescriptorStruct.ContainsReadOnly;
		identifierReference = ConstructIdentifierReference(typeDescriptorStruct, MetadataCatalog);
		AssociationReference = ConstructAssociationReference(typeDescriptorStruct, MetadataCatalog);
		if (parameterId != typeDescriptorStruct.ParameterId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Parameter", "TypeDescriptor" }));
		}
	}

	internal static IdentifierReference ConstructIdentifierReference(TypeDescriptorStruct rawValues, AdministrationMetadataCatalog metadataCatalog)
	{
		IdentifierReference result = null;
		if (rawValues.IdentifierId == 0)
		{
			if (rawValues.IdentifierReferenceName != null && rawValues.IdentifierReferenceEntityName != null && rawValues.IdentifierReferenceEntityNamespace != null)
			{
				result = new IdentifierReference(rawValues.IdentifierReferenceName, new EntityReference(rawValues.IdentifierReferenceEntityNamespace, rawValues.IdentifierReferenceEntityName, metadataCatalog), metadataCatalog);
			}
		}
		else
		{
			result = new IdentifierReference(rawValues.IdentifierId, metadataCatalog);
		}
		return result;
	}

	internal static AssociationReference ConstructAssociationReference(TypeDescriptorStruct rawValues, AdministrationMetadataCatalog metadataCatalog)
	{
		AssociationReference result = null;
		if (rawValues.AssociationId == 0)
		{
			if (rawValues.AssociationReferenceName != null && rawValues.AssociationReferenceEntityName != null && rawValues.AssociationReferenceEntityNamespace != null)
			{
				result = new AssociationReference(rawValues.AssociationReferenceName, new EntityReference(rawValues.AssociationReferenceEntityNamespace, rawValues.AssociationReferenceEntityName, metadataCatalog), metadataCatalog);
			}
		}
		else
		{
			result = new AssociationReference(rawValues.AssociationId, metadataCatalog);
		}
		return result;
	}

	[Obsolete("Use overload with settingId")]
	public static TypeDescriptor MergeXml(string xml, out string[] errors, PackageContents packageContents, Parameter parameter, TypeDescriptor parent)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		TypeDescriptorStruct typeDescriptorStruct = parameter.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, parameter.CreateStruct() as ParameterStruct, parent.CreateStruct() as TypeDescriptorStruct, string.Empty);
		parameter.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(typeDescriptorStruct, parameter.MetadataCatalog);
	}

	public static TypeDescriptor MergeXml(string xml, out string[] errors, PackageContents packageContents, Parameter parameter, TypeDescriptor parent, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		ParameterStruct parameterStruct = parameter.CreateStruct() as ParameterStruct;
		TypeDescriptorStruct parentTypeDescriptorStruct = ((parent == null) ? null : (parent.CreateStruct() as TypeDescriptorStruct));
		TypeDescriptorStruct typeDescriptorStruct = parameter.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, parameterStruct, parentTypeDescriptorStruct, settingId);
		parameter.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(typeDescriptorStruct, parameter.MetadataCatalog);
	}

	public static TypeDescriptor ReadXml(string xml, out string[] errors, PackageContents packageContents, Parameter parameter, TypeDescriptor parent)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		TypeDescriptorStruct typeDescriptorStruct = parameter.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, parameter.CreateStruct() as ParameterStruct, parent.CreateStruct() as TypeDescriptorStruct);
		parameter.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(typeDescriptorStruct, parameter.MetadataCatalog);
	}

	internal static TypeDescriptor CreateFrom(TypeDescriptorStruct typeDescriptorStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		TypeDescriptor typeDescriptor = new TypeDescriptor(typeDescriptorStruct.Id, typeDescriptorStruct.Name, typeDescriptorStruct.IsCached, typeDescriptorStruct.ObjectVersion, typeDescriptorStruct.ParameterId, typeDescriptorStruct.ParentTypeDescriptorId, typeDescriptorStruct.TypeName, typeDescriptorStruct.LobName, typeDescriptorStruct.ContainsIdentifier, ConstructIdentifierReference(typeDescriptorStruct, metadataCatalog), typeDescriptorStruct.ContainsFilterDescriptor, typeDescriptorStruct.FilterDescriptorId, typeDescriptorStruct.ContainsReadOnly, typeDescriptorStruct.Flags, ConstructAssociationReference(typeDescriptorStruct, metadataCatalog), metadataCatalog);
		InterpretedRule[] array = InterpretedRule.DeserializeAll(typeDescriptorStruct.SerializedRules);
		if (array != null)
		{
			typeDescriptor.rules = new List<InterpretedRule>(array);
		}
		return typeDescriptor;
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new TypeDescriptorStruct(this);
	}

	internal IList<TypeDescriptor> GetTypeDescriptorsWithIdentifiers()
	{
		TypeDescriptorStruct[] childTypeDescriptorsWithIdentifiersForTypeDescriptor = MetadataCatalog.ServiceApplicationProxy.GetChildTypeDescriptorsWithIdentifiersForTypeDescriptor((TypeDescriptorStruct)CreateStruct());
		IList<TypeDescriptor> list = new List<TypeDescriptor>(5);
		TypeDescriptorStruct[] array = childTypeDescriptorsWithIdentifiersForTypeDescriptor;
		foreach (TypeDescriptorStruct typeDescriptorStruct in array)
		{
			list.Add(new TypeDescriptor(typeDescriptorStruct, MetadataCatalog));
		}
		return list;
	}

	private object ExtractDefaultValue(DefaultValueStruct defaultValueStruct, BdcServiceApplicationProxy bdcServiceApplicationProxy)
	{
		Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor typeDescriptor = (Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor)bdcServiceApplicationProxy.GetDatabaseBackedMetadataCatalog().MaterializerFactory.CreateTypeDescriptorMaterializer().GetById(defaultValueStruct.TypeDescriptorId);
		return defaultValueStruct.GetValue(typeDescriptor.GetParameter().TypeReflector, (ITypeDescriptor)(object)typeDescriptor);
	}
}
