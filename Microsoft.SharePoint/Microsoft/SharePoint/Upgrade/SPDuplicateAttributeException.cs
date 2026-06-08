using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003079 RID: 12409
	[Serializable]
	internal class SPDuplicateAttributeException : SPUpgradeException
	{
		// Token: 0x0601E02A RID: 122922 RVA: 0x00A5FC77 File Offset: 0x00A5DE77
		public SPDuplicateAttributeException()
		{
		}

		// Token: 0x0601E02B RID: 122923 RVA: 0x00A5FC7F File Offset: 0x00A5DE7F
		public SPDuplicateAttributeException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E02C RID: 122924 RVA: 0x00A5FC88 File Offset: 0x00A5DE88
		public SPDuplicateAttributeException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E02D RID: 122925 RVA: 0x00A5FC92 File Offset: 0x00A5DE92
		protected SPDuplicateAttributeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
