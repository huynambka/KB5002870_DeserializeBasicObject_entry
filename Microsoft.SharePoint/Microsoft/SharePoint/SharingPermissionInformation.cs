using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E4B RID: 7755
	[ClientCallableType(Name = "SharingPermissionInformation", ServerTypeId = "1A97A9B7-5F9F-4DA3-9402-48324BCB9D9F", IsBeta = true)]
	internal class SharingPermissionInformation
	{
		// Token: 0x17005C64 RID: 23652
		// (get) Token: 0x06013224 RID: 78372 RVA: 0x0075DBEA File Offset: 0x0075BDEA
		// (set) Token: 0x06013225 RID: 78373 RVA: 0x0075DBF2 File Offset: 0x0075BDF2
		[ClientCallableProperty(SetProperty = false)]
		internal SharingPermissionKind PermissionKind { get; set; }

		// Token: 0x17005C65 RID: 23653
		// (get) Token: 0x06013226 RID: 78374 RVA: 0x0075DBFB File Offset: 0x0075BDFB
		// (set) Token: 0x06013227 RID: 78375 RVA: 0x0075DC03 File Offset: 0x0075BE03
		[ClientCallableProperty(SetProperty = false)]
		internal string PermissionName { get; set; }

		// Token: 0x17005C66 RID: 23654
		// (get) Token: 0x06013228 RID: 78376 RVA: 0x0075DC0C File Offset: 0x0075BE0C
		// (set) Token: 0x06013229 RID: 78377 RVA: 0x0075DC14 File Offset: 0x0075BE14
		[ClientCallableProperty(SetProperty = false)]
		internal SPRoleType PermissionRoleType { get; set; }

		// Token: 0x17005C67 RID: 23655
		// (get) Token: 0x0601322A RID: 78378 RVA: 0x0075DC1D File Offset: 0x0075BE1D
		// (set) Token: 0x0601322B RID: 78379 RVA: 0x0075DC25 File Offset: 0x0075BE25
		[ClientCallableProperty(SetProperty = false)]
		internal string PermissionId { get; set; }

		// Token: 0x17005C68 RID: 23656
		// (get) Token: 0x0601322C RID: 78380 RVA: 0x0075DC2E File Offset: 0x0075BE2E
		// (set) Token: 0x0601322D RID: 78381 RVA: 0x0075DC36 File Offset: 0x0075BE36
		[ClientCallableProperty(SetProperty = false)]
		internal string PermissionDescription { get; set; }

		// Token: 0x17005C69 RID: 23657
		// (get) Token: 0x0601322E RID: 78382 RVA: 0x0075DC3F File Offset: 0x0075BE3F
		// (set) Token: 0x0601322F RID: 78383 RVA: 0x0075DC47 File Offset: 0x0075BE47
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsDefaultPermission { get; set; }

		// Token: 0x06013230 RID: 78384 RVA: 0x0075DC50 File Offset: 0x0075BE50
		internal SharingPermissionInformation(SharingPermissionKind type, string name, string id)
		{
			this.PermissionKind = type;
			this.PermissionName = name;
			this.PermissionId = id;
		}

		// Token: 0x06013231 RID: 78385 RVA: 0x0075DC6D File Offset: 0x0075BE6D
		internal SharingPermissionInformation(SharingPermissionKind type, string name, string id, string description)
			: this(type, name, id)
		{
			this.PermissionDescription = description;
		}

		// Token: 0x06013232 RID: 78386 RVA: 0x0075DC80 File Offset: 0x0075BE80
		internal SharingPermissionInformation(SharingPermissionKind type, string name, string id, string description, SPRoleType roleType)
			: this(type, name, id)
		{
			this.PermissionDescription = description;
			this.PermissionRoleType = roleType;
		}

		// Token: 0x06013233 RID: 78387 RVA: 0x0075DC9B File Offset: 0x0075BE9B
		internal SharingPermissionInformation(SharingPermissionKind type, string name, string id, string description, bool IsDefaultPermission)
			: this(type, name, id, description)
		{
			this.IsDefaultPermission = IsDefaultPermission;
		}
	}
}
