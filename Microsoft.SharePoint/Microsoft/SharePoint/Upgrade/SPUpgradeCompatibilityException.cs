using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003076 RID: 12406
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPUpgradeCompatibilityException : SPUpgradeException
	{
		// Token: 0x0601E01E RID: 122910 RVA: 0x00A5FC08 File Offset: 0x00A5DE08
		public SPUpgradeCompatibilityException()
		{
		}

		// Token: 0x0601E01F RID: 122911 RVA: 0x00A5FC10 File Offset: 0x00A5DE10
		public SPUpgradeCompatibilityException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E020 RID: 122912 RVA: 0x00A5FC19 File Offset: 0x00A5DE19
		public SPUpgradeCompatibilityException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E021 RID: 122913 RVA: 0x00A5FC23 File Offset: 0x00A5DE23
		protected SPUpgradeCompatibilityException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
