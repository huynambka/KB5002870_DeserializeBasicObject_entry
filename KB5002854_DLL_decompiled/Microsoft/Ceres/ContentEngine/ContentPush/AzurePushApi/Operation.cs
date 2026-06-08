namespace Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;

internal sealed class Operation
{
	internal sealed class Content
	{
		public string data { get; set; }

		public string encryption { get; set; }
	}

	public string type { get; set; }

	public uint indexSystem { get; set; }

	public string tenant { get; set; }

	public string callbackHref { get; set; }

	public long localId { get; set; }

	public string correlationId { get; set; }

	public long version { get; set; }

	public int priority { get; set; }

	public Content encryptedContent { get; set; }

	public char origin { get; set; }

	public int metaDataChunkSize { get; set; }

	public string continuationToken { get; set; }

	public string targetContentFarm { get; set; }

	public string indexType { get; set; }

	public string indexName { get; set; }

	public string clientId { get; set; }

	public string updateGroup { get; set; }

	public bool hideFromAnalytics { get; set; }

	public string siteCollectionId { get; set; }

	public string webId { get; set; }

	public string listId { get; set; }

	public string uniqueId { get; set; }

	public int timeToLiveMs { get; set; }

	public string groupId { get; set; }

	public string customPayload { get; set; }

	public bool? isModernGroup { get; set; }

	public string geoLocation { get; set; }
}
