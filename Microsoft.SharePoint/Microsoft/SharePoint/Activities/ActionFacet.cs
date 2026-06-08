using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000213 RID: 531
	[ClientCallableType(ServerTypeId = "04005B67-4C09-433B-8D7A-0F8037CEB7A5", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class ActionFacet
	{
		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x001C58EF File Offset: 0x001C3AEF
		// (set) Token: 0x06001C88 RID: 7304 RVA: 0x001C58F7 File Offset: 0x001C3AF7
		[ClientCallable(Name = "create")]
		[DataMember]
		public CreateFacet Create { get; internal set; }

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x001C5900 File Offset: 0x001C3B00
		// (set) Token: 0x06001C8A RID: 7306 RVA: 0x001C5908 File Offset: 0x001C3B08
		[ClientCallable(Name = "edit")]
		[DataMember]
		public EditFacet Edit { get; internal set; }

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001C8B RID: 7307 RVA: 0x001C5911 File Offset: 0x001C3B11
		// (set) Token: 0x06001C8C RID: 7308 RVA: 0x001C5919 File Offset: 0x001C3B19
		[ClientCallable(Name = "version")]
		[DataMember]
		public VersionFacet Version { get; internal set; }

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001C8D RID: 7309 RVA: 0x001C5922 File Offset: 0x001C3B22
		// (set) Token: 0x06001C8E RID: 7310 RVA: 0x001C592A File Offset: 0x001C3B2A
		[ClientCallable(Name = "rename")]
		[DataMember]
		public RenameFacet Rename { get; internal set; }

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001C8F RID: 7311 RVA: 0x001C5933 File Offset: 0x001C3B33
		// (set) Token: 0x06001C90 RID: 7312 RVA: 0x001C593B File Offset: 0x001C3B3B
		[ClientCallable(Name = "comment")]
		[DataMember]
		public GetCommentFacet Comment { get; internal set; }

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x001C5944 File Offset: 0x001C3B44
		// (set) Token: 0x06001C92 RID: 7314 RVA: 0x001C594C File Offset: 0x001C3B4C
		[ClientCallable(Name = "mention")]
		[DataMember]
		public GetMentionFacet Mention { get; internal set; }

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001C93 RID: 7315 RVA: 0x001C5955 File Offset: 0x001C3B55
		// (set) Token: 0x06001C94 RID: 7316 RVA: 0x001C595D File Offset: 0x001C3B5D
		[ClientCallable(Name = "delete")]
		[DataMember]
		public DeleteFacet Delete { get; internal set; }

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001C95 RID: 7317 RVA: 0x001C5966 File Offset: 0x001C3B66
		// (set) Token: 0x06001C96 RID: 7318 RVA: 0x001C596E File Offset: 0x001C3B6E
		[ClientCallable(Name = "restore")]
		[DataMember]
		public RestoreFacet Restore { get; internal set; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001C97 RID: 7319 RVA: 0x001C5977 File Offset: 0x001C3B77
		// (set) Token: 0x06001C98 RID: 7320 RVA: 0x001C597F File Offset: 0x001C3B7F
		[ClientCallable(Name = "move")]
		[DataMember]
		public MoveFacet Move { get; internal set; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x001C5988 File Offset: 0x001C3B88
		// (set) Token: 0x06001C9A RID: 7322 RVA: 0x001C5990 File Offset: 0x001C3B90
		[ClientCallable(Name = "share")]
		[DataMember]
		public SharingFacet Share { get; internal set; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001C9B RID: 7323 RVA: 0x001C5999 File Offset: 0x001C3B99
		// (set) Token: 0x06001C9C RID: 7324 RVA: 0x001C59A1 File Offset: 0x001C3BA1
		[ClientCallable(Name = "checkin")]
		[DataMember]
		public CheckinFacet Checkin { get; internal set; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001C9D RID: 7325 RVA: 0x001C59AA File Offset: 0x001C3BAA
		// (set) Token: 0x06001C9E RID: 7326 RVA: 0x001C59B2 File Offset: 0x001C3BB2
		[ClientCallable(Name = "checkout")]
		[DataMember]
		public CheckoutFacet Checkout { get; internal set; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001C9F RID: 7327 RVA: 0x001C59BB File Offset: 0x001C3BBB
		// (set) Token: 0x06001CA0 RID: 7328 RVA: 0x001C59C3 File Offset: 0x001C3BC3
		[ClientCallable(Name = "discardCheckout")]
		[DataMember]
		public DiscardCheckoutFacet DiscardCheckout { get; internal set; }
	}
}
