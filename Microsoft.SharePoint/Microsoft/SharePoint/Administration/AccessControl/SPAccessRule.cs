using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200070A RID: 1802
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPAccessRule : IAccessRule
	{
		// Token: 0x06004640 RID: 17984 RVA: 0x0022C97D File Offset: 0x0022AB7D
		internal SPAccessRule()
		{
		}

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x06004641 RID: 17985
		public abstract string Name { get; }

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x06004642 RID: 17986
		public abstract string Description { get; }

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x06004643 RID: 17987
		public abstract SPObjectRights AllowedObjectRights { get; }

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x06004644 RID: 17988 RVA: 0x0022C985 File Offset: 0x0022AB85
		string IAccessRule.Name
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x06004645 RID: 17989 RVA: 0x0022C98D File Offset: 0x0022AB8D
		string IAccessRule.DisplayName
		{
			get
			{
				return this.Description;
			}
		}

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x06004646 RID: 17990 RVA: 0x0022C995 File Offset: 0x0022AB95
		IAccessRights IAccessRule.AllowedRights
		{
			get
			{
				return this.AllowedObjectRights;
			}
		}
	}
}
