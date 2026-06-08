using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000233 RID: 563
	internal enum SPActivityType
	{
		// Token: 0x0400141F RID: 5151
		Unknown = -1,
		// Token: 0x04001420 RID: 5152
		None,
		// Token: 0x04001421 RID: 5153
		Add,
		// Token: 0x04001422 RID: 5154
		Edit,
		// Token: 0x04001423 RID: 5155
		DeleteChildItem,
		// Token: 0x04001424 RID: 5156
		Rename,
		// Token: 0x04001425 RID: 5157
		ChangeVersion,
		// Token: 0x04001426 RID: 5158
		Restore,
		// Token: 0x04001427 RID: 5159
		MoveAwayChild,
		// Token: 0x04001428 RID: 5160
		MoveInto,
		// Token: 0x04001429 RID: 5161
		AddComment,
		// Token: 0x0400142A RID: 5162
		AddAtMention,
		// Token: 0x0400142B RID: 5163
		AddHashtag,
		// Token: 0x0400142C RID: 5164
		DeleteHashtag,
		// Token: 0x0400142D RID: 5165
		Share,
		// Token: 0x0400142E RID: 5166
		AddCommentOnItem,
		// Token: 0x0400142F RID: 5167
		AddRevisionSet,
		// Token: 0x04001430 RID: 5168
		Checkin,
		// Token: 0x04001431 RID: 5169
		Checkout,
		// Token: 0x04001432 RID: 5170
		DiscardCheckout
	}
}
