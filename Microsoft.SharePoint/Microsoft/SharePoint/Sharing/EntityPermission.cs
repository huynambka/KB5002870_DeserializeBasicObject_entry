using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E2E RID: 7726
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "6C146C91-E313-46EC-ADA6-BC22C368327E", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class EntityPermission
	{
		// Token: 0x06013109 RID: 78089 RVA: 0x0075BC6F File Offset: 0x00759E6F
		internal EntityPermission(SPUserPermissionResult permission)
		{
			if (permission == null)
			{
				throw new ArgumentNullException("Permission cannot be null");
			}
			this.m_entityPermission = permission;
		}

		// Token: 0x17005BE4 RID: 23524
		// (get) Token: 0x0601310A RID: 78090 RVA: 0x0075BC8C File Offset: 0x00759E8C
		[ClientCallableProperty(Name = "inputEntity", SetProperty = false)]
		internal string InputEntity
		{
			get
			{
				return this.m_entityPermission.InputEntity;
			}
		}

		// Token: 0x17005BE5 RID: 23525
		// (get) Token: 0x0601310B RID: 78091 RVA: 0x0075BC99 File Offset: 0x00759E99
		[ClientCallableProperty(Name = "resolvedEntity", SetProperty = false)]
		internal string ResolvedEntity
		{
			get
			{
				return this.m_entityPermission.ResolvedEntity;
			}
		}

		// Token: 0x17005BE6 RID: 23526
		// (get) Token: 0x0601310C RID: 78092 RVA: 0x0075BCA6 File Offset: 0x00759EA6
		[ClientCallableProperty(Name = "hasAccess", SetProperty = false)]
		internal bool HasAccess
		{
			get
			{
				return this.m_entityPermission.HasAccess;
			}
		}

		// Token: 0x17005BE7 RID: 23527
		// (get) Token: 0x0601310D RID: 78093 RVA: 0x0075BCB3 File Offset: 0x00759EB3
		[ClientCallableProperty(Name = "role", SetProperty = false)]
		internal Role Role
		{
			get
			{
				return this.m_entityPermission.Role;
			}
		}

		// Token: 0x0400C7A4 RID: 51108
		private SPUserPermissionResult m_entityPermission;
	}
}
