using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200208E RID: 8334
	internal class EmailMessage
	{
		// Token: 0x17006242 RID: 25154
		// (get) Token: 0x060147C5 RID: 83909 RVA: 0x007EE226 File Offset: 0x007EC426
		// (set) Token: 0x060147C6 RID: 83910 RVA: 0x007EE22E File Offset: 0x007EC42E
		public string Subject { get; set; }

		// Token: 0x17006243 RID: 25155
		// (get) Token: 0x060147C7 RID: 83911 RVA: 0x007EE237 File Offset: 0x007EC437
		// (set) Token: 0x060147C8 RID: 83912 RVA: 0x007EE23F File Offset: 0x007EC43F
		public MessageBody Body { get; set; }

		// Token: 0x17006244 RID: 25156
		// (get) Token: 0x060147C9 RID: 83913 RVA: 0x007EE248 File Offset: 0x007EC448
		// (set) Token: 0x060147CA RID: 83914 RVA: 0x007EE250 File Offset: 0x007EC450
		public List<EmailRecipient> ToRecipients { get; set; }
	}
}
