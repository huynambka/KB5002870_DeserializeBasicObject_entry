namespace Microsoft.Vroom.Helpers;

internal enum PeopleProviderErrorCodes
{
	PeopleProvider_GetItemViewers_Failed,
	PeopleProvider_GetTrendingPeople_Failed,
	PeopleProvider_GetManagerChain_Failed,
	PeopleProvider_AllDataSources_Failed,
	PeopleProvider_RankPeople_Failed,
	PeopleProvider_GetRelevantPeople_NoPeopleFound,
	PeopleProvider_GetItemViewers_NoPeopleFound,
	PeopleProvider_GetItemViewers_NoActivitiesFound
}
