using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003074 RID: 12404
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPUpgradeException : Exception
	{
		// Token: 0x0601E016 RID: 122902 RVA: 0x00A5FBBE File Offset: 0x00A5DDBE
		public SPUpgradeException()
		{
		}

		// Token: 0x0601E017 RID: 122903 RVA: 0x00A5FBC6 File Offset: 0x00A5DDC6
		public SPUpgradeException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E018 RID: 122904 RVA: 0x00A5FBCF File Offset: 0x00A5DDCF
		public SPUpgradeException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E019 RID: 122905 RVA: 0x00A5FBD9 File Offset: 0x00A5DDD9
		protected SPUpgradeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
