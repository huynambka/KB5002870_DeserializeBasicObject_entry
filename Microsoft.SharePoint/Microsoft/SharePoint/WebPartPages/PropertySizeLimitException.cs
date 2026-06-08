using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F8F RID: 12175
	[Serializable]
	internal class PropertySizeLimitException : WebPartPageUserException
	{
		// Token: 0x0601D7F1 RID: 120817 RVA: 0x00A27BCE File Offset: 0x00A25DCE
		internal PropertySizeLimitException(string message)
			: base(message)
		{
		}

		// Token: 0x0601D7F2 RID: 120818 RVA: 0x00A27BD7 File Offset: 0x00A25DD7
		protected PropertySizeLimitException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
