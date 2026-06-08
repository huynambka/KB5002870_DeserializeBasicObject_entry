using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "ActionStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ActionStruct : MetadataObjectStruct
{
	[DataMember]
	private byte position;

	[DataMember]
	private bool isOpenedInNewWindow;

	[DataMember]
	private string imageUrl;

	[DataMember]
	private string url;

	[DataMember]
	private uint entityId;

	public byte Position
	{
		get
		{
			return position;
		}
		set
		{
			position = value;
		}
	}

	public bool IsOpenedInNewWindow
	{
		get
		{
			return isOpenedInNewWindow;
		}
		set
		{
			isOpenedInNewWindow = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return imageUrl;
		}
		set
		{
			imageUrl = value;
		}
	}

	public string Url
	{
		get
		{
			return url;
		}
		set
		{
			url = value;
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

	internal override MetadataObjectAccessor Accessor => ActionAccessor.Value;

	internal ActionStruct()
	{
	}

	public ActionStruct(Microsoft.SharePoint.BusinessData.Administration.Action action)
		: base(action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		Position = action.Position;
		IsOpenedInNewWindow = action.IsOpenedInNewWindow;
		ImageUrl = action.ImageUrl;
		Url = action.Url;
		EntityId = action.Entity.Id;
	}

	public ActionStruct(uint id, string name, bool isCached, int version, Guid partitionId, byte position, bool isOpenedInNewWindow, string imageUrl, string url, uint entityId)
		: base(id, name, isCached, version, partitionId)
	{
		Position = position;
		IsOpenedInNewWindow = isOpenedInNewWindow;
		ImageUrl = imageUrl;
		Url = url;
		EntityId = entityId;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.Action;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		ActionStruct actionStruct = (ActionStruct)ActionAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		entityId = actionStruct.entityId;
	}
}
