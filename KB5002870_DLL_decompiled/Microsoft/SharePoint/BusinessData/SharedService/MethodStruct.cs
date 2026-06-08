using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "MethodStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MethodStruct : MetadataObjectStruct
{
	[DataMember]
	private bool isStatic;

	[DataMember]
	private string lobName;

	[DataMember]
	private uint entityId;

	public bool IsStatic
	{
		get
		{
			return isStatic;
		}
		set
		{
			isStatic = value;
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
			lobName = value;
		}
	}

	public uint EntityId
	{
		get
		{
			return entityId;
		}
		set
		{
			entityId = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => MethodAccessor.Value;

	internal MethodStruct()
	{
	}

	public MethodStruct(Method method)
		: base(method)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		IsStatic = method.IsStatic;
		LobName = method.LobName;
		EntityId = method.Entity.Id;
	}

	public MethodStruct(uint id, string name, bool isCached, int version, bool isStatic, string lobName, uint entityId, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		IsStatic = isStatic;
		LobName = lobName;
		EntityId = entityId;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.Method;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		entityId = methodStruct.entityId;
	}
}
