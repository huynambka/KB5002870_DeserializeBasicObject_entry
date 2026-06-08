using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C87 RID: 7303
	[ClientCallableType(ServerTypeId = "C9CADCF1-90F6-4391-8977-FF2FDAB3B67B", Name = "LikesAPI", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static class LikesAPI
	{
		// Token: 0x060120F6 RID: 73974 RVA: 0x006F3244 File Offset: 0x006F1444
		[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "likedBy", OperationType = OperationType.Read, IsBeta = true)]
		internal static LikeEntitySet GetLikedBy(this SPListItem item)
		{
			return new LikeEntitySet(LikesAPI.SPListItemToILikeable(item), null);
		}

		// Token: 0x060120F7 RID: 73975 RVA: 0x006F325C File Offset: 0x006F145C
		[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void Like(this SPListItem item)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("LikesAPI: SPListItem.Like()", TaggingUtilities.ReserveTag(24438684U), TaggingUtilities.ReserveTag(24438685U), TaggingUtilities.ReserveTag(24438686U), SPComponentId.SharePoint, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_Like, SPLogType.Engagement, null))
			{
				LikesAPI.ChangeItemLikeStatus(item, delegate(ILikeableItem likeableItem)
				{
					likeableItem.Like();
				}, spreliabilityMonitor);
			}
		}

		// Token: 0x060120F8 RID: 73976 RVA: 0x006F32F8 File Offset: 0x006F14F8
		[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void Unlike(this SPListItem item)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("LikesAPI: SPListItem.Unlike()", TaggingUtilities.ReserveTag(24438687U), TaggingUtilities.ReserveTag(24438688U), TaggingUtilities.ReserveTag(24438689U), SPComponentId.SharePoint, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_Unlike, SPLogType.Engagement, null))
			{
				LikesAPI.ChangeItemLikeStatus(item, delegate(ILikeableItem likeableItem)
				{
					likeableItem.Unlike();
				}, spreliabilityMonitor);
			}
		}

		// Token: 0x060120F9 RID: 73977 RVA: 0x006F3388 File Offset: 0x006F1588
		private static void ChangeItemLikeStatus(SPListItem item, Action<ILikeableItem> changeLikeStatus, SPReliabilityMonitor monitor)
		{
			try
			{
				ILikeableItem likeableItem = LikesAPI.SPListItemToILikeable(item);
				changeLikeStatus(likeableItem);
				monitor.Success(null);
			}
			catch (NotSupportedException ex)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(24438690U), ex, null);
				throw;
			}
			catch (UnauthorizedAccessException ex2)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(24438691U), ex2, null);
				throw;
			}
			catch (SPLikeException ex3)
			{
				if (ex3.ErrorCode == SPLikeErrorCode.LikeLimitExceeded)
				{
					monitor.ExpectedFailure(TaggingUtilities.ReserveTag(25215007U), ex3, null);
					throw new ClientServiceException(ex3.Message, ex3)
					{
						ErrorInformation = new ErrorInformation
						{
							Message = ex3.Message,
							RESTfulErrorCode = ex3.ErrorCode.ToString()
						},
						ErrorInformation = 
						{
							HttpStatusCode = new HttpStatusCode?((HttpStatusCode)507)
						}
					};
				}
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25215008U), ex3, null);
				throw;
			}
			catch (Exception ex4)
			{
				monitor.UnexpectedFailure(ex4, null);
				throw;
			}
		}

		// Token: 0x060120FA RID: 73978 RVA: 0x006F34A4 File Offset: 0x006F16A4
		private static ILikeableItem SPListItemToILikeable(SPListItem item)
		{
			if (SPKillSwitch.IsActivated(LikesAPI.LikeSupportedCheckKsId, "01/08/2018", "Like supported check"))
			{
				if (item.ContentTypeId.Parent.Equals(SitePagesFeatureReceiver.SitePageContentTypeId))
				{
					return new SPLikeableListItem(item);
				}
			}
			else if (LikesUtils.AreLikesSupported(item))
			{
				return new SPLikeableListItem(item);
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Likes are not supported in this item.", new object[0]));
		}

		// Token: 0x0400BC8E RID: 48270
		private const int HttpInsufficientStorage = 507;

		// Token: 0x0400BC8F RID: 48271
		private static readonly Guid LikeSupportedCheckKsId = new Guid("5FE2A68B-DAB0-4515-9AA8-06BA5B1B78ED");
	}
}
