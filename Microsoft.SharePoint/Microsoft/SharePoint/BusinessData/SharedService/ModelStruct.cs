using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003750 RID: 14160
	[DataContract(Name = "ModelStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ModelStruct : MetadataObjectStruct
	{
		// Token: 0x06020C17 RID: 134167 RVA: 0x00B5B982 File Offset: 0x00B59B82
		internal ModelStruct()
		{
		}

		// Token: 0x06020C18 RID: 134168 RVA: 0x00B5B98A File Offset: 0x00B59B8A
		public ModelStruct(Model model)
			: base(model)
		{
		}

		// Token: 0x06020C19 RID: 134169 RVA: 0x00B5B993 File Offset: 0x00B59B93
		public ModelStruct(uint id, string name, bool isCached, int version, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
		}

		// Token: 0x1700A6E9 RID: 42729
		// (get) Token: 0x06020C1A RID: 134170 RVA: 0x00B5B9A2 File Offset: 0x00B59BA2
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return ModelAccessor.Value;
			}
		}

		// Token: 0x06020C1B RID: 134171 RVA: 0x00B5B9A9 File Offset: 0x00B59BA9
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.Model;
		}

		// Token: 0x06020C1C RID: 134172 RVA: 0x00B5B9B0 File Offset: 0x00B59BB0
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
		}
	}
}
