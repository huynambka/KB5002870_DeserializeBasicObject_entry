using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "MethodInstanceStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[KnownType(typeof(AssociationStruct))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MethodInstanceStruct : MetadataObjectStruct, IParseContextMethodInstance, IParseContextMetadataObject
{
	[DataMember]
	private MethodInstanceType methodInstanceType;

	[DataMember]
	private bool isDefault;

	[DataMember]
	private uint methodId;

	[DataMember]
	private uint returnTypeDescriptorId;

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

	public uint MethodId
	{
		get
		{
			return methodId;
		}
		set
		{
			methodId = value;
		}
	}

	public uint ReturnTypeDescriptorId
	{
		get
		{
			return returnTypeDescriptorId;
		}
		set
		{
			returnTypeDescriptorId = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => MethodInstanceAccessor.Value;

	internal MethodInstanceStruct()
	{
		MethodInstanceType = (MethodInstanceType)1;
	}

	public MethodInstanceStruct(MethodInstance mi)
		: base(mi)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (mi == null)
		{
			throw new ArgumentNullException("mi");
		}
		MethodInstanceType = mi.MethodInstanceType;
		IsDefault = mi.IsDefault;
		MethodId = mi.MethodId;
		if (mi.HasReturnTypeDescriptor)
		{
			ReturnTypeDescriptorId = mi.ReturnTypeDescriptor.Id;
		}
	}

	public MethodInstanceStruct(uint id, string name, bool isCached, int version, MethodInstanceType methodInstanceType, bool isDefault, uint methodId, uint returnTypeDescriptorId, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MethodInstanceType = methodInstanceType;
		IsDefault = isDefault;
		MethodId = methodId;
		ReturnTypeDescriptorId = returnTypeDescriptorId;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.MethodInstance;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		MethodInstanceStruct methodInstanceStruct = (MethodInstanceStruct)MethodInstanceAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		methodId = methodInstanceStruct.methodId;
	}
}
