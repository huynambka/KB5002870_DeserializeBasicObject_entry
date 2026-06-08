using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E7C RID: 11900
	[Serializable]
	internal class MaxZonePartsExceededException : WebPartPageUserException
	{
		// Token: 0x0601CCBA RID: 117946 RVA: 0x009D3F27 File Offset: 0x009D2127
		public MaxZonePartsExceededException()
		{
		}

		// Token: 0x0601CCBB RID: 117947 RVA: 0x009D3F2F File Offset: 0x009D212F
		public MaxZonePartsExceededException(string message)
			: base(message)
		{
		}

		// Token: 0x0601CCBC RID: 117948 RVA: 0x009D3F38 File Offset: 0x009D2138
		public MaxZonePartsExceededException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0601CCBD RID: 117949 RVA: 0x009D3F42 File Offset: 0x009D2142
		protected MaxZonePartsExceededException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
