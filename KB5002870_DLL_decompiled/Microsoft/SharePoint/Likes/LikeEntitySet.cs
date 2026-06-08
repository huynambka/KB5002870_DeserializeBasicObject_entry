using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Likes;

[ClientCallableType(ServerTypeId = "F6A8FB59-0ACD-44E3-AA48-FFAEA55D1CB6", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetUsersQueryResult", ObjectUrlPathPropertyName = "UrlPath", CollectionChildItemType = typeof(LikeEntity))]
internal class LikeEntitySet : IEnumerable<LikeEntity>, IEnumerable
{
	private readonly ILikeableItem likeableItem;

	private readonly SPComponentId componentId;

	private readonly SPFeatureId featureId;

	private readonly SPOperationId operationId;

	private readonly Uri urlPath;

	internal List<LikeEntity> Likes { get; private set; }

	private LikedByQueryResult LikedByQueryResult { get; set; }

	internal Uri UrlPath => urlPath;

	internal LikeEntitySet(ILikeableItem item, LikedByQueryResult likedByQueryResult = null)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		LikedByQueryResult = likedByQueryResult;
		likeableItem = item;
		componentId = SPComponentId.SharePoint;
		string uriString;
		if (likeableItem.ItemType == LikeableItemType.ListItem)
		{
			featureId = SPFeatureId.SharePoint_SitePage;
			operationId = SPOperationId.SharePoint_SitePage_GetLikedBy;
			uriString = string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/lists('{1}')/GetItemById({2})/likedBy", new object[3]
			{
				likeableItem.ListItem.Web.Url,
				likeableItem.ListItem.ParentList.ID,
				likeableItem.ListItem.ID
			});
		}
		else
		{
			if (likeableItem.ItemType != LikeableItemType.Comment)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "LikeEntitySet does not support type: {0}", new object[1] { item.GetType() }));
			}
			featureId = SPFeatureId.SharePoint_Comments;
			operationId = SPOperationId.SharePoint_Comments_GetLikedBy;
			SPComment sPComment = likeableItem as SPComment;
			uriString = string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/lists('{1}')/GetItemById({2})/Comments({3})/likedBy", likeableItem.ListItem.Web.Url, likeableItem.ListItem.ParentList.ID, likeableItem.ListItem.ID, sPComment.Id);
		}
		urlPath = new Uri(uriString, UriKind.Absolute);
	}

	public IEnumerator<LikeEntity> GetEnumerator()
	{
		if (Likes == null)
		{
			return Enumerable.Empty<LikeEntity>().GetEnumerator();
		}
		return Likes.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<LikeEntity> GetUsersQueryResult(RESTfulQuery query)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("LikesAPI: LikeEntitySet.GetUsersQueryResult()", TaggingUtilities.ReserveTag(24438681u), TaggingUtilities.ReserveTag(24438682u), TaggingUtilities.ReserveTag(24438683u), componentId, featureId, operationId);
		try
		{
			LikedByQueryResult likedByQueryResult = LikedByQueryResult;
			int? num = null;
			if (likedByQueryResult == null)
			{
				LikedByQuery query2 = new LikedByQuery(query);
				likedByQueryResult = likeableItem.GetLikedBy(query2);
			}
			else if (likedByQueryResult.LikesInfo != null)
			{
				num = likedByQueryResult.LikesInfo.Count;
			}
			Likes = ((likedByQueryResult.LikesInfo != null) ? likedByQueryResult.LikesInfo.ConvertAll((SPLikeInformation likeInfo) => new LikeEntity(likeInfo)) : new List<LikeEntity>());
			RESTfulQueryResult<LikeEntity> rESTfulQueryResult = new RESTfulQueryResult<LikeEntity>(Likes);
			rESTfulQueryResult.InlineCount = likedByQueryResult.TotalCount;
			string skipToken = likedByQueryResult.SkipToken;
			if (!string.IsNullOrEmpty(skipToken))
			{
				if (RESTfulOperationContext.Current != null && RESTfulOperationContext.Current.RequestProcessor != null && !string.IsNullOrWhiteSpace(RESTfulOperationContext.Current.RequestProcessor.RequestPath) && RESTfulOperationContext.Current.RequestProcessor.RequestPath.EndsWith("/likedby", StringComparison.OrdinalIgnoreCase))
				{
					rESTfulQueryResult.NextPageSkipToken = skipToken;
				}
				else
				{
					UriBuilder uriBuilder = new UriBuilder(UrlPath);
					string text = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
					{
						Uri.EscapeDataString("$skiptoken"),
						Uri.EscapeDataString(skipToken)
					});
					if (num.HasValue)
					{
						text += string.Format(CultureInfo.InvariantCulture, "&{0}={1}", new object[2]
						{
							Uri.EscapeDataString("$top"),
							num.Value
						});
					}
					uriBuilder.Query += text;
					rESTfulQueryResult.NextLink = uriBuilder.Uri;
				}
			}
			sPReliabilityMonitor.Success();
			return rESTfulQueryResult;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}
}
