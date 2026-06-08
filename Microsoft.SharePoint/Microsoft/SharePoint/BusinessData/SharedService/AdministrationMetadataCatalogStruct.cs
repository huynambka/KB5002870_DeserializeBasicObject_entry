using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200373A RID: 14138
	[DataContract(Name = "AdministrationMetadataCatalogStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AdministrationMetadataCatalogStruct : MetadataObjectStruct
	{
		// Token: 0x06020B33 RID: 133939 RVA: 0x00B59BE1 File Offset: 0x00B57DE1
		internal AdministrationMetadataCatalogStruct()
		{
		}

		// Token: 0x06020B34 RID: 133940 RVA: 0x00B59BE9 File Offset: 0x00B57DE9
		public AdministrationMetadataCatalogStruct(AdministrationMetadataCatalog adminCatalog)
			: base(adminCatalog)
		{
		}

		// Token: 0x06020B35 RID: 133941 RVA: 0x00B59BF2 File Offset: 0x00B57DF2
		public AdministrationMetadataCatalogStruct(uint id, string name, bool isCached, int version, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
		}

		// Token: 0x1700A695 RID: 42645
		// (get) Token: 0x06020B36 RID: 133942 RVA: 0x00B59C01 File Offset: 0x00B57E01
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return ApplicationRegistryAccessor.Value;
			}
		}

		// Token: 0x06020B37 RID: 133943 RVA: 0x00B59C08 File Offset: 0x00B57E08
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.ApplicationRegistry;
		}

		// Token: 0x06020B38 RID: 133944 RVA: 0x00B59C0E File Offset: 0x00B57E0E
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
		}
	}
}
