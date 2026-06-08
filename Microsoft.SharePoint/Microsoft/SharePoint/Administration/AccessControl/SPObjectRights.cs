using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000952 RID: 2386
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPObjectRights : IAccessRights
	{
		// Token: 0x0600630A RID: 25354 RVA: 0x002EA0E2 File Offset: 0x002E82E2
		internal SPObjectRights()
		{
		}

		// Token: 0x0600630B RID: 25355
		public abstract bool IsSubsetOf(SPObjectRights objectRights);

		// Token: 0x0600630C RID: 25356
		public abstract SPObjectRights Union(SPObjectRights objectRights);

		// Token: 0x0600630D RID: 25357
		public abstract SPObjectRights Except(SPObjectRights objectRights);

		// Token: 0x0600630E RID: 25358 RVA: 0x002EA0EC File Offset: 0x002E82EC
		bool IAccessRights.IsSubsetOf(IAccessRights rights)
		{
			SPObjectRights objectRights = this.GetObjectRights(rights);
			return this.IsSubsetOf(objectRights);
		}

		// Token: 0x0600630F RID: 25359 RVA: 0x002EA108 File Offset: 0x002E8308
		IAccessRights IAccessRights.Union(IAccessRights rights)
		{
			SPObjectRights objectRights = this.GetObjectRights(rights);
			return this.Union(objectRights);
		}

		// Token: 0x06006310 RID: 25360 RVA: 0x002EA124 File Offset: 0x002E8324
		private SPObjectRights GetObjectRights(IAccessRights rights)
		{
			SPObjectRights spobjectRights = rights as SPObjectRights;
			if (rights == null)
			{
				throw new NotSupportedException();
			}
			return spobjectRights;
		}
	}
}
