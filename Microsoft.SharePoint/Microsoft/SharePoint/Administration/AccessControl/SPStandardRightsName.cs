using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000953 RID: 2387
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPStandardRightsName
	{
		// Token: 0x06006311 RID: 25361 RVA: 0x002EA142 File Offset: 0x002E8342
		private SPStandardRightsName(string resourceId)
		{
			if (string.IsNullOrEmpty(resourceId))
			{
				throw new ArgumentNullException("resourceId");
			}
			this.m_ResourceId = resourceId;
		}

		// Token: 0x17001BFB RID: 7163
		// (get) Token: 0x06006312 RID: 25362 RVA: 0x002EA164 File Offset: 0x002E8364
		internal string ResourceId
		{
			get
			{
				return this.m_ResourceId;
			}
		}

		// Token: 0x06006313 RID: 25363 RVA: 0x002EA16C File Offset: 0x002E836C
		public override string ToString()
		{
			return SPResource.GetString(this.m_ResourceId, new object[0]);
		}

		// Token: 0x04003B38 RID: 15160
		internal static readonly SPStandardRightsName FullControl = new SPStandardRightsName("FullControlAccess");

		// Token: 0x04003B39 RID: 15161
		internal static readonly SPStandardRightsName Modify = new SPStandardRightsName("ModifyAccess");

		// Token: 0x04003B3A RID: 15162
		internal static readonly SPStandardRightsName Read = new SPStandardRightsName("ReadAccess");

		// Token: 0x04003B3B RID: 15163
		private string m_ResourceId;
	}
}
