using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002011 RID: 8209
	[Serializable]
	internal class SPBITSSessionInProgressException : SPException
	{
		// Token: 0x060143F4 RID: 82932 RVA: 0x007D4FCF File Offset: 0x007D31CF
		public SPBITSSessionInProgressException()
			: base(SPResource.GetString("SPBITSSessionInProgressExceptionMessage", new object[0]), -2130575142)
		{
		}

		// Token: 0x060143F5 RID: 82933 RVA: 0x007D4FEC File Offset: 0x007D31EC
		protected SPBITSSessionInProgressException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x060143F6 RID: 82934 RVA: 0x007D4FF6 File Offset: 0x007D31F6
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
		}
	}
}
