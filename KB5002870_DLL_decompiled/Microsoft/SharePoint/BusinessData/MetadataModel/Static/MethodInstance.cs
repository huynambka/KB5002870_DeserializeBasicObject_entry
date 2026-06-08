using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class MethodInstance : AccessControlledMetadataObject, IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
{
	internal const string MethodFieldName = "method";

	internal const string ReturnTypeDescriptorIdFieldName = "returnTypeDescriptorId";

	internal const string MethodInstanceTypeFieldName = "methodInstanceType";

	internal const string IsDefaultFieldName = "isDefault";

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private MethodInstanceType methodInstanceType;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isDefault;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint returnTypeDescriptorId;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private Method method;

	private uint methodObjectCacheInvalidationStamp;

	private TypeDescriptor returnTypeDescriptor;

	private uint typeDescriptorObjectCacheInvalidationStamp;

	public MethodInstanceType MethodInstanceType => methodInstanceType;

	public bool HasReturnTypeDescriptor => returnTypeDescriptorId != 0;

	public bool IsDefault => isDefault;

	internal MethodInstance(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
		Initialize();
	}

	internal static MethodInstance GetById(uint methodInstanceId, MaterializerFactory materializerFactory)
	{
		return (MethodInstance)materializerFactory.CreateMethodInstanceMaterializer().GetById(methodInstanceId);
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

	public IFilterCollection GetFilters()
	{
		return GetMethod().GetFilters((IMethodInstance)(object)this);
	}

	public ITypeDescriptor GetReturnTypeDescriptor()
	{
		if (returnTypeDescriptorId != 0)
		{
			ITypeDescriptorMaterializer typeDescriptorMaterializer = base.MaterializerFactory.CreateTypeDescriptorMaterializer();
			if (typeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (syncRoot1)
				{
					if (typeDescriptorObjectCacheInvalidationStamp != typeDescriptorMaterializer.ObjectCacheInvalidationStamp)
					{
						returnTypeDescriptor = (TypeDescriptor)typeDescriptorMaterializer.GetById(returnTypeDescriptorId);
						typeDescriptorObjectCacheInvalidationStamp = typeDescriptorMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return (ITypeDescriptor)(object)returnTypeDescriptor;
		}
		return null;
	}

	protected new void Initialize()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		method = null;
		methodObjectCacheInvalidationStamp = uint.MaxValue;
		returnTypeDescriptorId = 0u;
		returnTypeDescriptor = null;
		typeDescriptorObjectCacheInvalidationStamp = uint.MaxValue;
		methodInstanceType = (MethodInstanceType)4;
		isDefault = false;
	}

	protected override MetadataObjectStruct CreateStruct()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return new MethodInstanceStruct(Convert.ToUInt32(base.Id), base.Name, base.IsCached, 0, MethodInstanceType, IsDefault, Convert.ToUInt32(method.Id, CultureInfo.InvariantCulture), returnTypeDescriptorId, base.MetadataCatalog.PartitionId);
	}
}
