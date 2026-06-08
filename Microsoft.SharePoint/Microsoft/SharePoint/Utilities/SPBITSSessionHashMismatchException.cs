using System;
using System.Runtime.Serialization;
using System.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002014 RID: 8212
	[Serializable]
	internal class SPBITSSessionHashMismatchException : SPException
	{
		// Token: 0x060143FF RID: 82943 RVA: 0x007D5065 File Offset: 0x007D3265
		public SPBITSSessionHashMismatchException()
		{
		}

		// Token: 0x06014400 RID: 82944 RVA: 0x007D506D File Offset: 0x007D326D
		protected SPBITSSessionHashMismatchException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x06014401 RID: 82945 RVA: 0x007D5077 File Offset: 0x007D3277
		[SecurityCritical]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
		}
	}
}
