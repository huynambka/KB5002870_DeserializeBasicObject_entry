using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200171D RID: 5917
	internal class ZoneMissingException : WebPartPageUserException
	{
		// Token: 0x0600F4D8 RID: 62680 RVA: 0x005FBEF4 File Offset: 0x005FA0F4
		internal ZoneMissingException(string message)
			: base(message)
		{
		}

		// Token: 0x0600F4D9 RID: 62681 RVA: 0x005FBEFD File Offset: 0x005FA0FD
		protected ZoneMissingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
