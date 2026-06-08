using System.IO;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace System.Web.Http.ModelBinding;

public class JQueryMvcFormUrlEncodedFormatter : FormUrlEncodedMediaTypeFormatter
{
	private readonly HttpConfiguration _configuration;

	public JQueryMvcFormUrlEncodedFormatter()
	{
	}

	public JQueryMvcFormUrlEncodedFormatter(HttpConfiguration config)
	{
		_configuration = config;
	}

	public override bool CanReadType(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		return true;
	}

	public override Task<object> ReadFromStreamAsync(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (readStream == null)
		{
			throw new ArgumentNullException("readStream");
		}
		if (((FormUrlEncodedMediaTypeFormatter)this).CanReadType(type))
		{
			return ((FormUrlEncodedMediaTypeFormatter)this).ReadFromStreamAsync(type, readStream, content, formatterLogger);
		}
		return ReadFromStreamAsyncCore(type, readStream, content, formatterLogger);
	}

	private async Task<object> ReadFromStreamAsyncCore(Type type, Stream readStream, HttpContent content, IFormatterLogger formatterLogger)
	{
		FormDataCollection fd = (FormDataCollection)(await _003C_003En__FabricatedMethod4(typeof(FormDataCollection), readStream, content, formatterLogger));
		try
		{
			return fd.ReadAs(type, string.Empty, ((MediaTypeFormatter)this).RequiredMemberSelector, formatterLogger, _configuration);
		}
		catch (Exception ex)
		{
			if (formatterLogger == null)
			{
				throw;
			}
			formatterLogger.LogError(string.Empty, ex);
			return MediaTypeFormatter.GetDefaultValueForType(type);
		}
	}

	[CompilerGenerated]
	private Task<object> _003C_003En__FabricatedMethod4(Type P_0, Stream P_1, HttpContent P_2, IFormatterLogger P_3)
	{
		return ((FormUrlEncodedMediaTypeFormatter)this).ReadFromStreamAsync(P_0, P_1, P_2, P_3);
	}
}
