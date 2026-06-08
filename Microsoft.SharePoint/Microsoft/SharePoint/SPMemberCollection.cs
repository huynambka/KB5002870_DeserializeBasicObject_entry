using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014AC RID: 5292
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPMemberCollection : SPBaseCollection
	{
		// Token: 0x0600D68B RID: 54923 RVA: 0x0054C7ED File Offset: 0x0054A9ED
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPMemberCollection()
		{
		}

		// Token: 0x170041A0 RID: 16800
		// (get) Token: 0x0600D68C RID: 54924 RVA: 0x0054C7F5 File Offset: 0x0054A9F5
		// (set) Token: 0x0600D68D RID: 54925 RVA: 0x0054C7FD File Offset: 0x0054A9FD
		public bool RetrieveAllRoles
		{
			get
			{
				return this.m_preloadRoles;
			}
			set
			{
				this.m_preloadRoles = value;
			}
		}

		// Token: 0x170041A1 RID: 16801
		// (get) Token: 0x0600D68E RID: 54926 RVA: 0x0054C806 File Offset: 0x0054AA06
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0600D68F RID: 54927 RVA: 0x0054C80E File Offset: 0x0054AA0E
		internal virtual void ClearAllVars()
		{
			this.m_dwCountRoles = 0U;
			this.m_arrRolesData = null;
			this.m_web.InvalidatePermsCollections();
		}

		// Token: 0x04008767 RID: 34663
		private bool m_preloadRoles;

		// Token: 0x04008768 RID: 34664
		protected SPWeb m_web;

		// Token: 0x04008769 RID: 34665
		protected object[,] m_arrRolesData;

		// Token: 0x0400876A RID: 34666
		protected uint m_dwCountRoles;

		// Token: 0x0400876B RID: 34667
		internal SPSecurableObject m_SecurableObject;

		// Token: 0x0400876C RID: 34668
		protected SPRoleDefinition m_role;
	}
}
