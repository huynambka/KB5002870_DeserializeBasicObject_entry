using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001312 RID: 4882
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPContentTypeSealedException : SPException
	{
		// Token: 0x0600C298 RID: 49816 RVA: 0x004EB7F0 File Offset: 0x004E99F0
		protected SPContentTypeSealedException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0600C299 RID: 49817 RVA: 0x004EB7FA File Offset: 0x004E99FA
		public SPContentTypeSealedException()
		{
		}

		// Token: 0x0600C29A RID: 49818 RVA: 0x004EB802 File Offset: 0x004E9A02
		public SPContentTypeSealedException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0600C29B RID: 49819 RVA: 0x004EB80B File Offset: 0x004E9A0B
		public SPContentTypeSealedException(string message, Exception e)
			: base(message, e)
		{
		}
	}
}
