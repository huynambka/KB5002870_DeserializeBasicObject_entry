using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration.Query;

[DataContract]
public sealed class SearchProvider : ISearchProvider
{
	private static class ProviderSqlColums
	{
		public const int Id = 0;

		public const int DisplayName = 1;

		public const int FlowName = 2;

		public const int Name = 3;

		public const int IsRemote = 4;
	}

	internal const int NameMaxLength = 256;

	internal const int FlowNameMaxLength = 1024;

	internal static readonly string LocalSharePointProviderName = "Local SharePoint Provider";

	internal static readonly string LocalSharePointProviderId = "FA947043-6046-4F97-9714-40D4C113963D";

	internal static readonly Guid LocalSharePointProviderGuid = new Guid(LocalSharePointProviderId);

	internal static readonly string LocalSharePointProviderFlow = "Microsoft.SharePointSearchProviderFlow";

	internal static readonly string LocalPeopleProviderName = "Local People Provider";

	internal static readonly string LocalPeopleProviderId = "E4BCC058-F133-4425-8FFC-1D70596FFD33";

	internal static readonly Guid LocalPeopleProviderGuid = new Guid(LocalPeopleProviderId);

	internal static readonly string LocalPeopleProviderFlow = "Microsoft.PeopleSearchFlow";

	internal static readonly string RemoteSharePointProviderName = "Remote SharePoint Provider";

	internal static readonly string RemoteSharePointProviderId = "1E0C8601-2E5D-4CCB-9561-53743B5DBDE7";

	internal static readonly Guid RemoteSharePointProviderGuid = new Guid(RemoteSharePointProviderId);

	internal static readonly string RemoteSharePointProviderFlow = "Microsoft.RemoteSharepointFlow";

	internal static readonly string RemotePeopleProviderName = "Remote People Provider";

	internal static readonly string RemotePeopleProviderId = "E377CAAA-FCAF-4a1b-B7A1-E69A506A07AA";

	internal static readonly Guid RemotePeopleProviderGuid = new Guid(RemotePeopleProviderId);

	internal static readonly string RemotePeopleProviderFlow = "Microsoft.RemoteSharepointFlow";

	internal static readonly string OpenSearchProviderName = "OpenSearch Provider";

	internal static readonly string OpenSearchProviderId = "3A17E140-1574-4093-BAD6-E19CDF1C0121";

	internal static readonly Guid OpenSearchProviderGuid = new Guid(OpenSearchProviderId);

	internal static readonly string OpenSearchProviderFlow = "Microsoft.OpenSearchProviderFlow";

	internal static readonly string ExchangeSearchProviderName = "Exchange Search Provider";

	internal static readonly string ExchangeSearchProviderId = "3A17E140-1574-4093-BAD6-E19CDF1C0122";

	internal static readonly Guid ExchangeSearchProviderGuid = new Guid(ExchangeSearchProviderId);

	internal static readonly string ExchangeSearchProviderFlow = "Microsoft.ExchangeSearchProviderFlow";

	internal static readonly string AcronymDefinitionProviderName = "Acronym Definition Provider";

	internal static readonly string AcronymDefinitionProviderId = "50fe6aad-274f-4f99-a5f4-5ed05999db7c";

	internal static readonly Guid AcronymDefinitionProviderGuid = new Guid(AcronymDefinitionProviderId);

	internal static readonly string AcronymDefinitionProviderFlow = "Microsoft.AcronymDefinitionProviderFlow";

	internal static readonly string BestBetProviderName = "Best Bet Provider";

	internal static readonly string BestBetProviderId = "8D07E50A-C924-4FB0-94B1-89573E0C2200";

	internal static readonly Guid BestBetProviderGuid = new Guid(BestBetProviderId);

	internal static readonly string BestBetProviderFlow = "Microsoft.BestBetProviderFlow";

	internal static readonly string PersonalFavoritesProviderName = "Personal Favorites Provider";

	internal static readonly string PersonalFavoritesProviderId = "8E35D350-E91E-4a6f-BE79-5009E5ED2A84";

	internal static readonly Guid PersonalFavoritesProviderGuid = new Guid(PersonalFavoritesProviderId);

	internal static readonly string PersonalFavoritesProviderFlow = "Microsoft.PersonalFavoritesProviderFlow";

	internal static readonly string GraphProviderName = "Graph Provider";

	internal static readonly string GraphProviderId = "0FA61622-80D1-4A8B-BCAA-E51327956397";

	internal static readonly Guid GraphProviderGuid = new Guid(GraphProviderId);

	internal static readonly string GraphProviderFlow = "Microsoft.GraphSearchProviderFlow";

	internal static HashSet<Guid> RemoteProviders = new HashSet<Guid> { RemoteSharePointProviderGuid, RemotePeopleProviderGuid, OpenSearchProviderGuid, ExchangeSearchProviderGuid };

	[DataMember]
	public Guid Id { get; internal set; }

	[DataMember]
	public string DisplayName { get; internal set; }

	[DataMember]
	public string FlowName { get; internal set; }

	[DataMember]
	public string Name { get; internal set; }

	[DataMember]
	public bool IsRemote { get; internal set; }

	public SearchProvider()
	{
	}

	internal SearchProvider(IDataReader reader)
	{
		Id = reader.GetGuid(0);
		DisplayName = reader.GetString(1);
		FlowName = reader.GetString(2);
		Name = reader.GetString(3);
		IsRemote = reader.GetBoolean(4);
	}
}
