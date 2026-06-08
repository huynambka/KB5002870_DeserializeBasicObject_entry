using System.ComponentModel;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.OData.Formatter;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Batch;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class ODataHttpContentExtensions
{
	public static Task<ODataMessageReader> GetODataMessageReaderAsync(this HttpContent content, IServiceProvider requestContainer)
	{
		return content.GetODataMessageReaderAsync(requestContainer, CancellationToken.None);
	}

	public static async Task<ODataMessageReader> GetODataMessageReaderAsync(this HttpContent content, IServiceProvider requestContainer, CancellationToken cancellationToken)
	{
		if (content == null)
		{
			throw Error.ArgumentNull("content");
		}
		cancellationToken.ThrowIfCancellationRequested();
		IODataRequestMessage oDataRequestMessage = (IODataRequestMessage)(object)new ODataMessageWrapper(await content.ReadAsStreamAsync(), content.Headers)
		{
			Container = requestContainer
		};
		ODataMessageReaderSettings settings = ServiceProviderServiceExtensions.GetRequiredService<ODataMessageReaderSettings>(requestContainer);
		return new ODataMessageReader(oDataRequestMessage, settings);
	}
}
