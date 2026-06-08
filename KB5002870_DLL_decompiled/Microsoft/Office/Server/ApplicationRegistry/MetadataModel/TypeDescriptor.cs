using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TypeDescriptor : MetadataObject
{
	public const string ComplexFormattingPropertyName = "ComplexFormatting";

	public const string FormatStringPropertyName = "FormatString";

	public const string RendererDefinitionPropertyName = "RendererDefinition";

	public const string SuppressCrawlPropertyName = "SuppressCrawl";

	internal const uint MaxTypeDescriptorNestingLevel = 10u;

	internal const string ParameterIdFieldName = "parameterId";

	internal const string ParentTypeDescriptorIdFieldName = "parentTypeDescriptorId";

	internal const string TypeNameFieldName = "typeName";

	internal const string InterpretedTypeNameFieldName = "interpretedTypeName";

	internal const string ContainsIdentifierFieldName = "containsIdentifier";

	internal const string IdentifierIdFieldName = "identifierId";

	internal const string ContainsFilterDescriptorFieldName = "containsFilterDescriptor";

	internal const string FilterDescriptorIdFieldName = "filterDescriptorId";

	internal const string IsCollectionFieldName = "isCollection";

	private static ITypeDescriptorMaterializer typeDescriptorMaterializer = MaterializerFactory.CreateTypeDescriptorMaterializer();

	private static IIdentifierMaterializer identifierMaterializer = MaterializerFactory.CreateIdentifierMaterializer();

	private static IParameterMaterializer parameterMaterializer = MaterializerFactory.CreateParameterMaterializer();

	private static IFilterDescriptorMaterializer filterDescriptorMaterializer = MaterializerFactory.CreateFilterDescriptorMaterializer();

	private static IDefaultValueMaterializer defaultValueMaterializer = MaterializerFactory.CreateDefaultValueMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string typeName;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string interpretedTypeName;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool containsIdentifier;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool containsFilterDescriptor;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isCollection;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint parameterId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint parentTypeDescriptorId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint identifierId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint filterDescriptorId;

	private uint[] childTypeDescriptorIds;

	private uint childTypeDescriptorCacheInvalidationStamp;

	private IDictionary defaultValuesByMethodInstanceId;

	private uint defaultValuesCacheInvalidationStamp;

	public string TypeName => typeName;

	public string InterpretedTypeName => interpretedTypeName;

	public bool IsCollection => isCollection;

	public bool ContainsIdentifier => containsIdentifier;

	public bool ContainsFilterDescriptor => containsFilterDescriptor;

	public bool IsIdentifierSet
	{
		get
		{
			PortalLog.EnterFunctionTag(925987125u, ULSCat.msoulscat_SPS_BusinessData, "TypeDescriptor.IsIdentifierSet");
			bool result = identifierId != 0;
			PortalLog.LeaveFunctionTag(925987126u, ULSCat.msoulscat_SPS_BusinessData, "TypeDescriptor.IsIdentifierSet");
			return result;
		}
	}

	public bool IsFilterDescriptorSet
	{
		get
		{
			PortalLog.EnterFunctionTag(925987127u, ULSCat.msoulscat_SPS_BusinessData, "TypeDescriptor.IsFilterDescriptorSet");
			bool result = filterDescriptorId != 0;
			PortalLog.LeaveFunctionTag(925987128u, ULSCat.msoulscat_SPS_BusinessData, "TypeDescriptor.IsFilterDescriptorSet");
			return result;
		}
	}

	internal TypeDescriptor()
	{
		Initialize();
	}

	public static TypeDescriptor GetById(uint metadataObjectId)
	{
		return (TypeDescriptor)typeDescriptorMaterializer.GetById(metadataObjectId);
	}

	public Parameter GetParameter()
	{
		return (Parameter)parameterMaterializer.GetById(parameterId);
	}

	public TypeDescriptorCollection GetChildTypeDescriptors()
	{
		if (childTypeDescriptorIds == null || childTypeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (childTypeDescriptorIds == null || childTypeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
				{
					childTypeDescriptorIds = typeDescriptorMaterializer.GetChildTypeDescriptorIds(base.Id);
					childTypeDescriptorCacheInvalidationStamp = typeDescriptorMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return typeDescriptorMaterializer.GetTypeDescriptorCollection(childTypeDescriptorIds);
	}

	public Identifier GetIdentifier()
	{
		Identifier identifier = null;
		if (identifierId != 0 && identifierId < int.MaxValue)
		{
			return (Identifier)identifierMaterializer.GetById(identifierId);
		}
		if (!containsIdentifier)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8953));
		}
		throw new InvalidMetadataObjectException(this, "IdentifierId");
	}

	public FilterDescriptor GetFilterDescriptor()
	{
		FilterDescriptor filterDescriptor = null;
		if (filterDescriptorId != 0 && filterDescriptorId < int.MaxValue)
		{
			return (FilterDescriptor)filterDescriptorMaterializer.GetById(filterDescriptorId);
		}
		if (!containsFilterDescriptor)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8954));
		}
		throw new InvalidMetadataObjectException(this, "FilterDescriptorId");
	}

	public TypeDescriptor GetParentTypeDescriptor()
	{
		TypeDescriptor typeDescriptor = null;
		if (parentTypeDescriptorId != 0 && parentTypeDescriptorId < int.MaxValue)
		{
			return (TypeDescriptor)typeDescriptorMaterializer.GetById(parentTypeDescriptorId);
		}
		throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), "ParentTypeDescriptorId");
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
		if (childTypeDescriptorIds == null || childTypeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (childTypeDescriptorIds == null || childTypeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
				{
					childTypeDescriptorIds = typeDescriptorMaterializer.GetChildTypeDescriptorIds(base.Id);
					childTypeDescriptorCacheInvalidationStamp = typeDescriptorMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return childTypeDescriptorIds.Length == 0;
	}

	internal object GetDefaultValue(MethodInstance forMethodInstance)
	{
		if (forMethodInstance == null)
		{
			throw new ArgumentNullException("forMethodInstance");
		}
		if (defaultValuesByMethodInstanceId == null || defaultValuesCacheInvalidationStamp != defaultValueMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (defaultValuesByMethodInstanceId == null || defaultValuesCacheInvalidationStamp != defaultValueMaterializer.CacheInvalidationStamp)
				{
					defaultValuesByMethodInstanceId = defaultValueMaterializer.GetDefaultValuesForTypeDescriptor(base.Id);
					defaultValuesCacheInvalidationStamp = defaultValueMaterializer.CacheInvalidationStamp;
				}
			}
			Type dotNetType = GetParameter().TypeReflector.GetDotNetType(this);
			foreach (object value in defaultValuesByMethodInstanceId.Values)
			{
				if (value != null && !dotNetType.IsAssignableFrom(value.GetType()))
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8955), new object[2] { base.Id, base.Name }), this, "TypeName");
				}
			}
		}
		return defaultValuesByMethodInstanceId[forMethodInstance.Id];
	}

	internal TypeDescriptorCollection GetTypeDescriptorsWithIdentifiers()
	{
		TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection();
		if (ContainsIdentifier)
		{
			GetTypeDescriptorsWithIdentifiers(this, typeDescriptorCollection, 0u);
		}
		return typeDescriptorCollection;
	}

	protected void GetTypeDescriptorsWithIdentifiers(TypeDescriptor root, TypeDescriptorCollection collector, uint recursionLevel)
	{
		if (recursionLevel > 10)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8816), new object[2] { root.Id, 10u }), root, "ParentTypeDescriptorId");
		}
		if (!root.ContainsIdentifier)
		{
			return;
		}
		if (root.IsIdentifierSet)
		{
			collector.Add(root);
		}
		foreach (TypeDescriptor childTypeDescriptor in root.GetChildTypeDescriptors())
		{
			if (childTypeDescriptor.ContainsIdentifier)
			{
				GetTypeDescriptorsWithIdentifiers(childTypeDescriptor, collector, checked(recursionLevel + 1));
			}
		}
	}

	internal TypeDescriptorCollection GetLeaves()
	{
		TypeDescriptorCollection typeDescriptorCollection = new TypeDescriptorCollection();
		typeDescriptorCollection.Add(this);
		if (!IsLeaf())
		{
			CollectLeaves(typeDescriptorCollection);
		}
		return typeDescriptorCollection;
	}

	protected void CollectLeaves(TypeDescriptorCollection leafCollection)
	{
		if (IsLeaf())
		{
			leafCollection.Add(this);
			return;
		}
		foreach (TypeDescriptor childTypeDescriptor in GetChildTypeDescriptors())
		{
			childTypeDescriptor.CollectLeaves(leafCollection);
		}
	}

	protected new void Initialize()
	{
		typeName = null;
		interpretedTypeName = null;
		containsIdentifier = false;
		containsFilterDescriptor = false;
		isCollection = false;
		parameterId = 0u;
		parentTypeDescriptorId = 0u;
		identifierId = 0u;
		filterDescriptorId = 0u;
		childTypeDescriptorIds = null;
		childTypeDescriptorCacheInvalidationStamp = uint.MaxValue;
		defaultValuesByMethodInstanceId = null;
		defaultValuesCacheInvalidationStamp = uint.MaxValue;
	}
}
