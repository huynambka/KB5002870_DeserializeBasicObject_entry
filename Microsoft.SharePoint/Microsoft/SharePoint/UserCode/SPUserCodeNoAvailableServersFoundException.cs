using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F3A RID: 7994
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeNoAvailableServersFoundException : SPException
	{
		// Token: 0x06013CBB RID: 81083 RVA: 0x007ADD78 File Offset: 0x007ABF78
		public SPUserCodeNoAvailableServersFoundException()
		{
		}

		// Token: 0x06013CBC RID: 81084 RVA: 0x007ADD80 File Offset: 0x007ABF80
		public SPUserCodeNoAvailableServersFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x06013CBD RID: 81085 RVA: 0x007ADD89 File Offset: 0x007ABF89
		public SPUserCodeNoAvailableServersFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06013CBE RID: 81086 RVA: 0x007ADD93 File Offset: 0x007ABF93
		private SPUserCodeNoAvailableServersFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
