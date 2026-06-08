using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F3E RID: 7998
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPUserCodeTimeoutException : SPException
	{
		// Token: 0x06013CCF RID: 81103 RVA: 0x007ADF38 File Offset: 0x007AC138
		internal SPUserCodeTimeoutException()
		{
		}

		// Token: 0x06013CD0 RID: 81104 RVA: 0x007ADF40 File Offset: 0x007AC140
		internal SPUserCodeTimeoutException(string message)
			: base(message)
		{
		}

		// Token: 0x06013CD1 RID: 81105 RVA: 0x007ADF49 File Offset: 0x007AC149
		internal SPUserCodeTimeoutException(string message, Exception innerException)
			: base(message, (innerException == null) ? null : new Exception(innerException.ToString()))
		{
		}

		// Token: 0x06013CD2 RID: 81106 RVA: 0x007ADF63 File Offset: 0x007AC163
		private SPUserCodeTimeoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
