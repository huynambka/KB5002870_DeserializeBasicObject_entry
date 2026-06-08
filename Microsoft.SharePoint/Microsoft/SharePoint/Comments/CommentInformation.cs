using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments.Client;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200115F RID: 4447
	[ClientCallableType(ValueObject = true, ServerTypeId = "75E3FC0F-62B4-47FA-BFBE-D671D91B8066", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class CommentInformation
	{
		// Token: 0x17003579 RID: 13689
		// (get) Token: 0x0600B20E RID: 45582 RVA: 0x0047C344 File Offset: 0x0047A544
		// (set) Token: 0x0600B20F RID: 45583 RVA: 0x0047C34C File Offset: 0x0047A54C
		[ClientCallableProperty(Name = "text")]
		internal string Text { get; set; }

		// Token: 0x1700357A RID: 13690
		// (get) Token: 0x0600B210 RID: 45584 RVA: 0x0047C355 File Offset: 0x0047A555
		// (set) Token: 0x0600B211 RID: 45585 RVA: 0x0047C35D File Offset: 0x0047A55D
		[ClientCallableProperty(Name = "mentions")]
		internal Identity[] Mentions { get; set; }

		// Token: 0x0600B212 RID: 45586 RVA: 0x0047C368 File Offset: 0x0047A568
		internal CommentData ToData()
		{
			return new CommentData
			{
				Text = this.Text
			};
		}
	}
}
