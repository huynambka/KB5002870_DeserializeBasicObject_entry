using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D9D RID: 11677
	[Serializable]
	internal class IgnoreCrossPageConnectionException : WebPartPageUserException
	{
		// Token: 0x0601C4F2 RID: 115954 RVA: 0x009A4A75 File Offset: 0x009A2C75
		public IgnoreCrossPageConnectionException()
		{
		}

		// Token: 0x0601C4F3 RID: 115955 RVA: 0x009A4A7D File Offset: 0x009A2C7D
		public IgnoreCrossPageConnectionException(string message)
			: base(message)
		{
		}

		// Token: 0x0601C4F4 RID: 115956 RVA: 0x009A4A86 File Offset: 0x009A2C86
		protected IgnoreCrossPageConnectionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0601C4F5 RID: 115957 RVA: 0x009A4A90 File Offset: 0x009A2C90
		public IgnoreCrossPageConnectionException(string message, Exception inner)
			: base(message, inner)
		{
		}
	}
}
