using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Portal;

internal sealed class RatingsFeatureConstants
{
	public const string ImageStripUrl_Name = "Ratings_ImageStripUrl";

	public const string ImageStripRtlUrl_Name = "Ratings_ImageStripRtlUrl";

	public const string NewRatingIconUrl_Name = "Ratings_NewRatingIconUrl";

	public const string EmptyIconUrl_Name = "Ratings_EmptyIconUrl";

	public const string FeatureActivated_Name = "Ratings_FeatureActivated";

	public const string RatingsExperience_Name = "Ratings_VotingExperience";

	public const string RatingsEnabled_Name = "Ratings_Enabled";

	public const string ImageStripUrl_Value = "/_layouts/Images/Ratings.png";

	public const string ImageStripRtlUrl_Value = "/_layouts/Images/Ratingsrtl.png";

	public const string NewRatingIconUrl_Value = "/_layouts/Images/RatingsNew.png";

	public const string EmptyIconUrl_Value = "/_layouts/Images/RatingsEmpty.png";

	public const string FeatureActivated_True_Value = "true";

	public const string FeatureActivated_False_Value = "false";

	public const string RatingsExperience_Likes_Value = "Likes";

	public const string RatingsExperience_Ratings_Value = "Ratings";

	public const string LoadingImg = "<img src=\\'/_layouts/images/loading16.gif\\'> ";

	public static readonly Guid RatingsFieldGuid_FeatureId = new Guid("915c240e-a6cc-49b8-8b2c-0bff8b553ed3");

	public static readonly Guid RatingsFieldGuid_AverageRating = new Guid("5a14d1ab-1513-48c7-97b3-657a5ba6c742");

	public static readonly Guid RatingsFieldGuid_RatingCount = new Guid("b1996002-9167-45e5-a4df-b2c41c6723c7");

	public static readonly Guid RatingsFieldGuid_RatedBy = new Guid("4D64B067-08C3-43DC-A87B-8B8E01673313");

	public static readonly Guid RatingsFieldGuid_Ratings = new Guid("434F51FB-FFD2-4A0E-A03B-CA3131AC67BA");

	public static readonly string RatingsFieldName_AverageRating = "AverageRating";

	public static readonly string RatingsFieldName_RatingCount = "RatingCount";

	public static readonly string RatingsFieldName_RatedBy = "RatedBy";

	public static readonly string RatingsFieldName_Ratings = "Ratings";

	public static List<NGenKeyValuePair<Guid, string>> reputationAllFields = new List<NGenKeyValuePair<Guid, string>>
	{
		new NGenKeyValuePair<Guid, string>(RatingsFieldGuid_AverageRating, "Ratings"),
		new NGenKeyValuePair<Guid, string>(RatingsFieldGuid_RatingCount, "Ratings"),
		new NGenKeyValuePair<Guid, string>(RatingsFieldGuid_RatedBy, "Ratings"),
		new NGenKeyValuePair<Guid, string>(RatingsFieldGuid_Ratings, "Ratings"),
		new NGenKeyValuePair<Guid, string>(CommunitiesConstants.ContentReputation_LikesCount_FieldId, "Likes"),
		new NGenKeyValuePair<Guid, string>(CommunitiesConstants.ContentReputation_LikedBy_FieldId, "Likes")
	};

	public static List<NGenKeyValuePair<string, string>> ratingImages = new List<NGenKeyValuePair<string, string>>
	{
		new NGenKeyValuePair<string, string>("RatingsLargeStarFilled", "/_layouts/15/images/RatingsLargeStarFilled.png?rev=43"),
		new NGenKeyValuePair<string, string>("RatingsSmallStarEmpty", "/_layouts/15/images/RatingsSmallStarEmpty.png?rev=43"),
		new NGenKeyValuePair<string, string>("RatingsSmallStarFilled", "/_layouts/15/images/RatingsSmallStarFilled.png?rev=43"),
		new NGenKeyValuePair<string, string>("RatingsSmallStarLeftHalfFilled", "/_layouts/15/images/RatingsSmallStarLeftHalfFilled.png?rev=43"),
		new NGenKeyValuePair<string, string>("RatingsSmallStarRightHalfFilled", "/_layouts/15/images/RatingsSmallStarRightHalfFilled.png?rev=43"),
		new NGenKeyValuePair<string, string>("RatingsSmallStarHoveroverEmpty", "/_layouts/15/images/RatingsSmallStarHoveroverEmpty.png?rev=43"),
		new NGenKeyValuePair<string, string>("RatingsSmallStarHoveroverFilled", "/_layouts/15/images/RatingsSmallStarHoveroverFilled.png?rev=43")
	};

	private RatingsFeatureConstants()
	{
	}
}
