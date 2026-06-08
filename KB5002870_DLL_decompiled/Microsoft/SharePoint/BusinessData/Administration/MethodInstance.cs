using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MethodInstance : IndividuallySecurableMetadataObject
{
	private uint methodId;

	private uint returnTypeDescriptorId;

	private bool isDefault;

	private MethodInstanceType methodInstanceType;

	public uint MethodId => methodId;

	public Method Method => Method.GetById(methodId, MetadataCatalog);

	public MethodInstanceType MethodInstanceType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return methodInstanceType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			methodInstanceType = value;
		}
	}

	public bool IsDefault
	{
		get
		{
			return isDefault;
		}
		set
		{
			isDefault = value;
		}
	}

	public bool HasReturnTypeDescriptor => returnTypeDescriptorId != 0;

	public virtual TypeDescriptor ReturnTypeDescriptor
	{
		get
		{
			if (returnTypeDescriptorId != 0)
			{
				return TypeDescriptor.GetById(returnTypeDescriptorId, MetadataCatalog);
			}
			throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), "ReturnTypeDescriptor");
		}
		set
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Invalid comparison between Unknown and I4
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Invalid comparison between Unknown and I4
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Invalid comparison between Unknown and I4
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Invalid comparison between Unknown and I4
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Invalid comparison between Unknown and I4
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Invalid comparison between Unknown and I4
			if (value != null)
			{
				if (value.Parameter.Method != null && value.Parameter.Method.Id != methodId)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadReturnTypeDescriptor"), new object[2] { base.Name, base.Id }));
				}
				returnTypeDescriptorId = value.Id;
			}
			else
			{
				if ((int)MethodInstanceType != 14 && (int)MethodInstanceType != 8 && (int)MethodInstanceType != 10 && (int)MethodInstanceType != 15 && (int)MethodInstanceType != 4 && (int)MethodInstanceType != 9)
				{
					throw new ArgumentNullException("value");
				}
				returnTypeDescriptorId = 0u;
			}
		}
	}

	internal MethodInstance(uint id, string name, bool isCached, int version, uint methodId, MethodInstanceType methodInstanceType, uint returnTypeDescriptorId, bool isDefault, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		this.methodId = methodId;
		if (this.methodId == 0)
		{
			throw new ArgumentOutOfRangeException("methodId");
		}
		MethodInstanceType = methodInstanceType;
		this.returnTypeDescriptorId = returnTypeDescriptorId;
		this.isDefault = isDefault;
	}

	public static MethodInstance GetById(uint id, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		MethodInstanceStruct methodInstanceById = metadataCatalog.ServiceApplicationProxy.GetMethodInstanceById(id, performErrorCheck: true, metadataCatalog.PartitionId);
		return CreateFrom(methodInstanceById, metadataCatalog);
	}

	internal static MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, bool isDefault, Method method, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "MethodInstance" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "MethodInstance" }), "name");
		}
		if (returnTypeDescriptor != null && (int)returnTypeDescriptor.Parameter.Direction == 1)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MethodInstanceAdmin_BadDirection"), "returnTypeDescriptor");
		}
		uint num = returnTypeDescriptor?.Id ?? 0;
		MethodInstanceStruct rawValues = new MethodInstanceStruct(0u, name, isCached, 0, type, isDefault, method.Id, num, metadataCatalog.PartitionId);
		MethodInstanceStruct methodInstanceStruct = (MethodInstanceStruct)metadataCatalog.ServiceApplicationProxy.Create(rawValues, method.CreateStruct());
		metadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom(methodInstanceStruct, metadataCatalog);
	}

	public override void Read()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		MethodInstanceStruct methodInstanceById = MetadataCatalog.ServiceApplicationProxy.GetMethodInstanceById(base.Id, performErrorCheck: true, MetadataCatalog.PartitionId);
		ReadCommon(methodInstanceById);
		MethodInstanceType = methodInstanceById.MethodInstanceType;
		if (methodInstanceById.ReturnTypeDescriptorId != 0)
		{
			ReturnTypeDescriptor = TypeDescriptor.CreateFrom(MetadataCatalog.ServiceApplicationProxy.GetTypeDescriptorById(methodInstanceById.ReturnTypeDescriptorId, performErrorCheck: true, methodInstanceById.PartitionId), MetadataCatalog);
		}
		IsDefault = methodInstanceById.IsDefault;
		if (methodId != methodInstanceById.MethodId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_DirectDbAccess"), new object[2] { "Method", "MethodInstance" }));
		}
	}

	public static MethodInstance MergeXml(string xml, out string[] errors, PackageContents packageContents, Method method, string settingId)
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
		MetadataObjectStruct mergedStruct = new MethodInstanceStruct();
		method.MetadataCatalog.ServiceApplicationProxy.MergeXml(xml, out errors, packageContents, method.CreateStruct(), ref mergedStruct, settingId);
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((MethodInstanceStruct)mergedStruct, method.MetadataCatalog);
	}

	public static MethodInstance ReadXml(string xml, out string[] errors, PackageContents packageContents, Method method)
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
		MetadataObjectStruct readStruct = new MethodInstanceStruct();
		method.MetadataCatalog.ServiceApplicationProxy.ReadXml(xml, out errors, packageContents, method.CreateStruct(), ref readStruct);
		method.MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return CreateFrom((MethodInstanceStruct)readStruct, method.MetadataCatalog);
	}

	internal static MethodInstance CreateFrom(MethodInstanceStruct methodInstanceStruct, AdministrationMetadataCatalog metadataCatalog)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new MethodInstance(methodInstanceStruct.Id, methodInstanceStruct.Name, methodInstanceStruct.IsCached, methodInstanceStruct.ObjectVersion, methodInstanceStruct.MethodId, methodInstanceStruct.MethodInstanceType, methodInstanceStruct.ReturnTypeDescriptorId, methodInstanceStruct.IsDefault, metadataCatalog);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new MethodInstanceStruct(this);
	}
}
