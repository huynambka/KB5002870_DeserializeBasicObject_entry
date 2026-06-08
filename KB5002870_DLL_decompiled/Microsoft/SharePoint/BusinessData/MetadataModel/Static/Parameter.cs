using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class Parameter : MetadataObject, IParameterInternal, IParameter, IMetadataObject, IMetadataStruct
{
	internal const string MethodFieldName = "method";

	internal const string RootTypeDescriptorIdFieldName = "rootTypeDescriptorId";

	internal const string OrdinalNumberFieldName = "ordinalNumber";

	internal const string DirectionFieldName = "direction";

	internal const string TypeReflectorFieldName = "typeReflector";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte ordinalNumber;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private DirectionType direction;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private ITypeReflector typeReflector;

	private ITypeReflector innerTypeReflector;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Method method;

	private uint methodObjectCacheInvalidationStamp;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint rootTypeDescriptorId;

	private TypeDescriptor rootTypeDescriptor;

	private uint rootTypeDescriptorRelationshipCacheInvalidationStamp;

	private uint rootTypeDescriptorObjectCacheInvalidationStamp;

	private bool ruleInitialized;

	private bool rootRuleConsidered;

	public DirectionType Direction => direction;

	public byte OrdinalNumber => ordinalNumber;

	public ITypeReflector TypeReflector
	{
		get
		{
			if (!ruleInitialized && !rootRuleConsidered)
			{
				ITypeDescriptorInternal typeDescriptorInternal = GetRootTypeDescriptor() as ITypeDescriptorInternal;
				ILobSystem lobSystem = GetMethod().GetDataClass().GetLobSystem();
				if (typeDescriptorInternal.DoesChildrenContainRules || typeDescriptorInternal.Rules != null || RuleInterpretingTypeReflector.HasRulesForSystem((ILobSystemStruct)(object)lobSystem, ((IMetadataObject)lobSystem).GetProperties()))
				{
					innerTypeReflector = typeReflector;
					typeReflector = (ITypeReflector)(object)new RuleInterpretingTypeReflector(typeReflector, (ILobSystemStruct)(object)lobSystem, ((IMetadataObject)lobSystem).GetProperties());
					ruleInitialized = true;
				}
				rootRuleConsidered = true;
			}
			return typeReflector;
		}
	}

	internal ITypeReflector InnerTypeReflector
	{
		get
		{
			if (innerTypeReflector == null)
			{
				innerTypeReflector = typeReflector;
			}
			return innerTypeReflector;
		}
	}

	internal Parameter(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal static Parameter GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
	{
		return (Parameter)materializerFactory.CreateParameterMaterializer().GetById(metadataObjectId);
	}

	public IMethod GetMethod()
	{
		IMethodMaterializer methodMaterializer = base.MaterializerFactory.CreateMethodMaterializer();
		if (methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodObjectCacheInvalidationStamp != methodMaterializer.ObjectCacheInvalidationStamp)
				{
					method = (Method)methodMaterializer.GetById(Convert.ToUInt32(method.Id, CultureInfo.InvariantCulture));
					methodObjectCacheInvalidationStamp = methodMaterializer.ObjectCacheInvalidationStamp;
				}
			}
		}
		return (IMethod)(object)method;
	}

	public ITypeDescriptor GetRootTypeDescriptor()
	{
		ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
		if (rootTypeDescriptorId == 0 || rootTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (rootTypeDescriptorId == 0 || rootTypeDescriptorRelationshipCacheInvalidationStamp != typeDescriptorMaterializer.RelationshipCacheInvalidationStamp)
				{
					rootTypeDescriptorId = typeDescriptorMaterializer.GetRootTypeDescriptorId((uint)base.Id);
					rootTypeDescriptorRelationshipCacheInvalidationStamp = typeDescriptorMaterializer.RelationshipCacheInvalidationStamp;
				}
			}
		}
		if (rootTypeDescriptorId != 0)
		{
			if (rootTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (syncRoot1)
				{
					if (rootTypeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						rootTypeDescriptor = (TypeDescriptor)typeDescriptorMaterializer.GetById(Convert.ToUInt32(rootTypeDescriptorId, CultureInfo.InvariantCulture));
						rootTypeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
						rootRuleConsidered = false;
					}
				}
			}
			return (ITypeDescriptor)(object)rootTypeDescriptor;
		}
		return null;
	}

	public object CreateDefaultInstance(IMethodInstance forMethodInstance)
	{
		return ParameterRuntime.Instance.CreateDefaultInstance((IParameter)(object)this, forMethodInstance);
	}

	object IParameterInternal.CreateDefaultInstanceInternal(IMethodInstance forMethodInstance)
	{
		return ParameterRuntime.Instance.CreateDefaultInstanceInternal((IParameter)(object)this, forMethodInstance);
	}

	protected new void Initialize()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		method = null;
		methodObjectCacheInvalidationStamp = uint.MaxValue;
		rootTypeDescriptor = null;
		rootTypeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
		rootTypeDescriptorRelationshipCacheInvalidationStamp = uint.MaxValue;
		typeReflector = null;
		direction = (DirectionType)1;
		ordinalNumber = 0;
	}
}
