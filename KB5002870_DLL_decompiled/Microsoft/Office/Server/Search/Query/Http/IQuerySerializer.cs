namespace Microsoft.Office.Server.Search.Query.Http;

internal interface IQuerySerializer
{
	string DefaultContentType { get; }

	T Deserialize<T>(byte[] data) where T : class;

	byte[] Serialize<T>(T objectToSerialize) where T : class;
}
