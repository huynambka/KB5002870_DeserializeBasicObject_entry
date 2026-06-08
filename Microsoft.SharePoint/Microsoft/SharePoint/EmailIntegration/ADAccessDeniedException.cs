using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A6A RID: 6762
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ADAccessDeniedException : ADException
	{
		// Token: 0x06010F1C RID: 69404 RVA: 0x006912DD File Offset: 0x0068F4DD
		public ADAccessDeniedException(string msg)
			: this(msg, null)
		{
		}

		// Token: 0x06010F1D RID: 69405 RVA: 0x006912E7 File Offset: 0x0068F4E7
		public ADAccessDeniedException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010F1E RID: 69406 RVA: 0x006912F1 File Offset: 0x0068F4F1
		public ADAccessDeniedException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context)
		{
		}
	}
}
