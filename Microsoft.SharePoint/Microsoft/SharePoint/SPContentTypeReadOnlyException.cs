using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001313 RID: 4883
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPContentTypeReadOnlyException : SPException
	{
		// Token: 0x0600C29C RID: 49820 RVA: 0x004EB815 File Offset: 0x004E9A15
		protected SPContentTypeReadOnlyException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0600C29D RID: 49821 RVA: 0x004EB81F File Offset: 0x004E9A1F
		public SPContentTypeReadOnlyException()
		{
		}

		// Token: 0x0600C29E RID: 49822 RVA: 0x004EB827 File Offset: 0x004E9A27
		public SPContentTypeReadOnlyException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0600C29F RID: 49823 RVA: 0x004EB830 File Offset: 0x004E9A30
		public SPContentTypeReadOnlyException(string message, Exception e)
			: base(message, e)
		{
		}
	}
}
