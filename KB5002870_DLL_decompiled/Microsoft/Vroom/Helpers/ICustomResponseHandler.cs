using System.Net.Http;

namespace Microsoft.Vroom.Helpers;

public interface ICustomResponseHandler
{
	void HandleResponse(HttpResponseMessage response);
}
