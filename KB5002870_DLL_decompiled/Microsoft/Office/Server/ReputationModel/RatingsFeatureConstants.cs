using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.ReputationModel;

internal sealed class RatingsFeatureConstants
{
	public const string RatingsExperience_Likes_Value = "Likes";

	public const string RatingsExperience_Name = "Ratings_VotingExperience";

	public const string RatingsExperience_Ratings_Value = "Ratings";

	public static readonly Guid RatingsFieldGuid_AverageRating;

	public static readonly Guid RatingsFieldGuid_FeatureId;

	public static readonly Guid RatingsFieldGuid_RatedBy;

	public static readonly Guid RatingsFieldGuid_RatingCount;

	public static readonly Guid RatingsFieldGuid_Ratings;

	public static readonly char ratingValuesDelimiter;

	public static List<Microsoft.Office.Server.ReputationModel.NGenKeyValuePair<Guid, string>> reputationAllFields;
}
