using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[DataContract(Name = "AdministrationMetadataCatalogStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AdministrationMetadataCatalogStruct : MetadataObjectStruct
{
	internal override MetadataObjectAccessor Accessor => ApplicationRegistryAccessor.Value;

	internal AdministrationMetadataCatalogStruct()
	{
	}

	public AdministrationMetadataCatalogStruct(AdministrationMetadataCatalog adminCatalog)
		: base(adminCatalog)
	{
	}

	public AdministrationMetadataCatalogStruct(uint id, string name, bool isCached, int version, Guid partitionId)
		: base(id, name, isCached, version, partitionId)
	{
	}

	internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
	{
		return type == MetadataObjectConstants.MetadataObjectType.ApplicationRegistry;
	}

	internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
	{
	}
}
