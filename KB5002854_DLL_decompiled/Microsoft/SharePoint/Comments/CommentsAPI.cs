using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Comments;

[ClientCallableType(ServerTypeId = "158F878B-5D90-4294-BD59-4377AE752BE4", Name = "CommentsAPI", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal static class CommentsAPI
{
	[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "comments", OperationType = OperationType.Read, IsBeta = true)]
	internal static CommentEntitySet GetComments(this SPListItem item)
	{
		if (!IsCommentFeatureEnabled())
		{
			return null;
		}
		RESTfulQuery query = ((RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.Query != null) ? RESTfulOperationContext.Current.Query : null);
		CommentQuery commentQuery = new CommentQuery(query, CommentsUtils.GetDefaultSortType(item));
		commentQuery.IncludeNumberOfRepliesInCount = IncludeRepliesInTotalCount();
		return new CommentEntitySet(item, commentQuery);
	}

	public static CommentEntitySet GetComments(this SPListItem item, CommentQuery query)
	{
		if (!IsCommentFeatureEnabled())
		{
			return null;
		}
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		query.IncludeNumberOfRepliesInCount = IncludeRepliesInTotalCount();
		return new CommentEntitySet(item, query);
	}

	internal static bool IsCommentFeatureEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsAPI);
		}
		return false;
	}

	private static bool IncludeRepliesInTotalCount()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsRepliesInTotalCount);
		}
		return false;
	}
}
