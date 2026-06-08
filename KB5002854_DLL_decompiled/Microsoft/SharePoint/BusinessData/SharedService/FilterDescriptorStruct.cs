using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "FilterDescriptorStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FilterDescriptorStruct : MetadataObjectStruct
{
	[DataMember]
	private string filterField;

	[DataMember]
	private FilterType filterType;

	[DataMember]
	private uint methodId;

	public string FilterField
	{
		get
		{
			return filterField;
		}
		set
		{
			filterField = value;
		}
	}

	public FilterType FilterType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return filterType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			filterType = value;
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

	internal override MetadataObjectAccessor Accessor => FilterDescriptorAccessor.Value;

	internal FilterDescriptorStruct()
	{
	}

	public FilterDescriptorStruct(FilterDescriptor filterDescriptor)
		: base(filterDescriptor)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (filterDescriptor == null)
		{
			throw new ArgumentNullException("filterDescriptor");
		}
		FilterType = filterDescriptor.Type;
		FilterField = filterDescriptor.FilterField;
		MethodId = filterDescriptor.Method.Id;
	}

	public FilterDescriptorStruct(uint id, string name, bool isCached, int version, string filterField, FilterType filterType, uint methodId, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		FilterType = filterType;
		FilterField = filterField;
		MethodId = methodId;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.FilterDescriptor;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		FilterDescriptorStruct filterDescriptorStruct = (FilterDescriptorStruct)FilterDescriptorAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		methodId = filterDescriptorStruct.methodId;
	}
}
