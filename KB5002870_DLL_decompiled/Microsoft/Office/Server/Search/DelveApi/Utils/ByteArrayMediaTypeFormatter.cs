using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal sealed class ByteArrayMediaTypeFormatter : MediaTypeFormatter
{
	public ByteArrayMediaTypeFormatter()
	{
		((MediaTypeFormatter)this).SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/octet-stream"));
	}

	public override bool CanReadType(Type type)
	{
		return type == typeof(byte[]);
	}

	public override bool CanWriteType(Type type)
	{
		return type == typeof(byte[]);
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream stream, HttpContent content, IFormatterLogger formatterLogger)
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			stream.CopyTo(memoryStream, 32768);
			taskCompletionSource.SetResult(memoryStream.ToArray());
		}
		catch (Exception exception)
		{
			taskCompletionSource.SetException(exception);
		}
		return taskCompletionSource.Task;
	}

	public override Task WriteToStreamAsync(Type type, object value, Stream stream, HttpContent content, TransportContext transportContext)
	{
		TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
		try
		{
			if (value == null)
			{
				value = new byte[0];
			}
			MemoryStream memoryStream = new MemoryStream((byte[])value);
			memoryStream.CopyTo(stream);
			taskCompletionSource.SetResult(null);
		}
		catch (Exception exception)
		{
			taskCompletionSource.SetException(exception);
		}
		return taskCompletionSource.Task;
	}
}
