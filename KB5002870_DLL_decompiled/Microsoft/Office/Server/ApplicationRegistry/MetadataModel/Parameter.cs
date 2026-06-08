using System;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Parameter : MetadataObject
{
	internal const string MethodIdFieldName = "methodId";

	internal const string RootTypeDescriptorIdFieldName = "rootTypeDescriptorId";

	internal const string OrdinalNumberFieldName = "ordinalNumber";

	internal const string DirectionFieldName = "direction";

	internal const string TypeReflectorFieldName = "typeReflector";

	private static IMethodMaterializer methodMaterializer = MaterializerFactory.CreateMethodMaterializer();

	private static IParameterMaterializer parameterMaterializer = MaterializerFactory.CreateParameterMaterializer();

	private static ITypeDescriptorMaterializer typeDescriptorMaterializer = MaterializerFactory.CreateTypeDescriptorMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private byte ordinalNumber;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private DirectionType direction;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private ITypeReflector typeReflector;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint methodId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint rootTypeDescriptorId;

	private uint rootTypeDescriptorCacheInvalidationStamp;

	public DirectionType Direction => direction;

	public byte OrdinalNumber => ordinalNumber;

	public ITypeReflector TypeReflector => typeReflector;

	internal Parameter()
	{
		Initialize();
	}

	public static Parameter GetById(uint metadataObjectId)
	{
		return (Parameter)parameterMaterializer.GetById(metadataObjectId);
	}

	public Method GetMethod()
	{
		return (Method)methodMaterializer.GetById(methodId);
	}

	public TypeDescriptor GetRootTypeDescriptor()
	{
		if (rootTypeDescriptorId == 0 || rootTypeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (rootTypeDescriptorId == 0 || rootTypeDescriptorCacheInvalidationStamp != typeDescriptorMaterializer.CacheInvalidationStamp)
				{
					rootTypeDescriptorId = typeDescriptorMaterializer.GetRootTypeDescriptorId(base.Id);
					rootTypeDescriptorCacheInvalidationStamp = typeDescriptorMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return (TypeDescriptor)typeDescriptorMaterializer.GetById(rootTypeDescriptorId);
	}

	public object CreateDefaultInstance(MethodInstance forMethodInstance)
	{
		if (forMethodInstance == null)
		{
			throw new ArgumentNullException("forMethodInstance");
		}
		if (Direction == DirectionType.Out || Direction == DirectionType.Return)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8951));
		}
		if (forMethodInstance.GetMethod().Id == GetMethod().Id)
		{
			return CreateDefaultInstanceInternal(forMethodInstance);
		}
		throw new ArgumentException(StringResourceManager.GetString((LocStringId)8952), "forMethodInstance");
	}

	internal object CreateDefaultInstanceInternal(MethodInstance forMethodInstance)
	{
		return TypeReflector.Instantiate(GetRootTypeDescriptor(), forMethodInstance);
	}

	protected new void Initialize()
	{
		methodId = 0u;
		rootTypeDescriptorId = 0u;
		typeReflector = null;
		direction = DirectionType.In;
		ordinalNumber = 0;
	}
}
