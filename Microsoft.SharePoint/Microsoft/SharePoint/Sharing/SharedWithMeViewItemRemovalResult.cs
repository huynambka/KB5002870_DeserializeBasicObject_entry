using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E18 RID: 7704
	[ClientCallableType(ServerTypeId = "{418572c1-2347-4190-90bd-30a19a251c11}", ValueObject = true)]
	internal class SharedWithMeViewItemRemovalResult
	{
		// Token: 0x06012F9C RID: 77724 RVA: 0x0074D366 File Offset: 0x0074B566
		internal SharedWithMeViewItemRemovalResult()
		{
			this.Success = true;
			this.ErrorMessage = null;
			this.ErrorCode = RemoveItemsFromSharedWithMeViewErrorCode.Success;
		}

		// Token: 0x06012F9D RID: 77725 RVA: 0x0074D383 File Offset: 0x0074B583
		internal SharedWithMeViewItemRemovalResult(string errorMessage, RemoveItemsFromSharedWithMeViewErrorCode errorCode)
		{
			this.Success = false;
			this.ErrorMessage = errorMessage;
			this.ErrorCode = errorCode;
		}

		// Token: 0x17005B7A RID: 23418
		// (get) Token: 0x06012F9E RID: 77726 RVA: 0x0074D3A0 File Offset: 0x0074B5A0
		// (set) Token: 0x06012F9F RID: 77727 RVA: 0x0074D3A8 File Offset: 0x0074B5A8
		[ClientCallableProperty(SetProperty = false)]
		internal bool Success { get; private set; }

		// Token: 0x17005B7B RID: 23419
		// (get) Token: 0x06012FA0 RID: 77728 RVA: 0x0074D3B1 File Offset: 0x0074B5B1
		// (set) Token: 0x06012FA1 RID: 77729 RVA: 0x0074D3B9 File Offset: 0x0074B5B9
		[ClientCallableProperty(SetProperty = false)]
		internal string ErrorMessage { get; private set; }

		// Token: 0x17005B7C RID: 23420
		// (get) Token: 0x06012FA2 RID: 77730 RVA: 0x0074D3C2 File Offset: 0x0074B5C2
		// (set) Token: 0x06012FA3 RID: 77731 RVA: 0x0074D3CA File Offset: 0x0074B5CA
		[ClientCallableProperty(SetProperty = false)]
		internal RemoveItemsFromSharedWithMeViewErrorCode ErrorCode { get; private set; }
	}
}
