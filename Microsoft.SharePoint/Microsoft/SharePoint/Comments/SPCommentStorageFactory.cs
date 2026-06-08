using System;
using Microsoft.SharePoint.Comments.Storage;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200117E RID: 4478
	internal class SPCommentStorageFactory
	{
		// Token: 0x0600B373 RID: 45939 RVA: 0x00481440 File Offset: 0x0047F640
		public static ISPCommentStorage GetCommentStorage(SPListItem commentedItem)
		{
			if (!SPCommentStorageFactory.IsStorageFeatureEnabled())
			{
				throw new NotSupportedException();
			}
			SPSiteSubscription siteSubscription = commentedItem.Web.Site.SiteSubscription;
			Guid guid = ((siteSubscription != null) ? siteSubscription.Id.Id : Guid.Empty);
			bool flag = commentedItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary;
			if (commentedItem.Web.Site.ContentDatabase.SupportsComments && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsTable, guid))
			{
				if (!flag || commentedItem.CommentCount > 0 || commentedItem.CommentFlags > 0)
				{
					return new SPCommentStorage();
				}
				return new SPCommentList(commentedItem.Web, true);
			}
			else
			{
				if (!flag)
				{
					throw new NotSupportedException();
				}
				return new SPCommentList(commentedItem.Web, false);
			}
		}

		// Token: 0x0600B374 RID: 45940 RVA: 0x004814F5 File Offset: 0x0047F6F5
		internal static bool IsStorageFeatureEnabled()
		{
			return (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CommentsStorage)) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CommentsStorage);
		}
	}
}
