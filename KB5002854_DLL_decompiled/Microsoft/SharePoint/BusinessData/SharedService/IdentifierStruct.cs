using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "IdentifierStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class IdentifierStruct : MetadataObjectStruct
{
	[DataMember]
	private string typeName;

	[DataMember]
	private byte ordinalNumber;

	[DataMember]
	private uint entityId;

	public string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			typeName = value;
		}
	}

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

	internal override MetadataObjectAccessor Accessor => IdentifierAccessor.Value;

	internal IdentifierStruct()
	{
	}

	public IdentifierStruct(Identifier identifier)
		: base(identifier)
	{
		if (identifier == null)
		{
			throw new ArgumentNullException("identifier");
		}
		TypeName = identifier.Type.FullName;
		OrdinalNumber = identifier.OrdinalNumber;
		EntityId = identifier.Entity.Id;
	}

	public IdentifierStruct(uint id, string name, bool isCached, int version, string typeName, byte ordinalNumber, uint entityId, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		TypeName = typeName;
		OrdinalNumber = ordinalNumber;
		EntityId = entityId;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.Identifier;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		IdentifierStruct identifierStruct = (IdentifierStruct)IdentifierAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		entityId = identifierStruct.entityId;
	}
}
