using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "ModelStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ModelStruct : MetadataObjectStruct
{
	internal override MetadataObjectAccessor Accessor => ModelAccessor.Value;

	internal ModelStruct()
	{
	}

	public ModelStruct(Model model)
		: base(model)
	{
	}

	public ModelStruct(uint id, string name, bool isCached, int version, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.Model;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
	}
}
