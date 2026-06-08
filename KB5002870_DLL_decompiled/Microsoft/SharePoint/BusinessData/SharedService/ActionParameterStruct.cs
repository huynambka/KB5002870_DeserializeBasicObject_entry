using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "ActionParameterStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ActionParameterStruct : MetadataObjectStruct
{
	[DataMember]
	private byte index;

	[DataMember]
	private uint actionId;

	public byte Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public uint ActionId
	{
		get
		{
			return actionId;
		}
		set
		{
			actionId = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => ActionParameterAccessor.Value;

	internal ActionParameterStruct()
	{
	}

	public ActionParameterStruct(ActionParameter actionParameter)
		: base(actionParameter)
	{
		if (actionParameter == null)
		{
			throw new ArgumentNullException("actionParameter");
		}
		Index = actionParameter.Index;
		ActionId = actionParameter.Action.Id;
	}

	public ActionParameterStruct(uint id, string name, bool isCached, int version, Guid partitionId, byte index, uint actionId)
		: base(id, name, isCached, version, partitionId)
	{
		Index = index;
		ActionId = actionId;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.ActionParameter;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
		ActionParameterStruct actionParameterStruct = (ActionParameterStruct)ActionParameterAccessor.Value.GetMetadataObjectById(base.Id, base.PartitionId, dbSessionWrapper);
		actionId = actionParameterStruct.actionId;
	}
}
