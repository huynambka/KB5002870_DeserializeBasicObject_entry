using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200307A RID: 12410
	[Serializable]
	internal class SPMissingAttributeException : SPUpgradeException
	{
		// Token: 0x0601E02E RID: 122926 RVA: 0x00A5FC9C File Offset: 0x00A5DE9C
		public SPMissingAttributeException()
		{
		}

		// Token: 0x0601E02F RID: 122927 RVA: 0x00A5FCA4 File Offset: 0x00A5DEA4
		public SPMissingAttributeException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E030 RID: 122928 RVA: 0x00A5FCAD File Offset: 0x00A5DEAD
		public SPMissingAttributeException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E031 RID: 122929 RVA: 0x00A5FCB7 File Offset: 0x00A5DEB7
		protected SPMissingAttributeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
