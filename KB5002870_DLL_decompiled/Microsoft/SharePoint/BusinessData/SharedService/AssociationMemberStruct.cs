using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "AssociationMemberStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AssociationMemberStruct
{
	[DataMember]
	private uint associationId;

	[DataMember]
	private uint entityId;

	[DataMember]
	private byte role;

	[DataMember]
	private string _entityName;

	[DataMember]
	private string _entityNamespace;

	[DataMember]
	private Guid partitionId;

	public uint AssociationId
	{
		get
		{
			return associationId;
		}
		set
		{
			associationId = value;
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

	public byte Role
	{
		get
		{
			return role;
		}
		set
		{
			role = value;
		}
	}

	public string _EntityName
	{
		get
		{
			return _entityName;
		}
		set
		{
			_entityName = value;
		}
	}

	public string _EntityNamespace
	{
		get
		{
			return _entityNamespace;
		}
		set
		{
			_entityNamespace = value;
		}
	}

	public Guid PartitionId
	{
		get
		{
			return partitionId;
		}
		set
		{
			partitionId = value;
		}
	}

	public AssociationMemberStruct(uint associationId, uint entityId, byte role, string _entityName, string _entityNamespace, Guid partitionId)
	{
		AssociationId = associationId;
		EntityId = entityId;
		Role = role;
		_EntityName = _entityName;
		_EntityNamespace = _entityNamespace;
		PartitionId = partitionId;
	}
}
