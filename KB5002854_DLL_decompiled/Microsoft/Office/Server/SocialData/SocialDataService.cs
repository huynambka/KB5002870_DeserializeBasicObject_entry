using System;
using System.Security.Permissions;
using System.Web.Services;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.SocialData;

[Obsolete("This class is deprecated")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/SocialDataService", Description = "Social Data Service")]
public sealed class SocialDataService : WebService
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DeletedSocialCommentDetail : DeletedSocialDataDetail
	{
		public DateTime LastModifiedTime
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal DeletedSocialCommentDetail()
		{
		}

		internal DeletedSocialCommentDetail(DeletedSocialComment comment)
		{
		}

		internal static DeletedSocialCommentDetail[] DetailsFrom(DeletedSocialComment[] comments)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class DeletedSocialDataDetail
	{
		public DateTime DeletedTime
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Owner
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Url
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal DeletedSocialDataDetail()
		{
		}

		internal DeletedSocialDataDetail(DeletedSocialData data)
		{
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DeletedSocialRatingDetail : DeletedSocialDataDetail
	{
		internal DeletedSocialRatingDetail()
		{
		}

		internal DeletedSocialRatingDetail(DeletedSocialRating rating)
		{
		}

		internal static DeletedSocialRatingDetail[] DetailsFrom(DeletedSocialRating[] ratings)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DeletedSocialTagDetail : DeletedSocialDataDetail
	{
		public Guid TermID
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal DeletedSocialTagDetail()
		{
		}

		internal DeletedSocialTagDetail(DeletedSocialTag tag)
		{
		}

		internal static DeletedSocialTagDetail[] DetailsFrom(DeletedSocialTag[] tags)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SocialCommentDetail : SocialDataDetail
	{
		public string Comment
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public bool IsHighPriority
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialCommentDetail()
		{
		}

		internal SocialCommentDetail(SocialComment comment)
		{
		}

		internal static SocialCommentDetail[] DetailsFromSocialComments(SocialComment[] comments)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SocialDataDetail
	{
		public DateTime LastModifiedTime
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Owner
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Title
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Url
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialDataDetail()
		{
		}

		internal SocialDataDetail(SocialData data)
		{
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SocialRatingAverageDetail
	{
		public float Average
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public long Count
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public int CurrentUserRating
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public DateTime LastModifiedTime
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Url
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialRatingAverageDetail()
		{
		}

		internal SocialRatingAverageDetail(SocialRatingAverage ratingAverage, SocialRating currentUserRating)
		{
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SocialRatingDetail : SocialDataDetail
	{
		public int Rating
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialRatingDetail()
		{
		}

		internal SocialRatingDetail(SocialRating rating)
		{
		}

		internal static SocialRatingDetail[] DetailsFromSocialRatings(SocialRating[] ratings)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SocialReplicationData
	{
		public SocialCommentDetail[] Comments
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public DeletedSocialCommentDetail[] DeletedComments
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public DeletedSocialRatingDetail[] DeletedRatings
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public DeletedSocialTagDetail[] DeletedTags
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public SocialRatingDetail[] Ratings
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public SocialTagDetail[] Tags
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SocialTagDetail : SocialDataDetail
	{
		public bool IsPrivate
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public TermDetail Term
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialTagDetail()
		{
		}

		internal SocialTagDetail(SocialTag tag)
		{
		}

		internal static SocialTagDetail[] DetailsFromSocialTags(SocialTag[] tags)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TermDetail
	{
		public Guid Id
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Name
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal TermDetail()
		{
		}

		internal TermDetail(Term term)
		{
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SocialTermDetail
	{
		public long Count
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public TermDetail Term
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialTermDetail()
		{
		}

		internal SocialTermDetail(SocialTerm term)
		{
		}

		internal static SocialTermDetail[] DetailsFromSocialTerms(SocialTerm[] terms)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SocialUrlDetail
	{
		public long Count
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		public string Url
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal SocialUrlDetail()
		{
		}

		internal SocialUrlDetail(SocialUrl url)
		{
		}

		internal static SocialUrlDetail[] DetailsFromSocialUrls(SocialUrl[] urls)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public int CountCommentsOfUser(string userAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public int CountCommentsOnUrl(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is being deprecated")]
	[WebMethod]
	public int CountCommentsOfUserOnUrl(string userAccountName, string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialCommentDetail[] GetCommentsOfUser(string userAccountName, int? maximumItemsToReturn, int? startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is being deprecated")]
	[WebMethod]
	public SocialCommentDetail[] GetCommentsOnUrl(string url, int? maximumItemsToReturn, int? startIndex, DateTime? excludeItemsTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialCommentDetail[] GetCommentsOfUserOnUrl(string userAccountName, string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is being deprecated")]
	[WebMethod]
	public SocialCommentDetail AddComment(string url, string comment, bool? isHighPriority, string title)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public DateTime UpdateComment(string url, DateTime lastModifiedTime, string comment, bool isHighPriority)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is being deprecated")]
	[WebMethod]
	public void DeleteComment(string url, DateTime lastModifiedTime)
	{
	}

	[WebMethod]
	public int CountRatingsOnUrl(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[WebMethod]
	public SocialRatingDetail[] GetRatingsOfUser(string userAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[WebMethod]
	public SocialRatingDetail[] GetRatingsOnUrl(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[WebMethod]
	public SocialRatingDetail GetRatingOnUrl(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[WebMethod]
	public SocialRatingDetail GetRatingOfUserOnUrl(string userAccountName, string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[WebMethod]
	public DateTime SetRating(string url, int rating, string title, FeedbackData analysisDataEntry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[WebMethod]
	public void DeleteRating(string url)
	{
	}

	[WebMethod]
	public SocialRatingAverageDetail GetRatingAverageOnUrl(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[WebMethod]
	public void PropagateRating(string url)
	{
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public int CountTagsOfUser(string userAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is being deprecated")]
	[WebMethod]
	public SocialTermDetail[] GetTagTerms(int? maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTermDetail[] GetTagTermsOfUser(string userAccountName, int? maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTermDetail[] GetTagTermsOnUrl(string url, int? maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTermDetail[] GetAllTagTerms(int? maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTermDetail[] GetAllTagTermsForUrlFolder(string urlFolder, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTagDetail[] GetTags(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTagDetail[] GetTagsOfUser(string userAccountName, int? maximumItemsToReturn, int? startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public string[] GetTagUrls(Guid termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public string[] GetTagUrlsByKeyword(string keyword)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public string[] GetTagUrlsOfUser(Guid termID, string userAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public string[] GetTagUrlsOfUserByKeyword(string keyword, string userAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialUrlDetail[] GetAllTagUrls(Guid termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialUrlDetail[] GetAllTagUrlsByKeyword(string keyword)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTagDetail AddTag(string url, Guid termID, string title, bool? isPrivate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialTagDetail AddTagByKeyword(string url, string keyword, string title, bool? isPrivate)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public void DeleteTag(string url, Guid termID)
	{
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public void DeleteTagByKeyword(string url, string keyword)
	{
	}

	[Obsolete("This method is being deprecated")]
	[WebMethod]
	public void DeleteTags(string url)
	{
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialReplicationData GetSocialDataForIncrementalReplication(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public SocialReplicationData GetSocialDataForFullReplication(string userAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is deprecated")]
	[WebMethod]
	public bool ReplicateIncrementalSocialData(SocialReplicationData changes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("This method is  deprecated")]
	[WebMethod]
	public bool ReplicateFullSocialData(string userAccountName, SocialReplicationData changes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
