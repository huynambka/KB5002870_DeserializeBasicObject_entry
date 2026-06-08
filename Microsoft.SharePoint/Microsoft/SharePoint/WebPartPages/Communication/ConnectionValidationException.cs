using System;
using System.Runtime.Serialization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D9C RID: 11676
	[Serializable]
	internal class ConnectionValidationException : WebPartPageUserException
	{
		// Token: 0x0601C4ED RID: 115949 RVA: 0x009A4A39 File Offset: 0x009A2C39
		public ConnectionValidationException()
		{
		}

		// Token: 0x0601C4EE RID: 115950 RVA: 0x009A4A41 File Offset: 0x009A2C41
		public ConnectionValidationException(string message)
			: base(message)
		{
		}

		// Token: 0x0601C4EF RID: 115951 RVA: 0x009A4A4A File Offset: 0x009A2C4A
		public ConnectionValidationException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0601C4F0 RID: 115952 RVA: 0x009A4A54 File Offset: 0x009A2C54
		protected ConnectionValidationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0601C4F1 RID: 115953 RVA: 0x009A4A5E File Offset: 0x009A2C5E
		internal ConnectionValidationException(WebPart part, string message, bool disableMenus)
			: base(message)
		{
			this.Part = part;
			this.DisableMenus = disableMenus;
		}

		// Token: 0x040178FC RID: 96508
		internal WebPart Part;

		// Token: 0x040178FD RID: 96509
		internal bool DisableMenus;
	}
}
