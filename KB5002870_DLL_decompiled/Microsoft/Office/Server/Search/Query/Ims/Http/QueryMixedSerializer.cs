using System.IO;
using System.IO.Compression;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Http;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class QueryMixedSerializer : IQuerySerializer
{
	private readonly IQuerySerializer inputSerializerInstance;

	private readonly IQuerySerializer outputSerializerInstance;

	public string DefaultContentType => outputSerializerInstance.DefaultContentType;

	internal bool InputIsCompressed { get; set; }

	internal bool OutputIsCompressed { get; set; }

	public QueryMixedSerializer(IQuerySerializer inputSerializer, IQuerySerializer outputSerializer)
	{
		inputSerializerInstance = inputSerializer;
		outputSerializerInstance = outputSerializer;
		string output = $"QueryHandler : Serializers input:{((object)inputSerializerInstance).GetType().FullName} / output:{((object)outputSerializer).GetType().FullName}.";
		ULS.SendTraceTag(25261961u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
	}

	public QueryMixedSerializer(IQuerySerializer inputSerializer, IQuerySerializer outputSerializer, bool inputIsCompressed, bool outputIsCompressed)
		: this(inputSerializer, outputSerializer)
	{
		InputIsCompressed = inputIsCompressed;
		OutputIsCompressed = outputIsCompressed;
	}

	public T Deserialize<T>(byte[] data) where T : class
	{
		if (InputIsCompressed)
		{
			using (MemoryStream stream = new MemoryStream(data))
			{
				using MemoryStream memoryStream = new MemoryStream();
				using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
				gZipStream.CopyTo(memoryStream);
				return inputSerializerInstance.Deserialize<T>(memoryStream.ToArray());
			}
		}
		return inputSerializerInstance.Deserialize<T>(data);
	}

	public byte[] Serialize<T>(T objectToSerialize) where T : class
	{
		byte[] array = outputSerializerInstance.Serialize<T>(objectToSerialize);
		if (OutputIsCompressed)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (MemoryStream memoryStream2 = new MemoryStream(array))
				{
					using GZipStream destination = new GZipStream(memoryStream, CompressionMode.Compress);
					memoryStream2.CopyTo(destination);
				}
				return memoryStream.ToArray();
			}
		}
		return array;
	}
}
