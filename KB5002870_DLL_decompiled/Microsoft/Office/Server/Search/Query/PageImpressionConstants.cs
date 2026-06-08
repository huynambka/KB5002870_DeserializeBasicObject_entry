using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query;

public sealed class PageImpressionConstants
{
	public const int BucketCount = 4096;

	public const string PageImpressionInPropertyBag = "piPageImpression";

	public const string PageImpressionBlockType = "piPageImpressionBlockType";

	public const string PageImpressionResultId = "piSearchResultId";

	public const string AdvancedSearchProperty = "AdvancedSearch";

	public const string SuggestedQueryProperty = "SuggestedQuery";

	public const string QuerySessionProperty = "QuerySession";

	public const byte OrganicSearchSet = 0;

	public const byte PeopleSearchSet = 1;

	public const byte RefinerSet = 2;

	public const byte BestBetBlockType = 0;

	public const byte PersonalFavoritesBlockType = 1;

	public const byte RelevantBlockType = 2;

	internal const int maxResultsInBackwardCompat = 10;

	internal const int maxResultsInSpo = 10;

	internal const byte customBlockMin = 100;

	public static readonly Guid BestBetBlockId = new Guid("441A5CE9-BB8E-421a-97E5-B9B179E39521");

	public static readonly Guid PersonalFavoriteBlockId = new Guid("7A1ED317-E147-466e-954E-076B94D3C9D0");

	public static readonly Guid RelevantBlockId = new Guid("521C97A3-0A28-415e-948F-79210DF65895");

	internal static Dictionary<string, NGenWrapper<KeyValuePair<byte, NGenWrapper<Guid>>>> BlockTypeToId = new Dictionary<string, NGenWrapper<KeyValuePair<byte, NGenWrapper<Guid>>>>
	{
		{
			KnownTableTypes.SpecialTermResults,
			new KeyValuePair<byte, NGenWrapper<Guid>>(0, BestBetBlockId)
		},
		{
			KnownTableTypes.RelevantResults,
			new KeyValuePair<byte, NGenWrapper<Guid>>(2, RelevantBlockId)
		},
		{
			KnownTableTypes.PersonalFavoriteResults,
			new KeyValuePair<byte, NGenWrapper<Guid>>(1, PersonalFavoriteBlockId)
		}
	};
}
