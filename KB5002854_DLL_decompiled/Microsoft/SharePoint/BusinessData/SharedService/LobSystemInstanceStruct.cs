using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "LobSystemInstanceStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LobSystemInstanceStruct : MetadataObjectStruct
{
	[DataMember]
	private uint lobSystemId;

	public uint LobSystemId
	{
		get
		{
			return lobSystemId;
		}
		set
		{
			lobSystemId = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => LobSystemInstanceAccessor.Value;

	internal LobSystemInstanceStruct()
	{
	}

	public LobSystemInstanceStruct(LobSystemInstance lsi)
		: base(lsi)
	{
		if (lsi == null)
		{
			throw new ArgumentNullException("lsi");
		}
		LobSystemId = lsi.LobSystemId;
	}

	public LobSystemInstanceStruct(uint id, string name, bool isCached, int version, uint lobSystemId, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		LobSystemId = lobSystemId;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.LobSystemInstance;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		LobSystemInstanceStruct lobSystemInstanceStruct = (LobSystemInstanceStruct)LobSystemInstanceAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		lobSystemId = lobSystemInstanceStruct.lobSystemId;
	}
}
