using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace System.Web.Http.Results;

public class JsonResult<T> : IHttpActionResult
{
	private readonly T _content;

	private readonly JsonSerializerSettings _serializerSettings;

	private readonly Encoding _encoding;

	private readonly StatusCodeResult.IDependencyProvider _dependencies;

	public T Content => _content;

	public JsonSerializerSettings SerializerSettings => _serializerSettings;

	public Encoding Encoding => _encoding;

	public HttpRequestMessage Request => _dependencies.Request;

	public JsonResult(T content, JsonSerializerSettings serializerSettings, Encoding encoding, HttpRequestMessage request)
		: this(content, serializerSettings, encoding, (StatusCodeResult.IDependencyProvider)new StatusCodeResult.DirectDependencyProvider(request))
	{
	}

	public JsonResult(T content, JsonSerializerSettings serializerSettings, Encoding encoding, ApiController controller)
		: this(content, serializerSettings, encoding, (StatusCodeResult.IDependencyProvider)new StatusCodeResult.ApiControllerDependencyProvider(controller))
	{
	}

	private JsonResult(T content, JsonSerializerSettings serializerSettings, Encoding encoding, StatusCodeResult.IDependencyProvider dependencies)
	{
		if (serializerSettings == null)
		{
			throw new ArgumentNullException("serializerSettings");
		}
		if (encoding == null)
		{
			throw new ArgumentNullException("encoding");
		}
		_content = content;
		_serializerSettings = serializerSettings;
		_encoding = encoding;
		_dependencies = dependencies;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(Execute());
	}

	private HttpResponseMessage Execute()
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK);
		try
		{
			ArraySegment<byte> arraySegment = Serialize();
			httpResponseMessage.Content = new ByteArrayContent(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
			MediaTypeHeaderValue mediaTypeHeaderValue = new MediaTypeHeaderValue("application/json");
			mediaTypeHeaderValue.CharSet = _encoding.WebName;
			httpResponseMessage.Content.Headers.ContentType = mediaTypeHeaderValue;
			httpResponseMessage.RequestMessage = _dependencies.Request;
			return httpResponseMessage;
		}
		catch
		{
			httpResponseMessage.Dispose();
			throw;
		}
	}

	private ArraySegment<byte> Serialize()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		JsonSerializer val = JsonSerializer.Create(_serializerSettings);
		using MemoryStream memoryStream = new MemoryStream();
		using (TextWriter textWriter = new StreamWriter(memoryStream, _encoding, 1024, leaveOpen: true))
		{
			JsonTextWriter val2 = new JsonTextWriter(textWriter);
			((JsonWriter)val2).CloseOutput = false;
			JsonWriter val3 = (JsonWriter)(object)val2;
			try
			{
				val.Serialize(val3, (object)_content);
				val3.Flush();
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		return new ArraySegment<byte>(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}
}
