using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Parameter : AccessControlledMetadataObject
{
	private uint methodId;

	private byte ordinalNumber;

	private uint rootTypeDescriptorId;

	private DirectionType direction;

	public Method Method => Method.GetById(methodId, MetadataCatalog);

	public byte OrdinalNumber
	{
		get
		{
			return ordinalNumber;
		}
		set
		{
			ordinalNumber = value;
		}
	}

	public TypeDescriptor RootTypeDescriptor
	{
		get
		{
			TypeDescriptorStruct rootTypeDescriptorForParameter = MetadataCatalog.ServiceApplicationProxy.GetRootTypeDescriptorForParameter(base.Id, MetadataCatalog.PartitionId);
			if (rootTypeDescriptorForParameter != null)
			{
				rootTypeDescriptorId = rootTypeDescriptorForParameter.Id;
				return TypeDescriptor.GetById(rootTypeDescriptorId, MetadataCatalog);
			}
			rootTypeDescriptorId = 0u;
			return null;
		}
	}

	public DirectionType Direction
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return direction;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			direction = value;
		}
	}

	internal Type TypeReflectorType
	{
		get
		{
			try
			{
				return Type.GetType(MetadataCatalog.ServiceApplicationProxy.GetTypeReflectorTypeNameForParameter((ParameterStruct)CreateStruct()), throwOnError: true);
			}
			catch (TypeLoadException)
			{
				throw new InvalidMetadataPropertyException("TypeReflectorTypeName", base.Name, GetType());
			}
			catch (FileNotFoundException)
			{
				throw new InvalidMetadataPropertyException("TypeReflectorTypeName", base.Name, GetType());
			}
			catch (FileLoadException)
			{
				throw new InvalidMetadataPropertyException("TypeReflectorTypeName", base.Name, GetType());
			}
		}
	}

	internal Parameter(uint id, string name, bool isCached, int version, uint methodId, byte ordinalNumber, DirectionType direction, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		this.methodId = methodId;
		if (this.methodId == 0)
		{
			throw new ArgumentOutOfRangeException("methodId");
		}
		OrdinalNumber = ordinalNumber;
		Direction = direction;
	}

	public TypeDescriptor GetTypeDescriptorByNameAndLevel(string name, int level)
	{
		TypeDescriptorStruct[] typeDescriptorsByNameAndLevelForParameter = MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorsByNameAndLevelForParameter(name, base.Id, level, MetadataCatalog.PartitionId);
		if (typeDescriptorsByNameAndLevelForParameter.Length == 0 || (level < 0 && typeDescriptorsByNameAndLevelForParameter.Length > 1))
		{
			throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NotFoundByNameAndLevel"), new object[2]
			{
				(level < 0) ? "?" : level.ToString(CultureInfo.CurrentCulture),
				name
			}));
		}
		if (typeDescriptorsByNameAndLevelForParameter.Length == 1 && level < 0)
		{
			return TypeDescriptor.CreateFrom(typeDescriptorsByNameAndLevelForParameter[0], MetadataCatalog);
		}
		TypeDescriptorStruct[] array = typeDescriptorsByNameAndLevelForParameter;
		foreach (TypeDescriptorStruct typeDescriptorStruct in array)
		{
			if (Convert.ToInt32(MetadataCatalog.ServiceApplicationProxy.GetLevelForTypeDescriptor(typeDescriptorStruct)) == level)
			{
				return TypeDescriptor.CreateFrom(typeDescriptorStruct, MetadataCatalog);
			}
		}
		throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NotFoundByNameAndLevel"), new object[2]
		{
			(level < 0) ? "?" : level.ToString(CultureInfo.CurrentCulture),
			name
		}));
	}

	public TypeDescriptor FindRootTypeDescriptor()
	{
		TypeDescriptorStruct rootTypeDescriptorForParameter = MetadataCatalog.ServiceApplicationProxy.GetRootTypeDescriptorForParameter(base.Id, MetadataCatalog.PartitionId);
		if (rootTypeDescriptorForParameter != null)
		{
			return TypeDescriptor.CreateFrom(rootTypeDescriptorForParameter, MetadataCatalog);
		}
		return null;
	}

	public TypeDescriptor CreateRootTypeDescriptor(string name, bool isCached, string typeName, string lobName, IdentifierReference identifierReference, FilterDescriptor filterDescriptor, TypeDescriptorFlags flags, AssociationReference associationReference, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		return TypeDescriptor.Create(name, isCached, typeName, lobName, identifierReference, filterDescriptor, flags, associationReference, this, null, metadataCatalog);
	}

	public bool IsReturnParameter()
	{
		return MetadataCatalog.ServiceApplicationProxy.IsParameterReferencedByMethodInstance(base.Id, MetadataCatalog.PartitionId);
	}

	public static Parameter GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		ParameterStruct parameterById = metadataCatalog.ServiceApplicationProxy.GetParameterById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(parameterById, metadataCatalog);
	}

	internal static Parameter Create(string name, bool isCached, DirectionType direction, Method method, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "Parameter" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "Parameter" }), "name");
		}
		if (!Enum.IsDefined(typeof(DirectionType), direction))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_DirectionInvalidException"), "direction");
		}
		ParameterStruct rawValues = new ParameterStruct(0u, name, isCached, 0, 0, direction, method.Id, 0u, metadataCatalog.PartitionId);
		ParameterStruct parameterStruct = (ParameterStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, method.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(parameterStruct, metadataCatalog);
	}

	public override void Read()
	{
		ParameterStruct parameterById = MetadataCatalog.ServiceApplicationProxy.GetParameterById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(parameterById);
		if (methodId != parameterById.MethodId)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Parameter_MethodChanged"));
		}
	}

	public static Parameter MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct mergedStruct = new ParameterStruct();
		method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref mergedStruct, settingId);
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((ParameterStruct)mergedStruct, method.MetadataCatalog);
	}

	public static Parameter ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		MetadataObjectStruct readStruct = new ParameterStruct();
		method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref readStruct);
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((ParameterStruct)readStruct, method.MetadataCatalog);
	}

	internal static Parameter CreateFrom(ParameterStruct parameterStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		return new Parameter(parameterStruct.Id, parameterStruct.Name, parameterStruct.IsCached, parameterStruct.ObjectVersion, parameterStruct.MethodId, parameterStruct.OrdinalNumber, parameterStruct.Direction, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new ParameterStruct(this);
	}
}
