using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A6B RID: 6763
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ADServerDownException : ADException
	{
		// Token: 0x06010F1F RID: 69407 RVA: 0x006912FB File Offset: 0x0068F4FB
		public ADServerDownException(string msg)
			: this(msg, null)
		{
		}

		// Token: 0x06010F20 RID: 69408 RVA: 0x00691305 File Offset: 0x0068F505
		public ADServerDownException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010F21 RID: 69409 RVA: 0x0069130F File Offset: 0x0068F50F
		public ADServerDownException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context)
		{
		}
	}
}
