using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200159D RID: 5533
	[Serializable]
	internal class IncorrectWebMethodException : WebPartPageUserException
	{
		// Token: 0x0600E1DF RID: 57823 RVA: 0x0058F199 File Offset: 0x0058D399
		public IncorrectWebMethodException()
		{
		}

		// Token: 0x0600E1E0 RID: 57824 RVA: 0x0058F1A1 File Offset: 0x0058D3A1
		public IncorrectWebMethodException(string message)
			: base(message)
		{
		}

		// Token: 0x0600E1E1 RID: 57825 RVA: 0x0058F1AA File Offset: 0x0058D3AA
		protected IncorrectWebMethodException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
