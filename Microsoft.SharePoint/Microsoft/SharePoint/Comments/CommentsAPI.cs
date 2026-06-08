using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001163 RID: 4451
	[ClientCallableType(ServerTypeId = "158F878B-5D90-4294-BD59-4377AE752BE4", Name = "CommentsAPI", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static class CommentsAPI
	{
		// Token: 0x0600B22C RID: 45612 RVA: 0x0047C658 File Offset: 0x0047A858
		[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "comments", OperationType = OperationType.Read, IsBeta = true)]
		internal static CommentEntitySet GetComments(this SPListItem item)
		{
			if (!CommentsAPI.IsCommentFeatureEnabled())
			{
				return null;
			}
			RESTfulQuery restfulQuery = ((RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.Query != null) ? RESTfulOperationContext.Current.Query : null);
			return new CommentEntitySet(item, new CommentQuery(restfulQuery, new CommentQuerySortType?(CommentsUtils.GetDefaultSortType(item)))
			{
				IncludeNumberOfRepliesInCount = CommentsAPI.IncludeRepliesInTotalCount()
			});
		}

		// Token: 0x0600B22D RID: 45613 RVA: 0x0047C6B3 File Offset: 0x0047A8B3
		public static CommentEntitySet GetComments(this SPListItem item, CommentQuery query)
		{
			if (!CommentsAPI.IsCommentFeatureEnabled())
			{
				return null;
			}
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			query.IncludeNumberOfRepliesInCount = CommentsAPI.IncludeRepliesInTotalCount();
			return new CommentEntitySet(item, query);
		}

		// Token: 0x0600B22E RID: 45614 RVA: 0x0047C6DE File Offset: 0x0047A8DE
		internal static bool IsCommentFeatureEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsAPI);
		}

		// Token: 0x0600B22F RID: 45615 RVA: 0x0047C6F8 File Offset: 0x0047A8F8
		private static bool IncludeRepliesInTotalCount()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsRepliesInTotalCount);
		}
	}
}
