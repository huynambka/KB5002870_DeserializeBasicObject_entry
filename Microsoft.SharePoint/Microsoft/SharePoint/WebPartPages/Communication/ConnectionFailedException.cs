using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D9B RID: 11675
	[Serializable]
	internal class ConnectionFailedException : WebPartPageUserException
	{
		// Token: 0x0601C4E9 RID: 115945 RVA: 0x009A4A14 File Offset: 0x009A2C14
		public ConnectionFailedException()
		{
		}

		// Token: 0x0601C4EA RID: 115946 RVA: 0x009A4A1C File Offset: 0x009A2C1C
		public ConnectionFailedException(string message)
			: base(message)
		{
		}

		// Token: 0x0601C4EB RID: 115947 RVA: 0x009A4A25 File Offset: 0x009A2C25
		public ConnectionFailedException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0601C4EC RID: 115948 RVA: 0x009A4A2F File Offset: 0x009A2C2F
		protected ConnectionFailedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
