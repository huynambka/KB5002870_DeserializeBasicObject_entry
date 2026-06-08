using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class TypeDescriptor : MetadataObject, ITypeDescriptor, IMetadataObject, IMetadataStruct, ITypeDescriptorInternal
{
	internal const string ParameterFieldName = "parameter";

	internal const string ParentTypeDescriptorIdFieldName = "parentTypeDescriptorId";

	internal const string TypeNameFieldName = "typeName";

	internal const string LobNameFieldName = "lobName";

	internal const string IdentifierFieldName = "identifier";

	internal const string UnboundIdentifierNameFieldName = "unboundIdentifierName";

	internal const string UnboundIdentifierEntityNameFieldName = "unboundIdentifierEntityName";

	internal const string UnboundIdentifierEntityNamespaceFieldName = "unboundIdentifierEntityNamespace";

	internal const string FilterDescriptorIdFieldName = "filterDescriptorId";

	internal const string AssociationIdFieldName = "associationId";

	internal const string AssociationNameFieldName = "associationName";

	internal const string AssociationEntityNameFieldName = "associationEntityName";

	internal const string AssociationEntityNamespaceFieldName = "associationEntityNamespace";

	internal const string FlagsFieldName = "flags";

	internal const string RulesFieldName = "rules";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string typeName;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string lobName;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private short flags;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private InterpretedRule[] rules;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Parameter parameter;

	private uint parameterObjectCacheInvalidationStamp;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint parentTypeDescriptorId;

	private TypeDescriptor parentTypeDescriptor;

	private uint parentTypeDescriptorObjectCacheInvalidationStamp;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Identifier identifier;

	private uint identifierObjectCacheInvalidationStamp;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint filterDescriptorId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint associationId;

	private TypeDescriptorCollection childTypeDescriptors;

	private uint childTypeDescriptorRelationshipCacheInvalidationStamp;

	private uint childTypeDescriptorObjectCacheInvalidationStamp;

	private IDictionary defaultValuesByMethodInstanceId;

	private uint defaultValuesCacheInvalidationStamp;

	private MemberInfo memberInfo;

	private Type resolvedType;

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

	public bool IsIdentifierSet => identifier != null;

	public bool IsFilterDescriptorSet
	{
		get
		{
			PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_WSS_General, "TypeDescriptor.IsFilterDescriptorSet");
			bool result = filterDescriptorId != 0;
			PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_WSS_General, "TypeDescriptor.IsFilterDescriptorSet");
			return result;
		}
	}

	public bool IsAssociationSet => associationId != 0;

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
		}
	}

	bool ITypeDescriptorInternal.DoesChildrenContainRules => (short)(flags & 0x800) == 2048;

	internal TypeDescriptor(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal static TypeDescriptor GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (TypeDescriptor)materializerFactory.CreateTypeDescriptorMaterializer().GetById(metadataObjectId);
	}

	public IParameter GetParameter()
	{
		IParameterMaterializer parameterMaterializer = base.MaterializerFactory.CreateParameterMaterializer();
		if (parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (parameterObjectCacheInvalidationStamp != parameterMaterializer.ObjectCacheInvalidationStamp)
				{
					parameter = (Parameter)parameterMaterializer.GetById(Convert.ToUInt32(parameter.Id, CultureInfo.InvariantCulture));
					parameterObjectCacheInvalidationStamp = parameterMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IParameter)(object)parameter;
	}

	public ITypeDescriptorCollection GetChildTypeDescriptors()
	{
		uint[] array = null;
		ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
		if (childTypeDescriptors == null || childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (childTypeDescriptors == null || childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
				{
					array = typeDescriptorMaterializer.GetChildTypeDescriptorIds((uint)base.Id);
					childTypeDescriptorRelationshipCacheInvalidationStamp = typeDescriptorMaterializer.RelationshipCacheInvalidationStamp;
					childTypeDescriptors = null;
				}
			}
		}
		if (childTypeDescriptors == null || childTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (childTypeDescriptors == null || childTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
				{
					if (array == null)
					{
						array = typeDescriptorMaterializer.GetChildTypeDescriptorIds((uint)base.Id);
					}
					childTypeDescriptors = typeDescriptorMaterializer.GetTypeDescriptorCollection(array);
					childTypeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (ITypeDescriptorCollection)(object)childTypeDescriptors;
	}

	public IIdentifier GetIdentifier()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (identifier != null)
		{
			IIdentifierMaterializer identifierMaterializer = base.MaterializerFactory.CreateIdentifierMaterializer();
			if (identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (syncRoot1)
				{
					if (identifierObjectCacheInvalidationStamp != identifierMaterializer.ObjectCacheInvalidationStamp)
					{
						identifier = (Identifier)identifierMaterializer.GetById(Convert.ToUInt32(identifier.Id, CultureInfo.InvariantCulture));
						identifierObjectCacheInvalidationStamp = identifierMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return (IIdentifier)(object)identifier;
		}
		if (!ContainsIdentifier)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs0"));
		}
		throw new InvalidMetadataObjectException((IMetadataObject)(object)this, "IdentifierId", ExceptionHelper.Instance);
	}

	public IFilterDescriptor GetFilterDescriptor()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		IFilterDescriptor val = null;
		if (filterDescriptorId != 0 && filterDescriptorId < int.MaxValue)
		{
			return (IFilterDescriptor)base.MaterializerFactory.CreateFilterDescriptorMaterializer().GetById(filterDescriptorId);
		}
		if (!ContainsFilterDescriptor)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs1"));
		}
		throw new InvalidMetadataObjectException((IMetadataObject)(object)this, "FilterDescriptorId", ExceptionHelper.Instance);
	}

	public IAssociation GetAssociation()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		IAssociation val = null;
		if (associationId != 0 && associationId < int.MaxValue)
		{
			return (IAssociation)base.MaterializerFactory.CreateAssociationMaterializer().GetById(associationId);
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
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (parentTypeDescriptorId != 0)
		{
			ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
			if (parentTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (syncRoot1)
				{
					if (parentTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						parentTypeDescriptor = (TypeDescriptor)typeDescriptorMaterializer.GetById(Convert.ToUInt32(parentTypeDescriptorId, CultureInfo.InvariantCulture));
						parentTypeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return (ITypeDescriptor)(object)parentTypeDescriptor;
		}
		throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), "ParentTypeDescriptorId", ExceptionHelper.Instance);
	}

	public bool IsRoot()
	{
		bool result = false;
		if (parentTypeDescriptorId == 0)
		{
			result = true;
		}
		else if (parentTypeDescriptorId != 0 && parentTypeDescriptorId < int.MaxValue)
		{
			result = false;
		}
		return result;
	}

	public bool IsLeaf()
	{
		ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
		if (childTypeDescriptors == null || childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (childTypeDescriptors == null || childTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
				{
					uint[] childTypeDescriptorIds = typeDescriptorMaterializer.GetChildTypeDescriptorIds((uint)base.Id);
					childTypeDescriptorRelationshipCacheInvalidationStamp = typeDescriptorMaterializer.RelationshipCacheInvalidationStamp;
					childTypeDescriptors = typeDescriptorMaterializer.GetTypeDescriptorCollection(childTypeDescriptorIds);
				}
			}
		}
		return childTypeDescriptors.Count == 0;
	}

	public bool TryGetDefaultValue(IMethodInstance forMethodInstance, out object value)
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (forMethodInstance == null)
		{
			throw new ArgumentNullException("forMethodInstance");
		}
		IDefaultValueMaterializer defaultValueMaterializer = base.MaterializerFactory.CreateDefaultValueMaterializer();
		if (defaultValuesByMethodInstanceId == null || defaultValuesCacheInvalidationStamp != defaultValueMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (defaultValuesByMethodInstanceId == null || defaultValuesCacheInvalidationStamp != defaultValueMaterializer.CacheInvalidationStamp)
				{
					defaultValuesByMethodInstanceId = defaultValueMaterializer.GetDefaultValuesForTypeDescriptor((uint)base.Id);
					defaultValuesCacheInvalidationStamp = defaultValueMaterializer.CacheInvalidationStamp;
				}
			}
			Parameter parameter = GetParameter() as Parameter;
			Type dotNetType = parameter.InnerTypeReflector.GetDotNetType((ITypeDescriptor)(object)this);
			foreach (object value2 in defaultValuesByMethodInstanceId.Values)
			{
				if (value2 != null && !dotNetType.IsAssignableFrom(value2.GetType()))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_TypeDescriptor_cs2"), new object[2] { base.Id, base.Name }), (IMetadataObject)(object)this, "TypeName", ExceptionHelper.Instance);
				}
			}
		}
		if (defaultValuesByMethodInstanceId.Contains((uint)((IMetadataStruct)forMethodInstance).Id))
		{
			value = defaultValuesByMethodInstanceId[(uint)((IMetadataStruct)forMethodInstance).Id];
			return true;
		}
		value = null;
		return false;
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

	protected new void Initialize()
	{
		typeName = null;
		lobName = null;
		flags = 0;
		rules = null;
		parameter = null;
		parameterObjectCacheInvalidationStamp = uint.MaxValue;
		parentTypeDescriptorId = 0u;
		parentTypeDescriptor = null;
		parentTypeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
		identifier = null;
		identifierObjectCacheInvalidationStamp = uint.MaxValue;
		filterDescriptorId = 0u;
		associationId = 0u;
		childTypeDescriptors = null;
		childTypeDescriptorRelationshipCacheInvalidationStamp = uint.MaxValue;
		childTypeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
		defaultValuesByMethodInstanceId = null;
		defaultValuesCacheInvalidationStamp = uint.MaxValue;
	}
}
