using System;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x0200100A RID: 4106
	internal class SPOAuthExceptionSerializationData
	{
		// Token: 0x1700329E RID: 12958
		// (get) Token: 0x0600A69A RID: 42650 RVA: 0x0043A15E File Offset: 0x0043835E
		// (set) Token: 0x0600A69B RID: 42651 RVA: 0x0043A166 File Offset: 0x00438366
		public string DiagnosticHeader { get; set; }

		// Token: 0x1700329F RID: 12959
		// (get) Token: 0x0600A69C RID: 42652 RVA: 0x0043A16F File Offset: 0x0043836F
		// (set) Token: 0x0600A69D RID: 42653 RVA: 0x0043A177 File Offset: 0x00438377
		public string ErrorResponseBody { get; set; }
	}
}
