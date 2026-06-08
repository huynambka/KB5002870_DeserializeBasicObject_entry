using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200307D RID: 12413
	[Serializable]
	internal class SPUnrecoverableException : SPUpgradeException
	{
		// Token: 0x0601E03A RID: 122938 RVA: 0x00A5FD0B File Offset: 0x00A5DF0B
		public SPUnrecoverableException()
		{
		}

		// Token: 0x0601E03B RID: 122939 RVA: 0x00A5FD13 File Offset: 0x00A5DF13
		public SPUnrecoverableException(string msg)
			: base(msg)
		{
		}

		// Token: 0x0601E03C RID: 122940 RVA: 0x00A5FD1C File Offset: 0x00A5DF1C
		public SPUnrecoverableException(string msg, Exception rootCause)
			: base(msg, rootCause)
		{
		}

		// Token: 0x0601E03D RID: 122941 RVA: 0x00A5FD26 File Offset: 0x00A5DF26
		protected SPUnrecoverableException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
