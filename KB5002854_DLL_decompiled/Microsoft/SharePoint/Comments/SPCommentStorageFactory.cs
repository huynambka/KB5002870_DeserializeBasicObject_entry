using System;
using Microsoft.SharePoint.Comments.Storage;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Comments;

internal class SPCommentStorageFactory
{
	public static ISPCommentStorage GetCommentStorage(SPListItem commentedItem)
	{
		if (IsStorageFeatureEnabled())
		{
			Guid subscriptionId = commentedItem.Web.Site.SiteSubscription?.Id.Id ?? Guid.Empty;
			bool flag = commentedItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary;
			if (commentedItem.Web.Site.ContentDatabase.SupportsComments && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsTable, subscriptionId))
			{
				if (!flag || commentedItem.CommentCount > 0 || commentedItem.CommentFlags > 0)
				{
					return new SPCommentStorage();
				}
				return new SPCommentList(commentedItem.Web, fallbackToDBStorage: true);
			}
			if (!flag)
			{
				throw new NotSupportedException();
			}
			return new SPCommentList(commentedItem.Web);
		}
		throw new NotSupportedException();
	}

	internal static bool IsStorageFeatureEnabled()
	{
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsStorage))
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CommentsStorage);
		}
		return true;
	}
}
