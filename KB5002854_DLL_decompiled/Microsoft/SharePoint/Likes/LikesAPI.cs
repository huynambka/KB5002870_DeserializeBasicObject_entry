using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Likes;

[ClientCallableType(ServerTypeId = "C9CADCF1-90F6-4391-8977-FF2FDAB3B67B", Name = "LikesAPI", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal static class LikesAPI
{
	private const int HttpInsufficientStorage = 507;

	private static readonly Guid LikeSupportedCheckKsId = new Guid("5FE2A68B-DAB0-4515-9AA8-06BA5B1B78ED");

	[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "likedBy", OperationType = OperationType.Read, IsBeta = true)]
	internal static LikeEntitySet GetLikedBy(this SPListItem item)
	{
		return new LikeEntitySet(SPListItemToILikeable(item));
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void Like(this SPListItem item)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("LikesAPI: SPListItem.Like()", TaggingUtilities.ReserveTag(24438684u), TaggingUtilities.ReserveTag(24438685u), TaggingUtilities.ReserveTag(24438686u), SPComponentId.SharePoint, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_Like);
		ChangeItemLikeStatus(item, delegate(ILikeableItem likeableItem)
		{
			likeableItem.Like();
		}, monitor);
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static void Unlike(this SPListItem item)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("LikesAPI: SPListItem.Unlike()", TaggingUtilities.ReserveTag(24438687u), TaggingUtilities.ReserveTag(24438688u), TaggingUtilities.ReserveTag(24438689u), SPComponentId.SharePoint, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_Unlike);
		ChangeItemLikeStatus(item, delegate(ILikeableItem likeableItem)
		{
			likeableItem.Unlike();
		}, monitor);
	}

	private static void ChangeItemLikeStatus(SPListItem item, Action<ILikeableItem> changeLikeStatus, SPReliabilityMonitor monitor)
	{
		try
		{
			ILikeableItem obj = SPListItemToILikeable(item);
			changeLikeStatus(obj);
			monitor.Success();
		}
		catch (NotSupportedException ex)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(24438690u), ex);
			throw;
		}
		catch (UnauthorizedAccessException ex2)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(24438691u), ex2);
			throw;
		}
		catch (SPLikeException ex3)
		{
			if (ex3.ErrorCode == SPLikeErrorCode.LikeLimitExceeded)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(25215007u), ex3);
				ClientServiceException ex4 = new ClientServiceException(ex3.Message, ex3);
				ex4.ErrorInformation = new ErrorInformation
				{
					Message = ex3.Message,
					RESTfulErrorCode = ex3.ErrorCode.ToString()
				};
				ex4.ErrorInformation.HttpStatusCode = (HttpStatusCode)507;
				throw ex4;
			}
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25215008u), ex3);
			throw;
		}
		catch (Exception ex5)
		{
			monitor.UnexpectedFailure(ex5);
			throw;
		}
	}

	private static ILikeableItem SPListItemToILikeable(SPListItem item)
	{
		if (SPKillSwitch.IsActivated(LikeSupportedCheckKsId, "01/08/2018", "Like supported check"))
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
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Likes are not supported in this item."));
	}
}
