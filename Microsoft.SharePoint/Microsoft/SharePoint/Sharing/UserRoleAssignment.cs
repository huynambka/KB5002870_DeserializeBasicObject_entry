using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E16 RID: 7702
	[ClientCallableType(ServerTypeId = "{74485063-E2B5-424B-950C-4B62E816E31F}", ValueObject = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class UserRoleAssignment
	{
		// Token: 0x06012F82 RID: 77698 RVA: 0x0074D201 File Offset: 0x0074B401
		[ClientCallable]
		public UserRoleAssignment()
		{
			this.m_UserId = string.Empty;
			this.m_Role = Role.None;
		}

		// Token: 0x06012F83 RID: 77699 RVA: 0x0074D21B File Offset: 0x0074B41B
		public UserRoleAssignment(string user, Role role)
		{
			this.m_UserId = user;
			this.m_Role = role;
		}

		// Token: 0x17005B6F RID: 23407
		// (get) Token: 0x06012F84 RID: 77700 RVA: 0x0074D231 File Offset: 0x0074B431
		// (set) Token: 0x06012F85 RID: 77701 RVA: 0x0074D239 File Offset: 0x0074B439
		[ClientCallable]
		public string UserId
		{
			get
			{
				return this.m_UserId;
			}
			set
			{
				this.m_UserId = value;
			}
		}

		// Token: 0x17005B70 RID: 23408
		// (get) Token: 0x06012F86 RID: 77702 RVA: 0x0074D242 File Offset: 0x0074B442
		// (set) Token: 0x06012F87 RID: 77703 RVA: 0x0074D24A File Offset: 0x0074B44A
		[ClientCallable]
		public Role Role
		{
			get
			{
				return this.m_Role;
			}
			set
			{
				this.m_Role = value;
			}
		}

		// Token: 0x06012F88 RID: 77704 RVA: 0x0074D254 File Offset: 0x0074B454
		public override bool Equals(object obj)
		{
			UserRoleAssignment userRoleAssignment = obj as UserRoleAssignment;
			return userRoleAssignment != null && this.m_Role == userRoleAssignment.Role && this.m_UserId == userRoleAssignment.UserId;
		}

		// Token: 0x06012F89 RID: 77705 RVA: 0x0074D28E File Offset: 0x0074B48E
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0400C6F9 RID: 50937
		private string m_UserId;

		// Token: 0x0400C6FA RID: 50938
		private Role m_Role;
	}
}
