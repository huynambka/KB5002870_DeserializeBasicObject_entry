using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

internal interface IRequestExecutor
{
	Task<T> PostAndDeserializeJsonAsync<T>(string endpoint, HttpContent postData, CancellationToken cancellationToken = default(CancellationToken));
}
