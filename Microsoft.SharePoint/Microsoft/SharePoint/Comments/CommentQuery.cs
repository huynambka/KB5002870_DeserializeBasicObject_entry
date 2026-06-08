using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001160 RID: 4448
	internal class CommentQuery
	{
		// Token: 0x1700357B RID: 13691
		// (get) Token: 0x0600B214 RID: 45588 RVA: 0x0047C390 File Offset: 0x0047A590
		// (set) Token: 0x0600B215 RID: 45589 RVA: 0x0047C398 File Offset: 0x0047A598
		internal int Limit { get; set; }

		// Token: 0x1700357C RID: 13692
		// (get) Token: 0x0600B216 RID: 45590 RVA: 0x0047C3A1 File Offset: 0x0047A5A1
		// (set) Token: 0x0600B217 RID: 45591 RVA: 0x0047C3A9 File Offset: 0x0047A5A9
		internal string SkipToken { get; set; }

		// Token: 0x1700357D RID: 13693
		// (get) Token: 0x0600B218 RID: 45592 RVA: 0x0047C3B2 File Offset: 0x0047A5B2
		// (set) Token: 0x0600B219 RID: 45593 RVA: 0x0047C3BA File Offset: 0x0047A5BA
		internal bool WithReplies { get; set; }

		// Token: 0x1700357E RID: 13694
		// (get) Token: 0x0600B21A RID: 45594 RVA: 0x0047C3C3 File Offset: 0x0047A5C3
		// (set) Token: 0x0600B21B RID: 45595 RVA: 0x0047C3CB File Offset: 0x0047A5CB
		internal int NumPreviewReplies { get; set; }

		// Token: 0x1700357F RID: 13695
		// (get) Token: 0x0600B21C RID: 45596 RVA: 0x0047C3D4 File Offset: 0x0047A5D4
		// (set) Token: 0x0600B21D RID: 45597 RVA: 0x0047C3DC File Offset: 0x0047A5DC
		internal bool GetReplies { get; set; }

		// Token: 0x17003580 RID: 13696
		// (get) Token: 0x0600B21E RID: 45598 RVA: 0x0047C3E5 File Offset: 0x0047A5E5
		// (set) Token: 0x0600B21F RID: 45599 RVA: 0x0047C3ED File Offset: 0x0047A5ED
		internal string CommentId { get; set; }

		// Token: 0x17003581 RID: 13697
		// (get) Token: 0x0600B220 RID: 45600 RVA: 0x0047C3F6 File Offset: 0x0047A5F6
		// (set) Token: 0x0600B221 RID: 45601 RVA: 0x0047C3FE File Offset: 0x0047A5FE
		internal bool IncludeNumberOfRepliesInCount { get; set; }

		// Token: 0x17003582 RID: 13698
		// (get) Token: 0x0600B222 RID: 45602 RVA: 0x0047C407 File Offset: 0x0047A607
		// (set) Token: 0x0600B223 RID: 45603 RVA: 0x0047C40F File Offset: 0x0047A60F
		internal CommentQuerySortType SortType { get; set; }

		// Token: 0x17003583 RID: 13699
		// (get) Token: 0x0600B224 RID: 45604 RVA: 0x0047C418 File Offset: 0x0047A618
		// (set) Token: 0x0600B225 RID: 45605 RVA: 0x0047C420 File Offset: 0x0047A620
		internal bool Ascending { get; set; }

		// Token: 0x17003584 RID: 13700
		// (get) Token: 0x0600B226 RID: 45606 RVA: 0x0047C429 File Offset: 0x0047A629
		// (set) Token: 0x0600B227 RID: 45607 RVA: 0x0047C431 File Offset: 0x0047A631
		internal int NumberOfLikes { get; set; }

		// Token: 0x0600B228 RID: 45608 RVA: 0x0047C43C File Offset: 0x0047A63C
		internal CommentQuery()
			: this(null, null)
		{
		}

		// Token: 0x0600B229 RID: 45609 RVA: 0x0047C45C File Offset: 0x0047A65C
		internal CommentQuery(RESTfulQuery query, CommentQuerySortType? defaultSortType = null)
		{
			this.NumPreviewReplies = 2;
			if (defaultSortType != null)
			{
				this.SortType = defaultSortType.Value;
			}
			if (query != null)
			{
				if (query.QueryableExpression != null)
				{
					if (!string.IsNullOrEmpty(query.QueryableExpression.SkipToken))
					{
						this.SkipToken = Uri.UnescapeDataString(query.QueryableExpression.SkipToken);
					}
					if (query.QueryableExpression.Take != null)
					{
						this.Limit = query.QueryableExpression.Take.Value;
					}
					if (query.QueryableExpression.Filter != null)
					{
						EdmParserNode filter = query.QueryableExpression.Filter;
						if (filter.NodeType == EdmParserNodeType.BinaryOp && filter.TokenType == Tokens.Eq && filter.Exp1.TokenValue == "NumReplies")
						{
							int num;
							int.TryParse(filter.Exp2.Value, out num);
							this.NumPreviewReplies = num;
						}
					}
				}
				if (query.Expand != null)
				{
					if (query.Expand.Properties.ContainsKey("Replies"))
					{
						this.WithReplies = true;
					}
					if (query.Expand.Properties.ContainsKey("likedBy"))
					{
						this.NumberOfLikes = 3;
					}
				}
			}
		}

		// Token: 0x0600B22A RID: 45610 RVA: 0x0047C594 File Offset: 0x0047A794
		internal CommentQuery Copy()
		{
			return new CommentQuery
			{
				Limit = this.Limit,
				SkipToken = this.SkipToken,
				WithReplies = this.WithReplies,
				NumPreviewReplies = this.NumPreviewReplies,
				GetReplies = this.GetReplies,
				CommentId = this.CommentId,
				IncludeNumberOfRepliesInCount = this.IncludeNumberOfRepliesInCount,
				Ascending = this.Ascending,
				NumberOfLikes = this.NumberOfLikes,
				SortType = this.SortType
			};
		}
	}
}
