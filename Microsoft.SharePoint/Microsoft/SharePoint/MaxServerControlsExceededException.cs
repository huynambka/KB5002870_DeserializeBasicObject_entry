using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200159C RID: 5532
	internal class MaxServerControlsExceededException : WebPartPageUserException
	{
		// Token: 0x0600E1DB RID: 57819 RVA: 0x0058F174 File Offset: 0x0058D374
		public MaxServerControlsExceededException()
		{
		}

		// Token: 0x0600E1DC RID: 57820 RVA: 0x0058F17C File Offset: 0x0058D37C
		public MaxServerControlsExceededException(string message)
			: base(message)
		{
		}

		// Token: 0x0600E1DD RID: 57821 RVA: 0x0058F185 File Offset: 0x0058D385
		public MaxServerControlsExceededException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0600E1DE RID: 57822 RVA: 0x0058F18F File Offset: 0x0058D38F
		protected MaxServerControlsExceededException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
