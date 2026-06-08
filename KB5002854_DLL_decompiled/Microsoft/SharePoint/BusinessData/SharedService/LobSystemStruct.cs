using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "LobSystemStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LobSystemStruct : MetadataObjectStruct, IParseContextLobSystem, IParseContextMetadataObject
{
	[DataMember]
	private SystemType systemType;

	public SystemType SystemType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return systemType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			systemType = value;
		}
	}

	internal override MetadataObjectAccessor Accessor => LobSystemAccessor.Value;

	internal LobSystemStruct()
	{
		SystemType = (SystemType)1;
	}

	public LobSystemStruct(LobSystem lobSystem)
		: base(lobSystem)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		SystemType = lobSystem.SystemType;
	}

	public LobSystemStruct(uint id, string name, bool isCached, int version, SystemType systemType, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		SystemType = systemType;
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.LobSystem;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
	}
}
