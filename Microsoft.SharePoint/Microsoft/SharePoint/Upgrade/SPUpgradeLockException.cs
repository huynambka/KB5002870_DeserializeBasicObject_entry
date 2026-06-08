using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003075 RID: 12405
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPUpgradeLockException : SPUpgradeException
	{
		// Token: 0x0601E01A RID: 122906 RVA: 0x00A5FBE3 File Offset: 0x00A5DDE3
		public SPUpgradeLockException()
		{
		}

		// Token: 0x0601E01B RID: 122907 RVA: 0x00A5FBEB File Offset: 0x00A5DDEB
		public SPUpgradeLockException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E01C RID: 122908 RVA: 0x00A5FBF4 File Offset: 0x00A5DDF4
		public SPUpgradeLockException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E01D RID: 122909 RVA: 0x00A5FBFE File Offset: 0x00A5DDFE
		protected SPUpgradeLockException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
