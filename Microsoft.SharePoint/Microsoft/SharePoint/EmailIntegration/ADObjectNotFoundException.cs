using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A69 RID: 6761
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class ADObjectNotFoundException : ADException
	{
		// Token: 0x06010F19 RID: 69401 RVA: 0x006912BF File Offset: 0x0068F4BF
		public ADObjectNotFoundException(string msg)
			: this(msg, null)
		{
		}

		// Token: 0x06010F1A RID: 69402 RVA: 0x006912C9 File Offset: 0x0068F4C9
		public ADObjectNotFoundException(string msg, Exception ex)
			: base(msg, ex)
		{
		}

		// Token: 0x06010F1B RID: 69403 RVA: 0x006912D3 File Offset: 0x0068F4D3
		public ADObjectNotFoundException(SerializationInfo Info, StreamingContext Context)
			: base(Info, Context)
		{
		}
	}
}
