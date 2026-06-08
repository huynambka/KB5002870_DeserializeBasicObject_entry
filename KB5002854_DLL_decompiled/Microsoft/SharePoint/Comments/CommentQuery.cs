using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;

namespace Microsoft.SharePoint.Comments;

internal class CommentQuery
{
	internal int Limit { get; set; }

	internal string SkipToken { get; set; }

	internal bool WithReplies { get; set; }

	internal int NumPreviewReplies { get; set; }

	internal bool GetReplies { get; set; }

	internal string CommentId { get; set; }

	internal bool IncludeNumberOfRepliesInCount { get; set; }

	internal CommentQuerySortType SortType { get; set; }

	internal bool Ascending { get; set; }

	internal int NumberOfLikes { get; set; }

	internal CommentQuery()
		: this(null)
	{
	}

	internal CommentQuery(RESTfulQuery query, CommentQuerySortType? defaultSortType = null)
	{
		NumPreviewReplies = 2;
		if (defaultSortType.HasValue)
		{
			SortType = defaultSortType.Value;
		}
		if (query == null)
		{
			return;
		}
		if (query.QueryableExpression != null)
		{
			if (!string.IsNullOrEmpty(query.QueryableExpression.SkipToken))
			{
				SkipToken = Uri.UnescapeDataString(query.QueryableExpression.SkipToken);
			}
			if (query.QueryableExpression.Take.HasValue)
			{
				Limit = query.QueryableExpression.Take.Value;
			}
			if (query.QueryableExpression.Filter != null)
			{
				EdmParserNode filter = query.QueryableExpression.Filter;
				if (filter.NodeType == EdmParserNodeType.BinaryOp && filter.TokenType == Tokens.Eq && filter.Exp1.TokenValue == "NumReplies")
				{
					int.TryParse(filter.Exp2.Value, out var result);
					NumPreviewReplies = result;
				}
			}
		}
		if (query.Expand != null)
		{
			if (query.Expand.Properties.ContainsKey("Replies"))
			{
				WithReplies = true;
			}
			if (query.Expand.Properties.ContainsKey("likedBy"))
			{
				NumberOfLikes = 3;
			}
		}
	}

	internal CommentQuery Copy()
	{
		CommentQuery commentQuery = new CommentQuery();
		commentQuery.Limit = Limit;
		commentQuery.SkipToken = SkipToken;
		commentQuery.WithReplies = WithReplies;
		commentQuery.NumPreviewReplies = NumPreviewReplies;
		commentQuery.GetReplies = GetReplies;
		commentQuery.CommentId = CommentId;
		commentQuery.IncludeNumberOfRepliesInCount = IncludeNumberOfRepliesInCount;
		commentQuery.Ascending = Ascending;
		commentQuery.NumberOfLikes = NumberOfLikes;
		commentQuery.SortType = SortType;
		return commentQuery;
	}
}
