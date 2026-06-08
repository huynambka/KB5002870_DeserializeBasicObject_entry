using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200307C RID: 12412
	[Serializable]
	internal class SPIllegalStateException : SPUpgradeException
	{
		// Token: 0x0601E036 RID: 122934 RVA: 0x00A5FCE6 File Offset: 0x00A5DEE6
		public SPIllegalStateException()
		{
		}

		// Token: 0x0601E037 RID: 122935 RVA: 0x00A5FCEE File Offset: 0x00A5DEEE
		public SPIllegalStateException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E038 RID: 122936 RVA: 0x00A5FCF7 File Offset: 0x00A5DEF7
		public SPIllegalStateException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E039 RID: 122937 RVA: 0x00A5FD01 File Offset: 0x00A5DF01
		protected SPIllegalStateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
